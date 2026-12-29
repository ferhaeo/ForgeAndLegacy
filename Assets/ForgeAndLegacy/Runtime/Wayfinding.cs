using System.Collections.Generic;
using UnityEngine;

namespace ForgeAndLegacy
{
    // The graph is baked from the control points that grade the walking terrain.
    // Project onto an edge first, so a switchback need not be followed backwards.
    public sealed class Wayfinding
    {
        readonly List<Vector2> points=new();
        readonly List<(int a,int b,float length)> segments=new();
        readonly int[,] next;
        readonly float[,] distance;
        readonly int[] targets;
        public Wayfinding()
        {
            int Id(Vector2 p)
            {
                int i=points.IndexOf(p);
                if(i>=0)return i;
                points.Add(p);return points.Count-1;
            }
            var bytes=Resources.Load<TextAsset>("Cadia/Trails").bytes;
            using var reader=new System.IO.BinaryReader(new System.IO.MemoryStream(bytes));
            while(reader.BaseStream.Position<bytes.Length)
            {
                int a=Id(new(reader.ReadSingle(),reader.ReadSingle()));
                int b=Id(new(reader.ReadSingle(),reader.ReadSingle()));
                segments.Add((a,b,Vector2.Distance(points[a],points[b])));
            }
            int n=points.Count;
            distance=new float[n,n];next=new int[n,n];
            for(int i=0;i<n;i++)for(int j=0;j<n;j++)
            {
                distance[i,j]=i==j?0:float.PositiveInfinity;
                next[i,j]=j;
            }
            foreach(var edge in segments)distance[edge.a,edge.b]=distance[edge.b,edge.a]=edge.length;
            for(int k=0;k<n;k++)for(int i=0;i<n;i++)for(int j=0;j<n;j++)
            {
                float cost=distance[i,k]+distance[k,j];
                if(cost>=distance[i,j])continue;
                distance[i,j]=cost; next[i,j]=next[i,k];
            }
            targets=new int[Cadia.Places.Length];
            for(int i=0;i<targets.Length;i++)
            {
                var goal=Cadia.Places[i];
                if(i==1)goal.y-=6;
                targets[i]=points.IndexOf(goal);
                if(targets[i]<0 || float.IsInfinity(distance[0,targets[i]]))
                    throw new System.IO.InvalidDataException("Disconnected trail to "+Cadia.Names[i]);
            }
        }
        public float Trace(Vector2 from,int to,List<Vector2> route=null)
        {
            int target=targets[to];
            float best=float.MaxValue;
            int at=target;
            Vector2 turn=from;
            float nearest=float.MaxValue;
            foreach(var e in segments)
            {
                var a=points[e.a];var b=points[e.b];
                var v=b-a;
                var p=a+v*Mathf.Clamp01(Vector2.Dot(from-a,v)/v.sqrMagnitude);
                float gap=Vector2.Distance(p,from);
                if(gap>nearest+1.3f)continue;
                float da=Vector2.Distance(p,a)+distance[e.a,target];
                float db=Vector2.Distance(p,b)+distance[e.b,target];
                float length=gap+Mathf.Min(da,db);
                if(gap>=nearest-1.3f && length>=best)continue;
                nearest=gap;best=length;at=da<db?e.a:e.b;turn=p;
            }
            float direct=Vector2.Distance(from,points[target]);
            if(direct<14 || float.IsInfinity(best)){best=direct;at=target;turn=from;}
            if(route!=null)
            {
                route.Clear();route.Add(from);
                if((turn-from).sqrMagnitude>6.25f)route.Add(turn);
                for(int i=0;i<points.Count;i++)
                {
                    if((from-points[at]).sqrMagnitude>10 || at==target)route.Add(points[at]);
                    if(at==target)break;
                    at=next[at,target];
                }
            }
            return best;
        }
    }

