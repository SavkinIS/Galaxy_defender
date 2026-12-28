using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class BootScenePlayMode
{
    private const string BootScenePath = "Assets/Scenes/Boot.unity";

    private const string LogPrefix = "[BootScenePlayMode]";

    static BootScenePlayMode()
    {
        EditorApplication.delayCall += Apply;
    }

    private static void Apply()
    {
        SceneAsset bootScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(BootScenePath);

        if (bootScene == null)
        {
            Debug.LogWarning($"{LogPrefix} Scene is missing at {BootScenePath}");
            return;
        }

        if (EditorSceneManager.playModeStartScene == bootScene)
            return;

        EditorSceneManager.playModeStartScene = bootScene;
    }
}
