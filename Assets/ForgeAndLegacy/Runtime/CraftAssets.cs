using UnityEngine;
using System.IO;
using System.Collections.Generic;
using UnityEngine.Rendering;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        readonly Dictionary<string,Mesh> assets = new();
        readonly List<Mesh> generated = new();
        static Color Tint(string s) { ColorUtility.TryParseHtmlString("#"+s,out var c);return c; }
        Material Surface(string tex,string color="FFFFFF",float shine=.22f,float metal=0,float tiles=1)
        {
            var key=tex+":"+color+":"+shine+":"+metal+":"+tiles;
            if(paints.TryGetValue(key,out var mat))return mat;
            mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.name=key;
            mat.color=Tint(color);
            mat.SetFloat("_Smoothness",shine);mat.SetFloat("_Metallic",Mathf.Clamp01(metal));
            if(tex!="")
            {
                mat.mainTexture=Resources.Load<Texture2D>("Cadia/"+tex+(tex.Length>1 && tex[0]=='P' && char.IsDigit(tex[1])?"":"Map"));
                mat.mainTextureScale=Vector2.one*tiles;
                var normal=Resources.Load<Texture2D>("Cadia/"+tex+"Normal");
                if(normal)
                {
                    mat.SetTexture("_BumpMap",normal);mat.EnableKeyword("_NORMALMAP");
                    mat.SetFloat("_BumpScale",.85f);
                }
            }
            if(tex=="Bush0" || tex=="Foliage0" || tex.StartsWith("Fern")||tex.StartsWith("Hair",System.StringComparison.Ordinal)||tex=="Brows")
            {
                mat.EnableKeyword("_ALPHATEST_ON");mat.SetFloat("_AlphaClip",1);
                mat.SetFloat("_Cutoff",.33f);mat.renderQueue=2450;
            }
            mat.SetFloat("_Cull",0);
            if(tex.Length>0 && tex!="Hair" && tex!="Brows" && tex!="Eyes")
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetTexture("_EmissionMap",mat.mainTexture);
                mat.SetColor("_EmissionColor",mat.color.linear*(tex=="Skin"?.215f:tex=="P7"?.38f:tex=="P11"?.42f:.105f));
            }
            paints.Add(key,mat);return mat;
        }
        Mesh Read(string id)
        {
            if(assets.TryGetValue(id,out var cached))return cached;
            using var input=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Cadia/"+id).bytes));
            int count=input.ReadInt32(), size=input.ReadInt32(), morph=input.ReadInt32();
            var pos=new Vector3[count];var uv=new Vector2[count];var tri=new int[size];
            Vector3 Point()=>new(input.ReadSingle(),input.ReadSingle(),input.ReadSingle());
            for(int i=0;i<count;i++){pos[i]=Point();uv[i]=new Vector2(input.ReadSingle(),input.ReadSingle());}
            for(int i=0;i<size;i++)tri[i]=input.ReadInt32();
            if(id=="Mallet0")
                for(int i=0;i<count;i++)
                {
                    float shrink=Mathf.Lerp(.71f,1,Mathf.SmoothStep(0,1,Mathf.InverseLerp(.28f,.41f,pos[i].y)));
                    pos[i].x*=shrink; pos[i].z*=shrink;
                }
            var mesh=new Mesh{name=id,indexFormat=IndexFormat.UInt32,vertices=pos,uv=uv,triangles=tri};
            mesh.RecalculateNormals();
            if(!id.StartsWith("PlaneTree",System.StringComparison.Ordinal))mesh.RecalculateTangents();
            if(morph>0)
            {
                var baseNormals=mesh.normals;
                var points=new Vector3[morph][];
                var deltaNormals=new Vector3[morph][];
                for(int pose=0;pose<morph;pose++)
                {
                    var end=new Vector3[count];
                    for(int i=0;i<count;i++)end[i]=Point();
                    mesh.vertices=end;mesh.RecalculateNormals();
                    var dn=mesh.normals;
                    for(int i=0;i<count;i++){dn[i]-=baseNormals[i];end[i]-=pos[i];}
                    points[pose]=end;deltaNormals[pose]=dn;
                }
                mesh.vertices=pos;mesh.normals=baseNormals;mesh.RecalculateBounds();
                var expressions=new[]{"Blink","Talk","Smile"};
                for(int pose=0;pose<morph;pose++)
                    mesh.AddBlendShapeFrame(morph==1?"Grip":expressions[pose],100,points[pose],deltaNormals[pose],null);
                var bounds=mesh.bounds;bounds.Expand(.16f);mesh.bounds=bounds;
            }
            assets[id]=mesh;generated.Add(mesh);return mesh;
        }
        Transform Shape(Transform holder,string id,Mesh mesh,Material mat,Vector3 point)
        {
            var t=Group(id,point,holder);
            if(mesh.blendShapeCount>0)
            {
                var r=t.gameObject.AddComponent<SkinnedMeshRenderer>();r.sharedMesh=mesh;r.sharedMaterial=mat;
                r.updateWhenOffscreen=true;
            }
            else
            {
                t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
            }
            return t;
        }
        // Branches and bark are also two-sided. All three parts use the
        // bounded diffuse pass, which doesn't need a tangent frame.
        Material StreetTreeSurface(string asset,bool foliage)
        {
            string key=asset+" canopy";
            if(paints.TryGetValue(key,out var cached))return cached;
            var mat=new Material(Resources.Load<Shader>("Cadia/Canopy")){name=key};
            mat.SetFloat("_StreetTree",1f);
            mat.SetTexture(foliage?"_Leaves":"_Bark",Resources.Load<Texture2D>("Cadia/"+asset+"Map"));
            var mesh=Read(asset);
            // Alpha selects leaf cutout + wind. Wood stays fixed, including in shadow passes.
            var colors=new Color32[mesh.vertexCount];
            var tint=foliage?new Color32(217,231,189,44):new Color32(238,224,205,0);
            System.Array.Fill(colors,tint);
            mesh.colors32=colors;
            paints.Add(key,mat);
            return mat;
        }
        Transform Prop(string id,Transform holder,Vector3 point,float scale,Vector3 rotation=default,int count=1)
        {
            var t=Group(id,point,holder);
            for(int i=0;i<count;i++)
            {
                string asset=id+(id=="Knife"?1:i);
                // Keep the same surface and silhouette at a scale-appropriate cost.
                string geometry=id=="Rock"?(scale<.6f?"RockChip":scale<3?"RockOre":"RockCrag"):asset;
                var finish=id switch
                {
                    "PlaneTree"=>StreetTreeSurface(asset,i==1),
                    "Pitcher"=>Surface(asset,"CF9258",.39f,.45f),
                    "Jug"=>Surface(asset,"BE7548",.28f),
                    "Vase"=>Surface(asset,"806146",.27f),
                    "Mace" or "Dagger"=>Surface(asset,"FDE0C3",.46f,.37f),
                    "Knife"=>Surface(asset,"FFFFFF",.53f,.55f),
                    _=>Surface(asset,"FFFFFF",.24f,.09f)
                };
                Shape(t,asset,Read(geometry),finish,Vector3.zero);
            }
            t.localScale=Vector3.one*scale;t.localEulerAngles=rotation;
            return t;
        }

        // Each cross section is height, X radius, depth radius, optional offset in X and Z.
        Transform Form(Transform t,Material paint,Vector3 anchor,float[][] rings,int count=24,float power=1,float folds=0)
        {
            int cols=count+1;
            var pts=new Vector3[cols*rings.Length];var uv=new Vector2[pts.Length];
            var idx=new List<int>();
            float Pow(float a)=>Mathf.Abs(a)<.00001f?0:Mathf.Sign(a)*Mathf.Pow(Mathf.Abs(a),power);
            float length=Mathf.Max(.0001f,rings[^1][0]-rings[0][0]);
            for(int y=0;y<rings.Length;y++)
            for(int x=0;x<=count;x++)
            {
                float f=x/(float)count, a=f*2*Mathf.PI;
                var r=rings[y];int j=y*cols+x;
                float amp=1+folds*(Mathf.Sin(a*9+r[0]*4)+.4f*Mathf.Sin(17*a-r[0]*8));
                pts[j]=new Vector3(Pow(Mathf.Sin(a))*r[1]*amp+(r.Length>3?r[3]:0),r[0],Pow(Mathf.Cos(a))*r[2]*amp+(r.Length>4?r[4]:0));
                uv[j]=new Vector2(f,(r[0]-rings[0][0])/length);
                if(y>0&&x>0) idx.AddRange(new[]{j-cols-1,j-cols,j,j-cols-1,j,j-1});
            }
            // Project each bevel onto its dominant plane. Top and side faces have
            // separate vertices so a flat iron surface does not inherit radial UVs.
            if(power<.5f)
            {
                var flat=new Vector3[idx.Count];
                uv=new Vector2[idx.Count];
                for(int i=0;i<idx.Count;i+=3)
                {
                    var a=pts[idx[i]];
                    var normal=Vector3.Cross(pts[idx[i+1]]-a,pts[idx[i+2]]-a).normalized;
                    bool top=Mathf.Abs(normal.y)>.65f;
                    bool side=Mathf.Abs(normal.x)>Mathf.Abs(normal.z);
                    for(int k=i;k<i+3;k++)
                    {
                        var q=flat[k]=pts[idx[k]];
                        uv[k]=top ? new Vector2(q.x,q.z) : new Vector2(side?q.z:q.x,q.y);
                        idx[k]=k;
                    }
                }
                pts=flat;
            }
            var mesh=new Mesh{name="Forged",vertices=pts,uv=uv,triangles=idx.ToArray()};
            mesh.RecalculateNormals();mesh.RecalculateTangents();generated.Add(mesh);
            return Shape(t,"Form",mesh,paint,anchor);
        }
        static float[] R(float y,float a,float b,float x=0,float z=0)=>new[]{y,a,b,x,z};
        Transform Band(Transform t,Material paint,Vector3 p,float h,float a,float b,float square=1)
        {
            float k=Mathf.Min(h*.2f,.004f);
            return Form(t,paint,p,new[]{R(-h*.5f,0,0),R(-h*.5f,a*.97f,b*.97f),R(k-h*.5f,a,b),R(h*.5f-k,a,b),R(h*.5f,a*.97f,b*.97f),R(h*.5f,0,0)},24,square);
        }
        Material hide=>Surface("P4","BB9D87",.32f);
        Material gold=>Surface("P8","FFBE69",.56f,.56f);
        Material black=>Surface("Steel","726C69",.38f,.54f);
        Material edge=>Surface("Steel","B1ADAA",.49f,.61f);
        Material skin=>Surface("Skin","F4D5BE",.12f);
        void Texture(Transform t,int id,string color="FFFFFF",float repeat=1,float shine=.18f,float metal=0)
        {
            t.GetComponent<Renderer>().sharedMaterial=Surface("P"+id,color,shine,metal,repeat);
        }
        void Dress(Transform t,string name,float a,float b,float c,string hex)
        {
            if(hex.StartsWith("*"))return;
            switch(name)
            {
                case "Bench":case "Leg":case "Shelf":Texture(t,14,"BD946B",1.2f);break;
                case "Plaster":Texture(t,0,"B5AEAA",2);break;
                case "Brick":case "Hearth":case "Chimney":Texture(t,1,"958B7D",name=="Brick"?.6f:1);break;
                case "Plank":Texture(t,3,"B8A595",.72f);break;
                case "Ceiling":Texture(t,3,"715B50",2);break;
                case "Rug":Texture(t,7,"712A22",3);break;
                case "Hood":case "Fireback":case "Casting bench":case "Band":case "Hoop":
                case "Hinge":case "Hammer":case "Hub":case "Tub":case "Mould":t.GetComponent<Renderer>().sharedMaterial=black;break;
                case "Stump": Texture(t,9);break;
                case "Ingot":case "Stamp":case "Base":case "Face":case "Trim":case "Hematite":case "Rivet":
                    t.GetComponent<Renderer>().sharedMaterial=hex==brass?gold:edge;break;
                case "Wheel":Texture(t,8,"908D84");break;
                case "Meadow":Texture(t,11,"FFFFFF",11);break;
                case "Trail":case "Uphill":Texture(t,12,"FDE8BE",2);break;
                case "Roof":Texture(t,13);break;
                case "Crags":case "Bank":case "Hills":case "Rock":case "Stone":case "Ridge":
                    Texture(t,8,hex,Mathf.Max(1,a/2));break;
                case "Cottage":Texture(t,0);break;
                case "Barrel": Texture(t,3,"C6A892");break;
                default: if(hex==oak || hex==dark || name=="Bench" || name=="Post")
                    Texture(t,14,hex==dark?"806956":"CCA77D",Mathf.Max(.55f,Mathf.Max(a,b,c)/3));break;
            }
        }
    }
}
