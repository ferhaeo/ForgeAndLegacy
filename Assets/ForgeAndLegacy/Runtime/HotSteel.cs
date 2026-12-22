using UnityEngine;
using System.Collections.Generic;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        const float AnvilTop=1.294f;
        Mesh blankMesh;
        Vector3[] blankMeshPositions;
        Material temper;
        Light hotLight;
        Transform jaws;
        float lastShape=-1;
        static readonly float[] shoulder={.01f,.07f,.12f,.171f,.221f,.27f,.301f,.355f,.406f,.49f,.57f,.72f,.803f,.873f,.932f,.973f,1f};
        public float Drawn {get;private set;}
        public static Vector3 FacePoint(int priorHits)
        {
            float u=Mathf.Clamp01(priorHits/5f);
            return new Vector3(-.68f+.098f*Mathf.Sin(priorHits*2.3f),AnvilTop+.109f-u*.079f,.22f);
        }
        void MakeBlank()
        {
            blankMesh=new Mesh{name="Drawn iron"};
            blankMesh.MarkDynamic();generated.Add(blankMesh);
            int n=shoulder.Length;
            blankMeshPositions=new Vector3[9*n];
            var indices=new List<int>();var uv=new Vector2[blankMeshPositions.Length];
            for(int i=0;i<n;i++)for(int j=0;j<=8;j++)
            {
                int k=i*9+j;
                uv[k]=new Vector2(shoulder[i],j/8f);
                if(i>0 && j>0)indices.AddRange(new[]{k-10,k-9,k,k-10,k,k-1});
            }
            for(int j=1;j<7;j++)
            {
                int end=(n-1)*9;
                indices.AddRange(new[]{0,j+1,j,end,end+j,end+j+1});
            }
            blankMesh.vertices=blankMeshPositions;blankMesh.uv=uv;blankMesh.triangles=indices.ToArray();
            ShapeMetal(0);
            temper=Custom("IronHeat");
            Billet=Shape(parent,"Work in progress",blankMesh,temper,U(-.68f,AnvilTop,.22f)).gameObject;
            hotLight=Glow(U(-.68f,1.526f,.194f),new Color(1,.27f,.032f),1.36f,0);
            jaws=Group("Holding jaws",Vector3.zero);
            for(int side=-1;side<2;side+=2)
            {
                Rod(jaws,U(side*.031f,0,0),U(0,0,.65f),.011f,black);
                Rod(jaws,U(0,0,.65f),U(side*.045f,0,.84f),.013f,forgeIron);
                Block(jaws,"Ashy jaw",forgeIron,U(side*.041f,0,.926f),U(.023f,.025f,.16f),.004f);
            }
            Band(jaws,bronze,U(0,0,.65f),.044f,.024f,.022f);
            Batch(jaws);
        }
        static readonly Vector2[] profile={
            new Vector2(1,0),new Vector2(.835f,.8f),new Vector2(0,1),new Vector2(-.835f,.8f),
            new Vector2(-1,0),new Vector2(-.815f,-.85f),new Vector2(0,-1),new Vector2(.815f,-.85f),new Vector2(1,0)};
        void ShapeMetal(float amount)
        {
            if(Mathf.Abs(amount-lastShape)<.0001f)return;
            lastShape=amount;
            for(int i=0;i<shoulder.Length;i++)
            {
                float f=shoulder[i];
                float width=f<.28f?.024f:f<.32f?.035f:.071f*(1-Mathf.Pow(Mathf.InverseLerp(.66f,1,f),1.75f));
                width=Mathf.Lerp(.091f,Mathf.Max(.002f,width),amount);
                float height=Mathf.Lerp(.055f,.015f,amount);
                float thickness=height*(1-amount*Mathf.Max(0,(f-.75f)*3.1f));
                for(int j=0;j<=8;j++)
                {
                    var p=profile[j];
                    float flare=1+.018f*Mathf.Sin(i*13.19f+j%8*4.13f);
                    float y=p.y*Mathf.Lerp(1,.27f,amount*Mathf.Abs(p.x));
                    blankMeshPositions[i*9+j]=U((f-.5f)*Mathf.Lerp(.389f,.624f,amount),height+y*thickness*flare,p.x*width*flare);
                }
            }
            blankMesh.vertices=blankMeshPositions;
            blankMesh.RecalculateNormals();blankMesh.RecalculateTangents();blankMesh.RecalculateBounds();
        }
        public void Forging(Workshop w,float swing)
        {
            var job=w.Journey;
            bool present=!w.Outside && (job.stage==Stage.Anvil || (job.stage==Stage.Shaped && swing>0));
            Billet.SetActive(present);
            jaws.gameObject.SetActive(false);
            hotLight.enabled=present;
            if(!present){Drawn=0;return;}
            float change=swing>0?Mathf.SmoothStep(0,1,Mathf.InverseLerp(.145f,.054f,swing)):1;
            Drawn=Mathf.Clamp01((job.strikes-(1-change))/5f);
            ShapeMetal(Drawn);
            float flash=Mathf.Exp(-Mathf.Max(0,Time.time-startImpact)*12);
            float heat=job.heat;
            hotLight.intensity=.27f*heat+.96f*flash;
            temper.SetFloat("_Heat",heat*(.977f+.023f*Mathf.Sin(Time.time*5)));
            temper.SetFloat("_Blow",flash);
        }
        void HoldMetal(Workshop w,float amount)
        {
            if(!Billet.activeSelf || w.Isometric || w.Intro)return;
            var end=Billet.transform.position+U(-.19f-.08f*Drawn,.05f-.035f*Drawn,0);
            var target=left.parent.InverseTransformPoint(end);
            if(target.z<.44f || target.z>1.76f || Mathf.Abs(target.x)>.92f)return;
            var grip=U(-.20f-.014f*amount,-.174f-.01f*amount,.427f);
            left.localPosition=grip+U(.003f*Mathf.Cos(Time.time*1.87f),0,.005f*Mathf.Sin(Time.time*2));
            left.localRotation=Quaternion.Euler(-11,5,-35);
            lGrip.SetBlendShapeWeight(0,97);
            var origin=left.TransformPoint(U(.028f,.001f,.079f));
            Vector3 arm=end-origin;
            jaws.gameObject.SetActive(true);
            jaws.SetPositionAndRotation(origin-arm*.145f,Quaternion.LookRotation(arm,Vector3.up));
            jaws.localScale=U(1,1,arm.magnitude*1.21f);
        }
    }
}
