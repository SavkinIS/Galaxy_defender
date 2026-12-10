using System;
using System.Collections.Generic;
using Galaxy.Data.Infrastructure;
using Galaxy.Infrastructure.Boosters;
using Galaxy.Infrastructure.Levels;
using Galaxy.Infrastructure.Tutorial;
using UnityEngine;

namespace Core.Boosts
{
    public sealed class BoosterUsageController : IBoosterPanel, IDisposable
    {
        private readonly Dictionary<BoosterType, IBooster> _boosters =
            new Dictionary<BoosterType, IBooster>();
        private readonly Dictionary<BoosterType, BoosterConfigSO> _configs =
            new Dictionary<BoosterType, BoosterConfigSO>();
        private readonly IBoosterInventoryService _inventory;
        private readonly IBoosterPurchaseService _purchase;
        private readonly BoosterContext _context;
        private readonly ILevelProgressService _progress;
        private readonly ITutorialProgress _tutorialProgress;
        private IBooster _active;

        public BoosterUsageController(BoosterCatalogSO catalog,
            IBoosterPurchaseService purchase, BoosterContext context, IBoosterInventoryService inventory,
            ILevelProgressService progress = null, ITutorialProgress tutorialProgress = null)
        {
            _purchase = purchase;
            _inventory = inventory;
            _context = context;
            _progress = progress;
            _tutorialProgress = tutorialProgress;

            IReadOnlyList<BoosterConfigSO> configs = catalog != null ? catalog.Boosters : null;

            if (configs != null)
            {
                for (var index = 0; index < configs.Count; index++)
                {
                    var config = configs[index];
                    if (config == null)
                        continue;

                    if (_progress != null && config.UnlockLevel > _progress.CurrentLevel)
                        continue;

                    var booster = BoosterFactory.Create(config, context);
                    if (booster == null)
                        continue;

                    if (_boosters.ContainsKey(config.Type))
                    {
                        Debug.LogWarning(
                            $"[Boosters] Duplicate config for type {config.Type}: " +
                            $"'{config.name}' is ignored.", config);
                        continue;
                    }

                    _configs[config.Type] = config;
                    _boosters[config.Type] = booster;

                    if (_inventory != null && !_inventory.TryGet(config.Type, out _))
                    {
                        var alreadyGranted = _tutorialProgress != null
                            && _tutorialProgress.IsBoosterGranted(config.Type);

                        if (!alreadyGranted)
                        {
                            _inventory.Set(config.Type, config.StartCount);
                            _tutorialProgress?.MarkBoosterGranted(config.Type);
                        }
                    }
                }
            }

            if (_inventory != null)
                _inventory.Changed += OnInventoryChanged;
        }

        public event Action<BoosterType> StateChanged;
        public event Action<BoosterType> PurchaseRequested;
        public event Action<BoosterType> Applied;

        public IReadOnlyCollection<BoosterType> Types => _boosters.Keys;

        public int GetCount(BoosterType type)
        {
            return _inventory != null ? _inventory.Get(type) : 0;
        }

        public int GetPrice(BoosterType type)
        {
            return _configs.TryGetValue(type, out var config) && config != null ? config.Price : 0;
        }

        public bool IsAvailable(BoosterType type)
        {
            return _boosters.ContainsKey(type);
        }

        public int GetMaxCount(BoosterType type)
        {
            return _configs.TryGetValue(type, out var config) && config != null ? config.MaxCount : 0;
        }

        public bool IsWaitingTarget(BoosterType type)
        {
            return _active != null && _active.Type == type;
        }

        public bool CanClick(BoosterType type)
        {
            if (!_boosters.TryGetValue(type, out var booster) || booster == null)
                return false;

            if (_active != null && _active.Type == type)
                return true;

            if (GetCount(type) > 0)
                return booster.CanApply();

            return _purchase != null && _purchase.CanPurchase(type);
        }

        public void Click(BoosterType type)
        {
            if (_context?.InputLock != null && _context.InputLock.IsLocked)
                return;

            if (!_boosters.TryGetValue(type, out var booster) || booster == null)
                return;

            if (_active != null && _active.Type == type)
            {
                DeactivateActive();
                return;
            }

            if (!CanClick(type))
                return;

            DeactivateActive();

            if (GetCount(type) <= 0)
            {
                PurchaseRequested?.Invoke(type);
                return;
            }

            if (booster.RequiresTarget)
            {
                _active = booster;
                booster.Cancel();
                Notify(type);
                return;
            }

            if (!booster.Apply())
                return;

            Consume(type);
        }

        public void RefreshAll()
        {
            foreach (var type in _boosters.Keys)
                Notify(type);
        }

        public bool TryHandleWorldClick(Vector2 screenPosition)
        {
            if (_active == null)
                return false;

            if (_context?.InputLock != null && _context.InputLock.IsLocked)
                return true;

            if (_active.TryApplyAt(screenPosition) != BoosterTargetResult.Consumed)
                return true;

            var type = _active.Type;
            _active = null;
            Consume(type);
            return true;
        }

        public void CancelActive()
        {
            DeactivateActive();
        }

        public bool TryPurchase(BoosterType type)
        {
            return _purchase != null && _purchase.TryPurchase(type);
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

        private void DeactivateActive()
        {
            if (_active == null)
                return;

            var type = _active.Type;
            _active.Cancel();
            _active = null;
            Notify(type);
        }

        private void Consume(BoosterType type)
        {
            if (_inventory != null)
                _inventory.TryConsume(type);

            Notify(type);
            Applied?.Invoke(type);
        }

        private void Notify(BoosterType type)
        {
            StateChanged?.Invoke(type);
        }
    }
}
