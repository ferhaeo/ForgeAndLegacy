using UnityEngine;
using System;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        readonly System.Random valleySeed=new(24713);
        float PickRange(float a,float b)=>Mathf.Lerp(a,b,(float)valleySeed.NextDouble());
        void Populate(Transform land)
        {
            Palette();
            var y=new Yard(this,land);
            Walls(y,0,17,0,94,32,6.3f,true);
            Town(y);
            Piazza(y);
            Hinterland(y);
            Wild(y);
            Streets(y);
            MarketDay(y.land);
            WaterEffects(land);
            Swifts(land);
        }
        void Colours(Yard y,float x,float h,float z,float w,float len,Material dye)
        {
            y.Box(joist,x,h,z,w+.34f,.09f,.105f);
            y.Box(dye,x,h-len*.5f,z,w,len,.045f);
            y.Box(straw,x,h-len*.46f,z,w*.15f,len*.91f,.06f);
            y.Box(straw,x,h-len*.35f,z,w*.72f,w*.13f,.061f);
            y.Q(dye,U(x-w*.5f,h-len,z),U(x,h-len-.5f*w,z),U(x+w*.5f,h-len,z),U(x+w*.5f,h-len,z));
        }
        void Turret(Yard y,float r,float h,bool roof)
        {
            y.Drum(ashlar,0,-2,0,r+.3f,r,h+2,20);
            y.Drum(foundation,0,-1,0,r+.56f,r+.22f,2.6f,20);
            y.Drum(foundation,0,h-1.1f,0,r,r+.45f,.7f,20);
            y.Drum(ashlar,0,h-.4f,0,r+.45f,r+.45f,1,20);
            var capsule=Group("Bastion",y.pos,y.land).gameObject.AddComponent<CapsuleCollider>();
            capsule.radius=r+.23f;capsule.height=h+4;capsule.center=Vector3.up*h*.45f;
            for(int i=0;i<16;i++)
            {
                float a=i*Mathf.PI/8;
                y.Box(ashlar,(r+.1f)*Mathf.Sin(a),h+1.09f,(r+.1f)*Mathf.Cos(a),r*.21f,1,.66f,false,i*22.5f);
                if(i%2==0)y.Box(panes,(r+.12f)*Mathf.Sin(a),h-2.8f,(r+.12f)*Mathf.Cos(a),.18f,1.22f,.12f,false,i*22.5f);
            }
            if(roof)
            {
                y.Drum(joist,0,h+.5f,0,r*.86f,r*.86f,1.35f,16);
                y.Drum(slate,0,h+1.65f,0,r+1,r*.67f,.97f,20);
                y.Drum(slate,0,h+2.62f,0,r*.69f,.12f,r*1.38f,20);
                float m=h+2.62f+r*1.38f;
                y.Box(joist,0,m+1,0,.124f,3,.124f);
                y.Q(burgundy,U(0,m+2.3f,0),U(3.7f,m+1.85f,.51f),U(0,m+1.26f,0),U(0,m+1.26f,0));
            }
        }
        void Walls(Yard y,float x,float h,float z,float radius,int count,float height,bool town)
        {
            float len=radius*Mathf.Tan(Mathf.PI/count),step=360f/count;
            for(int i=0;i<count;i++)
            {
                float a=i*step*Mathf.Deg2Rad;
                bool gate=town?i%(count/4)==0:i==count/2;
                y.At(x+Mathf.Sin(a)*radius,h,z+Mathf.Cos(a)*radius,i*step);
                if(gate)
                {
                    float cap=height+2.7f;
                    y.Arch(ashlar,foundation,0,3.9f,4,2.64f,5,.56f);
                    y.Box(ashlar,0,(cap+7.1f)/2,0,12,cap-7.1f,5,true);
                    y.Box(foundation,0,cap-.15f,0,13,.59f,5.58f);
                    for(int k=-3;k<=3;k++) y.Box(ashlar,k*1.85f,cap+.55f,0,.98f,1.3f,4.4f);
                    for(int s=-1;s<=1;s+=2)
                    {
                        y.Box(ashlar,s*6.5f,height*.5f,0,5,height+1.6f,5,true);
                        y.Box(foundation,s*4.3f,3.78f,0,.84f,.4f,5.5f);
                        Colours(y,s*4.76f,cap-1,-2.73f,1.37f,4.8f,burgundy);
                        Colours(y,s*4.76f,cap-1,2.73f,1.37f,4.8f,burgundy);
                    }
                    for(int s=-1;s<=1;s+=2)
                    {
                        var p=y.P(s*8.15f,0,0);
                        var save=y.pos;
                        y.pos=p;Turret(y,3.68f,height+5,true);y.pos=save;
                    }
                }
                else
                {
                    y.Box(ashlar,0,(height-2.7f)*.5f,0,2*len+.44f,height+2.7f,2.2f,true);
                    y.Box(foundation,0,.45f,0,2*len+.51f,1.5f,2.57f);
                    y.Box(foundation,0,height-.38f,0,2*len+.47f,.51f,2.66f);
                    for(float p=-len+.53f;p<len;p+=1.86f)y.Box(ashlar,p,height+.54f,0,1,1.08f,2.12f);
                    if(i%4==2 || !town && i%2==0)Turret(y,town?3.65f:4.35f,height+3,!town || i%8==2);
                }
            }
            y.Build(town?"Cadia • surlar":"Hisar");
        }
        void Window(Yard y,float x,float baseY,float z,float wide,bool shutter)
        {
            y.Box(joist,x,baseY,z,wide+.19f,1.48f,.18f);
            y.Box(x>0?windows:panes,x,baseY,z+.071f,wide,1.28f,.078f);
            y.Box(board,x,baseY,z+.124f,.06f,1.3f,.052f);
            y.Box(joist,x,baseY+.174f,z+.124f,wide,.071f,.048f);
            y.Box(joist,x,baseY-.76f,z,wide+.42f,.12f,.58f);
            if(!shutter)return;
            if(y.pos.x < -22 && y.pos.x > -65 && Mathf.Abs(y.pos.z)<12)
            {
                for(int i=-5;i<=5;i++)
                {
                    float t=i*.235f;
                    float lo=Mathf.Max(-wide*.48f,-.61f-t),hi=Mathf.Min(wide*.48f,.61f-t);
                    if(hi<=lo)continue;
                    for(int side=-1;side<=1;side+=2)
                        y.Beam(ironBand,U(x+lo,baseY+side*(lo+t),z+.116f),U(x+hi,baseY+side*(hi+t),z+.116f),.018f);
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                float u=x+s*wide*.81f;
                y.Box(board,u,baseY,z+.144f,wide*.49f,1.36f,.1f,false,s*14);
                for(int t=-1;t<=1;t+=2)y.Box(ironBand,u,baseY+t*.46f,z+.21f,wide*.47f,.062f,.046f,false,s*14);
            }
        }
        // The front doorway lies on the local +Z axis. All houses face a lane.
        void House(Yard y,float x,float ground,float z,float yaw,float w,float d,int levels,bool smith=false)
        {
            y.At(x,ground,z,yaw);
            float a=w*.5f,b=d*.5f;
            float h=levels*2.82f+PickRange(.07f,.63f),rise=d*PickRange(.32f,.59f);
            Material tiles=smith || valleySeed.Next(7)==0?slate:redTile;
            Material lime=valleySeed.Next(3)==0?ashlar:render;
            bool west=x < -22 && x > -65 && Mathf.Abs(z)<12;
            var lower=foundation;
            if(west)
            {
                int house=Mathf.RoundToInt((-x-28)/10)+(z>0?1:0);
                lower=house%3==0?Surface("Brick","E1BFA8",.13f,0,.36f):house%3==2?
                    Surface("Render","D9AD88",.145f,0,.34f):foundation;
                lime=Surface("Render",house%3==1?"E0B792":house%3==2?"FAE2BA":"D1CEBD",.143f,0,.36f);
                WestFront(y,a,b,house,smith);
            }
            y.Box(lower,0,.72f,0,w,4.36f,d,true);
            if(levels>1)y.Box(lime,0,(h+2.9f)*.5f,0,w+.4f,h-2.9f,d+.4f);
            y.Box(joist,0,2.87f,0,w+.57f,.26f,d+.58f);
            y.Box(ashlar,0,.26f,0,w+.28f,.52f,d+.26f);
            y.Box(joist,0,h,0,w+.89f,.28f,d+.86f);
            for(int k=2;k<levels;k++)y.Box(joist,0,k*2.82f,0,w+.53f,.226f,d+.54f);
            for(int s=-1;s<=1;s+=2)
            {
                y.Q(tiles,U(-a-.67f,h-.25f,(b+.76f)*s),U(a+.67f,h-.25f,(b+.76f)*s),U(a+.67f,h+rise,0),U(-a-.67f,h+rise,0));
                y.Box(joist,0,h-.28f,(b+.72f)*s,w+1.41f,.18f,.16f);
                float side=s*(a+.2f);
                y.Q(lime,U(side,h,-b-.22f),U(side,h,b+.22f),U(side,h+rise,0),U(side,h+rise,0));
                y.Box(joist,side,h+rise*.47f,0,.21f,rise,.18f);
                for(int j=-1;j<=1;j+=2)
                {
                    y.Beam(joist,U(s*(a+.61f),h-.29f,j*(b+.73f)),U(s*(a+.61f),h+rise,0),.21f,.21f);
                    y.Box(joist,s*(a+.19f),(h+2.85f)*.5f,j*(b+.19f),.22f,h-2.82f,.22f);
                    y.Box(joist,s*(a-.045f),1.43f,j*b,.26f,2.88f,.24f);
                }
                if(levels>1)
                {
                    int bays=w>9.3f?4:3;
                    for(int i=0;i<bays;i++)
                    {
                        float k=(i+.5f)/bays*w-a;
                        for(int level=1;level<levels;level++)Window(y,k,level*2.82f+1.49f,s*(b+.26f),.94f,s>0);
                        if(i!=0)y.Box(joist,i*w/bays-a,(2.8f+h)*.5f,s*(b+.2f),.17f,h-2.85f,.2f);
                        y.Beam(joist,U(k,2.22f,s*b),U(k,2.83f,s*(b+.45f)),.18f);
                    }
                    for(int j=-1;j<=1;j+=2)
                    {
                        y.Beam(joist,U(j*(a+.1f),2.94f,s*(b+.23f)),U(j*(a-1.28f),5.5f,s*(b+.23f)),.148f);
                        y.Beam(joist,U(side,2.91f,j*(b+.1f)),U(side,h-.1f,0),.17f);
                    }
                    y.Box(joist,side,(h+2.85f)*.5f,0,.24f,h-2.86f,.18f);
                }
            }
            y.Box(tiles,0,h+rise,0,w+1.54f,.22f,.32f);
            y.Box(joist,0,1.23f,b+.1f,1.72f,2.48f,.35f);
            if(!west)y.Box(board,0,1.07f,b+.267f,1.38f,2.18f,.1f);
            for(int i=-1;i<=1;i+=2)
            {
                if(!west)y.Box(ironBand,0,1.08f+i*.77f,b+.325f,1.38f,.095f,.046f);
                y.Box(joist,i*.823f,1.26f,b+.25f,.19f,2.55f,.3f);
                Window(y,i*a*.63f,1.6f,b+.043f,1.08f,true);
                y.Beam(joist,U(i*1.07f,2.09f,b),U(i*1.07f,2.67f,b+1.02f),.124f);
            }
            y.Q(tiles,U(-1.45f,2.62f,b+1.28f),U(1.45f,2.62f,b+1.28f),U(1.45f,3.02f,b),U(-1.45f,3.02f,b));
            y.Box(joist,0,2.61f,b+1.28f,2.97f,.11f,.149f);
            if(!west)y.Box(ironBand,.47f,1,b+.36f,.128f,.19f,.12f);
            float chimneyX=a*.58f,flue=smith?1.65f:.83f;
            y.Box(foundation,chimneyX,h+rise*.46f,-.86f,flue,rise+3,flue);
            y.Box(ashlar,chimneyX,h+rise*.96f+1.52f,-.86f,flue+.25f,.27f,flue+.25f);
            if(smith)
            {
                Sign(y.land,"DEMİRCİ",x,ground+3.34f,z+b+.46f,180);
                for(int i=0;i<4;i++)Prop(i<2?"Crate":"Cask",y.land,y.P(i<2?3+i*1.06f:-2-i*.88f,i<2?.208f:.454f,b+.85f),.99f,U(0,i*13,0),i<2?3:1);
                Smoke(y.land,y.P(chimneyX,h+rise*.96f+1.68f,-.86f));
            }
            else if(valleySeed.Next(8)==0)Smoke(y.land,y.P(chimneyX,h+rise*.96f+1.68f,-.86f));
        }
        void Town(Yard y)
        {
            House(y,-61,17,-11.2f,0,12.2f,11,2,true);
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
            {
                for(int n=0;n<3;n++)
                {
                    House(y,i*(28.2f+n*10.35f),17,j*10.87f,j>0?180:0,PickRange(8.8f,9.8f),10.4f,valleySeed.Next(2,4));
                    House(y,i*10.72f,17,j*(26.43f+n*10.3f),i>0?-90:90,PickRange(9,9.94f),10.1f,valleySeed.Next(2,4));
                }
                if(i>0 || j>0)House(y,i*60.85f,17,j*11,j>0?180:0,11.63f,10.7f,2);
                House(y,i*10.85f,17,j*59,i>0?-90:90,11.55f,10.7f,2);
                House(y,i*27.4f,17,j*25,i>0?-90:90,13,9.9f,3);
                for(int n=0;n<4;n++)
                {
                    House(y,i*(37.96f+n*9.8f),17,j*26.62f,j>0?0:180,8.99f,10.9f,valleySeed.Next(1,3));
                    House(y,i*26.46f,17,j*(37.13f+n*9.69f),i>0?90:-90,8.95f,10.6f,valleySeed.Next(1,3));
                }
                for(int n=0;n<5;n++)
                {
                    float x=n<3?45.87f:56.36f,z=n<3?45.9f+n*10:44.89f+(n-3)*10;
                    if(x*x+z*z>5550)continue;
                    House(y,i*x,17,j*z,i>0?-90:90,9.4f,10,valleySeed.Next(1,4));
                }
                House(y,i*69.89f,17,j*10.51f,j>0?180:0,6.8f,9.19f,2);
                House(y,i*10.4f,17,j*69.13f,i>0?-90:90,7.8f,9.1f,1);
                y.Build("Mahalle");
            }
            y.At(17.55f,17,49);
            Turret(y,3.9f,17,true);
            y.Build("Çan kulesi");
        }
    }
}
