using UnityEngine;
using UnityEngine.Rendering;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        void Outcrop(Yard y,float x,float h,float z,float radius,Material face)
        {
            float s=PickRange(.42f,.97f)*radius;
            float d=PickRange(.63f,1.33f)*radius;
            y.At(x,h,z,PickRange(0,360));
            var ring=new Vector3[9];
            for(int i=0;i<8;i++)
            {
                float a=i*.785398f;
                ring[i]=U(radius*Mathf.Sin(a),0,d*Mathf.Cos(a))*PickRange(.82f,1.24f);
            }
            ring[8]=ring[0];
            for(int j=0;j<3;j++)
            {
                var next=new Vector3[9];
                for(int i=0;i<8;i++)
                {
                    var p=ring[i];p.y=0;
                    next[i]=p*(j==0?1:j==1?.81f:.55f)+U(.07f*radius,s*((j==0?.14f:j==1?.74f:1)+PickRange(-.12f,.12f)),0);
                    if(j==0)ring[i].y=-s;
                }
                ring[8]=ring[0];next[8]=next[0];
                for(int i=0;i<8;i++)
                {
                    y.Q(face,ring[i],ring[i+1],next[i+1],next[i]);
                    var top=U(.14f*radius,s*1.14f,0);
                    if(j==2)y.Q(face,next[i],next[i+1],top,top);
                }
                ring=next;
            }
        }
        void Banks(Yard y)
        {
            var grass=Plant(2);
            var cob=Surface("P8","B3B5AE",.29f,0,.64f);
            var blue=Surface("P8","839199",.33f,0,.42f);
            var stone=Surface("P8","EBDEBA",.27f,0,.56f);
            for(int i=-5;i<5;i++)for(int k=-5;k<5;k++)
            {
                var seedlings=new Crown();
                int total=0;
                for(float a=0;a<100;a+=2.23f)for(float b=0;b<100;b+=2.23f)
                {
                    float x=100*i+a+PickRange(-1,1),z=100*k+b+PickRange(-1,1);
                    if(x*x+z*z<10200 || Mathf.Abs(x)<6&&Mathf.Abs(z+235)<45 ||
                       Mathf.Abs(x-370)<5&&Mathf.Abs(z+230)<39 ||
                       x< -211&&x> -270&&Mathf.Abs(z+330)<8 ||
                       x>280&&x<310&&z> -193&&z< -161)continue;
                    float h=Height(x,z);
                    bool border=h>4.61f&&h<9.12f;
                    bool cliffs=Weight(x,z,3)>.69f && h>27;
                    if(h<4.6f || Weight(x,z,2)>.08f || Weight(x,z,1)>.46f)continue;
                    if(border && PickRange(0,1)<.29f || cliffs && PickRange(0,1)<.026f)
                    {
                        float r=cliffs?PickRange(.67f,2.51f):PickRange(.22f,1.77f);
                        if(cliffs && Mathf.Abs(Height(x+r,z)-Height(x-r,z))>r*2.35f)continue;
                        if(Weight(x+r,z,1)>.43f||Weight(x-r,z,1)>.43f||Weight(x,z+r,1)>.43f||Weight(x,z-r,1)>.43f)continue;
                        Outcrop(y,x,h-.25f*r,z,r,cliffs?cob:valleySeed.Next(3)==0?stone:blue);
                    }
                    else if(border && h>5.48f || h>8.8f && h<75 && PickRange(0,1)<.084f && !Crops(x,z))
                    {
                        var col=Tint(border?"667939":"768234").linear*PickRange(.62f,1.24f);
                        col.a=1;
                        float r=border?PickRange(.52f,1.35f):PickRange(.32f,.68f);
                        for(int j=0;j<(border?6:4);j++)
                        {
                            var v=U(x+PickRange(-.4f,.4f),h-.14f,z+PickRange(-.4f,.4f));
                            var width=U(Mathf.Cos(j*1.21f),0,Mathf.Sin(j*1.21f))*r*.82f;
                            seedlings.Spray(v,v+U(.12f,r,0),width,Vector3.up,col);
                        }
                        total++;
                    }
                }
                if(total>0)
                {
                    var m=seedlings.Mesh("Sazlık");generated.Add(m);
                    var g=Shape(y.land,"Şev",m,grass,Vector3.zero);
                    g.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;
                    var lod=g.gameObject.AddComponent<LODGroup>();
                    lod.SetLODs(new[]{new LOD(.21f,new[]{g.GetComponent<Renderer>()})});
                    lod.RecalculateBounds();
                }
                y.Build("Dere taşları");
            }
            for(int n=0;n<2;n++)
            {
                var p=Sites[n==0?0:3];
                for(int i=0;i<23;i++)
                {
                    float a=(i-11)*.121f;
                    Outcrop(y,p.x+Mathf.Sin(a)*17,p.y-.8f,p.z+Mathf.Cos(a)*12+7,PickRange(4,9),i%3==0?blue:cob);
                }
                for(int j=-1;j<=1;j+=2)
                {
                    Outcrop(y,p.x+j*5.9f,p.y-.15f,p.z+7,3.06f,cob);
                    Outcrop(y,p.x+j*7.3f,p.y+3.23f,p.z+7.6f,4.05f,blue);
                }
                y.Build("Galerinin kayaları");
            }
        }
        void Waterside(Yard y)
        {
            // The wheel dips below the surface and turns about its own mill shaft.
            sluice=Group("Çark",U(291,10.18f,-184.1f),y.land);
            var rotor=new Yard(this,sluice);
            for(int s=-1;s<=1;s+=2)
            {
                Vector3 Ring(int index,float r)
                {
                    float a=Mathf.PI*index/16;
                    return U(s*1.18f,Mathf.Cos(a)*r,Mathf.Sin(a)*r);
                }
                for(int i=0;i<32;i++)
                {
                    rotor.Beam(board,Ring(i,4.68f),Ring(i+1,4.68f),.385f);
                    rotor.Beam(joist,Ring(i,4.18f),Ring(i+1,4.18f),.24f);
                    if(i%2==0)rotor.Beam(board,Ring(i,.15f),Ring(i,4.74f),.27f);
                    if(s<0)
                    {
                        var a=Ring(i,4.17f);var b=Ring(i,5.16f);
                        rotor.Q(board,a,b,b+Vector3.right*2.44f,a+Vector3.right*2.44f);
                        rotor.Beam(joist,b,b+Vector3.right*2.44f,.16f);
                    }
                }
                rotor.Beam(ironBand,U(-3.7f,0,0),U(3.7f,0,0),.82f);
            }
            rotor.Build("Meşe çark");
            y.At(291,10.75f,-178);
            y.Solid(0,-2.3f,-6.1f,3.33f,9,9);
            for(int s=-1;s<=1;s+=2)
            {
                y.Box(foundation,s*2.72f,-2.89f,-6,1.78f,5.37f,3.68f,true);
                y.Box(joist,s*2.72f,-.16f,-6,2.25f,.29f,4);
                y.Box(joist,s*4.72f,0,2,.37f,8,.37f);
            }
            y.Box(foundation,0,-3,2,10.22f,5.95f,7.9f,true);
            y.Box(board,0,.06f,2,10.88f,.16f,8.12f);
            y.Box(ashlar,0,2.6f,2,9.4f,5.1f,7.62f,true);
            y.Box(joist,0,5.11f,2,10,.3f,8);
            for(int i=-1;i<=1;i+=2)
            {
                y.Q(redTile,U(-5.42f,5,2+4.32f*i),U(5.42f,5,2+4.32f*i),U(5.42f,8,2),U(-5.42f,8,2));
                y.Q(render,U(i*4.69f,5,-2),U(i*4.69f,5,6),U(i*4.69f,8,2),U(i*4.69f,8,2));
                y.Box(joist,i*4.62f,2.73f,-1.81f,.3f,5.11f,.3f);
                y.Box(joist,i*4.62f,2.73f,5.8f,.3f,5.11f,.3f);
            }
            y.Box(joist,0,2.39f,-1.81f,9.55f,.26f,.27f);
            for(int j=-1;j<=1;j++)
            {
                y.Box(joist,j*2.78f,3.78f,-1.87f,1.51f,1.87f,.21f);
                y.Box(panes,j*2.78f,3.78f,-2,1.28f,1.61f,.11f);
                y.Box(board,j*2.78f,3.78f,-2.12f,.081f,1.65f,.12f);
            }
            y.Build("Su değirmeni");
            y.At(-255,7.23f,-330);
            y.Solid(0,-.25f,0,17,.5f,3.24f);
            for(int i=-24;i<=24;i++)y.Box(board,.35f*i,-.04f,0,.341f,.12f,PickRange(3.27f,3.53f));
            for(int s=-1;s<=1;s+=2)
            {
                y.Box(joist,0,-.28f,s*1.21f,17,.36f,.32f);
                for(int j=-2;j<=2;j++)y.Drum(joist,j*3.87f,-6,1.45f*s,.17f,.159f,6.71f,9);
            }
            for(int j=0;j<2;j++)Prop("Cask",y.land,y.P(-6.73f+j*1.29f,.53f,1.01f),1.12f,U(0,28*j,0));
            y.At(-260,6,-333.06f);
            for(int s=-1;s<=1;s+=2)for(int j=0;j<12;j++)
            {
                Vector3 Hull(int i,float t)
                {
                    float a=(i-6)/6f;
                    return U(a*3.13f,-.41f+t*.96f+.35f*a*a,(1-a*a)*(.67f+.41f*t)*s);
                }
                y.Q(board,Hull(j,0),Hull(j+1,0),Hull(j+1,1),Hull(j,1));
                y.Beam(joist,Hull(j,1),Hull(j+1,1),.09f);
            }
            for(int j=-1;j<=1;j++)y.Box(board,j*1.44f,.36f,0,.44f,.1f,j==0?2:1.52f);
            y.Build("Balıkçı iskelesi");
        }
    }
}
