using Core.Boosts;
using Core.Currency;
using Galaxy.Infrastructure.Boosters;
using Galaxy.Infrastructure.Routing;
using Galaxy.Lobby.Routing;
using Galaxy.Lobby.Screens;
using VContainer.Unity;

namespace Galaxy.Lobby.Presenters
{
    public class MainMenuPresenter : IInitializable
    {
        private readonly MainMenuScreen _mainMenuScreen;
        private readonly LobbyStateMachine _lobbyStateMachine;
        private readonly IGlobalRouter _globalRouter;
        private readonly ISoftCurrencyService _currencyService;
        private readonly IBoosterPurchaseService _boosterPurchase;
        private readonly IBoosterInventoryService _boosterInventory;

        public MainMenuPresenter(MainMenuScreen mainMenuScreen,
            LobbyStateMachine lobbyStateMachine, IGlobalRouter globalRouter,
            ISoftCurrencyService currencyService,
            IBoosterPurchaseService boosterPurchase,
            IBoosterInventoryService boosterInventory)
        {
            _mainMenuScreen = mainMenuScreen;
            _lobbyStateMachine = lobbyStateMachine;
            _globalRouter = globalRouter;
            _currencyService = currencyService;
            _boosterPurchase = boosterPurchase;
            _boosterInventory = boosterInventory;
        }

        public void Initialize()
        {
            _mainMenuScreen.Initialize(ChangeToGame, OpenShop, OpenSetting);

            // Boosters in the main menu are for buying only: the holder shows the owned
            // count and a click opens the purchase flow instead of using the booster.
            _mainMenuScreen.BoosterHolder?.InitShop(_boosterPurchase, _boosterInventory,
                _mainMenuScreen.BoosterBuyPopup);
        }

        public void Activate()
        {
            _mainMenuScreen.Show();
        }

        public void Deactivate()
        {
            _mainMenuScreen.Hide();
        }
        
        private void ChangeToGame()
        {
            _globalRouter.ChangeScene(SceneId.Game);
        }

        private void OpenShop()
            => ChangeState(LobbyStateId.Shop);

        private void OpenSetting()
            => ChangeState(LobbyStateId.Settings);

        private void ChangeState(LobbyStateId stateId)
        {
            _lobbyStateMachine.ChangeState(stateId);
        }
    }
}
