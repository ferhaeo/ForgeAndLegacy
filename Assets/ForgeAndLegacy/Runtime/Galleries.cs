using UnityEngine;

namespace ForgeAndLegacy
{
    // Galleries use separate local origins. A saved position identifies its
    // gallery independently of which surface mines were discovered.
    internal static class Gallery
    {
        public const int First=12, Slots=6;
        public static int Waypoint(int n)=>n==0?2:n==1?3:9;
        public static Vector3 Origin(int n)=>new(3000+100*n,20,0);
        public static float Length(int n)=>32+n*4;
        public static float Bend(int n,float z)=>Mathf.Sin(z*(.16f+n*.031f))*(1+n*.48f);
        public static int Index(Vector3 p)
        {
            for(int n=0;n<3;n++)
            {
                var v=p-Origin(n);
                if(v.y>-.3f && v.y<.7f && v.z>=0 && v.z<=Length(n) && Mathf.Abs(v.x-Bend(n,v.z))<=3.4f)return n;
            }
            return -1;
        }
        public static Vector3 Site(int n,int slot)
        {
            float z=6+(Length(n)-9)*slot/(Slots-1);
            return new Vector3(Bend(n,z)+(slot%2==0?-1.28f:1.28f),0,z);
        }
    }

    public sealed partial class WorkshopArt
    {
        readonly Transform[] galleries=new Transform[3];
        public void SwitchGallery(int current)
        {
            for(int i=0;i<3;i++)galleries[i].gameObject.SetActive(current==i);
        }
        public void UndergroundLight()
        {
            sun.intensity=0;
            RenderSettings.ambientLight=new Color(.17f,.19f,.245f);
            RenderSettings.fogColor=new Color(.028f,.032f,.047f);
            RenderSettings.fogDensity=.035f;
        }
        void BuildGalleries()
        {
            for(int n=0;n<3;n++)
            {
                var root=galleries[n]=Group(Cadia.Names[Gallery.Waypoint(n)],Gallery.Origin(n));
                var tunnel=Group("Tahkimat",Vector3.zero,root);
                var y=new Yard(this,tunnel);
                y.At(0,0,0);
                int length=(int)Gallery.Length(n);
                var rock=Surface("P8",n==0?"B47A56":n==1?"888787":"65758E",.32f,0,.43f);
                var floor=Surface("P12","9D897C",.17f,0,.42f);
                var timber=Surface("P14","98633A",.19f,0,.68f);
                float X(float z)=>Gallery.Bend(n,z);
                var random=new System.Random(714+n);
                float Random(float radius)=>radius*((float)random.NextDouble()*2-1);
                // Continuous arch with a jagged crown, walkable central path and
                // collision strips kept clear of the ore on either side.
                Vector3[] last=null;
                for(int j=0;j<=length*2;j++)
                {
                    float z=j*.5f,x=X(z);
                    var ring=new Vector3[15];
                    for(int k=0;k<ring.Length;k++)
                    {
                        float a=Mathf.PI*k/14;
                        float rad=2.93f+Random(.29f)+.17f*Mathf.Sin(.5f*z);
                        ring[k]=U(x-rad*Mathf.Cos(a),.96f+rad*Mathf.Sin(a)+Random(.18f),z);
                        if(k==0 || k==14)ring[k].y=-.22f;
                        if(j>0 && k>0)y.Q(rock,ring[k-1],last[k-1],last[k],ring[k],.5f,.75f,z);
                    }
                    last=ring;
                    y.Box(timber,x,.012f,z,1.64f,.04f,.16f,false,Random(5));
                    for(int side=-1;side<=1;side+=2)
                    {
                        if(j>0)y.Beam(ironBand,U(X(z-.5f)+side*.54f,.055f,z-.5f),U(x+side*.54f,.055f,z),.056f);
                        y.Solid(x+side*2.82f,1.5f,z,.81f,3.6f,.58f);
                        var stone=Prop("Rock",tunnel,U(x+side*(2.39f+Random(.18f)),.06f,z),.34f+Random(.19f),U(9,Random(180),24));
                        stone.localScale*=1.42f;
                        if(j%3==0)
                        {
                            var outcrop=Prop("Rock",tunnel,U(x+side*2.95f,.58f+Random(.44f),z),
                                1,U(Random(15),Random(32),side*Random(12)));
                            outcrop.localScale=U(1.07f,1.75f+Random(.72f),1.85f+Random(.53f));
                            outcrop.GetComponentInChildren<Renderer>().sharedMaterial=rock;
                        }
                    }
                }
                y.Box(floor,0,-.21f,length/2,14,.42f,length+1,true);
                y.Box(rock,0,2,length+.25f,14,6,.5f,true);
                y.Box(timber,0,2,-.23f,14,6,.46f,true);
                for(int i=-5;i<=5;i++)
                    y.Box(board,i*.46f,1.55f,.036f,.441f,3.1f,.08f);
                for(int j=1;j<length;j+=4)
                {
                    float x=X(j);
                    y.Box(timber,x,3.03f,j,5.08f,.26f,.27f);
                    for(int side=-1;side<=1;side+=2)
                    {
                        y.Box(timber,x+2.14f*side,1.5f,j,.242f,3.15f,.27f,true);
                        y.Beam(timber,U(x+2.15f*side,2,j),U(x+side*1.1f,3,j),.18f);
                        y.Box(ironBand,x+2.14f*side,.47f,j,.258f,.13f,.29f);
                    }
                    float lx=x+((j/4)%2==0?-1.81f:1.81f);
                    var lamp=Group("Galeri kandili",U(lx,2.05f,j),root);
                    Part("Cam",0,0,0,.135f,.23f,.135f,"*FFC363",false,lamp);
                    for(int side=-1;side<=1;side+=2)Part("Demir",0,side*.135f,0,.208f,.055f,.208f,iron,false,lamp);
                    y.Box(ironBand,lx,2.56f,j,.025f,.82f,.025f);
                    var light=lamp.gameObject.AddComponent<Light>();
                    light.type=LightType.Point;light.range=7;light.intensity=12.7f;
                    light.color=n==2 && j%8==5?new Color(.4f,.69f,1):new Color(1,.61f,.29f);
                }
                Prop("Crate",tunnel,U(-1.15f,.28f,2.4f),1.35f,Vector3.zero,3);
                y.Solid(-1.15f,.34f,2.4f,1.29f,.68f,.9f);
                y.Build("Galeri");
                Batch(tunnel);
                Sign(root,"ÇIKIŞ",0,2.34f,.19f,180);
                root.gameObject.SetActive(false);
            }
        }
    }

