using Galaxy.Infrastructure.Tutorial;
using UnityEngine;

namespace Galaxy.Infrastructure.Ads
{
    public interface IInterstitialAdScheduler
    {
        void NotifyWin();

        void TryShowAfterWin();
    }

    public sealed class InterstitialAdScheduler : IInterstitialAdScheduler
    {
        private const double FirstDelaySeconds = 5 * 60d;

        private const double CooldownSeconds = 2 * 60d;

        private const string LogPrefix = "[Ads]";

        private readonly IAdsService _ads;

        private readonly ITutorialProgress _tutorialProgress;

        private readonly double _sessionStart;

        private double _lastShownAt = double.NegativeInfinity;

        private bool _winPending;

        public InterstitialAdScheduler(IAdsService ads, ITutorialProgress tutorialProgress)
        {
            _ads = ads;
            _tutorialProgress = tutorialProgress;
            _sessionStart = Time.realtimeSinceStartupAsDouble;
        }

        public void NotifyWin()
        {
            _winPending = true;
        }

        public void TryShowAfterWin()
        {
            if (!_winPending)
                return;

            _winPending = false;

            double now = Time.realtimeSinceStartupAsDouble;

            if (now - _sessionStart < FirstDelaySeconds)
            {
                Log.Info($"{LogPrefix} Interstitial skipped: session time {now - _sessionStart:0}s");
                return;
            }

            if (now - _lastShownAt < CooldownSeconds)
            {
                Log.Info($"{LogPrefix} Interstitial skipped: cooldown {now - _lastShownAt:0}s");
                return;
            }

            if (!AllBoostersObtained())
            {
                Log.Info($"{LogPrefix} Interstitial skipped: not all boosters obtained");
                return;
            }

            if (_ads == null || !_ads.ShowInterstitial())
                return;

            _lastShownAt = now;
        }

        private bool AllBoostersObtained()
            => _tutorialProgress != null && _tutorialProgress.IsCompleted(TutorialBlock.AllBoosters);
    }
}
