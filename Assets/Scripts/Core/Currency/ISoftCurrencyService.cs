using System;

namespace Core.Currency
{
    public interface ISoftCurrencyService
    {
        event Action<int> BalanceChanged;

        int Balance { get; }

        void Add(int amount);

        /// <summary>
        /// Spends the amount when the balance allows it. Returns false and changes nothing
        /// otherwise.
        /// </summary>
        bool TrySpend(int amount);
    }
}
