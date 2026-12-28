using UnityEngine;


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
        static float Envelope(float t,float rise,float sustain,float end)
        {
            return Mathf.SmoothStep(0,1,Mathf.Clamp01(t/rise))*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(sustain,end,t)));
        }
        void Breathe(Vector3 viewer)
        {
            float t=Time.time,dt=Time.deltaTime;
            Vector3 pos=visitor.InverseTransformPoint(viewer);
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
            buyerHips.localPosition=U(.015f*(weight-.5f)+.003f*sway,.988f+.002f*breath-.006f*talk,.004f*breath);
            buyerTorso.localPosition=U(0,.198f+.004f*breath,.008f*talk);
            buyerTorso.localRotation=Quaternion.Slerp(buyerTorso.localRotation,
                Quaternion.Euler(3+breath+7*talk,focus*.24f+2*sway+talk*8,2-4*weight),1-Mathf.Exp(-5*dt));
            float blink=Envelope(Mathf.Repeat(t+.36f,3.76f),.068f,.088f,.196f);
            if(talk>.1f)blink=Mathf.Max(blink,Envelope(u-.76f,.062f,.089f,.192f));
            expression.SetBlendShapeWeight(0,100*blink);
            expression.SetBlendShapeWeight(1,talk*(46+28*Mathf.Sin(u*18)+18*Mathf.Cos(u*29)));
            expression.SetBlendShapeWeight(2,81*smile);
            eyebrows.localPosition=U(0,-1.542f+.004f*greet+.0026f*talk-.0014f*blink,-.023f);
            for(int j=1;j<=2;j++)beard.SetBlendShapeWeight(j,expression.GetBlendShapeWeight(j));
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
            HandleSample();
            smithHips.localPosition=U(.008f*sway,.989f+.002f*breath,.007f*weight);
            smithTorso.localPosition=U(0,.198f+.003f*breath,0);
            smithTorso.localRotation=Quaternion.Euler(4+2*breath,-5+6*sway,1.7f*sway);
        }
    }
}
