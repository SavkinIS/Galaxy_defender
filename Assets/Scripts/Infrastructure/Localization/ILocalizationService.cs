using System;

namespace Galaxy.Infrastructure.Localization
{
    public interface ILocalizationService
    {
        Language Current { get; }

        event Action<Language> Changed;

        void SetLanguage(Language language);
        string Get(string key);
    }
}
