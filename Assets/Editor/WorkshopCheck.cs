using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using ForgeAndLegacy;

public static class WorkshopCheck
{
    [MenuItem("Forge and Legacy/Verify Workshop")]
    public static void Run()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Workshop.unity", OpenSceneMode.Additive);
        try
        {
            foreach (var obj in scene.GetRootGameObjects())
                if (obj.name == "Prototype" && obj.GetComponent<PrototypeHud>() != null)
                {
                    Debug.Log("Workshop HUD verified");
                    return;
                }
            throw new System.Exception("PrototypeHud missing");
        }
        finally { EditorSceneManager.CloseScene(scene, true); }
    }
}
