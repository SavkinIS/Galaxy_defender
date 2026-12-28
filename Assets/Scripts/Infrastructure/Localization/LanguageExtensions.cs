namespace Galaxy.Infrastructure.Localization
{
    public static class LanguageExtensions
    {
        private const string RussianCode = "ru";

        private const string EnglishCode = "en";

        private const string TurkishCode = "tr";

        private const string RussianDisplayName = "Русский";

        private const string EnglishDisplayName = "English";

        private const string TurkishDisplayName = "Türkçe";

        public static string ToCode(this Language language)
        {
            switch (language)
            {
                case Language.Ru: return RussianCode;
                case Language.Tr: return TurkishCode;
                default: return EnglishCode;
            }
        }

        public static string ToDisplayName(this Language language)
        {
            switch (language)
            {
                case Language.Ru: return RussianDisplayName;
                case Language.Tr: return TurkishDisplayName;
                default: return EnglishDisplayName;
            }
        }

        public static bool TryParse(string code, out Language language)
        {
            switch (code)
            {
                case RussianCode:
                    language = Language.Ru;
                    return true;
                case EnglishCode:
                    language = Language.En;
                    return true;
                case TurkishCode:
                    language = Language.Tr;
                    return true;
                default:
                    language = Language.En;
                    return false;
            }
        }

        public static Language FromPlatformCode(string platformCode)
        {
            if (string.IsNullOrEmpty(platformCode))
                return Language.En;

            string normalized = platformCode.Trim().ToLowerInvariant();

            if (normalized.StartsWith(RussianCode))
                return Language.Ru;

            if (normalized.StartsWith(TurkishCode))
                return Language.Tr;

            return Language.En;
        }
    }
}
