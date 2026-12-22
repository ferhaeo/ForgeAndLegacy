using UnityEditor;
public class CadiaImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if(!assetPath.Contains("Resources/Cadia/"))return;
        var t=(TextureImporter)assetImporter;
        if(assetPath.Contains("Normal.")) t.textureType=TextureImporterType.NormalMap;
        t.anisoLevel=5;
    }
}
