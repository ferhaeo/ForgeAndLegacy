using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        Transform sluice;
        void Crossing(Yard y,bool stone)
        {
            float x=stone?0:370,z=stone?-235:-230,d=stone?8.85f:5.75f;
            y.At(x,0,z,90);
            y.Box(stone?ashlar:joist,0,9.77f,0,63,.64f,d,true);
            if(stone)
            {
                for(int i=-2;i<=2;i++)
                {
                    y.Arch(ashlar,foundation,i*12,5.73f,5.22f,3.25f,d,.58f);
                    y.Box(foundation,i*12+6,4.84f,0,1.57f,9.61f,d+.31f,true);
                    for(int s=-1;s<=1;s+=2)y.Drum(ashlar,i*12+6,1,d*.5f*s,1.29f,.62f,7.25f,8);
                }
                y.Box(foundation,-30,4.84f,0,1.57f,9.61f,d+.31f,true);
                y.Box(Surface("P10","FAF2E0",.21f,0,.5f),0,10.11f,0,63,.08f,d);
            }
            else
            {
                for(int i=-105;i<=105;i++)y.Box(board,i*.298f,10.12f,0,.291f,.1f,d+PickRange(0,.22f));
            }
            for(int s=-1;s<=1;s+=2)
            {
                y.Solid(0,10.55f,s*(d*.5f-.136f),62,1.21f,.37f);
                if(stone)y.Box(ashlar,0,10.53f,s*(d*.5f-.136f),62,.95f,.48f);
                else y.Box(joist,0,10.58f,s*(d*.5f-.136f),62,.14f,.145f);
                y.Box(stone?foundation:board,0,11,s*(d*.5f-.136f),62,.19f,stone?.57f:.21f);
                for(int i=-5;i<=5;i++)
                {
                    float k=s*(d*.5f-.14f);
                    if(stone)
                    {
                        y.Box(foundation,6*i,10.94f,k,.72f,1.83f,.72f);
                        y.Box(ashlar,6*i,11.79f,k,.93f,.24f,.93f);
                    }
                    else
                    {
                        y.Box(joist,6*i,6.4f,k,.32f,10.16f,.33f);
                        if(i<5)y.Beam(joist,U(6*i,6,k),U(6*i+5.88f,9.48f,k),.221f);
                    }
                }
            }
            y.Build(stone?"Kemer köprü":"Doğu geçidi");
        }
        void Dig(Yard y,int index)
        {
            var p=Sites[index];
            y.At(p.x,p.y,p.z+7,180);
            for(int j=-1;j<=1;j+=2)
            {
                y.Box(joist,2.75f*j,2,0,.68f,5.26f,.68f,true);
                y.Beam(board,U(1.14f*j,4.73f,.41f),U(2.92f*j,2.73f,.41f),.49f);
                for(int n=0;n<4;n++)y.Box(ironBand,2.75f*j,.51f+1.14f*n,0,.75f,.15f,.75f);
                for(int i=0;i<8;i++)
                {
                    float r=PickRange(4,8);
                    Prop("Rock",y.land,y.P(j*(4.5f+i*1.9f),1.3f,-1+PickRange(-2,1)),r,U(13,PickRange(0,360),22));
                }
            }
            y.Box(joist,0,4.66f,0,7.4f,.83f,1,true);
            y.Box(Surface("","121116"),0,2,-.64f,6.28f,4.75f,.59f,true);
            y.Box(foundation,0,3.65f,-4,16,7.82f,6,true);
            for(int i=0;i<6;i++)Prop("Rock",y.land,y.P(-7+2.73f*i,6.9f, -2.4f),PickRange(7,11),U(0,13*i,28));
            for(int side=-1;side<=1;side+=2)
            {
                for(int k=0;k<4;k++)y.Box(board,side*(1.29f+.32f*k),1.91f,-.24f,.307f,3.83f,.23f);
                y.Box(ironBand,side*1.89f,.71f,-.04f,1.45f,.14f,.15f);
                y.Box(ironBand,side*1.89f,3.01f,-.04f,1.45f,.14f,.15f);
                var lamp=Group("Ocak feneri",y.P(side*1.47f,2.35f,.19f),y.land);
                Part("Kandil",0,0,0,.16f,.32f,.16f,"*FFC36B",false,lamp);
                for(int k=-1;k<=1;k+=2)Part("Bant",0,k*.18f,0,.221f,.05f,.22f,iron,false,lamp);
                var light=Group("Işık",U(0,0,-.3f),lamp).gameObject.AddComponent<Light>();
                light.type=LightType.Point;light.range=5;light.intensity=5;light.color=new Color(1,.57f,.21f);
            }
            Sign(y.land,index==0?"BAKIR":"DEMİR",p.x,p.y+4.54f,p.z+6.38f);
            for(int i=0;i<4;i++)Prop("Crate",y.land,y.P(-5.41f+i%2*1.32f,.246f+i/2*.492f,3.36f),1.17f,U(0,14*i,0),3);
            y.Build("Maden");
        }
        void Hinterland(Yard y)
        {
            Crossing(y,true);Crossing(y,false);
            Walls(y,346,83,337,38,12,9,false);
            House(y,345,83,347,180,22,17,5);
            for(int i=-1;i<=1;i+=2)
            {
                y.At(345+12*i,83,341);
                Turret(y,4.65f,24,true);
                House(y,346+23*i,83,333,-90*i,12,9,2);
            }
            y.Build("İç kale");
            Dig(y,0);Dig(y,3);
            // A narrow timber portal tucked into the bank, clear of the castle road.
            var deep=Sites[8];
            y.At(deep.x,deep.y,deep.z+4.3f,180);
            for(int side=-1;side<=1;side+=2)
            {
                y.Box(joist,2*side,1.8f,0,.45f,4.3f,.52f,true);
                y.Beam(board,U(1.15f*side,3.6f,.28f),U(2*side,2.5f,.28f),.32f);
            }
            y.Box(joist,0,3.88f,0,5.2f,.6f,.65f,true);
            y.Box(Surface("","191614"),0,1.78f,-.37f,4,3.7f,.55f,true);
            for(int s=-1;s<=1;s+=2)
                for(int j=0;j<3;j++)y.Box(board,s*(1.19f+.24f*j),1.63f,0,.226f,3.26f,.22f);
            Sign(y.land,"DERİN",deep.x,deep.y+3.86f,deep.z+3.82f);
            y.Build("Derin Maden");
            for(int side=-1;side<=1;side+=2)
            {
                float px=deep.x+side*1.95f;
                var post=Group("Galeri feneri",U(px,deep.y+2.3f,deep.z+3.85f),y.land);
                Part("Lamba",0,0,0,.21f,.36f,.22f,"*FFBC68",false,post);
                for(int j=-1;j<=1;j+=2)Part("Demir",0,.2f*j,0,.31f,.061f,.31f,iron,false,post);
                var lamp=Group("Meşale",U(0,0,-.28f),post).gameObject.AddComponent<Light>();
                lamp.type=LightType.Point;lamp.color=new Color(1,.65f,.34f);
                lamp.intensity=4;lamp.range=6;
            }
            House(y,205,18,90,180,12,10,2);
            House(y,191,18,96,96,9,11,1);
            House(y,361,15,16,180,14,9,2);
            House(y,352,15,-12,0,11,10,1);
            y.Build("Çiftlik");
            House(y,291,10.75f,-162,180,11.6f,11,2);
            House(y,311,10.75f,-157,-50,9,10,1);
            y.Build("Değirmen");
        }
    }
}
