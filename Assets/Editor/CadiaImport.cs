using UnityEditor;
public class CadiaImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if(!assetPath.Contains("Resources/Cadia/"))return;
        var t=(TextureImporter)assetImporter;
        if(assetPath.Contains("Normal.")) t.textureType=TextureImporterType.NormalMap;
        t.anisoLevel=5;
        if(assetPath.EndsWith("/MorningPost.png") || assetPath.EndsWith("/Folio.png") || assetPath.EndsWith("/Woodcuts.png"))
        {
            t.npotScale=TextureImporterNPOTScale.None;
            t.textureCompression=TextureImporterCompression.Uncompressed;
            t.mipmapEnabled=false;
            t.wrapMode=UnityEngine.TextureWrapMode.Clamp;
            if(assetPath.EndsWith("/Woodcuts.png"))t.alphaSource=TextureImporterAlphaSource.FromGrayScale;
        }
    }
    void OnPostprocessTexture(UnityEngine.Texture2D image)
    {
        if(assetPath!="Assets/Resources/Cadia/Woodcuts.png")return;
        var pixels=image.GetPixels32();
        for(int i=0;i<pixels.Length;i++)
        {
            var p=pixels[i];
            pixels[i]=new UnityEngine.Color32(55,25,10,(byte)UnityEngine.Mathf.Clamp((250-p.g)*1.17f,0,255));
        }
        image.SetPixels32(pixels);
    }
}
