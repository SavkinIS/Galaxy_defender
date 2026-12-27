using System.Collections.Generic;
using Galaxy.Data.Levels;
using Galaxy.Infrastructure.Levels;
using Galaxy.Lobby.Routing;
using VContainer.Unity;

namespace Galaxy.Lobby
{
    public class LobbyEntryPoint : IStartable
    {
        private readonly LobbyStateMachine _stateMachine;
        private readonly EnemyMap _enemyMap;
        private readonly LevelCatalogSO _levelCatalog;
        private readonly IEnemySelector _enemySelector;
        private readonly ILevelProgressService _progressService;

        public LobbyEntryPoint(LobbyStateMachine stateMachine, IReadOnlyList<ILobbyState> states,
            EnemyMap enemyMap, LevelCatalogSO levelCatalog, IEnemySelector enemySelector,
            ILevelProgressService progressService)
        {
            _stateMachine = stateMachine;
            _enemyMap = enemyMap;
            _levelCatalog = levelCatalog;
            _enemySelector = enemySelector;
            _progressService = progressService;
            
            foreach (var state in states)
                _stateMachine.RegisterState(state);
        }
        
        public void Start()
        {
            ApplyEnemyMapLevel();
            _stateMachine?.ChangeState(LobbyStateId.MainMenu);
        }

        private void ApplyEnemyMapLevel()
        {
            if (_enemyMap == null || _levelCatalog == null || _levelCatalog.Count == 0)
                return;

            var level = _progressService != null ? _progressService.CurrentLevel : 1;
            var profile = LevelBandResolver.Resolve(level);
            var lastIndex = _progressService != null &&
                            _progressService.LastEnemyTypeIndexLevel == profile.Level
                ? -1
                : _progressService?.LastEnemyTypeIndex ?? -1;

            var index = _enemySelector.ResolveTypeIndex(profile.Level, profile.Seed,
                _levelCatalog.Count, lastIndex);
            var levelData = _levelCatalog.Get(index);

            if (levelData == null)
            {
                Log.Error($"[Lobby] No level data at index {index}");
                return;
            }

            _enemyMap.ApplyLevelData(levelData);
        }
    }
}