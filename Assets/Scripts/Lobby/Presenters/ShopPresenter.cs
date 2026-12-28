using System;
using Core.Boosts;
using Core.Currency;
using Core.Store;
using Galaxy.Infrastructure.Levels;
using Galaxy.Lobby.Routing;
using Galaxy.Lobby.Screens;
using VContainer.Unity;

namespace Galaxy.Lobby.Presenters
{
    public class ShopPresenter : IInitializable, IDisposable
    {
        private const int DefaultLevel = 1;

        private readonly ShopScreen _screen;

        private readonly LobbyStateMachine _lobbyStateMachine;

        private readonly BoosterCatalogSO _catalog;

        private readonly ISoftCurrencyService _currency;

        private readonly IStorePurchaseService _store;

        private readonly ILevelProgressService _progress;

        public ShopPresenter(ShopScreen screen,
            LobbyStateMachine lobbyStateMachine,
            BoosterCatalogSO catalog,
            ISoftCurrencyService currency,
            IStorePurchaseService store,
            ILevelProgressService progress)
        {
            _screen = screen;
            _lobbyStateMachine = lobbyStateMachine;
            _catalog = catalog;
            _currency = currency;
            _store = store;
            _progress = progress;
        }

        public void Initialize()
        {
            _screen.Initialize();
            _screen.BackRequested += ToMainMenu;

            _currency.BalanceChanged += OnBalanceChanged;
            _store.Purchased += OnStorePurchased;

            Refresh();
        }

        public void Activate()
        {
            _screen.Show();
            Refresh();
        }

        public void Deactivate()
        {
            _screen.Hide();
        }

        public void Dispose()
        {
            _screen.BackRequested -= ToMainMenu;
            _currency.BalanceChanged -= OnBalanceChanged;
            _store.Purchased -= OnStorePurchased;
        }

        private void OnOfferRequested(StoreOfferSO offer)
        {
            if (offer == null || !_store.RealMoneyPurchasesEnabled)
                return;

            _store.Purchase(offer, success =>
            {
                if (success)
                    Refresh();
            });
        }

        private void OnBalanceChanged(int balance) => Refresh();

        private void OnStorePurchased(StoreOfferSO offer) => Refresh();

        private void Refresh()
        {
            RefreshOfferCards();
        }

        private void RefreshOfferCards()
        {
            var cards = _screen.Offers;
            var currentLevel = _progress != null ? _progress.CurrentLevel : DefaultLevel;
            var purchasesEnabled = _store.RealMoneyPurchasesEnabled;

            _screen.ApplyPurchaseAvailability(purchasesEnabled);

            for (var index = 0; index < cards.Count; index++)
            {
                var card = cards[index];
                if (card == null)
                    continue;

                if (!purchasesEnabled || !_store.TryGetOffer(card.ProductId, out var offer))
                {
                    card.Bind(null, string.Empty, false, false, purchasesEnabled, _catalog,
                        OnOfferRequested, currentLevel);
                    continue;
                }

                _store.TryGetPrice(offer, out var price);

                bool owned = _store.IsOwned(offer);
                bool canBuy = purchasesEnabled && _store.IsReady && !owned;

                card.Bind(offer, price, owned, canBuy, purchasesEnabled, _catalog,
                    OnOfferRequested, currentLevel);
            }
        }

        private void ToMainMenu() => _lobbyStateMachine.ChangeState(LobbyStateId.MainMenu);
    }
}
