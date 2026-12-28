using System;
using System.Collections.Generic;
using Galaxy.Infrastructure.Platform;
using UnityEngine;

namespace Galaxy.Infrastructure.Localization
{
    
    public static class LocalizationService
    {
        private const string LogPrefix = "[Localization]";

        private static readonly Dictionary<(string Key, Language Language), string> Overrides = new();

        private static readonly List<string> CachedKeys = new();

#if UNITY_EDITOR
        private static readonly HashSet<string> ReportedMissingKeys = new();
#endif

        private static LocalizationTableSO _table;

        private static ISaveService _saveService;

        public static event Action<Language> Changed;

        public static Language Current { get; private set; } = Language.En;

        public static bool IsInitialized => _table != null;

        public static IReadOnlyList<string> Keys
        {
            get
            {
                if (CachedKeys.Count == 0 && _table != null)
                {
                    IReadOnlyList<LocalizationTableSO.Entry> entries = _table.Entries;

                    for (int i = 0; i < entries.Count; i++)
                    {
                        LocalizationTableSO.Entry entry = entries[i];

                        if (entry != null && !string.IsNullOrEmpty(entry.Key))
                            CachedKeys.Add(entry.Key);
                    }
                }

                return CachedKeys;
            }
        }

        public static int OverrideCount => Overrides.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Overrides.Clear();
            CachedKeys.Clear();
            _table = null;
            _saveService = null;
            Current = Language.En;
            Changed = null;
#if UNITY_EDITOR
            ReportedMissingKeys.Clear();
#endif
        }

        public static void Initialize(LocalizationTableSO table, ISaveService saveService,
            IPlatformService platformService)
        {
            _table = table != null ? table : ScriptableObject.CreateInstance<LocalizationTableSO>();
            _saveService = saveService;
            CachedKeys.Clear();

            SaveData data = saveService?.GetSaveData() ?? new SaveData();

            Current = LanguageExtensions.TryParse(data.Language, out Language saved)
                ? saved
                : LanguageExtensions.FromPlatformCode(platformService?.Language);

            if (string.IsNullOrEmpty(data.Language))
                data.Language = Current.ToCode();

            Refresh();
        }

        public static void SetLanguage(Language language)
        {
            if (Current == language)
                return;

            Current = language;

            SaveData data = _saveService?.GetSaveData();

            if (data != null)
            {
                data.Language = language.ToCode();
                _saveService.Save();
            }

            Refresh();
        }

        public static string Get(string key)
        {
            if (string.IsNullOrEmpty(key))
                return string.Empty;

            if (Overrides.TryGetValue((key, Current), out string overridden))
                return overridden;

            if (_table != null && _table.TryGet(key, Current, out string value))
                return value;

#if UNITY_EDITOR
            if (ReportedMissingKeys.Add(key))
                Log.Warn($"{LogPrefix} Missing key '{key}' for language {Current}. Key will be shown as is.");
#endif
            return key;
        }

        public static string Format(string key, params object[] args)
        {
            string format = Get(key);

            if (args == null || args.Length == 0)
                return format;

            try
            {
                return string.Format(format, args);
            }
            catch (FormatException exception)
            {
                Log.Warn($"{LogPrefix} Bad format for '{key}': {exception.Message}");
                return format;
            }
        }

        public static bool TryGetValue(string key, Language language, out string value)
        {
            if (Overrides.TryGetValue((key, language), out value))
                return true;

            if (_table != null && _table.TryGet(key, language, out value))
                return true;

            value = null;
            return false;
        }

        public static bool HasOverride(string key, Language language)
            => Overrides.ContainsKey((key, language));

        public static void SetOverride(string key, Language language, string value)
        {
            if (string.IsNullOrEmpty(key))
                return;

            Overrides[(key, language)] = value ?? string.Empty;
            Refresh();
        }

        public static void ClearOverride(string key, Language language)
        {
            if (Overrides.Remove((key, language)))
                Refresh();
        }

        public static void ClearAllOverrides()
        {
            if (Overrides.Count == 0)
                return;

            Overrides.Clear();
            Refresh();
        }

        public static void Refresh() => Changed?.Invoke(Current);

        public static void SaveToTable()
        {
#if UNITY_EDITOR
            if (_table == null || Overrides.Count == 0)
                return;

            int saved = 0;

            foreach (KeyValuePair<(string Key, Language Language), string> pair in Overrides)
            {
                if (_table.TrySetValue(pair.Key.Key, pair.Key.Language, pair.Value))
                    saved++;
            }

            UnityEditor.EditorUtility.SetDirty(_table);
            UnityEditor.AssetDatabase.SaveAssets();

            Overrides.Clear();
            Log.Info($"{LogPrefix} {saved} text(s) saved to the table asset.");
#endif
        }
    }
}
