namespace Galaxy.Infrastructure.Localization
{
    public static class LanguageExtensions
    {
        public static string ToCode(this Language language)
        {
            switch (language)
            {
                case Language.Ru: return "ru";
                case Language.Tr: return "tr";
                default: return "en";
            }
        }

        public static string ToDisplayName(this Language language)
        {
            switch (language)
            {
                case Language.Ru: return "Русский";
                case Language.Tr: return "Türkçe";
                default: return "English";
            }
        }

        public static bool TryParse(string code, out Language language)
        {
            switch (code)
            {
                case "ru":
                    language = Language.Ru;
                    return true;
                case "en":
                    language = Language.En;
                    return true;
                case "tr":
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

            if (normalized.StartsWith("ru"))
                return Language.Ru;

            if (normalized.StartsWith("tr"))
                return Language.Tr;

            return Language.En;
        }
    }
}
