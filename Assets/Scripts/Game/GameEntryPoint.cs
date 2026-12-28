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
using Galaxy.Infrastructure.Leaderboards;
using Galaxy.Infrastructure.Levels;
using Galaxy.Infrastructure.Tutorial;
using UnityEngine;
using VContainer.Unity;

namespace Galaxy.Game
{

    public class GameEntryPoint : IStartable, IDisposable
    {
        private const string LogPrefix = "[Level]";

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

        private readonly ILeaderboardService _leaderboard;

        private readonly IEnemySelector _enemySelector;

        private readonly LevelCatalogSO _levelCatalog;

        private readonly GenerationSettingsCatalogSO _generationSettingsCatalog;

        private readonly IAdsService _ads;

        private readonly IInputLockService _inputLock;

        private readonly ITutorialProgress _tutorialProgress;

        private readonly ITutorialService _tutorial;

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
            ILeaderboardService leaderboard,
            IEnemySelector enemySelector,
            LevelCatalogSO levelCatalog,
            GenerationSettingsCatalogSO generationSettingsCatalog,
            IAdsService ads,
            IInputLockService inputLock,
            ITutorialProgress tutorialProgress,
            ITutorialService tutorial)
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
            _leaderboard = leaderboard;
            _enemySelector = enemySelector;
            _levelCatalog = levelCatalog;
            _generationSettingsCatalog = generationSettingsCatalog;
            _ads = ads;
            _inputLock = inputLock;
            _tutorialProgress = tutorialProgress;
            _tutorial = tutorial;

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

            StartCoreTutorial();
            StartBoosterTutorial();

