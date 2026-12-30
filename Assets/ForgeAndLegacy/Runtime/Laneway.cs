using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        void WestFront(Yard y,float a,float b,int house,bool smith)
        {
            var t=Group(smith?"Demirci avlusu":"Batı hanı",y.pos,y.land);
            t.localRotation=y.rot;
            var oak=Surface("Timber","C0AD95",.16f,0,.515f);
            var brassEdge=Surface("P4","FBB856",.43f,.34f);
            if(house==1 && !smith && y.pos.z<0)
            {
                Prop("Weave",t,U(-2.407f,.028f,b+1.38f),1.086f,U(0,38,0));
                Prop("Basket",t,U(-1.579f,.027f,b+1.594f),.914f,U(0,53,0));
            }
            Prop("Door",t,U(0,.018f,b+.318f),2.35f,U(0,180,0));
            y.Box(ashlar,0,.044f,b+.44f,2.16f,.111f,.85f);
            y.Box(ashlar,0,.022f,b+.986f,2.29f,.059f,.298f);
            for(int i=-1;i<=1;i+=2)
            {
                float edge=(a-.327f)*i;
                y.Box(oak,edge,1.55f,b+.035f,.19f,3.185f,.24f);
                y.Beam(oak,U(edge,1.948f,b+.109f),U(edge-.87f*i,2.786f,b+.109f),.162f);
                if(i==1)y.Box(oak,0,2.76f,b+.131f,a*2,.12f,.236f);
                y.Box(ironBand,edge,.745f,b+.055f,.241f,.104f,.273f);
                y.Box(ironBand,edge,1.792f,b+.055f,.24f,.073f,.273f);
                for(int k=0;k<5;k++)
                {
                    float x=i*(.34f+(a-.83f)*k/4f);
                    y.Box(oak,x,2.832f,b+.35f,.158f,.22f,.497f);
                    y.Box(ironBand,x,2.832f,b+.607f,.052f,.052f,.016f);
                }
                if(i>0 || house%2==1)
                {
                    float x=i*(a-.924f),z=b+.806f;
                    Prop("Clay",t,U(x,.018f,z),.798f,U(0,32,0));
                    Prop("Bush",t,U(x,.52f,z),1.26f,U(0,61*house,0));
                    Prop("Foliage",t,U(x-i*.206f,.548f,z+.17f),.754f,U(11,0,19*i));
                }
                if((house+i)%3!=0 && !smith)
                {
                    float x=i*a*.689f;
                    y.Box(oak,x,3.588f,b+.6f,1.284f,.23f,.432f);
                    for(int j=-1;j<=1;j++)
                        Prop("Flower",t,U(x+j*.417f,3.645f,b+.716f),.545f,U(0,j*67,0));
                }
            }
            if(smith)
            {
                ForgeSign(y,b);
                PostBoard(y,b);
                // A roadside display beside the door. The threshold is kept clear.
                float x=2.024f;
                y.Box(oak,x,.399f,b+.852f,1.46f,.193f,.919f,true);
                y.Box(oak,x,1.534f,b+.531f,1.369f,.17f,.149f);
                for(int i=-1;i<=1;i+=2)
                {
                    y.Box(joist,x+.563f*i,.851f,b+.531f,.132f,1.592f,.17f);
                    y.Box(joist,x+.563f*i,.209f,b+1.164f,.137f,.38f,.141f);
                    y.Box(ironBand,x+.563f*i,1.464f,b+.606f,.151f,.065f,.104f);
                }
                for(int i=-2;i<=2;i++)
                {
                    float u=x+.241f*i;
                    Prop("Mace",t,U(u,.5f,b+1.084f),1.256f+.036f*(i%3),U(-16,0,.83f*i));
                    y.Box(ironBand,u,1.518f,b+.696f,.028f,.064f,.286f);
                }
                StreetLantern(t,U(-1.243f,2.317f,b+1.251f));
                StreetLantern(t,U(1.243f,2.317f,b+1.251f));
                for(int i=0;i<3;i++)
                {
                    float u=-3.27f+i*.297f;
                    Prop("Axe",t,U(u,.708f,b+.824f),1.38f,U(-17,83,0));
                }
                y.Box(oak,-2.97f,.956f,b+.687f,1.051f,.098f,.303f);
                for(int i=-1;i<=1;i+=2)
                    y.Box(joist,-2.97f+i*.49f,.49f,b+.615f,.079f,.973f,.161f);
                for(int s=-1;s<=1;s+=2)
                {
                    float u=s*1.82f;
                    y.Box(brassEdge,u,3.326f,b+.416f,.985f,.033f,.065f);
                    y.Drum(brassEdge,u,3.194f,b+.465f,.087f,.012f,.254f,6);
                }
            }
            Batch(t);
        }

        // Beaten brass anvil silhouette and rim, visible from both approaches.
        void ForgeSign(Yard y,float b)
        {
            var brassEdge=Surface("","E0A257",.35f,.26f);
            var dye=Surface("P4","692620",.19f);
            float x=2.568f,z=b+1.407f;
            y.Beam(ironBand,U(x,3.65f,b+.21f),U(x,3.65f,z+.817f),.08f);
            y.Beam(ironBand,U(x,3.035f,b+.21f),U(x,3.65f,z+.067f),.068f);
            for(int j=-1;j<=1;j+=2)y.Box(ironBand,x,3.389f,z+j*.295f,.034f,.529f,.042f);
            var artwork=GameIdentity.Current.workshopSign;
            if(artwork)
            {
                var mount=Group("Workshop sign",y.P(x,2.692f,z),y.land);
                mount.localRotation=y.rot*Quaternion.Euler(0,90,0);
                UnityEngine.Object.Instantiate(artwork,mount,false);
                return;
            }
            var p=y.pos;
            var q=y.rot;
            y.pos=y.P(x,2.692f,z);
            y.rot=q*Quaternion.Euler(0,90,0);
            for(int j=0;j<32;j++)
            {
                Vector3 R(int n,float r,float side)=>U(r*Mathf.Sin(n*Mathf.PI/16),r*Mathf.Cos(n*Mathf.PI/16),side);
                for(int s=-1;s<=1;s+=2)
                    y.Q(dye,R(j+1,.578f,.053f*s),R(j,.578f,.053f*s),U(0,0,.053f*s),U(0,0,.053f*s));
                y.Beam(brassEdge,R(j,.563f,0),R(j+1,.563f,0),.05f,.141f);
            }
            y.Box(brassEdge,-.065f,.107f,0,.586f,.13f,.132f);
            y.Box(brassEdge,0,-.006f,0,.252f,.205f,.131f);
            y.Box(brassEdge,0,-.179f,0,.495f,.076f,.132f);
            for(int i=-1;i<=1;i+=2)
            {
                y.Beam(brassEdge,U(.089f*i,-.058f,0),U(.17f*i,-.156f,0),.108f,.127f);
                y.Q(brassEdge,U(.177f,.172f,i*.066f),U(.454f,.172f,i*.066f),U(.286f,.047f,i*.066f),U(.173f,.047f,i*.066f));
                y.Beam(brassEdge,U(0,.238f,0),U(.095f*i,.343f,0),.046f,.132f);
            }
            y.pos=p;y.rot=q;
        }

        // Place the three tree meshes under a common root, outside the route
        // and the building footprints. Trunk collisions stay small.
        void StreetTree(Yard y,float x,float z,float size,float yaw)
        {
            var root=Prop("PlaneTree",y.land,y.P(x,-.085f,z),size,U(0,yaw,0),3);
            var trunk=root.gameObject.AddComponent<CapsuleCollider>();
            trunk.radius=.133f;
            trunk.height=2.22f;
            trunk.center=U(0,1.053f,0);
            for(int i=0;i<3;i++)
                Prop("Foliage",y.land,y.P(x+.36f*Mathf.Sin(i*2),.012f,z+.32f*Mathf.Cos(i*2)),.65f+.13f*i,U(0,62*i,0));
        }
        void Canopies(Yard y)
        {
            y.At(0,17,0);
            StreetTree(y,-55.31f,-4.643f,1.89f,16);
            StreetTree(y,-43.727f,4.62f,1.61f,164);
            StreetTree(y,-24.19f,3.82f,1.903f,232);
            StreetTree(y,-20.15f,-4.1f,1.566f,67);
            var rope=Surface("P4","604227",.16f);
            var yellow=Surface("Linen","D9A255",.14f);
            for(int i=0;i<6;i++)
            {
                float p=-55.08f+i*5.967f;
                float width=2.079f+.994f*Mathf.Sin(i*5);
                var sail=Surface("Linen",i switch {1 or 4=>"DBB389",2=>"B58A68",_=>"FCE8C3"},.12f,0,.65f);
                Vector3 Canvas(float z,float dx)
                {
                    float fall=Mathf.Sin(Mathf.PI*z);
                    float v=5.885f-.56f*Mathf.Sin(i)+(.52f*Mathf.Cos(i))*dx-(1.387f+.29f*Mathf.Cos(i*4))*fall;
                    return U(p+dx+Mathf.Sin(i*7)*1.71f*z+.192f*fall,v-.185f*Mathf.Sin(dx*Mathf.PI/width)*fall,11.64f*z-5.836f);
                }
                for(int j=0;j<24;j++)
                {
                    float a=j/24f,b=(j+1)/24f;
                    for(int k=0;k<5;k++)
                    {
                        float u=width*k/5,v=width*(k+1)/5;
                        if(j>0 && j<23)
                            y.Q(sail,Canvas(a,u),Canvas(a,v),Canvas(b,v),Canvas(b,u),v-u,.488f,u);
                    }
                    for(int side=0;side<2;side++)
                        y.Beam(rope,Canvas(a,width*side),Canvas(b,width*side),.031f);
                    if((i==0 || i==4) && j>1 && j<22)
                    {
                        var l=Canvas(a,0);var r=Canvas(b,0);
                        Vector3 peak=(l+r)*.5f+U(.083f,-.38f-.134f*Mathf.Cos(j),0);
                        y.Q((j+i)%3==0?burgundy:(j+i)%3==1?yellow:teal,l,r,peak,peak);
                    }
                }
            }
            var stone=Surface("Cobbles","CFC4B6",.108f,0,.37f);
            var old=Surface("Moss","D0C4BD",.13f,0,.374f);
            y.Q(stone,U(-67,.017f,-2.684f),U(-67,.017f,2.684f),U(-19,.017f,2.684f),U(-19,.017f,-2.684f));
            for(int s=-1;s<=1;s+=2)
            {
                float near=s==1?5.68f:-2.68f,far=s==1?2.68f:-5.68f;
                y.Q(old,U(-67,.016f,far),U(-67,.016f,near),U(-19,.016f,near),U(-19,.016f,far));
                for(int i=0;i<58;i++)
                    y.Box(i%3==0?foundation:ashlar,-66.58f+.827f*i,.011f,s*2.673f,.814f,.067f,.214f,false,1.64f*Mathf.Sin(i));
            }
        }
    }
}
