using System;
using System.IO;
using ForgeAndLegacy;
using UnityEditor;
using UnityEngine;

public static class IdentityChecks
{
    [MenuItem("Cadia/Oyun kimliğini aç")]
    public static void SelectIdentity()
    {
        var asset=AssetDatabase.LoadAssetAtPath<GameIdentity>(GameIdentity.AssetPath);
        if(!asset)
        {
            if(File.Exists(GameIdentity.AssetPath))throw new InvalidDataException("Oyun kimliği okunamıyor.");
            asset=ScriptableObject.CreateInstance<GameIdentity>();
            AssetDatabase.CreateAsset(asset,GameIdentity.AssetPath);
            AssetDatabase.SaveAssets();
        }
        Selection.activeObject=asset;
        EditorGUIUtility.PingObject(asset);
    }

    public static GameIdentity Validate()
    {
        Workshop.LoadTown();
        var id=AssetDatabase.LoadAssetAtPath<GameIdentity>(GameIdentity.AssetPath);
        if(!id)throw new FileNotFoundException(GameIdentity.AssetPath);
        var problem=id.Problem();
        if(problem!=null)throw new InvalidDataException(problem);
        return id;
    }

    [MenuItem("Cadia/Oyun kimliğini denetle")]
    public static void Check()
    {
        SelectIdentity();
        var source=Validate();
        var test=UnityEngine.Object.Instantiate(source);
        var picture=new Texture2D(4,5);
        int n=0;
        void Require(bool ok,string label)
        {
            if(!ok)throw new Exception("Identity check failed: "+label);
            n++;
        }
        try
        {
            Require(Resources.Load<GameIdentity>(GameIdentity.ResourceName)==source,"runtime asset");
            test.firstLine="Deneme";
            test.secondLine="";
            test.logo=picture;
            Require(test.Title=="Deneme" && test.logo==picture,"single line and artwork");
            test.secondLine="Adı";
            Require(test.Title=="Deneme Adı","two lines");
            int mask=0;
            for(int i=0;i<Guilds.Count;i++)
            {
                var group=Guilds.Get(i).group;
                var look=test.Group(i);
                look.title="Deneme "+i;
                look.shortName="";
                look.sign="İşaret "+i;
                Require(test.NameOf(group)==look.title && test.Group(group).sign==look.sign,"linked titles "+i);
                look.shortName="Kısa "+i;
                Require(test.NameOf(group)==look.shortName,"short label "+i);
                mask|=1<<Guilds.Of(Guilds.FirstHost+i);
                Require(Guilds.Met(mask,i),"discovery "+i);
            }
            Require(test.Problem()==null,"valid overrides");
            test.smiths.artwork=picture;
            test.miners.artwork=picture;
            Require(test.Problem()!=null,"duplicate artwork");
            test.miners.artwork=null;
            test.miners.symbol=GameIdentity.Symbol.Picks;
            test.miners.fabric=Color.magenta;
            test.guard.sign=test.merchants.sign;
            Require(test.Problem()!=null,"duplicate sign");
            test.guard.sign="";
            Require(test.Problem()!=null,"missing sign");
            Require(test.NameOf(Party.Draven)==Fellowship.Name(Party.Draven),"unrelated identities");
            Require(test.ambience!=source.ambience && test.birds!=source.birds,"independent theme copies");
            Require(source.Problem()==null,"source intact");
            Debug.Log("IDENTITY CHECK PASS "+n);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(test);
            UnityEngine.Object.DestroyImmediate(picture);
        }
    }
}
