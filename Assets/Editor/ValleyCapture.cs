using UnityEngine;
using UnityEditor;
using ForgeAndLegacy;
using System.Collections;
using System.IO;

public static class ValleyCapture
{
    static void Survey(Workshop w,Camera cam,string folder)
    {
        const int n=2560;
        var original=cam.transform.position;
        var rotation=cam.transform.rotation;
        float previousNear=cam.nearClipPlane,previousFar=cam.farClipPlane;
        float previousSize=cam.orthographicSize,bias=QualitySettings.lodBias;
        bool mist=RenderSettings.fog;
        var paper=RenderTexture.GetTemporary(n,n,24);
        var image=new Texture2D(n,n,TextureFormat.RGB24,false);
        try
        {
            cam.transform.SetPositionAndRotation(Cadia.Point(0,339,0),Quaternion.Euler(90,0,0));
            cam.targetTexture=paper;cam.orthographic=true;cam.orthographicSize=500;
            cam.aspect=1;cam.nearClipPlane=2.5f;cam.farClipPlane=1400;
            QualitySettings.lodBias=3;RenderSettings.fog=false;w.PrepareValleyShot();
            cam.Render();RenderTexture.active=paper;
            image.ReadPixels(new Rect(0,0,n,n),0,0);image.Apply();
            File.WriteAllBytes(Path.Combine(folder,"Cadia.png"),image.EncodeToPNG());
        }
        finally
        {
            RenderTexture.active=null;cam.targetTexture=null;
            cam.orthographic=false;cam.orthographicSize=previousSize;
            cam.nearClipPlane=previousNear;cam.farClipPlane=previousFar;
            cam.ResetAspect();cam.transform.SetPositionAndRotation(original,rotation);
            RenderSettings.fog=mist;QualitySettings.lodBias=bias;
            RenderTexture.ReleaseTemporary(paper);Object.Destroy(image);
        }
    }
    public static IEnumerator Stills(Workshop w)
    {
        w.EnterValley();
        yield return null;
        w.SendMessage("LateUpdate");
        var cam=Camera.main;
        cam.transform.Find("Left").gameObject.SetActive(false);
        cam.transform.Find("Right").gameObject.SetActive(false);
        Survey(w,cam,"Logs");
        EditorApplication.Exit(0);
    }

    public static IEnumerator Record(Workshop w)
    {
        const int width=1600,height=900,rate=24;
        var folder=System.Environment.GetEnvironmentVariable("CADIA_FILM");
        if(string.IsNullOrEmpty(folder))folder="Logs/ValleyFilm";
        Directory.CreateDirectory(folder);
        var cam=Camera.main;
        var rt=RenderTexture.GetTemporary(width,height,24);
        var tex=new Texture2D(width,height,TextureFormat.RGB24,false);
        Time.captureFramerate=rate;
        w.StartTour();
        Survey(w,cam,folder);
        for(int i=0;i<Workshop.Takes*rate*Workshop.SecondsPerTake;i++)
        {
            yield return null;
            try
            {
                w.PanoramaAt(i/(float)rate);
                cam.targetTexture=rt;cam.Render();
                RenderTexture.active=rt;
                tex.ReadPixels(new Rect(0,0,width,height),0,0);tex.Apply();
                RenderTexture.active=null;cam.targetTexture=null;
                File.WriteAllBytes(Path.Combine(folder,i.ToString("D4")+".jpg"),tex.EncodeToJPG(95));
                if(i%96==0)Debug.Log("CADIA FILM "+i);
            }
            catch(System.Exception ex){Debug.LogException(ex);EditorApplication.Exit(1);yield break;}
        }
        Time.captureFramerate=0;
        RenderTexture.ReleaseTemporary(rt);Object.Destroy(tex);
        EditorApplication.Exit(0);
    }
}
