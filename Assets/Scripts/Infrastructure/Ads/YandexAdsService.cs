using System;
using Core.Store;
using UnityEngine;
using YG;

namespace Galaxy.Infrastructure.Ads
{
    public sealed class YandexAdsService : IAdsService, IDisposable
    {
        private const string LogPrefix = "[Ads]";

        private readonly IStorePurchaseService _store;

        private Action _onRewarded;

        private Action _onClosed;

        private bool _pending;

        private bool _rewardGranted;

        public YandexAdsService(IStorePurchaseService store)
        {
            _store = store;
            YG2.onRewardAdv += HandleReward;
            YG2.onCloseRewardedAdv += HandleRewardedClosed;
            YG2.onErrorRewardedAdv += HandleRewardedError;
            YG2.onOpenAnyAdv += HandleAnyAdvOpened;
            YG2.onCloseAnyAdv += HandleAnyAdvClosed;
        }

        public bool IsShowing => _pending || YG2.nowAdsShow;

        public bool IsRewardedReady => YG2.isSDKEnabled && !YG2.nowAdsShow && !_pending;

        public void ShowRewarded(Action onRewarded, Action onClosed = null)
        {
            if (_pending)
            {
                Log.Warn($"{LogPrefix} Rewarded request is already active");
                onClosed?.Invoke();
                return;
            }
            
            if (_store != null && _store.HasNoAds)
            {
                Log.Info($"{LogPrefix} NoAds is active, reward granted without showing");
                onRewarded?.Invoke();
                return;
            }
            
            if (!YG2.isSDKEnabled || YG2.nowAdsShow)
            {
                Log.Warn($"{LogPrefix} Rewarded skipped. sdk={YG2.isSDKEnabled}, showing={YG2.nowAdsShow}");
                onClosed?.Invoke();
                return;
            }
            
            _pending = true;
            _rewardGranted = false;
            _onRewarded = onRewarded;
            _onClosed = onClosed;
            YG2.RewardedAdvShow(string.Empty);
        }

        public bool ShowInterstitial()
        {
            if (_store != null && _store.HasNoAds)
                return false;
            
            if (!YG2.isSDKEnabled || YG2.nowAdsShow)
                return false;
            
            if (!YG2.isTimerAdvCompleted)
                return false;
            
            YG2.InterstitialAdvShow();
            return true;
        }

        public void Dispose()
        {
            YG2.onRewardAdv -= HandleReward;
            YG2.onCloseRewardedAdv -= HandleRewardedClosed;
            YG2.onErrorRewardedAdv -= HandleRewardedError;
            YG2.onOpenAnyAdv -= HandleAnyAdvOpened;
            YG2.onCloseAnyAdv -= HandleAnyAdvClosed;
        }

        public void CancelPending()
        {
            if (!_pending)
                return;
            
            Action onClosed = _onClosed;
            ResetPending();
            Log.Warn($"{LogPrefix} Pending request cancelled");
            onClosed?.Invoke();
        }

        private static void HandleAnyAdvOpened()
        {
            AudioListener.pause = true;
        }

        private static void HandleAnyAdvClosed()
        {
            AudioListener.pause = false;
        }

        private void HandleReward(string id)
        {
            if (!_pending || _rewardGranted)
                return;
            _rewardGranted = true;
            Action onRewarded = _onRewarded;
            _onRewarded = null;
            onRewarded?.Invoke();
        }

        private void HandleRewardedClosed()
        {
            if (!_pending)
                return;
            bool rewarded = _rewardGranted;
            Action onClosed = _onClosed;
            ResetPending();
            if (!rewarded)
            {
                Log.Info($"{LogPrefix} Rewarded closed without reward");
                onClosed?.Invoke();
            }
        }

        private void HandleRewardedError()
        {
            if (!_pending)
                return;
            Action onClosed = _onClosed;
            ResetPending();
            Log.Warn($"{LogPrefix} Rewarded error");
            onClosed?.Invoke();
        }

        private void ResetPending()
        {
            _pending = false;
            _rewardGranted = false;
            _onRewarded = null;
            _onClosed = null;
        }
    }
}