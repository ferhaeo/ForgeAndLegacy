using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        readonly System.Random craftRandom=new System.Random(938);
        float Vary(float a,float b)=>Mathf.Lerp(a,b,(float)craftRandom.NextDouble());
        Material charcoal=>Surface("P8","4B433E",.25f,.05f);
        Material bronze=>Surface("P6","E7AC71",.4f,.48f);
        Material forgeIron=>Surface("P5","807B76",.37f,.55f);
        Material chestnut=>Surface("P14","916D4D",.22f);
        Material timber=>Surface("P3","986441",.21f);
        Material mortar=>Surface("P0","908376",.17f,0,1.4f);
        Material freestone=>Surface("P8","C8B5A1",.18f);
        Material brownstone=>Surface("P8","9A8579",.13f);
        Vector3 U(float x,float y,float z)=>new Vector3(x,y,z);

        // Offset the corners of the two end sections for wedge-shaped voussoirs.
        Transform Block(Transform parentNode,string name,Material mat,Vector3 center,Vector3 size,float bevel=.012f,float tile=1,float taper=0)
        {
            Vector3 half=size*.5f;
            float b=Mathf.Min(bevel,Mathf.Min(half.x,Mathf.Min(half.y,half.z))*.65f);
            var v=new List<Vector3>(144);
            var uv=new List<Vector2>(144);
            var tri=new List<int>(144);
            var offset=new Vector2(Vary(0,1),Vary(0,1));
            Vector3 Corner(Vector3 q)
            {
                q.x*=1+taper*q.y/half.y;
                return q;
            }
            void Face(Vector3 x,Vector3 y,Vector3 z,Vector3 norm)
            {
                x=Corner(x);y=Corner(y);z=Corner(z);
                int j=v.Count;
                if(Vector3.Dot(Vector3.Cross(y-x,z-x),norm)<0) (z,y)=(y,z);
                var normal=Vector3.Cross(y-x,z-x).normalized;
                bool up=Mathf.Abs(normal.y)>.67f, side=Mathf.Abs(normal.x)>Mathf.Abs(normal.z);
                void Add(Vector3 pos)
                {
                    v.Add(pos);
                    Vector2 q=up?new Vector2(pos.x,pos.z):new Vector2(side?pos.z:pos.x,pos.y);
                    if(size.y>size.x && size.y>size.z && !up)q=new Vector2(q.y,q.x);
                    uv.Add(q*tile+offset);
                }
                Add(x);Add(y);Add(z);tri.Add(j);tri.Add(j+1);tri.Add(j+2);
            }
            void Quad(Vector3 a,Vector3 c,Vector3 d,Vector3 e,Vector3 n)
            {
                Face(a,c,d,n);Face(a,d,e,n);
            }
            for(int axis=0;axis<3;axis++)
            {
                Vector3 dir=Vector3.zero,right=Vector3.zero,top=Vector3.zero;
                dir[axis]=1; right[(axis+1)%3]=1; top[(axis+2)%3]=1;
                Vector3 x=dir*half[axis], y=right*(half[(axis+1)%3]-b), z=top*(half[(axis+2)%3]-b);
                for(int i=-1;i<=1;i+=2)
                {
                    var a=x*i;
                    Quad(a-y-z,a+y-z,a+y+z,a-y+z,a);
                    for(int j=-1;j<=1;j+=2)
                    {
                        var c=a+y*j;
                        var e=c-dir*b*i+right*b*j;
                        Quad(c-z,c+z,e+z,e-z,dir*i+right*j);
                        if(axis!=0)continue;
                        for(int k=-1;k<=1;k+=2)Face(c+z*k,e+z*k,c+z*k-dir*b*i+top*b*k,dir*i+right*j+top*k);
                    }
                }
            }
            var mesh=new Mesh{name=name};
            mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(tri,0);
            mesh.RecalculateNormals();mesh.RecalculateTangents();
            generated.Add(mesh);
            return Shape(parentNode,name,mesh,mat,center);
        }
        Transform Rod(Transform t,Vector3 a,Vector3 b,float radius,Material material)
        {
            var bar=Band(t,material,(a+b)*.5f,(a-b).magnitude,radius,radius);
            bar.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);
            return bar;
        }
        Transform Beam(Transform t,Vector3 a,Vector3 b,float width,float depth,Material mat)
        {
            var bar=Block(t,"Cross brace",mat,(a+b)*.5f,U(width,(b-a).magnitude,depth),.014f,.78f);
            bar.localRotation=Quaternion.FromToRotation(Vector3.up,b-a);
            return bar;
        }
        void ColliderOnly(Transform t,string label,Vector3 at,Vector3 dim)
        {
            Group(label,at,t).gameObject.AddComponent<BoxCollider>().size=dim;
        }
        Transform Link(Transform holder,Material mat,Vector3 at,float r,float wire,float height=1)
        {
            int segments=24,ring=7;
            var pts=new Vector3[(segments+1)*(ring+1)]; var uv=new Vector2[pts.Length];
            var ids=new List<int>();
            for(int i=0;i<=segments;i++)
            for(int j=0;j<=ring;j++)
            {
                int k=i*(ring+1)+j;
                float a=2*Mathf.PI*i/segments,b=2*Mathf.PI*j/ring;
                pts[k]=U((r+wire*Mathf.Cos(b))*Mathf.Cos(a),(r*height+wire*Mathf.Cos(b))*Mathf.Sin(a),wire*Mathf.Sin(b));
                uv[k]=new Vector2((float)i/segments,(float)j/ring);
                if(i>0&&j>0)ids.AddRange(new[]{k-ring-2,k-1,k,k-ring-2,k,k-ring-1});
            }
            var mesh=new Mesh {name="Wrought link",vertices=pts,uv=uv,triangles=ids.ToArray()};
            mesh.RecalculateNormals();mesh.RecalculateTangents();generated.Add(mesh);
            return Shape(holder,"Link",mesh,mat,at);
        }
        void Shell()
        {
            var hall=Group("Flagstones and floorboards",Vector3.zero);
            ColliderOnly(hall,"Foundation",U(0,-.20f,0),U(10.45f,.40f,8.45f));
            Block(hall,"Mortar beds",charcoal,U(0,-.103f,0),U(10,.183f,8));
            for(int j=0;j<12;j++)
            {
                float z=-2.3f+(j+.5f)*.52f;
                float start=-2.84f;
                while(start<2.83f)
                {
                    float end=start+Vary(.63f,1.18f);
                    if(end>2.26f)end=2.84f;
                    var paving=Block(hall,"Worn flags",j>8?brownstone:Vary(0,1)>.28f?freestone:brownstone,U((start+end)*.5f,-.055f+Vary(-.003f,.003f),z),U(end-start-.005f,.107f,.514f),Vary(.008f,.026f),.68f);
                    paving.localEulerAngles=U(Vary(-.19f,.19f),0,Vary(-.18f,.18f));
                    start=end;
                }
            }
            foreach(int side in new[]{-1,1})
            {
                for(int k=0;k<7;k++)for(int m=0;m<2;m++)
                    Block(hall,"Worn planks",k%2==0?timber:chestnut,U(side*(2.99f+k*.308f),-.043f,-.75f+m*3.1f),U(.306f,.084f,3.09f),.007f,.7f).localRotation=Quaternion.identity;
            }
            for(int j=0;j<6;j++)for(int k=-1;k<=1;k++)
                Block(hall,"Entry",timber,U(3.33f*k,-.046f,-3.85f+j*.28f),U(3.322f,.091f,.278f),.006f,.53f);
            Batch(hall);
            for(int side=0;side<4;side++)
            {
                float len=side%2==0?10:8, depth=side%2==0?4:5;
                var wall=Group("Stone and oak",Vector3.zero,side>=2?NearWalls.transform:parent);
                wall.localRotation=Quaternion.Euler(0,side*90,0);
                ColliderOnly(wall,"Wall",U(0,2,depth),U(len,4,.2f));
                float bay=len*.334f;
                Block(wall,"Dado",mortar,U(0,.57f,depth),U(len,1.14f,.31f),.017f,.45f);
                Block(wall,"Lintel",mortar,U(0,3.53f,depth),U(len,1.1f,.32f),.024f,.44f);
                Block(wall,"Infill",mortar,U(0,2.06f,depth),U(2*bay-1.46f,1.86f,.33f),.02f,.49f);
                foreach(float h in new[]{.14f,1.065f,3.12f,3.87f})
                    Block(wall,"Rail",chestnut,U(0,h,depth-.228f),U(len,.17f,.195f),.014f,.62f);
                foreach(int sign in new[]{-1,1})
                {
                    float x=sign*bay;
                    float end=len*.5f-bay-.73f;
                    Block(wall,"Jamb",mortar,U(sign*(len*.5f-end*.5f),2.06f,depth),U(end,1.86f,.33f),.017f,.51f);
                    foreach(float v in new[]{len*.5f-.2f,bay-.856f})
                    {
                        Block(wall,"Oak pillar",chestnut,U(sign*v,1.98f,depth-.232f),U(.238f,4.02f,.267f),.017f,.65f);
                        for(int j=0;j<2;j++)
                            Block(wall,"Tie plate",forgeIron,U(sign*v,j==0?.29f:2.91f,depth-.232f),U(.252f,.121f,.284f),.012f);
                    }
                    Beam(wall,U(sign*(bay-.87f),2.7f,depth-.38f),U(sign*(bay-1.76f),3.83f,depth-.38f),.18f,.19f,chestnut);
                    Block(wall,"Sill",timber,U(x,1.13f,depth-.23f),U(1.76f,.124f,.46f),.012f);
                    for(int j=-1;j<=1;j++)
                    {
                        Block(wall,"Casement",timber,U(x+j*.703f,2.06f,depth-.195f),U(.073f,1.86f,.095f),.008f);
                        Block(wall,"Crosspiece",timber,U(x,2.06f+j*.908f,depth-.195f),U(1.49f,.065f,.1f),.007f);
                    }
                    Window(wall,x,depth,side);
                }
                Batch(wall);
            }
            var roof=NearWalls.transform;
            for(int k=-1;k<=1;k+=2)
            {
                Block(roof,"Roof boards",timber,U(k*2.5f,4.79f,0),U(5.47f,.17f,8.28f),.01f,.42f).localEulerAngles=U(0,0,-k*18);
                for(int j=-2;j<=2;j++)
                {
                    float z=1.79f*j;
                    Beam(roof,U(k*4.8f,3.83f,z),U(0,5.43f,z),.22f,.27f,chestnut);
                    Beam(roof,U(k*4.73f,2.9f,z),U(k*3.73f,3.77f,z),.171f,.191f,chestnut);
                }
            }
            for(int j=-2;j<=2;j++)
            {
                float z=1.79f*j;
                Block(roof,"Truss",chestnut,U(0,3.8f,z),U(9.82f,.24f,.24f),.024f,.61f);
                Block(roof,"King post",timber,U(0,4.59f,z),U(.24f,1.5f,.24f),.019f);
                if(Mathf.Abs(j)==2)Block(roof,"Gable",mortar,U(0,4.62f,j*2),U(9.95f,1.56f,.27f),.01f,.42f);
            }
            for(int i=-3;i<=3;i++)
                Block(roof,"Split oak door",chestnut,U(i*.227f,1.19f,-3.67f),U(.224f,2.36f,.147f));
            foreach(int side in new[]{-1,1})
            {
                Block(roof,"Doorpost",timber,U(.903f*side,1.195f,-3.64f),U(.20f,2.45f,.27f));
                foreach(float h in new[]{.36f,1.98f})Block(roof,"Strap",forgeIron,U(.413f*side,h,-3.565f),U(.674f,.108f,.061f));
            }
            Block(roof,"Entry lintel",chestnut,U(0,2.49f,-3.61f),U(2.1f,.224f,.28f));
            Link(roof,bronze,U(.53f,1.10f,-3.532f),.093f,.017f);
            Block(roof,"Door plate",forgeIron,U(.53f,1.173f,-3.574f),U(.147f,.144f,.052f));
            Batch(roof);
        }
    }
}
