using Galaxy.Data.Infrastructure;

namespace Core.Boosts
{
    public interface IBoosterPurchaseService
    {
        int GetPrice(BoosterType type);

        int GetMaxCount(BoosterType type);

        int GetCount(BoosterType type);

        bool HasConfig(BoosterType type);

        bool IsAvailable(BoosterType type);

        bool CanPurchase(BoosterType type);

        bool TryPurchase(BoosterType type);
    }
}
