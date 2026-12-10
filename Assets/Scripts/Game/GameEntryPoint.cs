using System;
using Core;
using Core.Ad;
using Core.Boosts;
using Core.Ship;
using Core.Waiting;
using Galaxy.Data.Levels;
using Galaxy.Game.Ship;
using Galaxy.Infrastructure.Ads;
using Galaxy.Infrastructure.Boosters;
using Galaxy.Infrastructure.Levels;
using Galaxy.Infrastructure.Tutorial;
using UnityEngine;
using VContainer.Unity;

namespace Galaxy.Game
{

    public class GameEntryPoint : IStartable, IDisposable
    {
        private readonly GamePauseService _pauseService;
        private readonly IShipsController _shipsController;
        private readonly IWaitingZonesController _waitingZonesController;
        private readonly IGameSessionHandler _sessionHandler;
        private readonly PlayerInput _playerInput;
        private readonly GameOverPopup _gameOverPopup;

        private readonly WinPopup _winPopup;
        private readonly GameSessionSettingsSO _sessionSettings;
        private readonly ShipsPuzzle _puzzle;
        private readonly BattleShipMover _battleShipMover;
        private readonly EnemyCellConnector _enemyCellConnector;
        private readonly BoosterHolder _boosterHolder;
        private readonly EnemyMap _enemyMap;
        private readonly IBoosterInventoryService _boosterInventory;
        private readonly IBoosterPurchaseService _boosterPurchase;
        private readonly BoosterCatalogSO _boosterCatalog;
        private readonly BoosterBuyPopup _boosterBuyPopup;
        private readonly IGameLaunchContext _launchContext;
        private readonly ILevelProgressService _progressService;
        private readonly IEnemySelector _enemySelector;
        private readonly LevelCatalogSO _levelCatalog;
        private readonly GenerationSettingsCatalogSO _generationSettingsCatalog;
        private readonly IAdsService _ads;
        private readonly IInputLockService _inputLock;
        private readonly ITutorialProgress _tutorialProgress;

        private BoosterUsageController _boostersController;
        private int _currentLevel = 1;

        public GameEntryPoint(IShipsController shipsController,
            IWaitingZonesController waitingZones, IGameSessionHandler sessionHandler, PlayerInput playerInput,
            GameOverPopup gameOverPopup, WinPopup winPopup, GameSessionSettingsSO sessionSettings, ShipsPuzzle puzzle,
            BattleShipMover battleShipMover, EnemyCellConnector enemyCellConnector, BoosterHolder boosterHolder,
            EnemyMap enemyMap,
            GamePauseService pauseService, IBoosterInventoryService boosterInventory,
            IBoosterPurchaseService boosterPurchase,
            BoosterCatalogSO boosterCatalog,
            BoosterBuyPopup boosterBuyPopup,
            IGameLaunchContext launchContext,
            ILevelProgressService progressService,
            IEnemySelector enemySelector,
            LevelCatalogSO levelCatalog,
            GenerationSettingsCatalogSO generationSettingsCatalog,
            IAdsService ads,
            IInputLockService inputLock,
            ITutorialProgress tutorialProgress)
        {
            _shipsController = shipsController;
            _waitingZonesController = waitingZones;
            _sessionHandler = sessionHandler;
            _playerInput = playerInput;
            _gameOverPopup = gameOverPopup;
            _winPopup = winPopup;
            _sessionSettings = sessionSettings;
            _puzzle = puzzle;
            _battleShipMover = battleShipMover;
            _enemyCellConnector = enemyCellConnector;
            _boosterHolder = boosterHolder;
            _enemyMap = enemyMap;
            _pauseService = pauseService;
            _boosterInventory = boosterInventory;
            _boosterPurchase = boosterPurchase;
            _boosterCatalog = boosterCatalog;
            _boosterBuyPopup = boosterBuyPopup;
            _launchContext = launchContext;
            _progressService = progressService;
            _enemySelector = enemySelector;
            _levelCatalog = levelCatalog;
            _generationSettingsCatalog = generationSettingsCatalog;
            _ads = ads;
            _inputLock = inputLock;
            _tutorialProgress = tutorialProgress;

            Log.Info("GameEntryPoint initialized");
        }

        public void Start()
        {
            ApplyLevel();

            _puzzle.ConfigureGeneration(_waitingZonesController.Capacity,
                _battleShipMover.Points, _enemyCellConnector);

            _shipsController.Initialize();

            InitBoosters();

            Subscribe();
            Log.Info("GameEntryPoint Started");
        }
        
