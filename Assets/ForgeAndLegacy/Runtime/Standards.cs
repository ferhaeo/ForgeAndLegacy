using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        readonly Texture2D[] insignia=new Texture2D[Guilds.Count];
        readonly bool[] generatedInsignia=new bool[Guilds.Count];
        public Texture2D Crest(int guild)=>insignia[guild];
        public int MemberCount=>townfolk.Count;
        public Vector3 MemberPoint(int id)
        {
            var p=townfolk[id];
            if(p.length==0)return p.root.position;
            return p.root.parent.TransformPoint(WalkAt(p,p.start+Time.time*p.pace,out _,out _,out _));
        }
        public bool MemberPresent(int id)=>townfolk[id].root.gameObject.activeInHierarchy;
        public int Meetable(Vector3 eye,Vector3 forward)
        {
            int id=-1;
            if(sleeping || townfolk.Count==0 || FarFromMarket(eye,4,out var local))return -1;
            float best=float.MaxValue;
            foreach(var member in townfolk)
            {
                if(member.route.SqrDistance(local)>16 || !member.root.gameObject.activeInHierarchy)continue;
                var chest=member.root.position+Vector3.up*1.37f*member.root.localScale.y;
                var gap=chest-eye;
                float d=gap.magnitude;
                if(d>2.95f || d<.08f)continue;
                float cos=Vector3.Dot(forward,gap/d);
                float merit=(1-cos)*6+d*.12f;
                if(cos<.72f || merit>=best || Physics.Linecast(eye,chest,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
                best=merit;
                id=member.role;
            }
            return id;
        }
        // One woven field and the same heraldic device on the banner, belt and handbook.
        static Texture2D PaintStandard(int guild)
        {
            const int width=160,height=200;
            var look=GameIdentity.Current.Group(guild);
            var ground=look.fabric;
            Color thread=new Color(1,.83f,.46f);
            Color light=new Color(1,.94f,.74f);
            var pixels=new Color32[width*height];
            for(int py=0;py<height;py++)
            for(int px=0;px<width;px++)
            {
                float x=(px+.5f-80)/65,y=(py+.5f-100)/65;
                float a=Mathf.Abs(x),b=Mathf.Abs(y);
                float rim=Mathf.Min(80-Mathf.Abs(px+.5f-80),100-Mathf.Abs(py+.5f-100));
                bool border=(rim>=4 && rim<=7) || (rim>=12 && rim<=13) || (b>1.18f && Mathf.Abs(a-.84f)+Mathf.Abs(b-1.29f)<.112f);
                bool device=false;
                switch(look.symbol)
                {
                    case GameIdentity.Symbol.Hammer: // Forge hammer
                        float u=x*.84f-y*.54f,v=y*.84f+x*.54f;
                        device=(Mathf.Abs(u)<.093f && v>-.92f && v<.78f) ||
                            (v>.22f && v<.65f && u>-.73f && u<.68f && (u>-.26f || v<.62f+.36f*(u+.26f))) ||
                            (u>.54f && u<.78f && v>.17f && v<.69f);
                        break;
                    case GameIdentity.Symbol.Picks: // Crossed picks
                        float s=(a+y)*.707f,t=(a-y)*.707f;
                        device=(Mathf.Abs(t)<.074f && s<.91f) || (Mathf.Abs(s)<.074f && t<1) ||
                            (Mathf.Abs(s-.68f+.51f*t*t)<.125f-.125f*Mathf.Abs(t) && Mathf.Abs(t)<.88f);
                        break;
                    case GameIdentity.Symbol.Scales: // Balance
                        float cord=Mathf.Abs(a-.56f);
                        device=(a<.063f && y>-.72f && y<.76f) || (a<.39f && Mathf.Abs(y+.73f)<.068f) ||
                            (a<.7f && Mathf.Abs(y-.39f-.096f*a)<.06f) || (a+Mathf.Abs(y-.65f)<.17f) ||
                            (y<.44f && y>-.22f && Mathf.Abs(cord-(.44f-y)*.42f)<.031f) ||
                            (y<-.18f && cord*cord+(y+.16f)*(y+.16f)<.105f);
                        break;
                    case GameIdentity.Symbol.Tower: // Crenellated tower
                        device=(a<.49f-.12f*y && y>-.73f && y<.38f && !(a<.155f && y<-.37f) &&
                                !(a<.075f && Mathf.Abs(y-.095f)<.13f)) ||
                            (a<.7f && y>.36f && y<.79f && (y<.56f || a>.45f || a<.125f)) ||
                            (a<.71f && Mathf.Abs(y+.75f)<.086f);
                        break;
                    default: // Compass rose
                        device=(a+.225f*b<.246f || b+.28f*a<.258f ||
                            Mathf.Abs(a-b)+.33f*(a+b)<.407f || Mathf.Abs(x*x+y*y-.49f)<.043f) && a+b>.13f;
                        break;
                }
                float grain=.956f+.024f*Mathf.Sin(px*2.7f)+.02f*Mathf.Sin(py*2.8f);
                Color color=(device?light:border?thread:ground)*grain;
                color.a=1;
                pixels[py*width+px]=color;
            }
            var tex=new Texture2D(width,height,TextureFormat.RGBA32,true){name=GameIdentity.Current.Group(guild).sign,wrapMode=TextureWrapMode.Clamp};
            tex.SetPixels32(pixels);tex.Apply(true,true);
            return tex;
        }
        Material Device(int guild)
        {
            string key="Cadia:Guild"+guild;
            if(paints.TryGetValue(key,out var material))return material;
            var image=GameIdentity.Current.Group(guild).artwork;
            generatedInsignia[guild]=!image;
            insignia[guild]=image?image:PaintStandard(guild);
            material=new Material(Surface("Linen","FFFFFF",.06f)){name=key,mainTexture=insignia[guild]};
            paints.Add(key,material);
            return material;
        }
        void DressMember(Citizen person)
        {
            int guild=Guilds.Of(person.role);
            var material=Device(guild);
            var root=person.root;
            Panel(person.joints[0],"Kemer arması",material,4,3,(u,v)=>
                U((u-.5f)*.176f,-.161f+.219f*v,.23f-.016f*v-.028f*(u-.5f)*(u-.5f)));
            if(!Guilds.IsHost(person.role))return;
            Vector3 inward=guild<2?Vector3.right:guild<4?Vector3.left:Vector3.back;
            root.localRotation=Quaternion.LookRotation(inward);
            var side=Vector3.Cross(Vector3.up,inward);
            var pole=Group(GameIdentity.Current.Group(guild).sign,person.a+side*.97f-inward*.16f,root.parent);
            pole.localRotation=root.localRotation;
            var timber=Surface("P4","65462F",.21f);
            Rod(pole,U(0,0,0),U(0,3.53f,0),.046f,timber);
            Band(pole,bronze,U(0,.16f,0),.31f,.12f,.12f);
            Rod(pole,U(-.65f,3.32f,.061f),U(.65f,3.32f,.061f),.034f,bronze);
            Band(pole,bronze,U(0,3.54f,0),.14f,.075f,.075f);
            Panel(pole,"Lonca sancağı",material,20,12,(u,v)=>{
                float folds=(1-.63f*v)*(.064f*Mathf.Sin(15*u+v)+.035f*Mathf.Sin(28*u-2*v));
                return U((u-.5f)*1.12f,1.94f+1.37f*v-.16f*(1-v)*(1-Mathf.Abs(2*u-1)),.16f+folds);
            });
        }
    }
}
