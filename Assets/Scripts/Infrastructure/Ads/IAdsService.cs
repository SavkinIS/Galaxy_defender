using System;

namespace Galaxy.Infrastructure.Ads
{
    public interface IAdsService
    {
        bool IsShowing { get; }
        bool IsRewardedReady { get; }
        
        void ShowRewarded(Action onRewarded, Action onClosed = null);
        
        void ShowInterstitial();

        void CancelPending();
    }
}