using System.IO;
using UnityEditor;
using UnityEngine;

public static class SaveFolderTools
{
    private const string LogPrefix = "[Save]";

    [MenuItem("Tools/Save/Open Save Folder", false, 100)]
    public static void OpenSaveFolder()
    {
        string path = Application.persistentDataPath;

        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);

        Debug.Log($"{LogPrefix} persistentDataPath: {path}");
        EditorUtility.RevealInFinder(path);
    }
}
