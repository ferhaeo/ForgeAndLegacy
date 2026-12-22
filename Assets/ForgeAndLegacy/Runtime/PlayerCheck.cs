#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEngine;

namespace ForgeAndLegacy
{
    public sealed partial class Workshop
    {
        // A background player can have no swap-chain image. Always read the game camera.
        void CaptureFrame(string path)
        {
            const int width=1440,height=810;
            var previous=RenderTexture.active;
            var destination=view.targetTexture;
            var buffer=RenderTexture.GetTemporary(width,height,24);
            var image=new Texture2D(width,height,TextureFormat.RGB24,false);
            try
            {
                view.targetTexture=buffer;
                view.Render();
                RenderTexture.active=buffer;
                image.ReadPixels(new Rect(0,0,width,height),0,0);
                image.Apply();
                File.WriteAllBytes(path,image.EncodeToPNG());
            }
            finally
            {
                view.targetTexture=destination;
                RenderTexture.active=previous;
                RenderTexture.ReleaseTemporary(buffer);
                Destroy(image);
            }
        }
        IEnumerator Start()
        {
            if(!System.Array.Exists(System.Environment.GetCommandLineArgs(),x=>x=="-cadiaCheck")) yield break;
            Testing=true;
            Application.runInBackground=true;
            string output=Path.GetDirectoryName(Application.consoleLogPath);
            intro=true;Capture(false);
            yield return new WaitForSecondsRealtime(1.5f);
            CaptureFrame(Path.Combine(output,"Title031.png"));
            yield return new WaitForSecondsRealtime(.8f);
            bool models=true;
            for(int i=0;i<2;i++)
            {
                ShowPortrait(i);
                yield return new WaitForSecondsRealtime(.6f);
                models &= portraitIndex==i && sitter.GetComponent<Animator>().avatar.isHuman && marker.activeSelf==(i==1);
                CaptureFrame(Path.Combine(output,i==0?"Eren031.png":"Usta031.png"));
                desiredFraming=1;
                desiredOrbit=i==0?-12:9;
                yield return new WaitForSecondsRealtime(.6f);
                models &= framing>.9f;
                CaptureFrame(Path.Combine(output,i==0?"ErenFull031.png":"UstaFull031.png"));
            }
            ShowPortrait(-1);
            models &= !marker.activeSelf && view.fieldOfView==67 && !portraitKey.enabled;
            Debug.Log("CADIA PORTRAITS "+models);
            Begin();
            yield return new WaitForSecondsRealtime(.55f);
            CaptureFrame(Path.Combine(output,"Game031.png"));
            yield return new WaitForSecondsRealtime(.75f);
            SetMenu(true);
            yield return new WaitForSecondsRealtime(.35f);
            CaptureFrame(Path.Combine(output,"Menu031.png"));
            yield return new WaitForSecondsRealtime(.42f);
            bool pass=models && Time.timeScale==0 && Application.version=="0.3.1";
            SetMenu(false);
            pass &= Time.timeScale==1 && TakeOre() && Ores.Bag.Count==1;
            Warp(new Vector3(0,.03f,1.2f),0,20);
            pass &= UseForge();Ores.Tick(7);
            pass &= UseForge() && HeatIron();Journey.Tick(3);
            pass &= HeatIron();
            Warp(new Vector3(-.68f,.03f,-.9f),0,17);
            pass &= Interact();
            yield return new WaitForSecondsRealtime(.35f);
            CaptureFrame(Path.Combine(output,"Smith031.png"));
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
            CaptureFrame(Path.Combine(output,"Buyer031.png"));
            yield return new WaitForSecondsRealtime(.38f);
            Warp(new Vector3(-2.94f,.03f,-2.13f),40,8);
            pass &= TakeBreak();
            RestStep(5.25f);
            yield return new WaitForSecondsRealtime(.4f);
            pass &= hud.Clock.Hour==20 && LightLevel<.2f;
            CaptureFrame(Path.Combine(output,"Night031.png"));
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
