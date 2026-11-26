using System;
using System.Collections.Generic;
using UnityEngine;

namespace Galaxy.Infrastructure.Localization
{
    [CreateAssetMenu(menuName = "Galaxy/Localization Table", fileName = "LocalizationTable")]
    public sealed class LocalizationTableSO : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            public string Key;
            [TextArea] public string Ru;
            [TextArea] public string En;
            [TextArea] public string Tr;
        }

        [SerializeField] private List<Entry> _entries = new();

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
    }
}
