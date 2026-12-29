using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        // Walking cycles follow horizontal displacement, including the weight penalty.
        public bool SteadyCamera {get;private set;}
        public float Stride {get;private set;}
        public float Gait {get;private set;}
        public float Running {get;private set;}
        public float Lean {get;private set;}
        public Vector2 ToolLag {get;private set;}
        public float Settle {get;private set;}
        float verticalKick,kickVelocity;
        Vector2 locomotion;
        float stepTarget;
        float PaceResponse(float frequency,float dt) => 1-Mathf.Exp(-frequency*dt);
        void ResetMotion()
        {
            Stride=Gait=Running=Lean=Settle=verticalKick=kickVelocity=0;
            locomotion=ToolLag=Vector2.zero;
            stepTarget=.48f;view.fieldOfView=options.fov;
        }
        void Motion(Vector3 worldStep,Vector2 input,Vector2 look,float dt)
        {
            if(dt<=0)return;
            float distance=new Vector2(worldStep.x,worldStep.z).magnitude;
            float speed=distance/dt;
            float move=Mathf.Clamp01(speed/2.3f);
            float run=Mathf.InverseLerp(3.45f,5.05f,speed);
            float last=Gait;
            Gait=Mathf.Lerp(Gait,move,PaceResponse(move>Gait?13:8,dt));
            Running=Mathf.Lerp(Running,run,PaceResponse(9,dt));
            Lean=Mathf.Lerp(Lean,input.x*move,PaceResponse(10,dt));
            Settle=Mathf.Lerp(Settle,Mathf.Clamp((Gait-last)/dt*.092f,-1,1),PaceResponse(11,dt));
            ToolLag=Vector2.Lerp(ToolLag,Vector2.ClampMagnitude(look*(.00055f/dt),1),PaceResponse(12,dt));
            Stride+=distance*Mathf.Lerp(4.55f,3.7f,Running);
            if(Stride>=stepTarget)
            {
                stepTarget+=Mathf.PI;
                Footstep();
            }
            verticalKick=Mathf.SmoothDamp(verticalKick,0,ref kickVelocity,.083f,100,dt);
        }
        public void BodyCamera()
        {
            if(Isometric || Intro)return;
            Aim();
            if(SteadyCamera){view.fieldOfView=options.fov;return;}
            float beat=Stride*2;
            float exertion=1-.32f*Running;
            float sway=Mathf.Sin(Stride)*Gait;
            float bob=(Mathf.Sin(beat-.54f)*.006f)*Gait*exertion;
            float breath=Mathf.Sin(Time.time*2.16f)*.003f*(1-Gait);
            var head=view.transform;
            float amount=options.shake*.01f;
            head.position+=amount*(player.transform.right*(.006f*sway+.009f*Lean)+Vector3.up*(bob+breath-.007f*Settle));
            head.rotation*=Quaternion.Euler(amount*new Vector3(.055f*Gait*Mathf.Sin(beat+.4f)+verticalKick*.55f+.12f*Settle,0,
                -.085f*sway-.28f*Lean-.09f*ToolLag.x));
            view.fieldOfView=options.fov+Running*1.6f*amount;
        }
        public void SetSteady(bool steady)
        {
            SteadyCamera=steady;
            options.shake=steady?0:100;
            if(!Isometric && !Intro)BodyCamera();
        }
        Vector2 EaseInput(Vector2 intent,float dt)
        {
            float rate=intent.sqrMagnitude<.01f?17:12;
            locomotion=Vector2.MoveTowards(locomotion,Vector2.ClampMagnitude(intent,1),rate*dt);
            return locomotion;
        }
    }

    public sealed partial class WorkshopArt
    {
        float swapAt=-2;
        int lastTool=-1;
        void NaturalPose(Workshop w,int tool,float strike)
        {
            if(lastTool!=tool)
            {
                if(lastTool>=0)swapAt=Time.time;
                lastTool=tool;
            }
            float pace=w.Gait;
            float run=w.Running;
            float cycle=w.Stride;
            float time=Time.time;
            float step=Mathf.Sin(cycle+.45f)*pace;
            float bounce=Mathf.Sin(cycle*2-1.4f)*pace;
            float shift=Mathf.Cos(cycle*.5f)*pace;
            float hold=1-strike;
            var lag=w.ToolLag;
            float still=1-pace;
            float breath=(Mathf.Sin(time*2.18f)+.42f*Mathf.Sin(time*4.33f+.31f))*still;
            float idle=Mathf.Sin(time*1.25f)*still;
            float change=1-Mathf.SmoothStep(0,1,(time-swapAt)/.29f);
            float lower=change*.15f;
            float open=tool==2?.4f:1;
            float turn=w.Lean*.014f;
            float drift=step*(.017f+.019f*run);
            float forward=step*(.043f+.043f*run);
            float tilt=lag.y*.033f;
            float vertical=bounce*(.016f+.007f*run)-.021f*w.Settle;
            right.localPosition+=hold*U(-turn-drift-lag.x*.045f+idle*.007f-run*.053f,
                vertical+breath*.007f+tilt-lower-run*.065f,-forward+.008f*shift-.01f*breath-run*.025f);
            right.localRotation*=Quaternion.Slerp(Quaternion.identity,
                Quaternion.Euler(3.8f*step+lag.y*8+idle*2+pace*2+13*run+21*change,
                    -8*lag.x+step*4.8f+breath*.94f,-5.4f*step-11*lag.x-run*18+idle*1.3f),hold);
            left.localPosition+=U(-turn*.7f+drift*.82f-lag.x*.038f+idle*.006f,
                vertical*.85f+breath*.007f+tilt*.82f-lower*.66f+.021f*run,forward*.88f+shift*.014f+breath*.005f)*open;
            left.localRotation*=Quaternion.Euler((-9*step+lag.y*8+breath*3)*open,
                (-lag.x*8-step*3.5f+idle*2)*open,(step*10+run*12+idle*3)*open);
        }
    }
}
