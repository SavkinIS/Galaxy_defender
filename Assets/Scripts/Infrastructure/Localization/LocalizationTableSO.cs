using System;
using System.Collections.Generic;
using UnityEngine;

namespace Galaxy.Infrastructure.Localization
{
    [CreateAssetMenu(menuName = "Galaxy/Localization Table", fileName = "LocalizationTable")]
    public sealed class LocalizationTableSO : ScriptableObject
    {
        [SerializeField] private List<Entry> _entries = new();

        public IReadOnlyList<Entry> Entries => _entries;

        public bool TryGetEntry(string key, out Entry entry)
        {
            entry = null;

            if (string.IsNullOrEmpty(key))
                return false;

            for (int i = 0; i < _entries.Count; i++)
            {
                Entry candidate = _entries[i];

                if (candidate == null || candidate.Key != key)
                    continue;

                entry = candidate;
                return true;
            }

            return false;
        }

        public bool TrySetValue(string key, Language language, string value)
        {
            if (TryGetEntry(key, out Entry entry) == false)
                return false;

            switch (language)
            {
                case Language.Ru:
                    entry.Ru = value;
                    break;
                case Language.Tr:
                    entry.Tr = value;
                    break;
                default:
                    entry.En = value;
                    break;
            }

            return true;
        }

        public bool TryGet(string key, Language language, out string value)
        {
            value = null;

            if (string.IsNullOrEmpty(key))
                return false;

            for (int i = 0; i < _entries.Count; i++)
            {
                Entry entry = _entries[i];

                if (entry == null || entry.Key != key)
                    continue;

                value = language switch
                {
                    Language.Ru => entry.Ru,
                    Language.Tr => entry.Tr,
                    _ => entry.En
                };

                if (string.IsNullOrEmpty(value))
                    value = !string.IsNullOrEmpty(entry.En) ? entry.En : entry.Ru;

                return !string.IsNullOrEmpty(value);
            }

            return false;
        }

        [Serializable]
        public sealed class Entry
        {
            public string Key;

            [TextArea] public string Ru;

            [TextArea] public string En;

            [TextArea] public string Tr;
        }
    }
}
