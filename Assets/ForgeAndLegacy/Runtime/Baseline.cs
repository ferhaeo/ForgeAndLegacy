#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEngine;
using System.Globalization;
using System.Diagnostics;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        // A hidden window may skip the back buffer. Render explicitly to a
        // fixed target and wait for one pixel from each completed camera pass.
        // The timing includes CPU submission, GPU work and readback overhead.
        void CameraCost(string output,string scene)
        {
            var original=view.targetTexture;
            var active=RenderTexture.active;
            var target=RenderTexture.GetTemporary(1280,720,24);
            var sample=new Texture2D(1,1,TextureFormat.RGB24,false);
            try
            {
                view.targetTexture=target;
                var times=new double[60];
                var timer=new Stopwatch();
                for(int frame=-12;frame<times.Length;frame++)
                {
                    timer.Restart();
                    view.Render();
                    RenderTexture.active=target;
                    sample.ReadPixels(new Rect(640,360,1,1),0,0,false);
                    timer.Stop();
                    if(frame>=0)times[frame]=timer.Elapsed.TotalMilliseconds;
                }
                using var log=File.AppendText(Path.Combine(output,"camera.csv"));
                for(int j=0;j<times.Length;j++)log.WriteLine($"{scene},{j},{times[j]:F5}");
            }
            finally
            {
                view.targetTexture=original;
                RenderTexture.active=active;
                RenderTexture.ReleaseTemporary(target);
                Destroy(sample);
            }
        }

        IEnumerator Baseline(string output)
        {
            CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
            var file=Path.Combine(output,"frames.csv");
            var meta=Path.Combine(output,"system.txt");
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=-1;
            Begin();
            yield return new WaitForSecondsRealtime(2);
            File.WriteAllText(meta,$"{Application.version} | {Application.unityVersion} | {Screen.width}x{Screen.height} | {SystemInfo.graphicsDeviceName} | {SystemInfo.graphicsDeviceType} | {SystemInfo.processorType} | {QualitySettings.names[QualitySettings.GetQualityLevel()]}\n");
            if(Screen.width!=1280 || Screen.height!=720) {Application.Quit(2);yield break;}
            Directory.CreateDirectory("Logs");
            if(File.Exists("Logs/TestRun.json") || File.Exists("Logs/TestRun.json.bak")){Application.Quit(3);yield break;}
            if(!Directory.Exists("Fixtures") || Directory.GetFiles("Fixtures","*.json").Length!=6)
            { Application.Quit(4); yield break; }
            Save("test");
            File.Copy("Logs/TestRun.json",Path.Combine(output,"fresh.json"));
            var start=File.ReadAllText("Logs/TestRun.json");
            var pass=true;
            foreach(var sample in Directory.GetFiles("Fixtures","*.json"))
            {
                File.Copy(sample,"Logs/TestRun.json",true);
                bool ok=Load("test");
                if(ok)ok=Save("test");
                if(ok)File.Copy("Logs/TestRun.json",Path.Combine(output,"out-"+Path.GetFileName(sample)));
                if(File.Exists("Logs/TestRun.json.bak"))File.Move("Logs/TestRun.json.bak",Path.Combine(output,"source-"+Path.GetFileName(sample)));
                pass &= ok;
                File.AppendAllText(meta,Path.GetFileName(sample)+" "+ok+"\n");
            }
            File.WriteAllText("Logs/TestRun.json",start);
            pass &= Load("test");
            File.WriteAllText(file,"scene,frame,ms\n");
            File.WriteAllText(Path.Combine(output,"camera.csv"),"scene,frame,ms\n");
            var names=new[]{"Atolye","Carsi","Meydan","DerinMaden","Vadi","Aksam","BakirGaleri","DemirGaleri","DerinGaleri"};
            for(int i=0;i<names.Length;i++)
            {
                int hour=i==5?18:12;
                hud.Clock.Restore(hour*120);
                if(i==0)Warp(new Vector3(0,.03f,-2.65f),0,12);
                if(i==1||i==5)Warp(Cadia.Point(-50,17.06f,0),90,2);
                if(i==2)Warp(Cadia.Point(-7,17.07f,-10),35,1);
                if(i==3)Warp(Cadia.Point(274,Altitude(274,223)+.09f,223),-63,9);
                if(i==4)Warp(Cadia.Point(-42,100,341),173,16);
                if(i>=6)
                {
                    Warp(Mouth(i-6),0,0);
                    pass &= Passage() && Underground==i-6;
                }
                for(int j=0;j<60;j++)yield return null;
                CaptureFrame(Path.Combine(output,names[i]+".png"));
                for(int j=0;j<15;j++)yield return null;
                var times=new double[180];
                var sw=Stopwatch.StartNew();
                for(int j=0;j<times.Length;j++)
                {
                    yield return null;
                    times[j]=sw.Elapsed.TotalMilliseconds;
                    sw.Restart();
                }
                using(var writer=File.AppendText(file))
                    for(int j=0;j<times.Length;j++) writer.WriteLine($"{names[i]},{j},{times[j]:F5}");
                CameraCost(output,names[i]);
            }
            Warp(Cadia.Point(-7,17.07f,-10),35,1);
            Time.timeScale=0;
            foreach(var hour in new[]{7,12,17})
            {
                hud.Clock.Restore(hour*120);
                for(int j=0;j<8;j++)yield return null;
                var v=RenderSettings.sun.transform.forward;
                File.AppendAllText(meta,$"Sun {hour} dx={v.x:F4} dy={v.y:F4} dz={v.z:F4} ratio={Mathf.Sqrt(v.x*v.x+v.z*v.z)/-v.y:F3}\n");
                CaptureFrame(Path.Combine(output,"Sun"+hour+".png"));
            }
            Time.timeScale=1;
            Warp(Cadia.Start,68,11);
            hud.Clock.Restore(11*120);
            for(int j=0;j<32;j++)yield return null;
            CaptureFrame(Path.Combine(output,"Handcart.png"));
            for(int j=0;j<3;j++)
            {
                hud.Clock.Restore((7+j*5)*120);
                Warp(Cadia.Point(-7,17.06f,-10),j==0?-119:j==1?180:119,j==1?65:39);
                for(int k=0;k<8;k++)yield return null;
                CaptureFrame(Path.Combine(output,"Player"+j+".png"));
            }
            hud.Clock.Restore(12*120);
            Warp(Mouth(0)+new Vector3(0,0,-3.5f),-17,-24);
            for(int j=0;j<28;j++)yield return null;
            CaptureFrame(Path.Combine(output,"Sign.png"));
            Warp(Cadia.Point(-47.5f,17.05f,-.9f),180,0);
            view.fieldOfView=32;
            for(int j=0;j<24;j++)yield return null;
            CaptureFrame(Path.Combine(output,"Cap.png"));
            // Check all three angles against the same hat and the same daylight.
            foreach(int angle in new[]{0,90,180})
            {
                var subject=room.Valley.transform.Find("Cadialı");
                for(int i=0;i<room.Valley.transform.childCount;i++)
                {
                    var child=room.Valley.transform.GetChild(i);
                    if(child.name=="Cadialı" && Mathf.Abs(child.localPosition.x+47.5f)<.02f){subject=child;break;}
                }
                var head=subject.Find("Hips/Spine/Chest/Neck/Head");
                if(!head){pass=false;break;}
                var centre=head.position+Vector3.up*.075f;
                var pos=centre+head.rotation*Quaternion.Euler(0,angle,0)*Vector3.forward*.64f;
                view.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(centre-pos));
                view.fieldOfView=43;
                CaptureFrame(Path.Combine(output,"Hat"+angle+".png"));
            }
            Warp(Mouth(1),0,0);pass &= Passage();
            Ores.Bag.Pack(new Parcel(Ware.Iron,2310));Ores.Bag.Pack(new Parcel(Ware.Iron,1530));
            Ores.Bag.Pack(new Parcel(Ware.Copper,2460));
            Browse(Page.Mining,Ware.Iron);
            OpenLedger(true);
            for(int j=0;j<20;j++)yield return null;
            pass &= LedgerOpen && Time.timeScale==0 && page==Page.Mining && Bins(Bin.Pack).items.Count==3;
            OpenLedger(false);
            UnityEngine.Debug.Log("BASELINE DONE "+pass);
            Application.Quit(pass?0:1);
        }
    }
}
#endif
