using ForgeAndLegacy;
using UnityEditor;
using UnityEngine;
using System.Collections;
using System.IO;

// Batch-only cinematic capture from a fresh play session. No user slots are used.
public static class WorkshopTour
{
    public static IEnumerator Record(Workshop w)
    {
        const int width=1280,height=720;
        Time.captureFramerate=24;
        var cam=Camera.main;
        var lens=cam.transform;
        var rt=RenderTexture.GetTemporary(width,height,24);
        var tex=new Texture2D(width,height,TextureFormat.RGB24,false);
        Directory.CreateDirectory("Logs/Film030c");
        void Look(Vector3 pos,Vector3 at)
            =>lens.SetPositionAndRotation(pos,Quaternion.LookRotation(at-pos));
        void Need(bool ok,int f)
        {
            if(!ok) throw new System.Exception("Tour action failed on frame "+f);
        }
        w.Begin();
        for(int frame=0;frame<924;frame++)
        {
            yield return null;
            try
            {
                bool onFoot=frame>=72 && frame<156;
                int f=frame<72?frame:frame-84;
                float t=f/24f;
                if(frame==72)
                    for(int k=0;k<345;k++)w.StepVisitor(.04f);
                if(f==72)w.Warp(new Vector3(1.16f,.03f,-1.42f),90,1);
                if(f==95)w.Interact();
                if(f==144)
                {
                    w.Warp(new Vector3(0,.03f,-2.65f),0,11);
                    Need(w.TakeOre(),f);
                }
                if(f>=144 && f<192)
                {
                    Vector2 intent=f<150?Vector2.right:w.Position.z<1.23f?Vector2.up:Vector2.zero;
                    w.Step(intent,new Vector2(f<163?-3.3f:0,0),1f/24);
                    w.BodyCamera();
                }
                if(f==192)
                {
                    w.Warp(new Vector3(.42f,.03f,1.15f),0,11);
                    Need(w.UseForge(),f);
                }
                if(f==264)
                {
                    w.Warp(new Vector3(.15f,.03f,1.08f),-6,16);
                    w.Ores.Tick(6);Need(w.UseForge() && w.HeatIron(),f);
                }
                if(f==312)
                {
                    w.Journey.Tick(3);Need(w.HeatIron(),f);
                    w.Warp(new Vector3(-.68f,.03f,-.88f),0,15);
                }
                if(f==360)Need(w.Interact(),f);
                if(f>=368 && f<=436 && (f-368)%17==0)Need(w.Hit(),f);
                if(f==452)w.Warp(new Vector3(-2.72f,.03f,.2f),-90,15);
                if(f==464 || f==511 || f==630)Need(w.Interact(),f);
                if(f==500)w.Warp(new Vector3(2.74f,.03f,.2f),90,12);
                if(f==548)w.Warp(new Vector3(.67f,.03f,-1.92f),-20,7);
                if(f>=548 && f<610)w.InspectTool(f>=552 && f<596,1f/24);
                if(f==610)w.Warp(new Vector3(1.1f,.03f,-1.42f),90,5);
                if(f==660)
                {
                    w.Warp(new Vector3(-2.91f,.03f,-2.05f),39,4);
                    Need(w.TakeBreak(),f);
                }
                if(f>=660 && f<784)w.RestStep(1f/24);
                w.SendMessage("LateUpdate");
                cam.fieldOfView=67;
                if(f<144 || (f>=192 && f<264) || f>=660)
                {
                    lens.Find("Right").gameObject.SetActive(false);
                    lens.Find("Left").gameObject.SetActive(false);
                }
                if(onFoot)
                {
                    cam.fieldOfView=53;
                    float clock=(frame-72)/84f;
                    Look(new Vector3(.01f+.19f*clock,1.29f,-1.835f+.43f*clock),w.BuyerPosition+new Vector3(0,.982f,0));
                }
                else if(f<72)
                {
                    cam.fieldOfView=54;
                    Look(new Vector3(1.82f-t*.389f,1.49f+t*.056f,-1.854f+t*.127f),new Vector3(-.45f,1.378f,1.32f));
                }
                else if(f<144)
                {
                    cam.fieldOfView=48;
                    Look(new Vector3(1.08f+.08f*(t-3),1.56f,-1.24f-.099f*(t-3)),new Vector3(2.32f,1.479f,-1.42f));
                }
                else if(f>=192 && f<264)
                {
                    cam.fieldOfView=51;
                    Look(new Vector3(-2.58f+(t-8)*.542f,1.44f,.73f),new Vector3(-1.81f+(t-8)*.67f,1.252f,2.55f));
                }
                else if(f>=264 && f<312)lens.rotation=Quaternion.Euler(7+(t-11)*6,-8+(t-11)*1.2f,0);
                else if(f>=312 && f<360)lens.rotation=Quaternion.Euler(11+(t-13)*3,-10+(t-13)*5,0);
                else if(f>=660 && f<780)
                {
                    cam.fieldOfView=63;
                    Look(new Vector3(-2.63f+(t-27.5f)*.36f,1.489f,-1.654f),new Vector3(.47f,1.507f,1.21f));
                }
                else if(f>=780)
                {
                    cam.fieldOfView=59;
                    Look(new Vector3(1.8f-(t-32.5f)*.18f,1.62f,-1.71f),new Vector3(-.34f,1.41f,1.1f));
                }
                cam.targetTexture=rt;cam.Render();
                RenderTexture.active=rt;
                tex.ReadPixels(new Rect(0,0,width,height),0,0);tex.Apply();
                RenderTexture.active=null;cam.targetTexture=null;
                File.WriteAllBytes("Logs/Film030c/"+frame.ToString("D4")+".jpg",tex.EncodeToJPG(94));
            }
            catch(System.Exception ex){Debug.LogException(ex);EditorApplication.Exit(1);yield break;}
        }
        Time.captureFramerate=0;
        RenderTexture.ReleaseTemporary(rt); Object.Destroy(tex);
        EditorApplication.Exit(0);
    }
}
