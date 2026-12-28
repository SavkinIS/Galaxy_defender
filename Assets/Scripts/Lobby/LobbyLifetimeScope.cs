using System;
using Galaxy.Infrastructure.Localization;
using Galaxy.Infrastructure.UI.Presenters;
using Galaxy.Lobby.Presenters;
using Galaxy.Lobby.Routing;
using Galaxy.Lobby.Screens;
using Galaxy.Lobby.States;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Galaxy.Lobby
{
    public class LobbyLifetimeScope : LifetimeScope
    {
        private const string MainCurrencyKey = "Main";

        private const string ShopCurrencyKey = "Shop";

        [SerializeField] private MainMenuScreen _mainMenuScreen;

        [SerializeField] private ShopScreen _shopScreen;

        [SerializeField] private SettingsScreen _settingsScreen;

        [SerializeField] private LeaderboardScreen _leaderboardScreen;

        [SerializeField] private EnemyMap _enemyMap;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponent(_mainMenuScreen);
            builder.RegisterComponent(_shopScreen);
            builder.RegisterComponent(_settingsScreen);
            builder.RegisterComponent(_leaderboardScreen);

            builder.RegisterComponent(_enemyMap);
            
            builder.RegisterComponent(_mainMenuScreen.SoftCurrencyView).Keyed(MainCurrencyKey);
            builder.RegisterComponent(_shopScreen.SoftCurrencyView).Keyed(ShopCurrencyKey);
            
            builder.Register<LobbyStateMachine>(Lifetime.Scoped);
            builder.Register<MainMenuPresenter>(Lifetime.Scoped).AsSelf().As<IInitializable>().As<IDisposable>();
            builder.Register<ShopPresenter>(Lifetime.Scoped).AsSelf().As<IInitializable>();
            builder.Register<SettingPresenter>(Lifetime.Scoped).AsSelf().As<IInitializable>();
            builder.Register<LeaderboardPresenter>(Lifetime.Scoped).AsSelf().As<IInitializable>().As<IDisposable>();
            builder.Register<MainMenuState>(Lifetime.Scoped).As<ILobbyState>();
            builder.Register<ShopState>(Lifetime.Scoped).As<ILobbyState>();
            builder.Register<SettingState>(Lifetime.Scoped).As<ILobbyState>();
            builder.Register<LeaderboardState>(Lifetime.Scoped).As<ILobbyState>();
            builder.Register<SoftCurrencyPresenter>(Lifetime.Scoped).AsSelf().As<IStartable>();

            builder.RegisterEntryPoint<LobbyEntryPoint>();
        }
    }
}