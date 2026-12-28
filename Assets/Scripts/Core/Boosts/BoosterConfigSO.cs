using Galaxy.Data.Infrastructure;
using Galaxy.Lobby.Screens.Shop;
using UnityEngine;

namespace Core.Boosts
{
    public abstract class BoosterConfigSO : ScriptableObject
    {
        private const int MinimumPrice = 0;

        private const int MinimumCount = 0;

        private const int MinimumMaxCount = 1;

        private const int MinimumUnlockLevel = 1;

        [SerializeField, Min(0)] private int _price = 100;

        [SerializeField, Min(0)] private int _startCount = 3;

        [SerializeField, Min(1)] private int _maxCount = 3;

        [SerializeField, Min(1)] private int _unlockLevel = 1;

        [SerializeField] private Sprite _icon;

        public abstract BoosterType Type { get; }

        public int Price => Mathf.Max(MinimumPrice, _price);

        public int StartCount => Mathf.Clamp(_startCount, MinimumCount, MaxCount);

        public int MaxCount => Mathf.Max(MinimumMaxCount, _maxCount);

        public int UnlockLevel => Mathf.Max(MinimumUnlockLevel, _unlockLevel);

        public Sprite Icon => _icon;
    }
}
