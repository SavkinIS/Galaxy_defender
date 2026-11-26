using System;
using Galaxy.Infrastructure.Platform;

namespace Galaxy.Infrastructure.Localization
{
    public sealed class LocalizationService : ILocalizationService
    {
        private readonly ISaveService _saveService;
        private readonly LocalizationTableSO _table;

        public Language Current { get; private set; }

        public event Action<Language> Changed;

        public LocalizationService(ISaveService saveService, IPlatformService platformService,
            LocalizationTableSO table)
        {
            _saveService = saveService;
            _table = table;

            SaveData data = _saveService.GetSaveData();

            Current = LanguageExtensions.TryParse(data.Language, out Language saved)
                ? saved
                : LanguageExtensions.FromPlatformCode(platformService?.Language);

            if (string.IsNullOrEmpty(data.Language))
                data.Language = Current.ToCode();
        }

        public void SetLanguage(Language language)
        {
            if (Current == language)
                return;

            Current = language;

            SaveData data = _saveService.GetSaveData();
            data.Language = language.ToCode();
            _saveService.Save();

            Changed?.Invoke(language);
        }

        public string Get(string key)
        {
            if (string.IsNullOrEmpty(key))
                return string.Empty;

            if (_table != null && _table.TryGet(key, Current, out string value))
                return value;

            return key;
        }
    }
}
