using System;
using UnityEngine;

namespace Core.Store
{
    public sealed class EditorStorePlatform : IStorePlatform
    {
        private const string LogPrefix = "[Store] ";

        private const string SimulatedPurchaseRejectedMessage = "Simulated purchase rejected: real-money purchases are disabled";

        private const string EmptyOfferMessage = "Simulated purchase rejected: offer is empty";

        private const string SimulatedPurchasePrefix = "Simulated purchase: ";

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
                Log.Info(LogPrefix + SimulatedPurchaseRejectedMessage);
                onComplete?.Invoke(false);
                return;
            }

            if (offer == null || !offer.HasReward)
            {
                Log.Error(LogPrefix + EmptyOfferMessage);
                onComplete?.Invoke(false);
                return;
            }

            Log.Info($"{LogPrefix}{SimulatedPurchasePrefix}{offer.ProductId}");
            onComplete?.Invoke(true);
        }
    }
}
