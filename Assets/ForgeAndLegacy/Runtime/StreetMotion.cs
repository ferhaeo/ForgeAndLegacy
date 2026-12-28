using System.IO;
using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        // CMU joint directions in character space. Eleven vectors per frame,
        // resampled offline. One shared copy, no Animator per passer-by.
        sealed class Motion
        {
            const int Stride=11;
            readonly Vector3[] samples;
            readonly float duration;
            readonly int count;
            public Motion(string key)
            {
                using var reader=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Cadia/"+key).bytes));
                count=reader.ReadInt32();
                duration=reader.ReadSingle();
                samples=new Vector3[count*Stride];
                for(int i=0;i<samples.Length;i++)
                    samples[i]=new(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
            }
            public float Frame(float t)=>Mathf.Repeat(t,duration)/duration*count;
            public Vector3 Sample(float frame,int joint)
            {
                int i=(int)frame;
                return Vector3.LerpUnclamped(samples[(i%count)*Stride+joint],
                    samples[((i+1)%count)*Stride+joint],frame-i);
            }
            public float Cycle(float phase)=>Mathf.Repeat(phase,1)*count;
        }
        Motion walkMotion,restMotion,bargainMotion,talkMotion;
        void StreetMotion(Citizen person,float tick,float cycle,float moving)
        {
            walkMotion??=new Motion("LaneWalk");
            restMotion??=new Motion("LaneRest");
            talkMotion??=new Motion("LaneTalk");
            bargainMotion??=new Motion("LaneDeal");
            var idle=person.role switch {22 or 4 or 6 or 18 or 27=>bargainMotion,23 or 2 or 5 or 19 or 26=>talkMotion,_=>restMotion};
            var b=person.joints;
            var walk=walkMotion.Cycle(cycle);
            var rest=idle.Frame(tick);
            Vector3 Mix(int i)=>Vector3.Lerp(idle.Sample(rest,i),walkMotion.Sample(walk,i),moving);
            var body=Mix(10);
            float sway=Mathf.Sin(cycle*6.283185f);
            float breath=Mathf.Sin(tick*1.73f);
            float turn=Mathf.Clamp(body.y,-24,24);
            b[2].localRotation=Quaternion.Euler(3+breath+body.z*40,turn,-body.x*63);
            b[4].localRotation=Quaternion.Euler(4+breath*4,13*Mathf.Sin(tick*.82f)-turn*.61f,body.x*23);
            float height=.94f;
            for(int j=0;j<2;j++)
            {
                int k=5+j*8,n=j*5,s=j*2-1;
                var upper=Mix(n);
                var lower=Mix(n+1);
                if(idle==bargainMotion)
                {
                    upper=Vector3.Lerp(upper,U(s*.32f,-.969f,.067f),.4f*(1-moving));
                    lower=Vector3.Lerp(lower,U(-s*.15f,-.142f,.87f),.27f*(1-moving));
                }
                if(idle==restMotion)
                {
                    upper=Vector3.Lerp(upper,U(s*.155f,-1,-.058f),.76f*(1-moving));
                    lower=Vector3.Lerp(lower,U(0,-.977f,.208f),.69f*(1-moving));
                }
                // Leave the sleeves clear of belts and cloaks when relaxed.
                upper.x=s*Mathf.Max(.155f,upper.x*s);
                if(lower.z<.36f && lower.y<0)lower.x=s*Mathf.Max(-.045f,lower.x*s);
                var arm=Quaternion.FromToRotation(Vector3.down,upper);
                b[k+1].localRotation=Quaternion.Inverse(b[2].localRotation)*arm;
                b[k+2].localRotation=Quaternion.Inverse(arm)*Quaternion.FromToRotation(Vector3.down,lower);
                var thigh=Vector3.Lerp(U(0,-1,.065f),walkMotion.Sample(walk,n+2),moving);
                var calf=Vector3.Lerp(U(0,-1,-.065f),walkMotion.Sample(walk,n+3),moving);
                thigh.x*=.35f;calf.x*=.35f;
                thigh.Normalize();calf.Normalize();
                var hip=Quaternion.FromToRotation(Vector3.down,thigh);
                var shin=Quaternion.FromToRotation(Vector3.down,calf);
                b[k+4].localRotation=hip;
                b[k+5].localRotation=Quaternion.Inverse(hip)*shin;
                var toe=walkMotion.Sample(walk,n+4);
                float pitch=moving*Mathf.Clamp(-Mathf.Atan2(toe.y,toe.z)*Mathf.Rad2Deg-17,-12,57);
                b[k+6].localRotation=Quaternion.Inverse(shin)*Quaternion.Euler(pitch,s*6,0);
                height=Mathf.Max(height,.141f-.427f*(thigh.y+calf.y)+.11f*Mathf.Max(0,Mathf.Sin(pitch*Mathf.Deg2Rad)));
            }
            b[0].localPosition=U(Mathf.Lerp(body.x*.34f,.018f*sway,moving),height,.004f*breath);
        }
    }
}
