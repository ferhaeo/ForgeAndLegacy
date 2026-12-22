using UnityEngine;
using System.Collections.Generic;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        sealed class Limb
        {
            public Transform upper,lower,palm;
            public SkinnedMeshRenderer grip;
        }
        readonly Limb[] arms=new Limb[4];
        SkinnedMeshRenderer expression;
        Transform eyebrows;
        float spokeAt=-20,greetedAt=-25;
        bool paid, nearby;
        public void Respond(bool sale)
        {
            spokeAt=Time.time;
            paid=sale;
        }
        void Clothes(Transform chest,Transform neck)
        {
            var wool=Surface("P7","5F734E",.11f,0,2);
            var lining=Surface("P7","374732",.08f,0,2);
            // Open hood, trailing to the nape, with a doubled leather hem.
            var points=new List<Vector3>();
            var coords=new List<Vector2>();
            var faces=new List<int>();
            var rows=new[]{
                U(.145f,-.02f,.16f),U(.12f,.061f,.161f),U(.113f,.108f,.151f),
                U(.103f,.18f,.146f),U(.102f,.231f,.134f),U(.091f,.26f,.119f),
                U(.07f,.279f,.088f),U(.052f,.291f,.058f),U(.025f,.3f,.03f),U(.002f,.307f,.003f)};
            const int strips=40;
            Vector3 HoodPoint(int k,int j)
            {
                var ring=rows[k];
                float f=j/(float)strips;
                float theta=(f-.5f)*(k<4?4.34f:k==4?4.76f:k==5?5.49f:6.2831853f);
                float folds=1+.025f*Mathf.Sin(theta*12+k*.67f)+.027f*Mathf.Sin(theta*7-k*.6f);
                float hoodTip=k>4?.046f:0;
                return U(Mathf.Sin(theta)*ring.x*folds,ring.y-.009f*Mathf.Cos(theta*4),
                    (k>6?.042f:.066f)+(-Mathf.Cos(theta)*ring.z*folds)+hoodTip*Mathf.Pow(Mathf.Abs(f-.5f)*2,6));
            }
            for(int k=0;k<rows.Length;k++)for(int j=0;j<=strips;j++)
            {
                int id=points.Count;
                points.Add(HoodPoint(k,j));coords.Add(new Vector2(j/(float)strips,k*.085f));
                if(k>0&&j>0)faces.AddRange(new[]{id-strips-2,id-1,id,id-strips-2,id,id-strips-1});
            }
            var hood=new Mesh{name="Hunter hood"};
            hood.SetVertices(points);hood.SetUVs(0,coords);hood.SetTriangles(faces,0);
            hood.RecalculateNormals();hood.RecalculateTangents();generated.Add(hood);
            Shape(neck,"Hood",hood,wool,Vector3.zero);
            foreach(int j in new[]{0,strips})
                for(int i=0;i<6;i++)
                    Rod(neck,HoodPoint(i,j),HoodPoint(i+1,j),.007f,hide);
            Form(chest,wool,Vector3.zero,new[]{
                R(.289f,.325f,.202f),R(.324f,.326f,.201f),R(.386f,.287f,.188f),
                R(.424f,.244f,.179f),R(.456f,.178f,.153f),R(.472f,.148f,.159f),R(.484f,.132f,.149f)},56,1,.045f);
            Form(chest,lining,Vector3.zero,new[]{
                R(.282f,.325f,.202f),R(.303f,.33f,.204f),R(.312f,.323f,.199f)},56,1,.047f);
            Form(chest,lining,U(0,0,.027f),new[]{
                R(.422f,.193f,.155f),R(.446f,.179f,.168f),R(.467f,.163f,.176f),
                R(.482f,.156f,.156f),R(.51f,.145f,.159f),R(.517f,.115f,.126f)},44,1,.045f);
            var badge=Group("Brooch",U(-.095f,.357f,.195f),chest);
            badge.localEulerAngles=U(0,-14,-7);
            Link(badge,bronze,Vector3.zero,.040f,.006f);
            Link(badge,gold,U(0,0,.003f),.032f,.003f);
            Rod(badge,U(-.04f,-.05f,.012f),U(.038f,.04f,.012f),.0045f,gold);
        }
        static float Envelope(float t,float rise,float sustain,float end)
        {
            return Mathf.SmoothStep(0,1,Mathf.Clamp01(t/rise))*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(sustain,end,t)));
        }
        void Breathe(Vector3 viewer)
        {
            float t=Time.time,dt=Time.deltaTime;
            Vector3 pos=buyerTorso.parent.InverseTransformPoint(viewer);
            float distance=new Vector2(pos.x,pos.z).magnitude;
            if(!nearby && distance<1.94f && t-greetedAt>6){greetedAt=t;nearby=true;}
            if(distance>2.59f)nearby=false;
            float greet=Envelope(t-greetedAt,.38f,.87f,1.52f);
            float u=t-spokeAt;
            float talk=Envelope(u,.24f,1.37f,2.21f);
            float smile=paid?Envelope(u,.43f,1.9f,2.95f):.22f*greet;
            float sway=Mathf.Sin(t*.96f)+.43f*Mathf.Sin(t*1.61f);
            float breath=Mathf.Sin(t*2.46f)+.26f*Mathf.Sin(t*4.92f+.6f);
            float weight=Envelope(Mathf.Repeat(t+1.4f,10.6f),1.26f,4.66f,6.02f);
            float glance=(1-Mathf.InverseLerp(1.6f,3.68f,distance));
            float yaw=Mathf.Clamp(Mathf.Atan2(pos.x,pos.z)*Mathf.Rad2Deg,-55,55);
            float focus=Mathf.Lerp(22*Mathf.Sin(.71f*t)+7*Mathf.Sin(t*2.05f),yaw,glance);
            float nod=greet*(8*Mathf.Sin((t-greetedAt)*6.4f)+4)+talk*(3.4f*Mathf.Sin(u*7.4f)+2);
            var target=Quaternion.Euler(1.41f*breath+nod+(1-glance)*6,focus*.76f+2*sway,-3.9f+sway*2+4*weight);
            buyerHead.localRotation=Quaternion.Slerp(buyerHead.localRotation,target,1-Mathf.Exp(-8*dt));
            buyerTorso.localPosition=U(.031f*(weight-.5f)+.004f*sway,.988f+.007f*breath-.012f*talk,.011f*breath+.037f*talk);
            buyerTorso.localRotation=Quaternion.Slerp(buyerTorso.localRotation,
                Quaternion.Euler(3+breath+7*talk,focus*.24f+2*sway+talk*8,2-4*weight),1-Mathf.Exp(-5*dt));
            float blink=Envelope(Mathf.Repeat(t+.36f,3.76f),.068f,.088f,.196f);
            if(talk>.1f)blink=Mathf.Max(blink,Envelope(u-.76f,.062f,.089f,.192f));
            expression.SetBlendShapeWeight(0,100*blink);
            expression.SetBlendShapeWeight(1,talk*(46+28*Mathf.Sin(u*18)+18*Mathf.Cos(u*29)));
            expression.SetBlendShapeWeight(2,81*smile);
            eyebrows.localPosition=Vector3.down*(1.47f-.004f*greet-.0026f*talk+.0014f*blink);
            float adjust=Envelope(Mathf.Repeat(t+6,10.6f),.65f,1.37f,2.22f)*(1-talk)*(1-greet);
            for(int i=0;i<4;i++)
            {
                var arm=arms[i];
                int s=i%2==0?-1:1;
                float phase=t*1.73f+i;
                float gesture=i==1?Mathf.Max(talk,greet):0;
                float check=i==0?adjust:i==2?Envelope(Mathf.Repeat(t,6.5f),.9f,2.42f,3.38f):0;
                float relaxed=(i==0?.57f:.23f)*weight;
                float up=gesture*(23+5*Mathf.Sin(phase*3))+11*check;
                arm.upper.localRotation=Quaternion.Euler(-2+2.3f*Mathf.Sin(phase)-up,s*(-7-8*relaxed-25*check),
                    s*(10+1.6f*breath+gesture*10+6*check));
                arm.lower.localRotation=Quaternion.Euler(-13-2*sway-31*relaxed-gesture*(54+9*Mathf.Sin(t*7))-check*78,0,
                    -s*(4+8*relaxed+gesture*13+38*check));
                arm.palm.localRotation=Quaternion.Euler(87+8*Mathf.Sin(phase)+20*gesture,s*gesture*15,s*gesture*42);
                arm.grip.SetBlendShapeWeight(0,31+10*Mathf.Sin(phase)-gesture*19+check*22);
            }
            WalkRhythm();
            smithTorso.localPosition=U(.014f*sway,.992f+.008f*breath,.013f*weight);
            smithTorso.localRotation=Quaternion.Euler(4+2*breath,-5+6*sway,1.7f*sway);
        }
    }
}
