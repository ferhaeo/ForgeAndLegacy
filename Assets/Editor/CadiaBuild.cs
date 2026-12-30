using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using System.IO;

public static class CadiaBuild
{
    public static void Windows()
    {
        // An upgraded editor cache can keep the default importer for URT files.
        const string mask="Packages/com.unity.render-pipelines.core/Editor/Lighting/ProbeVolume/RenderingLayerMask/TraceRenderingLayerMask.urtshader";
        if(!AssetDatabase.LoadAssetAtPath<ComputeShader>(mask) || !AssetDatabase.LoadAssetAtPath<RayTracingShader>(mask))
            AssetDatabase.ImportAsset(mask,ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
        var identity=IdentityChecks.Validate();
        string file=identity.windowsFile;
        if(string.IsNullOrWhiteSpace(file) || file.Length>80 || file!=file.Trim() ||
            file.IndexOfAny(Path.GetInvalidFileNameChars())>=0 || file.Contains(".") || file.Contains("/") || file.Contains("\\"))
            throw new InvalidDataException("Windows için uzantısız bir dosya adı girin.");
        var dest=System.Environment.GetEnvironmentVariable("CADIA_BUILD");
        if(string.IsNullOrEmpty(dest)) dest=Path.GetFullPath("Builds/Windows");
        Directory.CreateDirectory(dest);
        if(!AssetDatabase.IsValidFolder("Assets/Resources")) AssetDatabase.CreateFolder("Assets","Resources");
        foreach(string key in new[]{"Lit","Unlit"})
        {
            string path="Assets/Resources/Cadia"+key+".mat";
            if(!AssetDatabase.LoadAssetAtPath<Material>(path))
                AssetDatabase.CreateAsset(new Material(Shader.Find("Universal Render Pipeline/"+key)),path);
        }
        AssetDatabase.SaveAssets();
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth=1280;
        PlayerSettings.defaultScreenHeight=720;
        PlayerSettings.resizableWindow=true;
        var preview=System.Environment.GetEnvironmentVariable("CADIA_FIRST_DAY")=="1";
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=new[]{"Assets/Scenes/Workshop.unity"},
            locationPathName=Path.Combine(dest,file+".exe"),
            target=BuildTarget.StandaloneWindows64,
            extraScriptingDefines=preview?new[]{"CADIA_FIRST_DAY"}:System.Array.Empty<string>()
        });
        Debug.Log("CADIA BUILD "+report.summary.result+" "+report.summary.totalErrors);
        if(report.summary.result!=BuildResult.Succeeded) throw new System.Exception("Windows build failed");
    }
}
