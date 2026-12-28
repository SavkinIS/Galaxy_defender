using System;
using YG;

namespace Galaxy.Infrastructure.Platform
{
    public class YandexPlatformService : IPlatformService
    {
        private const string RussianLocaleCode = "ru-RU";

        private const string MobilePlatformMarker = "mobile";

        public YandexPlatformService()
        {
            YG2.onGetSDKData += OnSdkReady;
            if (YG2.isSDKEnabled)
                OnSdkReady();
        }

        public event Action Ready;

        public bool IsReady => YG2.isSDKEnabled;

        public string Language { get;} = RussianLocaleCode;

        public bool IsMobile => YG2.platform.Contains(MobilePlatformMarker, StringComparison.InvariantCultureIgnoreCase);

        public void NotifyGameReady()
        {
            if (YG2.isSDKEnabled)
            {
                YG2.GameReadyAPI();
                return;
            }

            YG2.onGetSDKData -= OnSdkDataForGameReady;
            YG2.onGetSDKData += OnSdkDataForGameReady;
        }

        private void OnSdkDataForGameReady()
        {
            YG2.onGetSDKData -= OnSdkDataForGameReady;
            YG2.GameReadyAPI();
        }

        private void OnSdkReady()
        {
            YG2.onGetSDKData -= OnSdkReady;
            Ready?.Invoke();
        }
    }
}