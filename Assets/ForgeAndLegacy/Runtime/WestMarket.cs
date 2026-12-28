using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        Material Awning(int id,int stripe)
        {
            string dye=id switch {0=>"963A33",1=>"E2B26B",2=>"54817F",_=>"BA6044"};
            return Surface("Linen",stripe==1||stripe==7?dye:"FFEDD1",.115f,0,.77f);
        }

        // The four west-lane counters use individual meshes, combined once by material.
        // Placement is local so that adding dressing never advances the valley seed.
        void DressCounter(Yard y,int kind)
        {
            var t=Group("Bedesten • sergi",y.pos,y.land);
            t.localRotation=y.rot;
            var boards=Surface("Timber","C6A686",.21f,0,.54f);
            var cloth=Surface("Wool",kind switch {0=>"983A2E",1=>"952F24",2=>"C99353",_=>"457274"},.14f,0,1.3f);
            var gold=Surface("Linen","F8CA76",.18f);
            var random=new System.Random(181+kind);
            float Roll()=> (float)random.NextDouble();
            void Item(string id,float x,float z,float size,float yaw,float height=1.062f)
                =>Prop(id,t,U(x,height,z),size,U(0,yaw,0));
            void Fruit(float x,float z,bool pear)
            {
                Item("Basket",x,z,.875f,Roll()*14-7);
                for(int level=0;level<3;level++)
                {
                    int count=level==0?14:level==1?9:4;
                    for(int j=0;j<count;j++)
                    {
                        float angle=6.28318f*j/count+level*.44f;
                        float dx=(.288f-level*.101f)*Mathf.Sin(angle);
                        float dz=(.214f-level*.073f)*Mathf.Cos(angle);
                        var p=U(x+dx,1.22f+.074f*level+Roll()*.027f,z+dz);
                        Prop(pear?"Pear":"Apple",t,p,(pear?.184f:.113f)+Roll()*.024f,U(Roll()*38-19,-angle*57,Roll()*33-17));
                    }
                }
                Item("Apple",x,z,.127f,0,1.419f);
            }
            void Drape(float x,float width,float bottom)
            {
                y.Box(cloth,x,1.057f,1.806f,width,.019f,1.349f);
                Vector3 Edge(float u,float v)
                {
                    float wave=.012f*Mathf.Cos(45*u)+.018f*Mathf.Sin(23*u);
                    return U(x+(u-.5f)*width,1.066f-v*(1.066f-bottom+.06f*Mathf.Cos(9*u)),2.481f+v*(wave+.035f));
                }
                for(int j=0;j<30;j++)
                {
                    float a=j/30f,b=(j+1)/30f;
                    void Panel(Material dye,float lo,float hi)
                        =>y.Q(dye,Edge(a,hi),Edge(b,hi),Edge(b,lo),Edge(a,lo),width/30,hi-lo,width*a);
                    Panel(cloth,0,.77f);Panel(gold,.77f,.79f);Panel(cloth,.79f,.85f);
                    Panel(gold,.85f,.906f);Panel(cloth,.906f,1);
                    y.Beam(gold,Edge(a,1),Edge(a,1)+U(.007f,-.063f-.02f*Roll(),0),.008f);
                }
            }
            for(int n=0;n<15;n++)
                y.Box(boards,(n-7)*.32f,.51f,2.382f,.309f,.92f,.047f);
            y.Box(joist,0,.16f,2.421f,4.94f,.146f,.089f);
            Drape(kind%2==0?-1.14f:1.18f,1.58f,.32f);
            Drape(kind%2==0?1.59f:-1.61f,.71f,.604f);
            for(int sign=-1;sign<=1;sign+=2)
            {
                float x=sign*2.93f;
                for(int ring=0;ring<6;ring++)y.Drum(gold,x,2.06f+ring*.021f,2.71f,.115f,.117f,.018f,12);
                y.Beam(ironBand,U(x,2.6f,2.74f),U(sign*2.49f,2.64f,2.74f),.034f);
                y.Beam(ironBand,U(sign*2.49f,2.63f,2.74f),U(sign*2.49f,2.29f,2.74f),.02f);
                if(sign==(kind%2==0?-1:1))StreetLantern(t,U(sign*2.49f,2.101f,2.74f));
                else
                {
                    Item("Clay",x,1.85f,.69f,12,.025f);
                    Item("Bush",x,1.85f,1.046f,kind*45,.472f);
                }
            }
            switch(kind)
            {
                case 1:
                    Fruit(-1.83f,1.819f,false);Fruit(-.848f,1.93f,true);
                    Item("Bowl",.114f,1.796f,.591f,76);Fruit(1.345f,1.973f,false);
                    Item("Weave",2.1f,1.469f,.859f,14);
                    Item("Jug",-1.12f,1.258f,.487f,-71);
                    Item("Bowl",2.08f,2.164f,.403f,4);
                    for(int k=0;k<7;k++)Item("Pear",1.853f+.194f*Mathf.Cos(k),2.13f+.135f*Mathf.Sin(k),.144f,49*k,1.15f);
                    for(int k=0;k<4;k++)Item("Apple",-.59f+.132f*k,2.309f-.036f*(k%2),.117f,51*k);
                    break;
                case 3:
                    for(int j=0;j<5;j++)
                    {
                        float x=-2.054f+j*1.011f;
                        Item(j%2==0?"Vase":"Jug",x,1.38f,j==2?.224f:.454f+Roll()*.245f,117*j);
                        Item("Pitcher",x-.153f,1.978f,.339f+Roll()*.159f,j*61);
                        for(int k=0;k<j%3+1;k++)Item("Bowl",x+.289f,2.172f,.35f-k*.022f,59*j,1.066f+.057f*k);
                    }
                    Item("Jug",.7f,1.983f,.361f,32);
                    break;
                case 2:
                    for(int j=0;j<6;j++)
                    {
                        float x=-2.016f+j*.795f;
                        int layers=j switch {1=>2,2=>1,3=>2,_=>3};
                        for(int k=0;k<layers;k++)
                        {
                            float size=.756f-k*.055f;
                            var dye=Surface("Wool",((j+k)%4) switch {0=>"B47636",1=>"963C32",2=>"3B706E",_=>"EDD2A9"},.1f,0,2);
                            Block(t,"Çuha",dye,U(x,1.125f+.122f*k,1.761f),U(size,.13f,1.02f),.055f).localEulerAngles=U(0,Roll()*6-3,0);
                        }
                    }
                    break;
                default:
                    for(int j=0;j<4;j++)
                    {
                        float x=-2.207f+.35f*j;
                        Prop("Axe",t,U(x,1.11f,1.697f),.939f,U(90,6,-90));
                        Prop("Dagger",t,U(.413f+.255f*j,1.091f,2.24f),.544f,U(-90,0,3));
                    }
                    Item("Weave",1.975f,1.747f,.879f,83);
                    for(int j=0;j<4;j++)
                        Prop("Mace",t,U(1.96f+.075f*j,1.107f,1.79f+.078f*(j%2)),1.083f,U(6*j,0,24-15*j));
                    for(int j=0;j<3;j++)Prop("Mace",t,U(-.836f+.339f*j,1.142f,1.194f),1.098f,U(90,-4,0));
                    break;
            }
            // A back shelf frames the stallholder while leaving the centre bay free.
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*1.968f;
                y.Box(boards,x,1.297f,.438f,1.409f,.098f,.389f);
                for(int n=-1;n<=1;n+=2)
                    y.Beam(joist,U(x+n*.491f,.998f,.21f),U(x+n*.491f,1.258f,.562f),.094f);
                if(kind==1)
                {
                    Item("Basket",x,.487f,.636f,0,1.346f);
                    Item("Weave",x+side*.537f,.46f,.418f,12,1.346f);
                    Item("Weave",x,.474f,.411f,14,1.493f);
                }
                else if(kind==3)
                {
                    Item("Jug",x,.486f,.444f,21*side,1.346f);
                    for(int n=-1;n<=1;n+=2)
                        Item("Pitcher",x+n*.43f,.429f,.321f+n*.042f,32*side,1.346f);
                }
                else if(kind==0)
                {
                    for(int n=-1;n<=1;n++)Prop("Mace",t,U(x+.364f*n,1.347f,.486f),1.02f+n*.091f,U(-14,0,4*n));
                }
                else
                {
                    for(int n=0;n<3;n++)
                        Block(t,"Yün",n==1?cloth:gold,U(x,1.405f+n*.112f,.42f),U(1.013f-n*.042f,.122f,.418f),.038f);
                }
            }
            Batch(t);
        }

        void StreetLantern(Transform holder,Vector3 location)
        {
            var lamp=Prop("Lamp",holder,location,.475f,U(0,9,0),5);
            var glow=Surface("","FFE099",.1f);
            glow.EnableKeyword("_EMISSION");
            glow.SetColor("_EmissionColor",new Color(5.3f,1.77f,.274f));
            for(int j=2;j<=4;j+=2)lamp.Find("Lamp"+j).GetComponent<Renderer>().sharedMaterial=glow;
            var light=Group("Fener",location+U(0,-.16f,.14f),holder).gameObject.AddComponent<Light>();
            light.type=LightType.Point;light.color=new Color(1,.57f,.278f);
            light.range=4.76f;light.shadows=LightShadows.None;
            streetLights.Add(light);
        }
        readonly System.Collections.Generic.List<Light> streetLights=new();
    }
}
