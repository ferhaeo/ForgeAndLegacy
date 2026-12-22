#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        IEnumerator Start()
        {
            if(!System.Array.Exists(System.Environment.GetCommandLineArgs(),x=>x=="-cadiaCheck")) yield break;
            Testing=true;
            Application.runInBackground=true;
            string output=Path.GetDirectoryName(Application.consoleLogPath);
            intro=true;Capture(false);
            yield return new WaitForSecondsRealtime(1.5f);
            ScreenCapture.CaptureScreenshot(Path.Combine(output,"Title030.png"));
            yield return new WaitForSecondsRealtime(.8f);
            Begin();
            yield return new WaitForSecondsRealtime(.55f);
            ScreenCapture.CaptureScreenshot(Path.Combine(output,"Game030.png"));
            yield return new WaitForSecondsRealtime(.75f);
            var targetBuffer=RenderTexture.GetTemporary(Screen.width,Screen.height,24);
            view.targetTexture=targetBuffer;
            view.Render();
            RenderTexture.active=targetBuffer;
            var image=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            image.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);
            image.Apply();
            RenderTexture.active=null;
            view.targetTexture=null;
            RenderTexture.ReleaseTemporary(targetBuffer);
            File.WriteAllBytes(Path.Combine(output,"Cadia030.png"),image.EncodeToPNG());
            SetMenu(true);
            yield return new WaitForSecondsRealtime(.35f);
            ScreenCapture.CaptureScreenshot(Path.Combine(output,"Menu030.png"));
            yield return new WaitForSecondsRealtime(.42f);
            bool pass=Time.timeScale==0 && Application.version=="0.3.0";
            SetMenu(false);
            pass &= Time.timeScale==1 && TakeOre() && Ores.Bag.Count==1;
            Warp(new Vector3(0,.03f,1.2f),0,20);
            pass &= UseForge();Ores.Tick(7);
            pass &= UseForge() && HeatIron();Journey.Tick(3);
            pass &= HeatIron();
            Warp(new Vector3(-.68f,.03f,-.9f),0,17);
            pass &= Interact();
            yield return new WaitForSecondsRealtime(.35f);
            ScreenCapture.CaptureScreenshot(Path.Combine(output,"Smith030.png"));
            for(int index=0;index<5;index++)
            {
                pass &= Hit();
                yield return new WaitForSecondsRealtime(.39f);
            }
            Warp(new Vector3(-2.72f,.03f,.2f),-90,14);
            pass &= Interact();
            Warp(new Vector3(2.74f,.03f,.2f),90,14);
            pass &= Interact();
            Warp(new Vector3(1.16f,.03f,-1.42f),90,4);
            pass &= Interact() && Journey.sold==1 && hud.Purse.Balance>95;
            yield return new WaitForSecondsRealtime(.71f);
            ScreenCapture.CaptureScreenshot(Path.Combine(output,"Buyer030.png"));
            yield return new WaitForSecondsRealtime(.38f);
            Warp(new Vector3(-2.94f,.03f,-2.13f),40,8);
            pass &= TakeBreak();
            RestStep(5.25f);
            yield return new WaitForSecondsRealtime(.4f);
            pass &= hud.Clock.Hour==20 && LightLevel<.2f;
            ScreenCapture.CaptureScreenshot(Path.Combine(output,"Night030.png"));
            yield return new WaitForSecondsRealtime(.4f);
            Warp(new Vector3(0,.03f,-2.65f),180,0);
            pass &= Travel() && Outside;
            Debug.Log("CADIA SALE "+Journey.sold+" | "+hud.Purse.Balance);
            Debug.Log("CADIA CHECK "+pass);
            Application.Quit(pass?0:1);
        }
    }
}
#endif
