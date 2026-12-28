using Core;
using Core.Ad;
using Core.Boosts;
using Core.Currency;
using Core.Effects;
using Core.Ship;
using Core.Waiting;
using Galaxy.Game.Ship;
using Galaxy.Infrastructure.UI.Presenters;
using Galaxy.Lobby.Screens;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Galaxy.Game
{

    public class GameLifetimeScope : LifetimeScope
    {
        private const string SettingsRegistrationKey = "Settings";

        [SerializeField] private EnemyMap _enemyMap;

        [SerializeField] private ShipsPuzzle _puzzle;

        [SerializeField] private PlayerInput _playerInput;

        [SerializeField] private GameSessionSettingsSO _gameSessionSettings;

        [SerializeField] private ShipParkingMover _shipParkingMover;

        [SerializeField] private BattleShipMover _battleShipMover;

        [SerializeField] private EnemyCellConnector _enemyCellConnector;

        [SerializeField] private WaitingZonesHandler _waitingZones;

        [Space] [Header("Effects")] [SerializeField]
        private EffectPool _projectilePool;

        [SerializeField] private EffectPool _muzzleFlashPool;

        [SerializeField] private EffectPool _impactFlashPool;

        [SerializeField] private EffectPool _impactSparksPool;

        [Space] [Header("UI")] [SerializeField]
        private WinPopup _winPopup;

        [SerializeField] private SoftCurrencyView _softCurrencyView;

        [SerializeField] private AdUnlockZoneOffer _unlockZoneOffer;

        [SerializeField] private AdOverflowOffer _overflowOffer;

        [SerializeField] private GameOverPopup _gameOverPopup;

        [SerializeField] private BoosterHolder _boosterHolder;

        [SerializeField] private BoosterBuyPopup _boosterBuyPopup;

        [SerializeField] private ExitButton _exitButton;

        [SerializeField] private ExitButton _settingsButton;

        [SerializeField] private SettingsScreen _settingsScreen;

        [SerializeField] private ShipCounterView _shipCounterView;

        [SerializeField] private Core.UI.ConfirmPopup _confirmPopup;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponent(_enemyMap);
            builder.RegisterComponent(_puzzle);
            builder.RegisterComponent(_playerInput);
            builder.RegisterComponent(_shipParkingMover);
            builder.RegisterComponent(_battleShipMover);
            builder.RegisterComponent(_enemyCellConnector);
            builder.RegisterComponent(_waitingZones);

            builder.RegisterInstance(new EffectPoolSet(
                _projectilePool,
                _muzzleFlashPool,
                _impactFlashPool,
                _impactSparksPool));

            builder.RegisterComponent(_softCurrencyView);
            builder.RegisterComponent(_winPopup);
            builder.RegisterComponent(_unlockZoneOffer);
            builder.RegisterComponent(_overflowOffer);
            builder.RegisterComponent(_gameOverPopup);
            builder.RegisterComponent(_boosterHolder);
            builder.RegisterComponent(_exitButton);
            builder.RegisterComponent(_settingsButton).Keyed(SettingsRegistrationKey);
            builder.RegisterComponent(_settingsScreen);

            if (_confirmPopup != null)
                builder.RegisterComponent(_confirmPopup);

            if (_shipCounterView != null)
                builder.RegisterComponent(_shipCounterView);

            builder.RegisterInstance(_gameSessionSettings);

            builder.Register<BoosterBuyPopup>(_ => _boosterBuyPopup, Lifetime.Singleton);

            builder.Register<SoftCurrencyPresenter>(Lifetime.Scoped)
                .AsSelf().As<IStartable>();

            builder.Register<ShipsController>(Lifetime.Scoped).AsSelf().As<IShipsController>();
            builder.Register<ShipShotFx>(Lifetime.Singleton).AsSelf();
            builder.Register<GameSessionHandler>(Lifetime.Scoped).AsSelf().As<IGameSessionHandler>().As<IStartable>();
            builder.Register<WaitingZonesController>(Lifetime.Scoped).AsSelf().As<IWaitingZonesController>();

            builder.RegisterEntryPoint<ExitGamePresenter>();
            builder.RegisterEntryPoint<GameSettingsPresenter>();
            builder.RegisterEntryPoint<GameEntryPoint>();

        }
    }
}