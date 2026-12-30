using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        Transform bellows,lever,coalBed;
        float pump;
        float pumpStart=-20;
        public void Blow()=>pumpStart=Time.time;
        void Forge()
        {
            Transform forge=Group("Forge masonry",Vector3.zero);
            ColliderOnly(forge,"Hearth",U(0,.38f,3),U(3,.76f,1.75f));
            ColliderOnly(forge,"Casting bench",U(0,.76f,2.11f),U(1.72f,.14f,.59f));
            Block(forge,"Core",charcoal,U(0,.32f,3.04f),U(2.89f,.65f,1.62f));
            for(int y=0;y<3;y++)
            {
                float x=-1.51f;
                int i=0;
                while(x<1.5f)
                {
                    float r=x+(i++==0 && y%2==0?.29f:.558f);
                    if(r>1.29f)r=1.51f;
                    Block(forge,"Base stone",Vary(0,1)>.5f?brownstone:freestone,U((x+r)*.5f,.115f+.226f*y,3.04f),U(r-x-.009f,.221f,1.79f),.021f,1.02f);
                    x=r;
                }
            }
            Block(forge,"Hearthstone",brownstone,U(0,.735f,2.98f),U(3.26f,.138f,1.88f),.028f,.8f);
            Block(forge,"Fireback",charcoal,U(0,1.69f,3.57f),U(2.93f,2.08f,.36f),.018f);
            var clinker=Surface("P1","7B5847",.15f);
            var soot=Surface("P8","544942",.2f);
            for(int i=-2;i<=2;i++)for(int j=0;j<6;j++)
                Block(forge,"Kiln brick",soot,U(i*.43f,1.01f+j*.207f,3.362f),U(.424f,.203f,.12f),.009f);
            foreach(int sign in new[]{-1,1})
            {
                ColliderOnly(forge,"Pier",U(sign*1.22f,1.51f,3.08f),U(.45f,1.51f,1.46f));
                Block(forge,"Refractory",clinker,U(sign*1.245f,1.48f,3.24f),U(.504f,1.49f,1.2f));
                for(int j=0;j<4;j++)
                    Block(forge,"Quoin",j%2==0?brownstone:freestone,U(sign*1.243f,.915f+j*.206f,2.462f),U(.471f,.201f,.53f),.016f,1.07f);
                Block(forge,"Springer",brownstone,U(sign*1.24f,1.658f,2.46f),U(.58f,.103f,.614f),.011f);
                Block(forge,"Coping",soot,U(sign*1.237f,1.963f,2.59f),U(.465f,.538f,.38f),.015f);
                for(int j=0;j<3;j++)
                    Rod(forge,U(sign*(.995f+j*.12f),.85f,2),U(sign*(.995f+j*.12f),.85f,1.93f),.024f,forgeIron);
            }
            // Elliptical stone arch with independently splayed blocks.
            int voussoirs=17;
            for(int i=0;i<voussoirs;i++)
            {
                float angle=(i+.5f)*Mathf.PI/voussoirs;
                float c=Mathf.Cos(angle),s=Mathf.Sin(angle);
                float radius=Mathf.Sqrt(1.18f*1.18f*s*s+.56f*.56f*c*c);
                var block=Block(forge,"Arch stone",i==8?freestone:i%3==1?brownstone:Surface("P8","AF9D87",.2f),
                    U(1.18f*c,1.70f+.553f*s,2.41f),U(radius*.202f,i==8?.505f:.391f,i==8?.71f:.60f),.014f,1.38f,.165f);
                block.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(-.56f*c,1.18f*s)*Mathf.Rad2Deg);
            }
            Block(forge,"Register",soot,U(0,2.36f,2.96f),U(2.91f,.282f,1.38f),.023f);
            var weathered=Surface("P6","89867B",.36f,.51f);
            Form(forge,weathered,U(0,2.43f,2.96f),new[]{
                R(0,1.569f,.981f),R(.109f,1.56f,.97f),R(.14f,1.521f,.94f),
                R(.68f,.863f,.641f,0,.21f),R(.77f,.829f,.62f,0,.22f)},48,.14f);
            Band(forge,forgeIron,U(0,2.47f,2.96f),.119f,1.594f,.99f,.135f);
            Band(forge,bronze,U(0,2.54f,2.96f),.023f,1.583f,.978f,.135f);
            Band(forge,bronze,U(0,3.16f,3.17f),.063f,.896f,.667f,.155f);
            for(int i=-8;i<=8;i++)
                Rod(forge,U(.176f*i,2.47f,1.961f),U(.176f*i,2.47f,1.932f),.018f,bronze);
            for(int i=-2;i<=2;i++)
                Beam(forge,U(.53f*i,2.545f,1.993f),U(.28f*i,3.147f,2.518f),.052f,.045f,forgeIron);
            Block(forge,"Chimney",mortar,U(0,3.59f,3.24f),U(1.55f,.86f,1.16f),.032f,.65f);
            Emblem(forge,U(0,2.865f,2.207f),.92f,Quaternion.Euler(-43,0,0));
            Block(forge,"Casting plate",black,U(0,.762f,2.048f),U(1.76f,.154f,.532f),.023f);
            foreach(int side in new[]{-1,1})
            {
                Beam(forge,U(.73f*side,.37f,2.162f),U(.73f*side,.703f,1.865f),.081f,.096f,forgeIron);
                Rod(forge,U(.73f*side,.755f,1.774f),U(.73f*side,.755f,1.743f),.024f,bronze);
            }
            Block(forge,"Ingot mould",charcoal,U(0,.838f,2.034f),U(.66f,.072f,.372f),.009f);
            foreach(int side in new[]{-1,1})
            {
                Block(forge,"Lip",edge,U(side*.292f,.89f,2.035f),U(.049f,.057f,.33f),.006f);
                Block(forge,"Lip",edge,U(0,.89f,2.035f+side*.14f),U(.53f,.057f,.039f),.005f);
            }
            Batch(forge);
            melt=Part("Molten iron",0,.881f,2.035f,.537f,.029f,.24f,"*FF982B",false,forge).gameObject;
            output=Ingot(U(0,.882f,2.035f),true);
            ShowHeat(HeatState.Idle);
            coalBed=Group("Firebed",U(0,.846f,2.877f));
            Part("Coals",0,0,0,1.9f,.08f,1.1f,"*F3500B",false,coalBed);
            Bellows();
        }
        void Emblem(Transform root,Vector3 point,float scale,Quaternion rot)
        {
            var artwork=GameIdentity.Current.furnaceMark;
            if(artwork)
            {
                var mount=Group("Maker mark",point,root);
                mount.localScale=Vector3.one*scale;
                mount.localRotation=rot;
                UnityEngine.Object.Instantiate(artwork,mount,false);
                return;
            }
            var t=Group("Eight point maker's mark",point,root);
            t.localScale=Vector3.one*scale;t.localRotation=rot;
            Rod(t,U(0,0,.042f),U(0,0,0),.221f,black);
            Link(t,bronze,U(0,0,-.012f),.199f,.015f);
            Link(t,gold,U(0,0,-.019f),.163f,.005f);
            for(int j=0;j<8;j++)
            {
                float a=j*Mathf.PI/4;
                var spike=Form(t,bronze,U(.025f*Mathf.Sin(a),.025f*Mathf.Cos(a),-.025f),new[]{
                    R(0,.016f,.009f),R(.036f,.026f,.015f),R(j%2==0?.13f:.097f,.003f,.008f)},7);
                spike.localRotation=Quaternion.Euler(0,0,-j*45);
            }
            Rod(t,U(0,0,-.011f),U(0,0,-.046f),.043f,gold);
        }
        void Bellows()
        {
            var frame=Group("Double bellows",U(-1.49f,.88f,2.592f));
            Block(frame,"Trestle",chestnut,U(-.53f,-.09f,0),U(1.15f,.123f,.64f));
            foreach(int s in new[]{-1,1})
            {
                Block(frame,"Leg",chestnut,U(-.963f,-.47f,s*.239f),U(.112f,.861f,.111f));
                Block(frame,"Leg",chestnut,U(-.27f,-.47f,s*.239f),U(.112f,.861f,.111f));
            }
            bellows=Group("Pleats",U(-.13f,0,0),frame);
            for(int i=0;i<6;i++)
            {
                var fold=Form(bellows,hide,U(-.417f,.083f*i,0),new[]{
                    R(0,.429f,.273f),R(.034f,.466f,.32f),R(.057f,.469f,.317f),R(.085f,.426f,.275f)},24,.68f);
                fold.localEulerAngles=U(0,0,-3);
            }
            lever=Group("Bellows lever",U(-.036f,.16f,0),frame);
            Band(lever,chestnut,U(-.51f,0,0),.089f,.56f,.353f,.59f);
            Block(lever,"Handle",timber,U(-1.09f,.006f,0),U(.69f,.079f,.089f));
            Block(lever,"Handle wrap",hide,U(-1.316f,.006f,0),U(.22f,.085f,.098f));
            Rod(frame,U(.51f,.22f,0),U(-.25f,.22f,0),.088f,bronze);
            foreach(int i in new[]{-1,1})
                Block(frame,"Hinge",black,U(-.22f,.141f,i*.243f),U(.08f,.362f,.05f));
        }
        void Operate(float t)
        {
            float u=t-pumpStart;
            pump=u>=0 && u<5.7f ? Mathf.Pow(Mathf.Sin(Mathf.PI*u*2/1.9f),2) : 0;
            bellows.localScale=U(1,1-.54f*pump,1);
            lever.localRotation=Quaternion.Euler(0,0,-25+21*pump);
        }
    }
}