        private void ApplyLevel()
        {
            var hasLaunchLevel = _launchContext != null && _launchContext.HasLevel;

            _currentLevel = hasLaunchLevel
                ? _launchContext.Level
                : _progressService.CurrentLevel;

            var profile = LevelBandResolver.Resolve(_currentLevel);
            var seed = hasLaunchLevel ? _launchContext.Seed : profile.Seed;

            Log.Info($"[Level] {profile}");

            ApplyEnemy(profile, seed);
            ApplyDifficulty(profile);
        }

        private void ApplyEnemy(LevelProfile profile, int seed)
        {
            if (_levelCatalog == null || _levelCatalog.Count == 0)
            {
                Log.Warn("[Level] Enemy catalog is empty, the layout from the scene is used");
                return;
            }
            
            var lastIndex = _progressService.LastEnemyTypeIndexLevel == profile.Level
                ? -1
                : _progressService.LastEnemyTypeIndex;

            var index = _enemySelector.ResolveTypeIndex(profile.Level, seed,
                _levelCatalog.Count, lastIndex);

            var levelData = _levelCatalog.Get(index);

            if (levelData == null)
            {
                Log.Error($"[Level] No level data at index {index}");
                return;
            }

            if (!_enemyMap.ApplyLevelData(levelData))
                return;

            _puzzle.ApplyLevelData(levelData);
            _progressService.SetLastEnemyTypeIndex(profile.Level, index);

            Log.Info($"[Level] enemy {index} '{levelData.name}'");
        }

        private void ApplyDifficulty(LevelProfile profile)
        {
            if (_generationSettingsCatalog != null &&
                _generationSettingsCatalog.TryGet(profile.Difficulty, out var preset))
            {
                if (ReferenceEquals(_puzzle.CurrentGenerationSettings, preset))
                {
                    Log.Info($"[Level] difficulty {profile.Difficulty} already applied from '{preset.name}'");
                    return;
                }

                _puzzle.ApplyGenerationSettings(preset);
                Log.Info($"[Level] difficulty {profile.Difficulty} from catalog preset '{preset.name}'");
                return;
            }

            var current = _puzzle.CurrentGenerationSettings;

            if (current != null && current.Difficulty == profile.Difficulty)
            {
                Log.Info($"[Level] difficulty {profile.Difficulty} from the scene settings");
                return;
            }

            var baseline = current != null
                ? current
                : PuzzleGenerationSettingsSO.CreateRuntimeDefault();

            _puzzle.ApplyGenerationSettings(baseline.CreateRuntimeCopy(profile.Difficulty));

            Log.Info($"[Level] difficulty {profile.Difficulty} from a runtime copy");
        }

        private void InitBoosters()
        {
            if (_boosterHolder == null)
                return;

            _boosterHolder.Init(_shipsController, _waitingZonesController,
                _enemyMap, _pauseService, _boosterInventory, _boosterPurchase, _boosterCatalog, _boosterBuyPopup,
                _inputLock, _progressService, _tutorialProgress);

            _boostersController = _boosterHolder.Controller;
            _boostersController?.RefreshAll();
        }

        private void UnSubscribe()
        {
            _playerInput.MouseClicked -= OnMouseClicked;
            _sessionHandler.WaitingZoneOverflow -= OnWaitingZoneOverflow;
            _sessionHandler.BattleCompleted -= OnBattleCompleted;
        }

        private void Subscribe()
        {
            _playerInput.MouseClicked += OnMouseClicked;
            _sessionHandler.WaitingZoneOverflow += OnWaitingZoneOverflow;
            _sessionHandler.BattleCompleted += OnBattleCompleted;
        }

        private void OnMouseClicked(Vector2 screenPosition)
        {
            if (_boostersController != null && _boostersController.TryHandleWorldClick(screenPosition))
                return;

            _shipsController?.MouseClicked(screenPosition);
            _waitingZonesController?.MouseClicked(screenPosition);
        }

        private void OnWaitingZoneOverflow()
        {
            _gameOverPopup?.Show();
        }

        private void OnBattleCompleted()
        {
            var isFirstCompletion = _progressService.CompleteLevel(_currentLevel);

            if (isFirstCompletion)
                Log.Info($"[Level] completed {_currentLevel}, next is {_progressService.CurrentLevel}");
            else
                Log.Info($"[Level] {_currentLevel} already completed, no reward");

            int reward = isFirstCompletion
                ? (_sessionSettings != null
                    ? _sessionSettings.WinReward
                    : GameSessionSettingsSO.DefaultWinReward)
                : 0;

            _winPopup?.Show(reward);
        }

        public void Dispose()
        {
            _ads?.CancelPending();
            _inputLock?.UnlockAll();
            UnSubscribe();
            Log.Info("GameEntryPoint Dispose");
        }
    }
}
