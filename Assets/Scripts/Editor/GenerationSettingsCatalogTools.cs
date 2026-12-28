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

    private const string AssetExtension = ".asset";

    private const string EntriesPropertyName = "_entries";

    private const string DifficultyPropertyName = "_difficulty";

    private const string SettingsPropertyName = "_settings";

    private const string TrainingSettingsName = "Training";

    private const string EasySettingsName = "Easy";

    private const string NormalSettingsName = "Normal";

    private const string HardSettingsName = "Hard";

    private const string HardcoreSettingsName = "Hardcore";

    private const string LogPrefix = "[GenerationSettings]";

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
            { PuzzleDifficulty.Training, TrainingSettingsName },
            { PuzzleDifficulty.Easy, EasySettingsName },
            { PuzzleDifficulty.Medium, NormalSettingsName },
            { PuzzleDifficulty.Hard, HardSettingsName },
            { PuzzleDifficulty.Hardcore, HardcoreSettingsName }
        };

        var entries = new List<GenerationSettingsEntry>();

        foreach (var pair in known)
        {
            string path = $"{SettingsFolder}/{pair.Value}{AssetExtension}";
            var settings = AssetDatabase.LoadAssetAtPath<PuzzleGenerationSettingsSO>(path);

            if (settings == null)
            {
                Debug.LogWarning($"{LogPrefix} Not found: {path}");
                continue;
            }

            entries.Add(new GenerationSettingsEntry(pair.Key, settings));
        }

        var serialized = new SerializedObject(catalog);
        var array = serialized.FindProperty(EntriesPropertyName);
        array.arraySize = entries.Count;

        for (int i = 0; i < entries.Count; i++)
        {
            var element = array.GetArrayElementAtIndex(i);
            element.FindPropertyRelative(DifficultyPropertyName).intValue = (int)entries[i].Difficulty;
            element.FindPropertyRelative(SettingsPropertyName).objectReferenceValue = entries[i].Settings;
        }

        serialized.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(catalog);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"{LogPrefix} Catalog rebuilt: {entries.Count} entries at {CatalogPath}");
    }
}
