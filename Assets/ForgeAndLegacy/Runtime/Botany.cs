using UnityEngine;
using System.Collections.Generic;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        readonly List<Texture2D> fronds=new();
        // Greyscale branch masks. Values encode light caught by individual leaves.
        // Generate only once per species. Position, shape and colour vary in the mesh.
        sealed class Frond
        {
            const int N=256;
            readonly Color32[] pixels=new Color32[N*N];
            readonly System.Random random=new(734);
            float R(float a,float b)=>Mathf.Lerp(a,b,(float)random.NextDouble());
            void Stroke(Vector2 a,Vector2 b,float width,float brightness)
            {
                int steps=1+Mathf.CeilToInt((a-b).magnitude*1.35f);
                var color=new Color(brightness,brightness,brightness,1f);
                Color32 c=color;
                for(int step=0;step<=steps;step++)
                {
                    float t=step/(float)steps;
                    Vector2 p=Vector2.Lerp(a,b,t);
                    float r=width*(.98f-.69f*t);
                    int m=(int)r;
                    for(int z=-m;z<=m;z++)for(int x=-m;x<=m;x++)
                    {
                        int u=(int)p.x+x,v=(int)p.y+z;
                        if(u<=1||u>=N-2||v<0||v>=N-2||x*x+z*z>r*r)continue;
                        pixels[u+v*N]=c;
                    }
                }
            }
            void Cluster(Vector2 origin,Vector2 direction,bool broad)
            {
                var end=origin+direction;
                Stroke(origin,end,1.9f,.53f);
                var side=new Vector2(direction.y,-direction.x).normalized;
                for(int k=0;k<(broad?11:20);k++)
                {
                    float s=k%2==0?1:-1;
                    var v=origin+direction*R(.03f,1.01f);
                    var tip=v+(direction.normalized*R(.3f,1)+side*R(.51f,1)*s)*R(4,13);
                    Stroke(v,tip,broad?R(1.8f,4.1f):R(.69f,1.43f),R(.48f,1));
                }
            }
            public Texture2D Make(int kind)
            {
                // A vertical spray for either a fir bough, broadleaf cluster, meadow or grain.
                if(kind<2)
                {
                    Stroke(new(128,0),new(128,238),4.6f,.47f);
                    for(int i=0;i<23;i++)
                    {
                        int sign=i%2==0?1:-1;
                        float t=i/23f;
                        var root=new Vector2(128,t*213+R(4,12));
                        var step=new Vector2(sign*(1-t*.71f)*R(64,105),(1-t*.59f)*R(40,82));
                        Stroke(root,root+step,2.4f,.53f);
                        for(int j=0;j<6;j++)
                        {
                            var q=root+step*(j*.151f);
                            Cluster(q,new Vector2(sign*R(10,34),R(-9,39))*(1-t*.35f),kind==1);
                        }
                    }
                    Cluster(new(128,215),new(0,29),kind==1);
                }
                else
                {
                    bool grain=kind==3;
                    for(int j=0;j<(grain?90:84);j++)
                    {
                        var root=new Vector2(R(24,232),0);
                        float height=grain?R(157,223):R(41,220);
                        float lean=R(-1,1)*(grain?19:64);
                        var mid=root+new Vector2(lean*.14f,height*.56f);
                        var top=root+new Vector2(lean,height);
                        float b=R(.53f,1);
                        Stroke(root,mid,grain?1.82f:3.92f,b*.73f);
                        Stroke(mid,top,grain?1.58f:2.62f,b);
                        if(grain)Stroke(top,top+new Vector2(lean*.3f,24),R(2.3f,3.9f),R(.76f,1));
                    }
                }
                var tex=new Texture2D(N,N,TextureFormat.RGBA32,true,true){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
                tex.SetPixels32(pixels);
                tex.Apply(true,true);
                return tex;
            }
        }
        Material Plant(int kind)
        {
            var leaf=new Frond().Make(kind);
            fronds.Add(leaf);
            var mat=new Material(Resources.Load<Shader>("Cadia/Canopy")){enableInstancing=true};
            mat.SetTexture("_Leaves",leaf);
            mat.SetTexture("_Bark",Resources.Load<Texture2D>("Cadia/P9"));
            paints.Add("Wild"+kind,mat);
            return mat;
        }
        sealed class Crown
        {
            readonly List<Vector3> p=new(),normals=new();
            readonly List<Vector2> uv=new();
            readonly List<Color32> shade=new();
            readonly List<int> indices=new();
            public void Spray(Vector3 a,Vector3 b,Vector3 width,Vector3 n,Color color,float ratio=1,float height=1)
            {
                int k=p.Count;
                p.Add(a-width);p.Add(a+width);p.Add(b+width);p.Add(b-width);
                uv.Add(new(0,0));uv.Add(new(ratio,0));uv.Add(new(ratio,height));uv.Add(new(0,height));
                var bottom=color*.64f;bottom.a=color.a;
                shade.Add(bottom);shade.Add(bottom);shade.Add(color);shade.Add(color);
                n.Normalize();
                for(int i=0;i<4;i++)normals.Add(n);
                indices.Add(k);indices.Add(k+1);indices.Add(k+2);
                indices.Add(k);indices.Add(k+2);indices.Add(k+3);
            }
            public void Branch(Vector3 a,Vector3 b,float r,float tip,int sides)
            {
                var rot=Quaternion.FromToRotation(Vector3.up,b-a);
                var c=new Color(.68f,.64f,.58f,0);
                Vector3 Axis(int i)
                {
                    float angle=i*Mathf.PI*2/sides;
                    return rot*new Vector3(Mathf.Sin(angle),0,Mathf.Cos(angle));
                }
                for(int i=0;i<sides;i++)
                {
                    var u=Axis(i);var v=Axis(i+1);
                    var k=p.Count;
                    Spray(a,b,u,u+v,c,.35f,(a-b).magnitude*.53f);
                    p[k]=a+r*u;p[k+1]=a+r*v;p[k+2]=b+tip*v;p[k+3]=b+tip*u;
                }
            }
            public Mesh Mesh(string id)
            {
                var mesh=new Mesh{name=id};
                if(p.Count>65534)mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.SetVertices(p);mesh.SetColors(shade);mesh.SetUVs(0,uv);mesh.SetNormals(normals);mesh.SetTriangles(indices,0);
                var bounds=mesh.bounds;bounds.Expand(.42f);mesh.bounds=bounds;
                return mesh;
            }
        }
        Mesh Tree(bool broad,bool sparse,int variant)
        {
            var m=new Crown();
            float h=broad?9:15;
            m.Branch(U(0,-1.55f,0),U(.02f,h*.97f,.05f),broad?.43f:.31f,.042f,sparse?4:9);
            int count=broad?(sparse?15:32):(sparse?25:78);
            var green=Tint(broad?(variant==0?"6A8434":"879844"):(variant==0?"516F43":"678341")).linear;
            for(int i=0;i<count;i++)
            {
                float t=i/(float)count;
                float a=i*2.39996f+PickRange(-.17f,.17f);
                Vector3 u=U(Mathf.Cos(a),0,Mathf.Sin(a)),v=U(-u.z,0,u.x);
                float r=broad?Mathf.Sqrt(1-t*t)*PickRange(2.87f,4.3f):Mathf.Pow(1-t,.72f)*PickRange(2.36f,3.62f)+.25f;
                Vector3 branch=U(0,h*(broad?.25f+.66f*t:.16f+.83f*t),0);
                var b=branch+u*r+Vector3.up*(broad?PickRange(1.85f,3.07f):PickRange(-1,.4f)+t*.43f);
                if(!sparse || broad)m.Branch(branch,b,broad?.134f:.046f,broad?.041f:.009f,sparse?3:4);
                Color c=green*PickRange(.73f,1.35f)*(.69f+.52f*t);
                c.a=1;
                if(broad)
                {
                    for(int j=0;j<(sparse?2:7);j++)
                    {
                        var start=Vector3.Lerp(branch,b,PickRange(.62f,1.16f));
                        float w=sparse?2.4f:PickRange(1.1f,1.7f);
                        var dir=u*Mathf.Cos(j*1.14f)+v*Mathf.Sin(j*1.14f);
                        var axis=Vector3.Cross(dir,Vector3.up);
                        m.Spray(start-Vector3.up*w*.71f,start+Vector3.up*w*.99f+dir*w*.46f,axis*w,u+Vector3.up*PickRange(.27f,1.5f),c);
                    }
                }
                else
                {
                    float w=(sparse?1.02f:.57f)*r+.08f;
                    m.Spray(branch,b+u*.29f,v*w,u+Vector3.up,c);
                    m.Spray(branch,b+u*.27f,(v*.28f+Vector3.up)*w*.75f,u+Vector3.up*.31f,c);
                    if(!sparse)for(int j=-1;j<=1;j+=2)
                    {
                        var mid=Vector3.Lerp(branch,b,.46f);
                        m.Spray(mid,b+v*w*.68f*j-Vector3.up*.49f,(v-u*j*.8f)*w*.44f,u+v*.4f*j,c);
                    }
                }
            }
            Mesh mesh=m.Mesh(broad?"Meşe":"Göknar");generated.Add(mesh);return mesh;
        }
    }
}
