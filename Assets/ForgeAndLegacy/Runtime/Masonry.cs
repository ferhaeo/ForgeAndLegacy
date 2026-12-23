using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        // Build a small number of static meshes per district, with metre-based UVs.
        sealed class Faces
        {
            readonly List<Vector3> v=new();
            readonly List<Vector2> uv=new();
            readonly List<int> t=new();
            public void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float u=0,float h=0,float start=0)
            {
                int i=v.Count;
                if(u==0)u=Vector3.Distance(a,b);
                if(h==0)h=Vector3.Distance(a,d);
                v.Add(a);v.Add(b);v.Add(c);v.Add(d);
                uv.Add(new(start,0));uv.Add(new(start+u,0));uv.Add(new(start+u,h));uv.Add(new(start,h));
                t.Add(i);t.Add(i+1);t.Add(i+2);
                if(d!=c){t.Add(i);t.Add(i+2);t.Add(i+3);}
            }
            public Mesh Finish(string name,bool tangents=true)
            {
                var m=new Mesh{name=name,indexFormat=v.Count>65534?IndexFormat.UInt32:IndexFormat.UInt16};
                m.SetVertices(v);m.SetUVs(0,uv);m.SetTriangles(t,0);m.RecalculateNormals();
                if(tangents)m.RecalculateTangents();
                return m;
            }
        }
        sealed class Yard
        {
            public readonly WorkshopArt art;
            public readonly Transform land;
            readonly Dictionary<Material,Faces> groups=new();
            public Vector3 pos;
            public Quaternion rot=Quaternion.identity;
            public Yard(WorkshopArt a,Transform root){art=a;land=root;}
            public void At(float x,float y,float z,float degrees=0)
            {
                pos=new(x,y,z);rot=Quaternion.Euler(0,degrees,0);
            }
            public Vector3 P(Vector3 p)=>pos+rot*p;
            public Vector3 P(float x,float y,float z)=>P(new Vector3(x,y,z));
            public void Build(string label)
            {
                foreach(var pair in groups)
                {
                    var mesh=pair.Value.Finish(label);
                    art.generated.Add(mesh);
                    art.Shape(land,label,mesh,pair.Key,Vector3.zero);
                }
                groups.Clear();
            }
            Faces BatchOf(Material mat)
            {
                if(!groups.TryGetValue(mat,out var f))groups[mat]=f=new Faces();
                return f;
            }
            public void Q(Material m,Vector3 a,Vector3 b,Vector3 c,Vector3 d,float u=0,float h=0,float start=0)
                =>BatchOf(m).Face(P(a),P(b),P(c),P(d),u,h,start);
            public void Solid(float x,float y,float z,float w,float h,float d)
            {
                var o=art.Group("Footprint",P(x,y,z),land);
                o.localRotation=rot;
                o.gameObject.AddComponent<BoxCollider>().size=new(w,h,d);
            }
            public void Box(Material mat,float x,float y,float z,float w,float h,float d,bool body=false,float turn=0)
            {
                if(body)Solid(x,y,z,w,h,d);
                var q=rot*Quaternion.Euler(0,turn,0);
                Prism(mat,P(x,y,z),q*Vector3.right*w*.5f,q*Vector3.up*h*.5f,q*Vector3.forward*d*.5f);
            }
            void Prism(Material m,Vector3 o,Vector3 a,Vector3 b,Vector3 c)
            {
                var f=BatchOf(m);
                f.Face(o-a-b+c,o+a-b+c,o+a+b+c,o-a+b+c);
                f.Face(o+a-b-c,o-a-b-c,o-a+b-c,o+a+b-c);
                f.Face(o+a-b+c,o+a-b-c,o+a+b-c,o+a+b+c);
                f.Face(o-a-b-c,o-a-b+c,o-a+b+c,o-a+b-c);
                f.Face(o-a+b+c,o+a+b+c,o+a+b-c,o-a+b-c);
                f.Face(o-a-b-c,o+a-b-c,o+a-b+c,o-a-b+c);
            }
            public void Beam(Material m,Vector3 a,Vector3 b,float width,float depth=0)
            {
                var up=(b-a).normalized;
                var front=Mathf.Abs(up.z)>.99f?Vector3.right:Vector3.forward;
                var side=Vector3.Cross(up,front).normalized;
                Prism(m,P((a+b)*.5f),rot*side*(width*.5f),rot*(b-a)*.5f,rot*Vector3.Cross(side,up)*((depth>0?depth:width)*.5f));
            }
            public void Drum(Material m,float x,float y,float z,float r,float top,float h,int n=16,bool lid=true)
            {
                Vector3 o=new(x,y,z);
                var peak=o+Vector3.up*h;
                float u=2*Mathf.PI*r/n;
                for(int i=0;i<n;i++)
                {
                    float a=i*Mathf.PI*2/n,b=(i+1)*Mathf.PI*2/n;
                    var v=new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));
                    var w=new Vector3(Mathf.Sin(b),0,Mathf.Cos(b));
                    Q(m,o+r*v,o+r*w,peak+top*w,peak+top*v,u,h,i*u);
                    if(lid && top>0)Q(m,peak+top*v,peak+top*w,peak,peak);
                }
            }
            // Flat spandrels above an elliptical arch and a ring of dressed voussoirs.
            public void Arch(Material body,Material stone,float x,float y,float radius,float rise,float depth,float thick)
            {
                for(int i=0;i<18;i++)
                {
                    float a=i*Mathf.PI/18,b=(i+1)*Mathf.PI/18;
                    Vector3 V(float t,float k,float z)=>new(x+Mathf.Cos(t)*(radius+k),y+Mathf.Sin(t)*(rise+k),z);
                    float f=depth*.5f;
                    Q(body,V(a,0,-f),V(b,0,-f),V(b,0,f),V(a,0,f));
                    for(int s=-1;s<=1;s+=2)
                    {
                        var p=V(a,0,s*f);var q=V(b,0,s*f);
                        var h=y+rise+thick;
                        var left=new Vector3(p.x,h,p.z);var right=new Vector3(q.x,h,q.z);
                        float e=s*(f+.065f+(i%2)*.014f);
                        if(s==1){
                            Q(body,q,p,left,right);
                            Q(stone,V(b,0,e),V(a,0,e),V(a,thick,e),V(b,thick,e));
                        }else{
                            Q(body,p,q,right,left);
                            Q(stone,V(a,0,e),V(b,0,e),V(b,thick,e),V(a,thick,e));
                        }
                    }
                }
            }
        }
        Material ashlar,foundation,joist,board,ironBand,render,redTile,slate,burgundy,straw,teal,panes;
        void Palette()
        {
            ashlar=Surface("P1","FAF2DA",.16f,0,.37f);
            foundation=Surface("P0","CCB899",.16f,0,.56f);
            joist=Surface("P14","765741",.19f,0,.6f);
            board=Surface("P3","DAB386",.21f,0,.57f);
            ironBand=Surface("P5","534E49",.42f,.58f,.7f);
            render=Surface("P0","FFF1C9",.1f,0,.48f);
            redTile=Surface("P13","FF9A66",.18f,0,.38f);
            slate=Surface("P13","9299A6",.2f,0,.39f);
            burgundy=Surface("P7","AD3725",.14f,0,.6f);
            teal=Surface("P7","356C6B",.13f,0,.6f);
            straw=Surface("P7","FFE4B0",.14f,0,.6f);
            windows=Surface("","3B3530",.35f); windows.EnableKeyword("_EMISSION");
            panes=Surface("","2E3033",.6f,.26f);
        }
    }
}
