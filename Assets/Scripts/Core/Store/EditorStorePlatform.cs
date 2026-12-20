using System;
using UnityEngine;

namespace Core.Store
{
    public sealed class EditorStorePlatform : IStorePlatform
    {
        public bool IsReady => true;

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
                Log.Info("[Store] Simulated purchase rejected: real-money purchases are disabled");
                onComplete?.Invoke(false);
                return;
            }

            if (offer == null || !offer.HasReward)
            {
                Log.Error("[Store] Simulated purchase rejected: offer is empty");
                onComplete?.Invoke(false);
                return;
            }

            Log.Info($"[Store] Simulated purchase: {offer.ProductId}");
            onComplete?.Invoke(true);
        }
    }
}
