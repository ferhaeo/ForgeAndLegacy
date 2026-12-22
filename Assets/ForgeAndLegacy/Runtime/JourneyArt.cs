using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        public GameObject Valley, Billet, Hammer, Pick, Held;
        public readonly GameObject[] Veins = new GameObject[6];
        public static readonly Vector3[] Sites = {
            new Vector3(94,0,10),new Vector3(90,0,16),new Vector3(92,0,21),
            new Vector3(107,5,30),new Vector3(111,5,34),new Vector3(108,5,39)
        };

        Transform Group(string label,Vector3 pos,Transform root=null)
        {
            var t=new GameObject(label).transform;
            t.SetParent(root ? root : parent,false);
            t.localPosition=pos;
            return t;
        }
        void Sign(Transform root,string title,float x,float y,float z,float turn=0)
        {
            var t=Group(title,new Vector3(x,y,z),root);
            t.localRotation=Quaternion.Euler(0,turn,0);
            Part("Oak",0,0,0,2.15f,.46f,.12f,dark,false,t);
            Part("Edge",0,.225f,0,2.17f,.038f,.14f,brass,false,t);
            var label=Group("Lettering",new Vector3(0,0,-.074f),t).gameObject.AddComponent<TextMesh>();
            label.text=title;
            label.fontSize=64;
            label.characterSize=.027f;
            label.anchor=TextAnchor.MiddleCenter;
            label.color=new Color(1,.86f,.59f);
        }
        public void BuildJourney(Camera camera)
        {
            Furnish();
            var hunter=Group("Avcı",new Vector3(2.32f,0,-1.42f));
            hunter.localRotation=Quaternion.Euler(0,-70,0);
            Smith(hunter);
            MakeBlank();
            FirstPerson(camera);
            Valley=Group("Cadia",Vector3.zero).gameObject;
            var land=Valley.transform;
            Part("Meadow",100,-.25f,20,44,.5f,52,"758250",true,land);
            Part("Brook",86,.018f,20,5,.028f,52,"438E9F",false,land);
            Part("Ridge",109,2.48f,36,10,5,18,"6B6958",true,land);
            Part("Uphill",109,2.29f,19,8,.4f,16.95f,"BA9663",true,land).localRotation=Quaternion.Euler(-17.35f,0,0);
            for(int k=0;k<16;k++)
            {
                float height=(k+.05f)*.31f;
                Part("Bank",109,height*.5f,11.5f+k,7.96f,height,1.01f,"756454",false,land);
            }
            for(int j=0;j<2;j++)
            {
                float sign=j==0?-1:1;
                Part("Trail",100+sign*4.5f,.014f,6,3,.025f,13,"C6A36A",false,land).localRotation=Quaternion.Euler(0,sign*45,0);
                Part("Marker",100+sign*2,.84f,4,.13f,1.68f,.14f,dark,false,land);
                Sign(land,j==0?"DERE • BAKIR":"SIRT • DEMİR",100+sign*2,1.61f,4);
            }
            Part("Trail",91,.014f,16,3,.026f,14,"C6A36A",false,land);
            Part("Trail",109,5.001f,35,3,.032f,16,"BC985C",false,land);
            var rng=new System.Random(712);
            for(int i=0;i<66;i++)
            {
                float x=80+rng.Next(40), z=-4+rng.Next(48);
                if((x>83 && x<95) || (x>103 && x<115) || z<10) continue;
                float h=2+rng.Next(4);
                h*=2.3f;
                Band(land,Surface("P9"),new Vector3(x,h*.33f,z),h*.68f,h*.018f,h*.018f);
                var leaves=Shape(land,"Fir",Read("Spruce"),Surface("P11","638052"),new Vector3(x,0,z));
                leaves.localScale=Vector3.one*h;leaves.localEulerAngles=new Vector3(0,111*i,0);
            }
            for(int i=0;i<290;i++)
            {
                float x=88.7f+(float)rng.NextDouble()*23,z=1+(float)rng.NextDouble()*18;
                if(Mathf.Abs(Mathf.Abs(x-100)-(z-1))<2 || z>10 && (x<93 || x>104))continue;
                var g=Shape(land,"Grasses",Read("Grass"),Surface("P11","9FB571"),new Vector3(x,0,z));
                g.localScale=Vector3.one*(1+rng.Next(4)*.53f);
                if(i%8==0)Prop("Fern",land,g.position,1.5f,new Vector3(0,i*75,0),4);
            }
            for(int i=0;i<30;i++)
            {
                float x=i<15 ? 72+i*4 : (i%2==0?73:127);
                float z=i<15 ? 53 : (i-15)*4;
                var cliff=Prop("Rock",land,new Vector3(x,0,z),17+rng.Next(9),new Vector3(i*13,i*31,15));
                cliff.localScale=Vector3.Scale(cliff.localScale,new Vector3(1,1.9f,1));
            }
            for(int i=-3;i<=3;i++)
            {
                float x=100+i*5;
                Part("Cottage",x,1.45f,-3.5f,4,2.9f,3,"D5AE76",true,land);
                Part("Chimney",x+.86f,3.62f,-3.95f,.49f,1.57f,.49f,stone,false,land);
                Part("Trim",x,2.73f,-1.94f,4.11f,.14f,.13f,dark,false,land);
                Part("Plank",x,3.04f,-2.06f,2.83f,.56f,.1f,oak,false,land);
                Part("Plank",x,3.52f,-2.06f,1.22f,.48f,.1f,oak,false,land);
                foreach(int b in new[]{-1,1})
                {
                    foreach(float v in new[]{.74f,1.92f})Part("Post",x+b*v,1.4f,-1.94f,.13f,2.82f,.17f,dark,false,land);
                    Part("Post",x+b*1.36f,1.46f,-1.87f,.045f,.88f,.05f,dark,false,land);
                    Part("Post",x+b*1.36f,1.46f,-1.87f,.63f,.04f,.05f,dark,false,land);
                }
                for(int k=0;k<2;k++)
                    Part("Roof",x+(k==0?-1:1),3.36f,-3.5f,2.72f,.26f,3.6f,"874333",false,land).localRotation=Quaternion.Euler(0,0,k==0?31:-31);
                Part("Door",x,1,-1.96f,1.24f,2,.16f,dark,false,land);
                foreach(int a in new[]{-1,1}) Part("Window",x+1.36f*a,1.44f,-1.96f,.6f,.85f,.12f,"*FFD094",false,land);
            }
            for(int i=0;i<14;i++)
                Prop("Rock",land,new Vector3(68+i*5,-1,-15),18+i%5*3,new Vector3(21,i*14,34));
            Sign(land,"ATÖLYE   /   R",100,2.4f,-1.8f,180);
            for(int i=0;i<Sites.Length;i++)
            {
                var seam=Group("Damar",Sites[i],land);
                Veins[i]=seam.gameObject;
                var solid=seam.gameObject.AddComponent<BoxCollider>();
                solid.center=new Vector3(0,.51f,0);
                solid.size=new Vector3(1.36f,1.06f,1.09f);
                var geode=Prop("Rock",seam,new Vector3(0,.41f,0),1.73f,new Vector3(8,i*83,12));
                geode.localScale=new Vector3(1.78f,2.28f,1.6f);
                var ore=Surface("P8",i<3?"EA8043":"CAD7E2",.48f,.48f);
                for(int n=-3;n<=3;n++)
                {
                    float x=n*.173f;
                    var crystal=Form(seam,ore,new Vector3(x,.63f-.028f*n*n,-.24f+.12f*Mathf.Sin(n*8)),new[]{
                        R(0,.13f,.11f),R(.4f,.091f,.095f),R(.49f,.015f,.019f)},6);
                    crystal.localEulerAngles=new Vector3(-32+4*n,i*40, -11*n);
                    var fragment=Prop("Rock",seam,new Vector3(n*.18f,.12f,-.46f),.33f,new Vector3(0,n*71,i*14));
                    fragment.GetComponentInChildren<Renderer>().sharedMaterial=ore;
                }
            }
            Valley.SetActive(false);
        }
        GameObject Tool(Transform camera,bool pick)
        {
            var t=Group(pick?"Kazma":"Çekiç",new Vector3(.32f,-.24f,.59f),camera);
            Band(t.transform,Surface("P14","C9905D"),Vector3.zero,.58f,.021f,.026f);
            for(int k=-5;k<=3;k++)Band(t.transform,hide,new Vector3(0,.024f*k-.103f,0),.023f,.023f,.029f);
            Band(t.transform,black,Vector3.up*.222f,.106f,.057f,.048f,.4f);
            foreach(int i in new[]{-1,1})
            {
                var tooth=Form(t.transform,edge,Vector3.up*.235f,new[]{
                    R(0,.037f,.039f),R(.076f,.032f,.032f),R(.17f,.026f,.023f,i*.02f),R(.25f,.018f,.014f,i*.06f),
                    R(.302f,.004f,i<0?.003f:.036f,i*.096f),R(.306f,0,0,i*.098f)},20,.54f);
                tooth.localEulerAngles=new Vector3(0,0,-90*i);
            }
            return t.gameObject;
        }
    }
}
