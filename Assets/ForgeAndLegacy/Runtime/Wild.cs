using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        readonly List<Vector3> stacks=new();
        void Smoke(Transform land,Vector3 point)=>stacks.Add(point);
        readonly Vector4[] parcels={
            new(147,76,47,65),new(212,131,71,49),new(307,83,52,52),new(391,100,74,60),
            new(245,17,48,43),new(285,-31,54,58),new(384,-61,92,44),new(162,-74,52,39),
            new(109,-159,58,27),new(189,-113,45,26),new(285,-111,33,41),
            new(140,-293,85,41),new(233,-283,58,42),new(323,-312,64,48),
            new(167,-408,102,66),new(289,-431,62,40),new(-122,-427,66,57)
        };
        bool Crops(float x,float z)
        {
            foreach(var a in parcels)
                if(Mathf.Abs(x-a.x)<a.z*.5f+1 && Mathf.Abs(z-a.y)<a.w*.5f+1)return true;
            return false;
        }
        void Fields(Yard y)
        {
            var wheat=Plant(3);int no=0;
            foreach(var p in parcels)
            {
                float x=p.x-p.z*.5f,z=p.y-p.w*.5f;
                var rows=new Crown();
                var baseColor=Tint((no++)%3==0?"E8B958":"D69B42").linear;
                baseColor.a=.88f;
                for(float k=0;k<p.z;k+=1.02f)
                for(float j=0;j<p.w;j+=.85f)
                {
                    float px=x+k+PickRange(-.12f,.12f),pz=z+j+PickRange(-.14f,.14f);
                    float h=Height(px,pz);
                    if(h<8 || Weight(px,pz,1)>.3f || Weight(px,pz,3)>.31f)continue;
                    var centre=U(px,h-.24f,pz);
                    var end=centre+U(.17f,PickRange(1.27f,1.55f),0);
                    var col=baseColor*(.74f+.27f*Mathf.PerlinNoise(px*.2f,pz*.11f));
                    rows.Spray(centre,end,U(.98f,.02f,.11f),Vector3.up,col);
                    rows.Spray(centre,end,U(.17f,0,.86f),Vector3.up,col);
                    rows.Spray(centre+U(-.76f,.95f,0),end+U(.68f,-.32f,0),U(0,0,.92f),Vector3.up,col);
                }
                var m=rows.Mesh("Arpa");generated.Add(m);
                var r=Shape(y.land,"Hasat",m,wheat,Vector3.zero).GetComponent<Renderer>();
                r.shadowCastingMode=ShadowCastingMode.Off;
                for(int sign=0;sign<4;sign++)
                {
                    var start=sign<2?new Vector2(x+sign*p.z,z):new Vector2(x,z+(sign-2)*p.w);
                    Vector3 last=Vector3.zero;bool valid=false;
                    for(float l=0;l<=(sign<2?p.w:p.z);l+=3)
                    {
                        var at=start+(sign<2?Vector2.up:Vector2.right)*l;
                        float h=Height(at.x,at.y);
                        if(Weight(at.x,at.y,1)>.11f||Weight(at.x,at.y,3)>.44f||h<8.4f){valid=false;continue;}
                        var q=U(at.x,h-.16f,at.y);
                        y.At(0,0,0);
                        y.Box(joist,q.x,q.y+.63f,q.z,.15f,1.51f,.15f);
                        if(valid && Mathf.Abs(last.y-q.y)<1.8f)
                        {
                            for(int j=0;j<2;j++)
                            {
                                var offset=Vector3.up*(.66f+j*.54f);
                                y.Beam(board,last+offset,q+offset,.121f);
                            }
                        }
                        last=q; valid=true;
                    }
                }
                if(no%4==0)y.Build("Tarla çitleri");
            }
            y.Build("Tarla çitleri");
        }
        void Woods(Yard y)
        {
            var leaves=new[]{Plant(0),Plant(1)};
            var trees=new Mesh[4,2];
            for(int i=0;i<4;i++)for(int j=0;j<2;j++)trees[i,j]=Tree(i>=2,j==1,i%2);
            var forest=Group("Koru",Vector3.zero,y.land);
            int count=0;
            void Sapling(float x,float z,float height,int kind,float size)
            {
                int variant=kind*2+valleySeed.Next(2);
                // Keep the mine approach clear without reseeding the rest of the valley.
                float rotation=PickRange(0,360),stretch=PickRange(.85f,1.2f);
                if((x-268)*(x-268)+(z-226)*(z-226)<132)return;
                var t=Group(kind==1?"Oak":"Fir",U(x,height,z),forest);
                t.localRotation=Quaternion.Euler(0,rotation,0);
                t.localScale=U(size,size*stretch,size);
                var near=Shape(t,"Needles",trees[variant,0],leaves[kind],Vector3.zero).GetComponent<Renderer>();
                var far=Shape(t,"Crown",trees[variant,1],leaves[kind],Vector3.zero).GetComponent<Renderer>();
                near.lightProbeUsage=far.lightProbeUsage=LightProbeUsage.Off;
                near.reflectionProbeUsage=far.reflectionProbeUsage=ReflectionProbeUsage.Off;
                far.shadowCastingMode=ShadowCastingMode.Off;
                var lod=t.gameObject.AddComponent<LODGroup>();
                lod.SetLODs(new[]{new LOD(.135f,new[]{near}),new LOD(.009f,new[]{far})});
                lod.RecalculateBounds();
                if(size>.45f)
                {
                    var trunk=t.gameObject.AddComponent<CapsuleCollider>();
                    trunk.center=Vector3.up*2.7f;trunk.radius=kind==1?.33f:.25f;trunk.height=7.3f;
                }
                count++;
            }
            for(float i=-496;i<498;i+=6.8f)for(float j=-496;j<498;j+=6.8f)
            {
                float x=i+PickRange(-2.65f,2.65f),z=j+PickRange(-2.65f,2.65f);
                float r=x*x+z*z;
                if(r<10400 || (x< -214 && x> -262 && Mathf.Abs(z+330)<6) || Crops(x,z) || (x-346)*(x-346)+(z-337)*(z-337)<2450 ||
                    (x-299)*(x-299)+(z+165)*(z+165)<600)continue;
                if(Weight(x,z,1)>.18f || Weight(x,z,2)>.1f || Weight(x,z,3)>.76f)continue;
                float h=Height(x,z);
                if(h<6.62f||h>116 || Mathf.Abs(Height(x+2,z)-h)>1.75f)continue;
                float patch=Mathf.PerlinNoise(47+x*.018f,66+z*.018f);
                float density=x< -112?.64f:z>130?.45f:z< -260?.27f:.136f;
                if(x>108 && z<160)density*=.5f;
                density+=(patch-.52f)*1.63f;
                if(PickRange(0,1)>density || Weight(x+2,z,1)>.5f || Weight(x-2,z,1)>.5f ||
                    Weight(x,z+2,1)>.5f||Weight(x,z-2,1)>.5f)continue;
                if((x+350)*(x+350)+(z-155)*(z-155)<367 || (x+35)*(x+35)+(z-398)*(z-398)<367)continue;
                int kind=PickRange(0,1)<(h>40||x< -150?.78f:.23f)?0:1;
                float scale=PickRange(.46f,1.21f);
                if(h>78)scale*=.81f;
                Sapling(x,z,h,kind,scale);
            }
            for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
            {
                foreach(var p in new Vector2[]{new(20,13),new(18,30),new(18,41),new(18,61),new(32,51),new(30,76),new(62,40),new(13,85),new(86,16)})
                    Sapling(i*p.x,j*p.y,17,1,PickRange(.52f,.88f));
                for(int n=0;n<4;n++)
                {
                    float x=12*i,z=j*(106+n*9.6f);
                    if(Weight(x,z,1)<.23f)Sapling(x,z,Height(x,z),1,PickRange(.64f,.97f));
                }
            }
            Debug.Log("CADIA TREES "+count);
        }
        void Rim(Yard y)
        {
            // A non-traversable skirt meets the outermost height samples exactly.
            var rockFace=Surface("P8","7D807E",.13f,0,.052f);
            var moor=Surface("P11","69884F",.17f,0,.09f);
            var snow=Surface("P0","D3E3EF",.17f,0,.04f);
            y.At(0,0,0);
            for(int side=0;side<4;side++)
            {
                Vector3 At(int i,int j)
                {
                    float d=500+j*9.5f;
                    var p=Quaternion.Euler(0,90*side,0)*U((i/64f-1)*d,0,d);
                    float h=Height(p.x*500/d,p.z*500/d);
                    float ridge=Mathf.PerlinNoise(30+p.x*.006f,41+p.z*.006f);
                    float middle=Mathf.PerlinNoise(60+p.x*.021f,60+p.z*.021f);
                    float peak=45+ridge*156+middle*77+Mathf.Max(0,p.z*.11f);
                    p.y=Mathf.Lerp(h-.42f,peak,Mathf.SmoothStep(0,1,j/30f));
                    if(j>29)p.y+=(j-29)*1.56f;
                    return p;
                }
                for(int i=0;i<128;i++)for(int j=0;j<63;j++)
                {
                    var a=At(i,j);var b=At(i,j+1);var c=At(i+1,j+1);var d=At(i+1,j);
                    y.Q(a.y<60?moor:a.y>285?snow:rockFace,a,b,c,d);
                }
                // Overlap the outer ring and the terrain where ridge heights change quickly.
                for(int i=0;i<1024;i++)
                {
                    Vector3 Edge(int sample)
                    {
                        var pt=Quaternion.Euler(0,90*side,0)*U((sample/512f-1)*500,0,500);
                        pt.y=Height(pt.x,pt.z);
                        return pt;
                    }
                    var a=Edge(i);var b=Edge(i+1);
                    var c=Vector3.Lerp(At((i+1)/8,0),At((i+1)/8+1,0),(i+1)%8/8f);
                    var d=Vector3.Lerp(At(i/8,0),At(i/8+1,0),i%8/8f);
                    y.Q(rockFace,a+Vector3.down*1.4f,b+Vector3.down*1.4f,c+Vector3.up*.55f,d+Vector3.up*.55f);
                    y.Q(rockFace,c+Vector3.down*1.5f,d+Vector3.down*1.5f,a+Vector3.up*.44f,b+Vector3.up*.44f);
                }
                y.Build("Ufuk");
            }
        }
        void Wild(Yard y)
        {
            Rim(y);
            Woods(y);
            Fields(y);
            Banks(y);
            Waterside(y);
        }
        public void ValleyFrame(Camera cam)
        {
            Dusk(Daylight);
            Flight(Time.time);
            Shoppers(cam.transform.position);
            if(sluice)sluice.localRotation=Quaternion.AngleAxis(Time.time*-12f,Vector3.right);
        }
    }
}
