using System;
using Galaxy.Data.Infrastructure;

namespace Core.Boosts
{
    public interface IBoosterPanel
    {
        event Action<BoosterType> StateChanged;

        event Action<BoosterType> PurchaseRequested;

        int GetCount(BoosterType type);

        int GetPrice(BoosterType type);

        bool IsAvailable(BoosterType type);

        bool IsWaitingTarget(BoosterType type);

        bool CanClick(BoosterType type);

        void Click(BoosterType type);

        bool TryPurchase(BoosterType type);

        void Dispose();
    }
}
