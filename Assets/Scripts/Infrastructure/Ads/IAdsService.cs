using System;

namespace Galaxy.Infrastructure.Ads
{
    public interface IAdsService
    {
        bool IsShowing { get; }
        bool IsRewardedReady { get; }
        
        void ShowRewarded(Action onRewarded, Action onClosed = null);
        
        /// <summary>Показывает interstitial. Возвращает false, если показ не состоялся.</summary>
        bool ShowInterstitial();

        void CancelPending();
    }
}