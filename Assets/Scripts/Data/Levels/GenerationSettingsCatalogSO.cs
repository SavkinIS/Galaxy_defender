using System;
using UnityEngine;

namespace Galaxy.Data.Levels
{
    [Serializable]
    public struct GenerationSettingsEntry
    {
        [SerializeField] private PuzzleDifficulty _difficulty;

        [SerializeField] private PuzzleGenerationSettingsSO _settings;

        public GenerationSettingsEntry(PuzzleDifficulty difficulty, PuzzleGenerationSettingsSO settings)
        {
            _difficulty = difficulty;
            _settings = settings;
        }

        public PuzzleDifficulty Difficulty => _difficulty;

        public PuzzleGenerationSettingsSO Settings => _settings;
    }

    [CreateAssetMenu(fileName = "GenerationSettingsCatalog", menuName = "Galaxy/Generation Settings Catalog")]
    public sealed class GenerationSettingsCatalogSO : ScriptableObject
    {
        [SerializeField] private GenerationSettingsEntry[] _entries = Array.Empty<GenerationSettingsEntry>();

        public int Count => _entries?.Length ?? 0;

        public bool TryGet(PuzzleDifficulty difficulty, out PuzzleGenerationSettingsSO settings)
        {
            if (_entries != null)
            {
                for (int i = 0; i < _entries.Length; i++)
                {
                    if (_entries[i].Difficulty == difficulty && _entries[i].Settings != null)
                    {
                        settings = _entries[i].Settings;
                        return true;
                    }
                }
            }

            settings = null;
            return false;
        }
    }
}
