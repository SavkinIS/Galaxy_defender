using System;
using Core.Boosts;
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
        private readonly ILocalizationService _localization;
        private readonly IAdsService _ads;
        private readonly ITutorialProgress _tutorialProgress;

        public MainMenuPresenter(MainMenuScreen mainMenuScreen,
            LobbyStateMachine lobbyStateMachine, IGlobalRouter globalRouter,
            IBoosterPurchaseService boosterPurchase,
            IBoosterInventoryService boosterInventory,
            IGameLaunchContext launchContext,
            ILevelProgressService progressService,
            ILocalizationService localization,
            IAdsService ads,
            ITutorialProgress tutorialProgress)
        {
            _mainMenuScreen = mainMenuScreen;
            _lobbyStateMachine = lobbyStateMachine;
            _globalRouter = globalRouter;
            _boosterPurchase = boosterPurchase;
            _boosterInventory = boosterInventory;
            _launchContext = launchContext;
            _progressService = progressService;
            _localization = localization;
            _ads = ads;
            _tutorialProgress = tutorialProgress;
        }

        public void Initialize()
        {
            _mainMenuScreen.Initialize(ChangeToGame, OpenShop, OpenSetting);
         
            _mainMenuScreen.BoosterHolder?.InitShop(_boosterPurchase, _boosterInventory,
                _mainMenuScreen.BoosterBuyPopup, _tutorialProgress);

            _progressService.LevelChanged += OnLevelChanged;
        }

        public void Dispose()
        {
            _progressService.LevelChanged -= OnLevelChanged;
        }

        public void Activate()
        {
            _ads?.ShowInterstitial();
            RefreshLevelInfo();
            _mainMenuScreen.Show();
        }

        public void Deactivate()
        {
            _mainMenuScreen.Hide();
        }

        private void OnLevelChanged(int level)
            => RefreshLevelInfo();

        private void RefreshLevelInfo()
        {
            int level = _progressService.CurrentLevel;
            LevelProfile profile = LevelBandResolver.Resolve(level);

            string levelFormat = LocalizedOr("menu.level.format", "Уровень {0}");
            string levelLabel = string.Format(levelFormat, level);
            string difficultyLabel = LocalizedOr(DifficultyKey(profile.Band), DifficultyFallback(profile.Band));

            _mainMenuScreen.SetLevelInfo(levelLabel, difficultyLabel, profile.Band);
        }

        private static string DifficultyKey(LevelBand band)
        {
            switch (band)
            {
                case LevelBand.Hard:
                    return "difficulty.hard";
                case LevelBand.VeryHard:
                    return "difficulty.veryhard";
                default:
                    return "difficulty.normal";
            }
        }

        private static string DifficultyFallback(LevelBand band)
        {
            switch (band)
            {
                case LevelBand.Hard:
                    return "Сложно";
                case LevelBand.VeryHard:
                    return "Очень сложно";
                default:
                    return "Нормально";
            }
        }

        private string LocalizedOr(string key, string fallback)
        {
            string value = _localization?.Get(key);
            return string.IsNullOrEmpty(value) || value == key ? fallback : value;
        }
        
        private void ChangeToGame()
        {
            _launchContext.SetLevel(_progressService.CurrentLevel);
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
