using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        public bool Resting {get;private set;}
        public bool HideHud {get;private set;}
        public float Inspect {get;private set;}
        public float RestAmount {get;private set;}
        public float LightLevel=>room.Daylight;
        public float IronShape=>room.Drawn;
        public bool AtStool=>!Outside && !Isometric && (Near(-3.86f,-2.07f,1.32f)||Near(3.86f,-2.07f,1.32f));
        bool AfterDark=>hud.Clock.Hour>=20 || hud.Clock.Hour<6;
        double endTime,startTime;
        float breakTime;
        float seatYaw;
        public bool TakeBreak()
        {
            if(Resting || !AtStool || menu || intro)return false;
            if(Journey.stage!=Stage.Empty || Ores.Forge.State!=HeatState.Idle)
            {
                Tell("Dinlenmeden önce ocaktaki işi bitir");
                return false;
            }
            if(shop.Count>0){Tell("Dinlenmek için önce müşterileri uğurla");return false;}
            if(shop.open){shop.Close();Tell("Dinlenirken dükkânı kapattın");}
            startTime=hud.Clock.Elapsed;
            endTime=startTime-startTime%2880+(AfterDark?720:2400);
            if(endTime<=startTime)endTime+=2880;
            Resting=true;breakTime=0;RestAmount=0;
            seatYaw=Quaternion.LookRotation(new Vector3(0,Position.y,2.22f)-Position).eulerAngles.y;
            Inspect=0;ResetMotion();
            Sound("Cloth",.37f);
            return true;
        }
        public void RestStep(float dt)
        {
            if(!Resting)return;
            breakTime+=dt;
            float dayFraction=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.68f,4.37f,breakTime));
            double target=startTime+(endTime-startTime)*dayFraction;
            hud.Clock.Advance(System.Math.Max(0,target-hud.Clock.Elapsed));
            RestAmount=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.86f,breakTime))*
                (1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(4.14f,5.02f,breakTime)));
            view.transform.SetPositionAndRotation(Position+Vector3.up*(1.62f-.39f*RestAmount),
                Quaternion.Slerp(Quaternion.Euler(pitch,yaw,0),Quaternion.Euler(1,seatYaw,0),RestAmount));
            if(breakTime<5.02f)return;
            energy=100;
            Resting=false;
            Sound("VillageBell",.49f);
            Tell(AfterDark?"Akşam oldu    •    Enerjin yenilendi":"Gün doğdu    •    Enerjin yenilendi");
            Aim();
        }
        public void InspectTool(bool held,float dt)
        {
            bool allowed=!Resting && !Isometric && !intro && !menu && swing<=0 && Journey.stage!=Stage.Tongs && Journey.stage!=Stage.Anvil;
            Inspect=allowed?Mathf.MoveTowards(Inspect,held?1:0,dt*(held?2.9f:4.13f)):0;
        }
    }
    public sealed partial class WorkshopArt
    {
        void Examine(Workshop w,bool blade)
        {
            float q=Mathf.SmoothStep(0,1,w.Inspect);
            if(q<=.001f)return;
            float tilt=Mathf.Sin(Time.time*2.03f);
            var pos=U(.154f,-.113f,.484f);
            right.localPosition=Vector3.Lerp(right.localPosition,pos,q);
            right.localRotation=Quaternion.Slerp(right.localRotation,
                Quaternion.Euler(blade?-13:-19,tilt*18-33,blade?48:39+tilt*8),q);
            left.localPosition+=Vector3.down*.108f*q;
        }
    }
}