    public sealed partial class WorkshopArt
    {
        // Paint an accurate survey from gameplay heights, paving and road masks.
        public Texture2D Survey()
        {
            const int n=512;
            var tex=new Texture2D(n,n,TextureFormat.RGBA32,true){name="Cadia survey",wrapMode=TextureWrapMode.Clamp};
            fronds.Add(tex);
            var data=new Color32[n*n];
            float Elev(int x,int z)
            {
                int j=(Mathf.Clamp(x,0,n-1)+(Grid+1)*Mathf.Clamp(z,0,n-1))*4;
                return (field[j]+256*field[j+1])/256f;
            }
            var birch=Tint("A49055");var pine=Tint("4F6144");var hill=Tint("99896B");
            var crag=Tint("EBDEC4");var river=Tint("2B5860");var shore=Tint("449395");
            var clay=Tint("E0B971");var pave=Tint("CBA168");
            var tile=Tint("915437");var wall=Tint("4D3827");var path=Tint("F0DFB7");var trail=Tint("FFD78C");
            for(int z=0;z<n;z++)for(int x=0;x<n;x++)
            {
                float a=(x+.5f)*1000/n-500,b=(z+.5f)*1000/n-500;
                float h=Elev(x,z),slope=Elev(x+1,z-1)-Elev(x-1,z+1);
                int j=MaskStart+8*(x+Grid*z);
                float stone=field[j+3]/255f;
                float grass=Mathf.PerlinNoise(x*.046f,z*.046f);
                var color=Color.Lerp(birch,pine,grass*.77f+(a< -95?.21f:0));
                if(Crops(a,b))color=clay;
                color=Color.Lerp(color,hill,stone);
                color=Color.Lerp(color,crag,Mathf.InverseLerp(66,171,h));
                if(h<6.18f)color=Color.Lerp(river,shore,h*.155f);
                if(h>6 && h%10<.6f)color*=.815f;
                float town=Mathf.Sqrt(a*a+b*b);
                if(town<94 || (a-346)*(a-346)+(b-337)*(b-337)<38*38)
                    color=town<78?tile:pave;
                if(Mathf.Abs(town-94)<2.4f)color=wall;
                color=Color.Lerp(color,path,field[j+2]/255f);
                color=Color.Lerp(color,trail,Mathf.SmoothStep(0,1,field[j+1]/255f));
                if(Cadia.Deck(a+Cadia.Origin,b))color=clay;
                float grain=Mathf.Repeat(Mathf.Sin(x*37.71f+z*12.07f)*790.1f,1);
                color*=Mathf.Clamp(.91f+slope*.056f+.1f*grain,.53f,1.28f);
                color.a=1;data[x+z*n]=color;
            }
            tex.SetPixels32(data);tex.Apply(true,true);return tex;
        }
    }
    public sealed partial class Workshop
    {
        readonly List<Vector2> tracing=new();
        Wayfinding graph;
        bool illustration;
        Texture2D survey;
        Vector2 Here=>Underground>=0?Cadia.Places[Gallery.Waypoint(Underground)]:new(Position.x-Cadia.Origin,Position.z);
        public float Road(int destination)
        {
            graph??=new Wayfinding();
            return graph.Trace(Here,destination,tracing);
        }
        void MapInset(float x,float y,float size)
        {
            var rect=new Rect(x,y,size,size);
            GUI.DrawTexture(rect,illustration?chart:survey,ScaleMode.ScaleToFit);
            if(!illustration)
            {
                if(AdminMap(rect))return;
                Vector2 Plot(Vector2 p)=>new(x+size*(.5f+p.x*.001f),y+size*(.5f-p.y*.001f));
                void Mark(Vector2 a,Vector2 b,float w,Color c)
                {
                    Vector2 d=b-a;
                    var old=GUI.matrix;
                    Pivot(Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg,a);
                    Panel(a.x,a.y-w*.5f,d.magnitude,w,c);
                    GUI.matrix=old;
                }
                for(int n=1;n<10;n++)
                {
                    var fine=new Color(.15f,.095f,.029f,.16f);
                    Panel(x+size*n/10,y,1,size,fine);Panel(x,y+size*n/10,size,1,fine);
                }
                float len=Road(selected);
                for(int w=0;w<2;w++)for(int i=1;i<tracing.Count;i++)
                    Mark(Plot(tracing[i-1]),Plot(tracing[i]),w==0?5:2.3f,w==0?ink:gold);
                for(int i=0;i<Cadia.Names.Length;i++)
                {
                    var a=Plot(Cadia.Places[i]);
                    bool known=(discovered&(1<<i))!=0;
                    var r=new Rect(a.x-14,a.y-14,28,28);
                    bool active=selected==i||r.Contains(Event.current.mousePosition);
                    Gem(a.x,a.y,active?26:21,ink);
                    Gem(a.x,a.y,active?22:17,active?gold:known?linen:muted);
                    Gem(a.x,a.y,active?18:14,known?new Color(.44f,.19f,.063f):ink);
                    Label(a.x-12,a.y-10,24,(i+1).ToString(),linen,13,Face.Hud,TextAnchor.MiddleCenter);
                    if(GUI.Button(r,GUIContent.none,GUIStyle.none))selected=i;
                }
                var cart=Plot(new Vector2(Wagon.x-Cadia.Origin,Wagon.z));
                if((cart-Plot(Here)).sqrMagnitude>18*18)
                {
                    Panel(cart.x-10,cart.y-10,20,20,ink);
                    Label(cart.x-10,cart.y-11,20,"A",sage,15,Face.Hud,TextAnchor.MiddleCenter);
                }
                Vector2 viewer=Plot(Here);
                var compass=GUI.matrix;
                Pivot(yaw,viewer);
                for(int i=0;i<=10;i++)
                {
                    Panel(viewer.x-i*.56f-1,viewer.y-10+i*1.23f,2+i*1.12f,2.6f,ink);
                }
                for(int i=0;i<=9;i++)
                    Panel(viewer.x-i*.49f,viewer.y-8+i*1.23f,i*.98f+1,1.44f,new Color(.33f,1,.99f));
                GUI.matrix=compass;
                Panel(x+12,y+11,39,43,ink);Label(x+12,y+16,39,"K",gold,21,Face.Hud,TextAnchor.MiddleCenter);
                Panel(x+11,y+size-54,230,42,ink);
                Label(x+23,y+size-48,207,"Yol    /    "+Mathf.RoundToInt(len)+" m",linen,18);
                Panel(x+size*.5f-1,y+size-32,size*.1f,2,linen);
                Label(x+size*.5f,y+size-55,size*.1f,"100 m",linen,14,Face.Hud,TextAnchor.MiddleCenter);
            }
            Panel(x+size-176,y+size-55,166,44,ink);
            if(Btn(x+size-172,y+size-52,158,illustration?"Yol haritası":"Kuşbakışı çizim"))illustration=!illustration;
        }
    }
}
