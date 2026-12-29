using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        // The title tour uses the same camera, terrain and daylight as play.
        // It does not tick the clock, register discoveries or touch a slot.
        public bool InTour {get;private set;}
        public const int Takes=9;
        public const float SecondsPerTake=4;
        float tourTime;
        string takeName="";
        Vector3 returnPoint;
        float returnHeading,returnPitch;
        public void StartTour()
        {
            if(InTour)return;
            returnPoint=Position;returnHeading=yaw;returnPitch=pitch;
            InTour=true;tourTime=0;
            Warp(Cadia.Start,80,0);
            Capture(false);
            PanoramaAt(0);
        }
        public void StopTour()
        {
            if(!InTour)return;
            InTour=false;
            view.fieldOfView=options.fov;
            Warp(returnPoint,returnHeading,returnPitch);
            Capture(!intro);
            if(intro)AimTitle();
            UpdateTools();
        }
        void TourUpdate()
        {
            if(Testing)return;
            tourTime+=Time.unscaledDeltaTime;
            if(Down(KeyCode.Space)||Down(KeyCode.Escape)||tourTime>=Takes*SecondsPerTake)
            {
                StopTour();return;
            }
            Effects(Time.unscaledDeltaTime);
        }
        public void PanoramaAt(float seconds)
        {
            int take=Mathf.Clamp((int)(seconds/SecondsPerTake),0,Takes-1);
            float t=seconds/SecondsPerTake-take;
            void CameraMove(string name,Vector3 a,Vector3 b,Vector3 start,Vector3 end,float zoom,float hour,float fog=.00121f)
            {
                var here=Vector3.Lerp(a,b,t);
                var aim=Vector3.Lerp(start,end,t);
                view.transform.SetPositionAndRotation(Cadia.Point(here.x,here.y,here.z),Quaternion.LookRotation(aim-here));
                view.fieldOfView=zoom;
                takeName=name;
                view.transform.Find("Left").gameObject.SetActive(false);
                view.transform.Find("Right").gameObject.SetActive(false);
                RenderSettings.fogDensity=fog;
                room.TimeOfDay(hour*120,Outside,false);
                room.ValleyFrame(view);
            }
            switch(take)
            {
                case 0:CameraMove("Cadia Vadisi",new(-73,119,-225),new(9,96,-175),new(0,24,0),new(0,22,14),46,9.1f,.00189f);break;
                case 1:CameraMove("Taş Köprü",new(-47,10.5f,-246),new(-26,11,-242),new(0,8,-234),new(0,9,-231),51,11);break;
                case 2:CameraMove("Güney Kapısı",new(-2.2f,20.4f,-129),new(1.43f,19.2f,-109),new(0,23,-88),new(0,20.7f,-89),53,10.3f);break;
                case 3:CameraMove("Çarşı",new(-55.73f,18.74f,.42f),new(-44.4f,18.82f,.02f),new(-37,18.92f,-1),new(-24,18.86f,1),54,9.25f);break;
                case 4:CameraMove("Pazar Meydanı",new(-10,19.62f,-10),new(3,19.13f,-10),new(.3f,18.81f,0),new(1,18.69f,1),54,14.3f);break;
                case 5:CameraMove("Su Değirmeni",new(310,12.48f,-201),new(296,10.2f,-199),new(290,11,-182),new(291,11,-182),51,10.7f);break;
                case 6:CameraMove("Hisar",new(302,125,227),new(370,119,235),new(346,91,334),new(343,94,339),42,10.3f,.00218f);break;
                case 7:CameraMove("Kuzey Sırtları",new(-42,100,341),new(-4,92,316),new(0,17,0),new(0,22,0),38,16.86f,.00161f);break;
                default:CameraMove("Demirciler Sokağı",new(-55.8f,18.79f,-1),new(-48.7f,18.7f,-.8f),new(-34,19,0),new(-29,19.14f,.1f),52,19.65f);break;
            }
        }
        void TourHud(float width,float height)
        {
            float t=(tourTime%SecondsPerTake)/SecondsPerTake;
            Panel(0,0,width,35,Color.black);
            Panel(0,height-51,width,51,Color.black);
            Label(33,height-40,364,takeName,linen,19,Face.Book);
            Label(width-293,height-38,262,"Boşluk   /   Turu bitir",muted,16,Face.Hud,TextAnchor.MiddleRight);
            Panel(0,height-3,width*tourTime/(SecondsPerTake*Takes),3,gold);
            float edge=Mathf.Min(t,1-t);
            if(edge<.067f)Panel(0,35,width,height-86,new Color(0,0,0,1-edge/.067f));
        }
    }
}
