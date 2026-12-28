using System;
using Core.Boosts;
using Core.Store;
using Galaxy.Data.Levels;
using Galaxy.Infrastructure.Ads;
using Galaxy.Infrastructure.Boosters;
using Galaxy.Infrastructure.Levels;
using Galaxy.Infrastructure.Localization;
using Galaxy.Infrastructure.Routing;
using Galaxy.Infrastructure.Tutorial;
using Galaxy.Lobby.Routing;
using Galaxy.Lobby.Screens;
using VContainer.Unity;

namespace Galaxy.Lobby.Presenters
{
    public class MainMenuPresenter : IInitializable, IDisposable
    {
        private readonly MainMenuScreen _mainMenuScreen;

        private readonly LobbyStateMachine _lobbyStateMachine;

        private readonly IGlobalRouter _globalRouter;

        private readonly IBoosterPurchaseService _boosterPurchase;

        private readonly IBoosterInventoryService _boosterInventory;

        private readonly IGameLaunchContext _launchContext;

        private readonly ILevelProgressService _progressService;

        private readonly IInterstitialAdScheduler _interstitialAds;

        private readonly ITutorialProgress _tutorialProgress;

        private readonly IStorePurchaseService _store;

        public MainMenuPresenter(MainMenuScreen mainMenuScreen,
            LobbyStateMachine lobbyStateMachine, IGlobalRouter globalRouter,
            IBoosterPurchaseService boosterPurchase,
            IBoosterInventoryService boosterInventory,
            IGameLaunchContext launchContext,
            ILevelProgressService progressService,
            IInterstitialAdScheduler interstitialAds,
            ITutorialProgress tutorialProgress,
            IStorePurchaseService store)
        {
            _mainMenuScreen = mainMenuScreen;
            _lobbyStateMachine = lobbyStateMachine;
            _globalRouter = globalRouter;
            _boosterPurchase = boosterPurchase;
            _boosterInventory = boosterInventory;
            _launchContext = launchContext;
            _progressService = progressService;
            _interstitialAds = interstitialAds;
            _tutorialProgress = tutorialProgress;
            _store = store;
        }

        public void Initialize()
        {
            _mainMenuScreen.Initialize(ChangeToGame, OpenShop, OpenSetting, OpenLeaderboard);
            _mainMenuScreen.SetShopVisible(_store != null && _store.RealMoneyPurchasesEnabled);
         
            _mainMenuScreen.BoosterHolder?.InitShop(_boosterPurchase, _boosterInventory,
                _mainMenuScreen.BoosterBuyPopup, _tutorialProgress);

            _progressService.LevelChanged += OnLevelChanged;
            LocalizationService.Changed += OnLanguageChanged;
        }

        public void Dispose()
        {
            _progressService.LevelChanged -= OnLevelChanged;
            LocalizationService.Changed -= OnLanguageChanged;
        }

        public void Activate()
        {
            _interstitialAds?.TryShowAfterWin();
            RefreshLevelInfo();
            _mainMenuScreen.Show();
        }

        public void Deactivate()
        {
            _mainMenuScreen.Hide();
        }

        private static string DifficultyKey(LevelBand band)
        {
            switch (band)
            {
                case LevelBand.Hard:
                    return LocalizationKeys.Difficulty.Hard;
                case LevelBand.VeryHard:
                    return LocalizationKeys.Difficulty.VeryHard;
                default:
                    return LocalizationKeys.Difficulty.Normal;
            }
        }

        private void OnLanguageChanged(Language language)
            => RefreshLevelInfo();

        private void OnLevelChanged(int level)
            => RefreshLevelInfo();

        private void RefreshLevelInfo()
        {
            int level = _progressService.CurrentLevel;
            LevelProfile profile = LevelBandResolver.Resolve(level);

            string levelLabel = LocalizationService.Format(LocalizationKeys.Menu.LevelFormat, level);
            string difficultyLabel = LocalizationService.Get(DifficultyKey(profile.Band));

            _mainMenuScreen.SetLevelInfo(levelLabel, difficultyLabel, profile.Band);
        }

        private void ChangeToGame()
        {
            _launchContext.ClearCheatOverrides();
            _launchContext.SetLevel(_progressService.CurrentLevel);
            _globalRouter.ChangeScene(SceneId.Game);
        }

        private void OpenShop()
            => ChangeState(LobbyStateId.Shop);

        private void OpenSetting()
            => ChangeState(LobbyStateId.Settings);

        private void OpenLeaderboard()
            => ChangeState(LobbyStateId.Leaderboard);

        private void ChangeState(LobbyStateId stateId)
        {
            _lobbyStateMachine.ChangeState(stateId);
        }
    }
}
