using System;
using Galaxy.Data.Infrastructure;
using Galaxy.Infrastructure.Boosters;

namespace Core.Boosts
{
    public sealed class BoosterShopController : IBoosterPanel, IDisposable
    {
        private readonly IBoosterPurchaseService _purchase;
        private readonly IBoosterInventoryService _inventory;

        public BoosterShopController(IBoosterPurchaseService purchase, IBoosterInventoryService inventory)
        {
            _purchase = purchase;
            _inventory = inventory;

            if (_inventory != null)
                _inventory.Changed += OnInventoryChanged;
        }

        public event Action<BoosterType> StateChanged;
        public event Action<BoosterType> PurchaseRequested;

        public int GetCount(BoosterType type)
        {
            return _purchase != null ? _purchase.GetCount(type) : 0;
        }

        public int GetPrice(BoosterType type)
        {
            return _purchase != null ? _purchase.GetPrice(type) : 0;
        }

        public bool IsAvailable(BoosterType type)
        {
            return _purchase != null && _purchase.IsAvailable(type);
        }

        public bool IsWaitingTarget(BoosterType type)
        {
            return false;
        }

        public bool CanClick(BoosterType type)
        {
            return _purchase != null && _purchase.CanPurchase(type);
        }

        public void Click(BoosterType type)
        {
            if (!CanClick(type))
                return;

            PurchaseRequested?.Invoke(type);
        }

        public bool TryPurchase(BoosterType type)
        {
            var purchased = _purchase != null && _purchase.TryPurchase(type);

            if (purchased)
                Notify(type);

            return purchased;
        }

        public void Dispose()
        {
            if (_inventory != null)
                _inventory.Changed -= OnInventoryChanged;
        }

        private void OnInventoryChanged(BoosterType type, int count)
        {
            Notify(type);
        }

        private void Notify(BoosterType type)
        {
            StateChanged?.Invoke(type);
        }
    }
}
