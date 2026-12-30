using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class WorkshopArt
    {
        Transform right,left,knife;
        Material bladeMetal;
        float nearCustomer;
        float finishTime=-2;
        bool cooling;
        Transform grindstone;
        Vector3 finishPoint;
        static readonly Vector3 waterTarget=new Vector3(-3.82f,1.406f,.23f);
        static readonly Vector3 wheelTarget=new Vector3(3.65f,1.59f,.18f);
        public void Finish(bool quench)
        {
            finishTime=Time.time;
            cooling=quench;
            finishPoint=quench?waterTarget:wheelTarget;
            if(quench){steamTime=Time.time+.22f;Shader.SetGlobalFloat("_DippedAt",steamTime);}
            else Burst(wheelTarget,.245f);
        }
        SkinnedMeshRenderer rGrip,lGrip;
        float reach=-2;
        public void Reach()=>reach=Time.time;

        public void FirstPerson(Camera cam)
        {
            Transform Wrist(bool mirror)
            {
                var wrist=Group(mirror?"Left":"Right",Vector3.zero,cam.transform);
                var sleeve=Group("Armour",Vector3.zero,wrist);
                sleeve.localEulerAngles=new Vector3(90,0,0);
                Form(sleeve,Surface("P7","5F4934",.14f,0,3),Vector3.zero,new[]{
                    R(-.59f,.10f,.097f),R(-.32f,.085f,.078f),R(-.299f,.078f,.076f),
                    R(-.279f,.089f,.082f),R(-.229f,.076f,.071f),R(-.202f,.082f,.077f),R(-.171f,.062f,.06f)},36,1,.05f);
                Form(sleeve,hide,Vector3.zero,new[]{R(-.211f,.077f,.074f),R(-.176f,.073f,.069f),
                    R(-.079f,.053f,.05f),R(-.017f,.039f,.04f),R(.003f,.038f,.039f)},36);
                foreach(float z in new[]{-.2f,-.079f,-.012f})
                {
                    float rad=.04f-z*.195f;
                    Band(sleeve,black,Vector3.up*z,.023f,rad,rad);
                    Band(sleeve,gold,Vector3.up*(z+.006f),.003f,rad+.001f,rad+.001f);
                    for(int i=0;i<10;i++)
                    {
                        var r=Quaternion.Euler(0,36*i,0);
                        var stud=Band(sleeve,gold,new Vector3(0,z,0)+r*Vector3.forward*rad,.004f,.0035f,.0035f);
                        stud.localRotation=r*Quaternion.Euler(90,0,0);
                    }
                }
                Band(wrist,hide,Vector3.back*.034f,.097f,.042f,.041f).localRotation=Quaternion.Euler(90,0,0);
                return wrist;
            }
            left=Wrist(true);right=Wrist(false);
            rGrip=Hand(right,false,100);lGrip=Hand(left,true,35);
            var grip=new Vector3(-.029f,0,.090f);
            Hammer=Prop("Mallet",right,grip+Vector3.up*.086f,.41f,new Vector3(0,90,0)).gameObject;
            Hammer.transform.localScale=new Vector3(.55f,.42f,.50f);
            knife=Prop("Knife",right,grip+new Vector3(.026f,.145f,.015f),.46f,new Vector3(0,-24,0));
            var bladeRenderer=knife.GetComponentInChildren<Renderer>();
            bladeMetal=new Material(bladeRenderer.sharedMaterial);
            bladeMetal.EnableKeyword("_EMISSION");
            paints["Forged dagger"]=bladeMetal;
            bladeRenderer.sharedMaterial=bladeMetal;
            Pick=Tool(right,true);
            Pick.transform.localPosition=grip+Vector3.up*.094f;
            Pick.transform.localScale=Vector3.one*.82f;
            Pick.transform.localEulerAngles=new Vector3(0,90,0);
            Held=Group("Forging tongs",new Vector3(.023f,0,.09f),left).gameObject;
            Held.transform.localEulerAngles=new Vector3(-7,16,0);
            var shaft=Surface("P8","8C8581",.48f,.75f);
            foreach(int s in new[]{-1,1})
            {
                var rod=Band(Held.transform,shaft,new Vector3(.016f*s,0,.07f),.379f,.009f,.009f);
                rod.localRotation=Quaternion.Euler(90,-s*5,0);
                var jaw=Band(Held.transform,black,new Vector3(.029f*s,0,.32f),.18f,.014f,.011f,.45f);
                jaw.localRotation=Quaternion.Euler(90,s*20,0);
            }
            Band(Held.transform,gold,new Vector3(0,0,.248f),.032f,.014f,.014f);
            var bar=Ingot(Vector3.zero,true);
            bar.transform.SetParent(Held.transform,false);bar.transform.localPosition=new Vector3(0,-.029f,.41f);
            bar.transform.localEulerAngles=new Vector3(0,90,0);
            bar.transform.localScale=Vector3.one*.45f;
        }
        // A two-link arm connects the shirt sleeve to the actual first-person
        // wrist. Hide the duplicate palm, leaving one silhouette per held tool.
        void MatchWrist(int side,Vector3 target)
        {
            var pole=smithHips.right*(side==0?-.68f:.68f)-smithHips.up;
            SolveArm(arms[2+side],target,pole);
        }
        static void SolveArm(Limb limb,Vector3 target,Vector3 pole)
        {
            Vector3 reach=target-limb.upper.position;
            if(reach.sqrMagnitude<.0001f)return;
            Vector3 axis=reach.normalized;
            float a=limb.lower.localPosition.magnitude,b=limb.palm.localPosition.magnitude;
            float d=Mathf.Clamp(reach.magnitude,Mathf.Abs(a-b)+.001f,a+b-.001f);
            float along=(a*a-b*b+d*d)/(2*d);
            var elbow=axis*along+Vector3.ProjectOnPlane(pole,axis).normalized*Mathf.Sqrt(Mathf.Max(0,a*a-along*along));
            limb.upper.rotation=Quaternion.FromToRotation(-limb.upper.up,elbow)*limb.upper.rotation;
            limb.lower.rotation=Quaternion.FromToRotation(-limb.lower.up,axis*d-elbow)*limb.lower.rotation;
        }
        public void Pose(Workshop w,float swing)
        {
            bool outside=w.Outside;
            // Leg travel follows actual movement, including encumbrance.
            for(int side=0;side<2;side++)
            {
                int k=5+side*8;
                float phase=w.Stride+side*Mathf.PI;
                float lift=Mathf.Max(0,Mathf.Cos(phase))*w.Gait;
                float bend=lift*(22+14*w.Running);
                float step=-Mathf.Sin(phase)*w.Gait*(16+8*w.Running)-bend*.5f;
                playerBones[k+4].localRotation=Quaternion.Euler(step,0,0);
                playerBones[k+5].localRotation=Quaternion.Euler(bend,0,0);
                playerBones[k+6].localRotation=Quaternion.Euler(-step-bend,0,0);
            }
            bool fp=!w.Intro && !w.Isometric && !w.Talking;
            var s=w.Journey.stage;
            bool tongs=s==Stage.Tongs, blade=!outside && (s==Stage.Quenched || s==Stage.Finished || (s==Stage.Shaped && swing<=0));
            bool hammer=!outside&&!tongs&&!blade;
            knife.gameObject.SetActive(blade);
            float elapsed=Time.time-finishTime;
            if(!cooling && elapsed<1)
                wheelCrank.Rotate(0,0,750*(1-elapsed)*Time.deltaTime,Space.Self);
            if(blade)
            {
                bladeMetal.SetColor("_EmissionColor",s==Stage.Shaped ? new Color(1.54f,.18f,.019f) : Color.black);
                bladeMetal.SetFloat("_Smoothness",s==Stage.Finished?.77f:.24f);
            }
            right.gameObject.SetActive(fp && !w.Hitched);
            left.gameObject.SetActive(fp && !w.Hitched);
            Held.SetActive(tongs);
            Hammer.SetActive(hammer);
            Pick.SetActive(outside && !w.Talking && !w.Hitched && w.Mine.Life>0);
            float sway=Mathf.Sin(w.Stride)*w.Gait;
            float bob=Mathf.Cos(w.Stride*2)*w.Gait;
            float breath=.005f*Mathf.Sin(Time.time*2.18f);
            float progress=Mathf.Clamp01(1-swing/(outside?.32f:.29f));
            // Hold the top of the arc briefly before dropping the head. A small
            // rebound carries the weight back into the resting grip.
            float hit=progress<.5f?Mathf.SmoothStep(0,1,Mathf.InverseLerp(.195f,.50f,progress)):
                 1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.515f,.945f,progress));
            float wind=Mathf.Sin(Mathf.Min(progress/.394f,1)*Mathf.PI);
            float recoil=Mathf.Sin(Mathf.Clamp01((progress-.55f)/.45f)*Mathf.PI);
            float y=tongs?-.34f:-.183f;
            right.localPosition=U(.215f-.117f*hit+.028f*wind,y+breath+.106f*wind-.031f*hit+.047f*recoil,
                .371f+.18f*hit-.056f*wind+.057f*recoil);
            right.localRotation=Quaternion.Euler(-12+88*hit-32*wind+10*recoil,-22+14*hit,-12-5*hit-9*wind);
            if(blade)
            {
                float dip=Mathf.Sin(Mathf.Clamp01((Time.time-finishTime)/.64f)*Mathf.PI);
                float tilt=Mathf.Sin(Time.time*1.65f);
                right.localPosition+=new Vector3(-.034f,-.017f,.11f);
                right.localRotation=Quaternion.Euler(-9,5+tilt*11,-21+tilt*4);
                var target=right.parent.InverseTransformPoint(finishPoint);
                if(dip>.001f && target.z>.25f && Mathf.Abs(target.x)<.85f)
                {
                    var toTool=Quaternion.LookRotation(new Vector3(-.14f,-.80f,.58f),new Vector3(-.6f,.50f,.66f));
                    Vector3 tip=knife.localPosition+knife.localRotation*(new Vector3(-.057f,.49f,0)*.46f);
                    right.localPosition=Vector3.Lerp(right.localPosition,Vector3.ClampMagnitude(target-toTool*tip,.88f),dip);
                    right.localRotation=Quaternion.Slerp(right.localRotation,toTool,dip);
                }
            }
            left.localPosition=new Vector3(tongs?-.175f:-.208f,(tongs?-.16f:-.239f)+breath+.009f*bob,(tongs?.31f:.314f)-.014f*sway);
            left.localRotation=Quaternion.Euler(tongs?-5:-6,tongs?15:24,tongs?-4:-61);
            NaturalPose(w,tongs?2:blade?3:outside?1:0,hit);
            lGrip.SetBlendShapeWeight(0,tongs?100:62+9*sway+4*Mathf.Sin(Time.time*2.18f));
            rGrip.SetBlendShapeWeight(0,tongs?30:100);
            if(hit>.001f)
            {
                var headOffset = outside ? new Vector3(-.031f,.283f,.279f) : new Vector3(-.029f,.279f,.181f);
                var end = right.parent.InverseTransformPoint(w.ImpactPosition);
                if(end.z>.15f && Mathf.Abs(end.x)<.85f)
                {
                    if(outside)end=Vector3.ClampMagnitude(end,1.10f);
                    var strike = Quaternion.LookRotation(new Vector3(-.23f,-.704f,.67f),new Vector3(-.81f,.13f,.59f));
                    right.localRotation=Quaternion.Slerp(right.localRotation,strike,hit);
                    right.localPosition=Vector3.Lerp(right.localPosition,end-strike*headOffset,hit);
                }
            }
            bool close=!outside && Vector3.Distance(w.Position,w.BuyerPosition)<1.56f;
            nearCustomer=Mathf.MoveTowards(nearCustomer,close?1:0,Time.deltaTime*3.4f);
            if(hammer && hit<.001f)
            {
                right.localPosition-=Vector3.up*(.167f*nearCustomer);
                right.localRotation*=Quaternion.Euler(17*nearCustomer,0,-8*nearCustomer);
            }
            if(outside && !w.Hitched)
            {
                var distance=w.Position-Cadia.Point(0,17,0);
                float rest=(1-Mathf.SmoothStep(0,1,(distance.magnitude-83)/17))*(1-Mathf.Clamp01(3*(hit+wind)));
                right.localPosition+=U(.052f,-.227f,.015f)*rest;
                right.localRotation*=Quaternion.Euler(32*rest,0,-10*rest);
                left.localPosition+=Vector3.down*.064f*rest;
            }
            Examine(w,blade);
            right.localPosition+=Vector3.down*.48f*w.RestAmount;
            left.localPosition+=Vector3.down*.46f*w.RestAmount;
            var arm=right.Find("Armour");
            arm.localPosition=Vector3.back*.044f*Mathf.Max(hit,w.Inspect);
            var elbow=right.parent.TransformPoint(new Vector3(.36f,-.4f,.06f));
            var axis=arm.position-elbow;
            arm.rotation=Quaternion.Slerp(right.rotation*Quaternion.Euler(90,0,0),Quaternion.FromToRotation(Vector3.up,axis),blade?1:Mathf.Max(hit,w.Inspect));
            arm.localScale=new Vector3(1,Mathf.Max(1,axis.magnitude/.52f),1);
            if(Time.time-reach<.42f && !tongs && hit<.03f)
            {
                float amount=Mathf.Sin((Time.time-reach)*7.48f);
                left.localPosition+=new Vector3(.135f,.112f,.167f)*amount;
                left.localRotation=Quaternion.Slerp(left.localRotation,Quaternion.Euler(9,18,-85),amount);
                lGrip.SetBlendShapeWeight(0,65-amount*56);
            }
            HoldMetal(w,hit);
            Breathe(w.Position);
            arms[2].grip.enabled=arms[3].grip.enabled=!fp || w.Hitched;
            if(fp && w.Hitched)
            {
                for(int side=0;side<2;side++)
                {
                    var grip=Handcart.TransformPoint(U(side==0?-.4f:.4f,.91f,1.73f));
                    MatchWrist(side,grip);
                    arms[side+2].grip.SetBlendShapeWeight(0,92);
                }
            }
            else if(fp){MatchWrist(0,left.position);MatchWrist(1,right.position);}
        }
    }
}
