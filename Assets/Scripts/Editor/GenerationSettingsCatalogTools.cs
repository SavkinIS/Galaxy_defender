using System.Collections.Generic;
using System.IO;
using Galaxy.Data.Levels;
using UnityEditor;
using UnityEngine;

public static class GenerationSettingsCatalogTools
{
    private const string SettingsFolder = "Assets/Data/GenerationSettings";
    private const string CatalogFolder = "Assets/Resources";
    private const string CatalogPath = CatalogFolder + "/GenerationSettingsCatalog.asset";

    [MenuItem("Tools/Galaxy/Rebuild Generation Settings Catalog")]
    public static void Rebuild()
    {
        var catalog = AssetDatabase.LoadAssetAtPath<GenerationSettingsCatalogSO>(CatalogPath);

        if (catalog == null)
        {
            if (!Directory.Exists(CatalogFolder))
                Directory.CreateDirectory(CatalogFolder);

            catalog = ScriptableObject.CreateInstance<GenerationSettingsCatalogSO>();
            AssetDatabase.CreateAsset(catalog, CatalogPath);
        }

        var known = new Dictionary<PuzzleDifficulty, string>
        {
            { PuzzleDifficulty.Training, "Training" },
            { PuzzleDifficulty.Easy, "Easy" },
            { PuzzleDifficulty.Medium, "Normal" },
            { PuzzleDifficulty.Hard, "Hard" },
            { PuzzleDifficulty.Hardcore, "Hardcore" }
        };

        var entries = new List<GenerationSettingsEntry>();

        foreach (var pair in known)
        {
            string path = $"{SettingsFolder}/{pair.Value}.asset";
            var settings = AssetDatabase.LoadAssetAtPath<PuzzleGenerationSettingsSO>(path);

            if (settings == null)
            {
                Debug.LogWarning($"[GenerationSettings] Not found: {path}");
                continue;
            }

            entries.Add(new GenerationSettingsEntry(pair.Key, settings));
        }

        var serialized = new SerializedObject(catalog);
        var array = serialized.FindProperty("_entries");
        array.arraySize = entries.Count;

        for (int i = 0; i < entries.Count; i++)
        {
            var element = array.GetArrayElementAtIndex(i);
            element.FindPropertyRelative("_difficulty").intValue = (int)entries[i].Difficulty;
            element.FindPropertyRelative("_settings").objectReferenceValue = entries[i].Settings;
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(catalog);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"[GenerationSettings] Catalog rebuilt: {entries.Count} entries at {CatalogPath}");
    }
}
