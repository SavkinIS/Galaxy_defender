#if Payments_yg
using System;
using YG;

namespace Core.Store
{
    /// <summary>
    /// Real billing through the Yandex Games purchases module.
    /// Compiled only when the plugin module is enabled
    /// (define "Payments_yg" appears after enabling it in InfoYG).
    ///
    /// TODO after enabling the module: verify the exact signatures of
    /// YG2.Purchase / YG2.onPurchaseSuccess / YG2.onPurchaseFailed and
    /// replace the price lookup with the platform catalogue price.
    /// </summary>
    public sealed class YandexStorePlatform : IStorePlatform, IDisposable
    {
        private const string LogPrefix = "[Store] ";

        private const string PurchaseRejectedMessage = "Purchase rejected: real-money purchases are disabled";

        private const string PlatformNotReadyMessage = "Purchase rejected: platform is not ready";

        private const string PurchaseInProgressMessage = "Purchase rejected: another purchase is in progress";

        private Action<bool> _pending;

        public YandexStorePlatform()
        {
            YG2.onPurchaseSuccess += OnPurchaseSuccess;
            YG2.onPurchaseFailed += OnPurchaseFailed;
        }

        public bool IsReady => YG2.isSDKEnabled;

        public bool TryGetPrice(StoreOfferSO offer, out string price)
        {
            if (!StoreFeatureFlags.RealMoneyPurchasesEnabled)
            {
                price = string.Empty;
                return false;
            }

            price = offer != null ? offer.FallbackPrice : string.Empty;
            return !string.IsNullOrEmpty(price);
        }

        public void Purchase(StoreOfferSO offer, Action<bool> onComplete)
        {
            if (!StoreFeatureFlags.RealMoneyPurchasesEnabled)
            {
                Log.Info(LogPrefix + PurchaseRejectedMessage);
                onComplete?.Invoke(false);
                return;
            }

            if (offer == null || !offer.HasReward)
            {
                onComplete?.Invoke(false);
                return;
            }

            if (!IsReady)
            {
                Log.Error(LogPrefix + PlatformNotReadyMessage);
                onComplete?.Invoke(false);
                return;
            }

            if (_pending != null)
            {
                Log.Error(LogPrefix + PurchaseInProgressMessage);
                onComplete?.Invoke(false);
                return;
            }

            _pending = onComplete;
            YG2.PurchaseByID(offer.ProductId);
        }

        public void Dispose()
        {
            YG2.onPurchaseSuccess -= OnPurchaseSuccess;
            YG2.onPurchaseFailed -= OnPurchaseFailed;
            _pending = null;
        }

        private void OnPurchaseSuccess(string productId)
        {
            var callback = _pending;
            _pending = null;

            if (callback == null)
            {
                Log.Info($"{LogPrefix}Purchase '{productId}' confirmed without a pending request");
                return;
            }

            callback.Invoke(true);
        }

        private void OnPurchaseFailed(string productId)
        {
            var callback = _pending;
            _pending = null;
            callback?.Invoke(false);
        }
    }
}
#endif
