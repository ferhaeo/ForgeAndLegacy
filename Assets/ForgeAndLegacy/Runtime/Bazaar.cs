using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        void Stall(Yard y,float x,float z,int degree,int cloth)
        {
            y.At(x,17,z,degree);
            var dye=cloth%3==0?burgundy:cloth%3==1?teal:board;
            for(int i=-1;i<=1;i+=2)
            {
                for(int j=-1;j<=1;j+=2)
                {
                    y.Box(joist,2.08f*i,1.44f,j*1.22f,.14f,2.89f,.14f);
                    y.Beam(board,U(2.08f*i,2.19f,1.22f*j),U(1.53f*i,2.77f,1.22f*j),.094f);
                }
                y.Box(joist,0,2.65f,1.29f*i,4.71f,.15f,.13f);
                y.Beam(joist,U(2.08f*i,2.83f,0),U(2.08f*i,3.63f,0),.131f);
                y.Box(joist,2.08f*i,2.72f,0,.15f,.13f,2.85f);
                for(int j=0;j<11;j++)
                {
                    float u=-2.42f+j*.44f;
                    var m=j%3==1?dye:straw;
                    for(int k=0;k<5;k++)
                    {
                        Vector3 D(int q,float dx)
                        {
                            float f=q*.2f;
                            return U(u+dx,3.6f-1.5f*f+.49f*f*f+.072f*Mathf.Abs(u+dx),i*1.58f*f);
                        }
                        y.Q(m,D(k,0),D(k,.44f),D(k+1,.44f),D(k+1,0));
                        if(k==4)y.Q(m,D(5,0),D(5,.44f),D(5,.43f)+U(0,-.29f,.045f*i),D(5,.012f)+U(0,-.24f,.06f*i));
                    }
                }
            }
            y.Box(joist,0,3.56f,0,4.92f,.13f,.12f);
            y.Box(board,0,.46f,1,4.12f,.86f,1.12f);
            y.Box(joist,0,.91f,1,4.49f,.15f,1.26f);
            y.Solid(0,.81f,0,4.36f,1.66f,2.97f);
            Material[] goods={Surface("","AC4525"),Surface("","CF8F40"),Surface("","96A440"),Surface("","593747")};
            for(int j=0;j<4;j++)
            {
                float p=-1.52f+j;
                y.Box(board,p,1.062f,1,.94f,.184f,.95f);
                for(int k=0;k<14;k++)
                {
                    float xx=p+(k%4-1.5f)*.197f;
                    var fruit=goods[(j+cloth)%4];
                    y.Drum(fruit,xx,1.09f+.046f*(k%3),.67f+.204f*(k/4),.089f,.081f,.131f,6);
                }
            }
        }
        void Piazza(Yard y)
        {
            y.At(0,17,0);
            y.Drum(foundation,0,-.1f,0,3.6f,3.6f,.23f,24);
            y.Drum(ashlar,0,.13f,0,3.13f,3.01f,.53f,24);
            y.Drum(Surface("","4A9095",.92f,.27f),0,.66f,0,3,3,.03f,24);
            y.Solid(0,.61f,0,5.43f,1.2f,5.43f);
            for(int k=0;k<24;k++)
            {
                float a=k*Mathf.PI/12;
                y.Box(ashlar,3.04f*Mathf.Sin(a),.732f,3.04f*Mathf.Cos(a),.81f,.22f,.4f,false,15*k);
            }
            y.Drum(foundation,0,.69f,0,.93f,.36f,1.32f);
            y.Drum(ashlar,0,1.94f,0,.44f,1.49f,.41f);
            y.Drum(foundation,0,2.35f,0,1.49f,1.58f,.18f);
            y.Drum(ashlar,0,2.51f,0,.46f,.235f,.95f);
            y.Drum(foundation,0,3.42f,0,.195f,.72f,.18f);
            y.Drum(ashlar,0,3.59f,0,.72f,.81f,.11f);
            y.Drum(ashlar,0,3.67f,0,.26f,0,.71f);
            for(int s=-1;s<=1;s+=2)
            {
                for(int k=0;k<3;k++)
                {
                    Stall(y,s*16.87f,6.73f+k*5.68f,-90*s,k+(s+1));
                    Stall(y,s*16.87f,-6.81f-k*5.63f,-90*s,k+1);
                }
                for(int j=-1;j<=1;j+=2)
                {
                    Stall(y,s*8.66f,j*16.73f,j>0?180:0,s+j+2);
                    y.At(s*12.5f,17,j*15.66f);
                    y.Box(joist,0,3,0,.21f,6,.21f,true);
                    Colours(y,0,5.7f,0,1.35f,2.71f,s==j?teal:burgundy);
                    for(int k=0;k<3;k++)Prop("Cask",y.land,y.P(s*(.81f+k%2*1.22f),.52f,-j*(1.39f+k/2*1.22f)),1.17f,U(0,21*k,0));
                }
            }
            // Canvas is tensioned between the eaves above the west market lane.
            y.At(0,17,0);
            for(int i=0;i<6;i++)
            {
                float p=-54.5f+i*5.74f;
                for(int j=0;j<14;j++)
                {
                    Vector3 Canvas(int k,float dx)
                    {
                        float z=k/14f;
                        return U(p+dx+.67f*z,5.83f-.54f*Mathf.Sin(i)+.18f*dx-1.5f*Mathf.Sin(Mathf.PI*z),11.66f*z-5.86f);
                    }
                    y.Q(i==1||i==4?burgundy:straw,Canvas(j,0),Canvas(j,2.86f),Canvas(j+1,2.86f),Canvas(j+1,0));
                    y.Beam(joist,Canvas(j,0),Canvas(j+1,0),.043f);
                }
            }
            y.Build("Bedesten");
        }
    }
}