    public sealed partial class Workshop
    {
        public Mining Mine {get;private set;}=new();
        public int Underground {get;private set;}=-1;
        public Vector3 Mouth(int n)
        {
            var p=DepositAt(n==0?0:n==1?3:8);
            p.z+=n==2?2.46f:5.22f;
            p.y=Altitude(p.x-Cadia.Origin,p.z)+.075f;
            return p;
        }
        int Entrance()
        {
            if(!Outside || Underground>=0)return -1;
            for(int n=0;n<3;n++)
            {
                if(Range(Gallery.Waypoint(n))>15)continue;
                var point=Mouth(n);
                if(Near(point.x,point.z,3.35f))return n;
            }
            return -1;
        }
        public bool Passage()
        {
            if(Hitched){Tell("Önce J ile arabayı bırak");return false;}
            if(Underground>=0)
            {
                if(Position.z>3.25f)return false;
                var exit=Mouth(Underground);
                Warp(ClearLanding(exit),180,9);Tell("Gün ışığına çıktın");return true;
            }
            int n=Entrance();
            if(n<0)return false;
            VisitDistrict();
            Warp(Gallery.Origin(n)+new Vector3(.45f,.065f,1.58f),0,8);
            Tell("B   Madencilik   •   Girişte yük sandığı");
            return true;
        }
        int Assay(int i)
        {
            // Stable for the entire life of the vein, including reloads.
            int period=(int)(returns[i]%997);
            return (i<Gallery.First?72+(i*7+period)%14:45+(i*13+period)%49)*30;
        }
        void SwapPick()
        {
            Mine.active=1-Mine.active;
            Tell($"Kazma {Mine.active+1}    •    {Mine.Life} / {Mine.Capacity}");
        }
    }
}
