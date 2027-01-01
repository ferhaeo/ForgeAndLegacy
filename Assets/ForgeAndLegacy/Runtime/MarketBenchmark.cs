#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Globalization;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Profiling;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        // -cadiaCheck -marketBench. A hidden window has no reliable swapchain.
        // Drive the real game camera once per frame and synchronize one GPU pixel.
        IEnumerator MarketBenchmark(string output)
        {
            CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
            float loaded=Time.realtimeSinceStartup;
            QualitySettings.vSyncCount=0;
            Application.targetFrameRate=-1;
            Begin();
            const int width=1920,height=1080;
            var target=RenderTexture.GetTemporary(width,height,24);
            var pixel=new Texture2D(1,1,TextureFormat.RGB24,false);
            string system=Path.Combine(output,"market-system.txt");
            File.WriteAllText(system,$"Cadia {Application.version} GP / Unity {Application.unityVersion} / {width}x{height} / {QualitySettings.names[QualitySettings.GetQualityLevel()]} / {SystemInfo.graphicsDeviceName} / {SystemInfo.graphicsDeviceType} / {SystemInfo.processorType} / vSync 0\nStartup to Start {loaded:F3} s\n");
            using var log=new StreamWriter(Path.Combine(output,"market-frames.csv"));
            log.WriteLine("scene,frame,ms,camera_ms");
            var previous=RenderTexture.active;
            view.enabled=false;
            view.targetTexture=target;
            var sw=new Stopwatch();
            var whole=new Stopwatch();
            var sites=new (string name,Vector3 pos,float yaw,float pitch,int hour)[]{
                ("Forge",new Vector3(0,.03f,-2.65f),0,12,10),
                ("ShopEmpty",new Vector3(2.55f,.025f,2.32f),215,9,10),
                ("ShopFull",new Vector3(2.55f,.025f,2.32f),215,9,10),
                ("Road",Cadia.Point(-60,17.065f,-1),88,1,9),
                ("Market",Cadia.Point(-50,17.065f,0),90,2,12),
                ("Seller",Cadia.Point(-48.44f,17.065f,-2.58f),178,7,11),
                ("Evening",Cadia.Point(-50,17.065f,0),90,2,18),
                ("Night",Cadia.Point(-60,17.065f,-.75f),97,0,20)
            };
            foreach(var site in sites)
            {
                hud.Clock.Restore(site.hour*120);
                Warp(site.pos,site.yaw,site.pitch);
                // Same light, lens and position, with and without three visible guests.
                if(site.name=="ShopFull")
                {
                    shop.Open(minuteNow);
                    shop.next=minuteNow+60;
                    for(int slot=0;slot<3;slot++)
                        shop.guests[slot]=new ShopGuest{local=slot==0?-1:slot+8,appearance=slot,wanted=Ware.Dagger,
                            arrived=minuteNow-9,call=minuteNow+16,depart=minuteNow+34,budget=85,units=1};
                }
                const int count=240;
                double[] frame=new double[count], render=new double[count];
                for(int f=-45;f<count;f++)
                {
                    yield return null;
                    sw.Restart();
                    view.Render();
                    RenderTexture.active=target;
                    pixel.ReadPixels(new Rect(width/2,height/2,1,1),0,0,false);
                    RenderTexture.active=previous;
                    sw.Stop();
                    if(site.name=="Forge" && f==-45)
                        File.AppendAllText(system,$"First render {Time.realtimeSinceStartup:F3} s\n");
                    if(f>=0){frame[f]=whole.Elapsed.TotalMilliseconds;render[f]=sw.Elapsed.TotalMilliseconds;}
                    whole.Restart();
                }
                for(int j=0;j<count;j++)log.WriteLine($"{site.name},{j},{frame[j]:F5},{render[j]:F5}");
                log.Flush();
                File.AppendAllText(system,$"{site.name} Unity allocated {Profiler.GetTotalAllocatedMemoryLong()/1048576} MiB\n");
            }
            view.targetTexture=null;
            view.enabled=true;
            RenderTexture.ReleaseTemporary(target);
            Destroy(pixel);
            UnityEngine.Debug.Log("MARKET BENCH COMPLETE");
            Application.Quit(0);
        }
    }
}
#endif