            Log.Info("GameEntryPoint Started");
        }

        public void Dispose()
        {
            _tutorial?.Cancel();
            _ads?.CancelPending();
            _inputLock?.UnlockAll();
            UnSubscribe();
            Log.Info("GameEntryPoint Dispose");
        }

        private void StartBoosterTutorial()
        {
            if (_tutorial == null || _boosterCatalog == null || _currentLevel <= 1)
                return;

            var configs = _boosterCatalog.Boosters;
            if (configs == null)
                return;

            var candidate = TutorialBlock.None;

            for (var index = 0; index < configs.Count; index++)
            {
                var config = configs[index];
                if (config == null || config.UnlockLevel > _currentLevel)
                    continue;

                var block = BoosterTutorialMap.BlockFor(config.Type);
                if (block == TutorialBlock.None)
                    continue;

                if (_tutorialProgress != null && _tutorialProgress.IsCompleted(block))
                    continue;

                if (config.UnlockLevel == _currentLevel)
                {
                    candidate = block;
                    break;
                }

                if (candidate == TutorialBlock.None)
                    candidate = block;
            }

            if (candidate != TutorialBlock.None)
                _tutorial.TryStartBlock(candidate);
        }

        private void StartCoreTutorial()
        {
            if (_tutorial == null || _currentLevel != 1)
                return;

            _tutorial.TryStartBlock(TutorialBlock.Core);
        }

        private void ApplyLevel()
        {
            var hasLaunchLevel = _launchContext != null && _launchContext.HasLevel;

            _currentLevel = hasLaunchLevel
                ? _launchContext.Level
                : _progressService.CurrentLevel;

            var profile = LevelBandResolver.Resolve(_currentLevel);
            var seed = hasLaunchLevel ? _launchContext.Seed : profile.Seed;

            var difficulty = _launchContext != null && _launchContext.HasDifficultyOverride
                ? _launchContext.DifficultyOverride
                : profile.Difficulty;

            if (_launchContext != null && _launchContext.HasMapOverride)
                Log.Info($"{LogPrefix} {profile} | cheat: map={_launchContext.MapOverride} difficulty={difficulty}");
            else
                Log.Info($"{LogPrefix} {profile}");

            ApplyEnemy(profile, seed);
            ApplyDifficulty(difficulty);
        }

        private void ApplyEnemy(LevelProfile profile, int seed)
        {
            if (_levelCatalog == null || _levelCatalog.Count == 0)
            {
                Log.Warn(LogPrefix + " Enemy catalog is empty, the layout from the scene is used");
                return;
            }

            var hasMapOverride = _launchContext != null && _launchContext.HasMapOverride;

            int index;
            if (hasMapOverride)
            {
                index = Mathf.Clamp(_launchContext.MapOverride, 0, _levelCatalog.Count - 1);
            }
            else
            {
                var lastIndex = _progressService.LastEnemyTypeIndexLevel == profile.Level
                    ? -1
                    : _progressService.LastEnemyTypeIndex;

                index = _enemySelector.ResolveTypeIndex(profile.Level, seed,
                    _levelCatalog.Count, lastIndex);
            }

            var levelData = _levelCatalog.Get(index);

            if (levelData == null)
            {
                Log.Error($"{LogPrefix} No level data at index {index}");
                return;
            }

            if (!_enemyMap.ApplyLevelData(levelData))
                return;

            _puzzle.ApplyLevelData(levelData);

            if (hasMapOverride == false)
                _progressService.SetLastEnemyTypeIndex(profile.Level, index);

            Log.Info(hasMapOverride
                ? $"{LogPrefix} enemy {index} '{levelData.name}' (cheat override)"
                : $"{LogPrefix} enemy {index} '{levelData.name}'");
        }

        private void ApplyDifficulty(PuzzleDifficulty difficulty)
        {
            if (_generationSettingsCatalog != null &&
                _generationSettingsCatalog.TryGet(difficulty, out var preset))
            {
                if (ReferenceEquals(_puzzle.CurrentGenerationSettings, preset))
                {
                    Log.Info($"{LogPrefix} difficulty {difficulty} already applied from '{preset.name}'");
                    return;
                }

                _puzzle.ApplyGenerationSettings(preset);
                Log.Info($"{LogPrefix} difficulty {difficulty} from catalog preset '{preset.name}'");
                return;
            }

            var current = _puzzle.CurrentGenerationSettings;

            if (current != null && current.Difficulty == difficulty)
            {
                Log.Info($"{LogPrefix} difficulty {difficulty} from the scene settings");
                return;
            }

            var baseline = current != null
                ? current
                : PuzzleGenerationSettingsSO.CreateRuntimeDefault();

            _puzzle.ApplyGenerationSettings(baseline.CreateRuntimeCopy(difficulty));

            Log.Info($"{LogPrefix} difficulty {difficulty} from a runtime copy");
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

            _shipsController.ShipEnteredWaiting -= OnShipEnteredWaiting;
        }

        private void Subscribe()
        {
            _playerInput.MouseClicked += OnMouseClicked;
            _sessionHandler.WaitingZoneOverflow += OnWaitingZoneOverflow;
            _sessionHandler.BattleCompleted += OnBattleCompleted;

            _shipsController.ShipEnteredWaiting += OnShipEnteredWaiting;
        }

        private void OnShipEnteredWaiting(Core.Ship.Ship ship)
        {
            _tutorial?.TryStartBlock(TutorialBlock.WaitingZones);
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
            _tutorial?.ReportAction(TutorialAction.BattleCompleted);

            var isFirstCompletion = _progressService.CompleteLevel(_currentLevel);

            if (isFirstCompletion)
                Log.Info($"{LogPrefix} completed {_currentLevel}, next is {_progressService.CurrentLevel}");
            else
                Log.Info($"{LogPrefix} {_currentLevel} already completed, no reward");

            _leaderboard?.SubmitCompletedLevels(Math.Max(0, _progressService.CurrentLevel - 1));

            int reward = isFirstCompletion
                ? (_sessionSettings != null
                    ? _sessionSettings.WinReward
                    : GameSessionSettingsSO.DefaultWinReward)
                : 0;

            _winPopup?.Show(reward);
        }
    }
}
