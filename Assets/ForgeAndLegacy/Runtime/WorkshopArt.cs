using UnityEngine;
using System.Collections.Generic;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        readonly Transform parent;
        readonly Dictionary<string,Material> paints = new Dictionary<string,Material>();
        public GameObject NearWalls {get;}
        const string oak="834729", dark="45291E", iron="29303B", steel="75808C", brass="C58B43", stone="625955";
        public WorkshopArt(Transform root)
        {
            parent=root;
            NearWalls=new GameObject("Cutaway");
            NearWalls.transform.SetParent(root);
        }
        Transform Part(string name,float x,float y,float z,float a,float b,float c,string hex,
            bool solid=false,Transform group=null,PrimitiveType shape=PrimitiveType.Cube)
        {
            var o=GameObject.CreatePrimitive(shape);
            o.name=name;
            o.transform.SetParent(group ? group : parent,false);
            o.transform.localPosition=new Vector3(x,y,z);
            o.transform.localScale=new Vector3(a,shape==PrimitiveType.Cylinder?b/2:b,c);
            if(!solid) o.GetComponent<Collider>().enabled=false;
            if(!paints.TryGetValue(hex,out var mat))
            {
                bool glow=hex.StartsWith("*");
                mat=new Material(Shader.Find(glow?"Universal Render Pipeline/Unlit":"Universal Render Pipeline/Lit"));
                ColorUtility.TryParseHtmlString("#"+hex.TrimStart('*'),out var col);
                mat.color=glow ? col*(name=="Window"?2.8f:1.4f) : col;
                if(!glow) mat.SetFloat("_Smoothness",hex==steel?.54f:.13f);
                paints.Add(hex,mat);
            }
            o.GetComponent<Renderer>().sharedMaterial=mat;
            Dress(o.transform,name,a,b,c,hex);return o.transform;
        }
        void Lamp(float x,float y,float z,Color col,float power)
        {
            var l=new GameObject("Glow").AddComponent<Light>();
            l.transform.SetParent(parent);
            l.transform.position=new Vector3(x,y,z);
            l.type=LightType.Point; l.range=6; l.color=col; l.intensity=power;
        }
        public void Flicker(float time) => AnimateFire(time);
        public GameObject Ore(Vector3 position)
        {
            var rock = new GameObject("Demir cevheri");
            var t = rock.transform;
            t.SetParent(parent, false);
            t.position = position;
            Prop("Rock",t,new Vector3(0,.155f,0),.46f);
            for(int i=0;i<3;i++)
                Part("Hematite",-.1f+i*.091f,.235f,.04f-i*.056f,.065f,.085f,.069f,
                    i==1?"DB8250":"B75432",false,t).localRotation = Quaternion.Euler(14,40,22-i*24);
            return rock;
        }
        GameObject melt, output;
        public void ShowHeat(HeatState state)
        {
            if(state==HeatState.Smelting) Blow();
            melt.SetActive(state == HeatState.Smelting);
            output.SetActive(state == HeatState.Ready);
        }

        public GameObject Ingot(Vector3 position, bool hot)
        {
            var item = new GameObject("Demir külçesi");
            var t = item.transform;
            t.SetParent(parent,false);
            t.position = position;
            var billet=Form(t,edge,Vector3.zero,new[]{
                R(0,0,0),R(.006f,.24f,.104f),R(.026f,.252f,.115f),
                R(.115f,.232f,.10f),R(.14f,.216f,.09f),R(.141f,0,0)},32,.21f);
            if(hot)
            {
                var glow=Surface("Steel","F98733",.3f);
                glow.SetColor("_EmissionColor",new Color(3.93f,.76f,.056f));
                billet.GetComponent<Renderer>().sharedMaterial=glow;
            }
            Part("Stamp",0,.142f,0,.062f,.006f,.062f,iron,false,t).localRotation=Quaternion.Euler(0,45,0);
            return item;
        }
        public void Build()
        {
            Shell();
            Forge();
            Part("Stump",-.68f,.36f,.22f,1,.72f,1,oak,true,null,PrimitiveType.Cylinder);
            foreach(float y in new[]{.12f,.62f}) Part("Band",-.68f,y,.22f,1.02f,.09f,1.02f,iron,false,null,PrimitiveType.Cylinder);
            Part("Forging collider",-.68f,1,.22f,1.1f,.57f,.43f,iron,true).GetComponent<Renderer>().enabled=false;
            foreach(int side in new[]{-1,1})
            {
                for(int j=0;j<2;j++)
                {
                    float bx=side*(2.35f+j*1.15f);
                    var obstacle=Group("Cask collider",U(bx,.565f,-2.96f)).gameObject.AddComponent<CapsuleCollider>();
                    obstacle.radius=.49f;obstacle.height=1.13f;
                    float scale=j==0?1.17f:1.04f;
                    Prop(j==0?"Keg":"Cask",parent,U(bx,.459f*scale,-2.96f),scale,U(0,j*23+side*55,0));
                }
            }
        }
        public void Dispose()
        {
            DisposeLand();
            // Imported textures belong to the theme and can be reused by the next scene.
            for(int i=0;i<insignia.Length;i++)
                if(generatedInsignia[i] && insignia[i])Object.Destroy(insignia[i]);
            foreach(var avatar in avatars)Object.Destroy(avatar);
            if(grading)Object.Destroy(grading);
            foreach(var mesh in generated)Object.Destroy(mesh);
            foreach(var mat in paints.Values)Object.Destroy(mat);
        }
    }
}
