using System;

namespace Galaxy.Infrastructure.Levels
{
    public interface ILevelProgressService
    {
        event Action<int> LevelChanged;

        int CurrentLevel { get; }

        int LastEnemyTypeIndex { get; }

        int LastEnemyTypeIndexLevel { get; }

        bool CompleteLevel(int completedLevel);

        void SetLastEnemyTypeIndex(int level, int index);
    }

    public sealed class LevelProgressService : ILevelProgressService
    {
        private readonly ISaveService _saveService;

        public LevelProgressService(ISaveService saveService)
        {
            _saveService = saveService;
        }

        public event Action<int> LevelChanged;

        public int CurrentLevel
        {
            get
            {
                var level = Save.Level;
                return level < 1 ? 1 : level;
            }
        }

        public int LastEnemyTypeIndex => Save.LastEnemyTypeIndex;

        public int LastEnemyTypeIndexLevel => Save.LastEnemyTypeIndexLevel;

        private SaveData Save => _saveService.GetSaveData();

        public bool CompleteLevel(int completedLevel)
        {
            if (completedLevel < CurrentLevel)
                return false;

            Save.Level = completedLevel + 1;
            _saveService.Save();

            LevelChanged?.Invoke(Save.Level);
            return true;
        }

        public void SetLastEnemyTypeIndex(int level, int index)
        {
            if (Save.LastEnemyTypeIndex == index && Save.LastEnemyTypeIndexLevel == level)
                return;

            Save.LastEnemyTypeIndex = index;
            Save.LastEnemyTypeIndexLevel = level;
            _saveService.Save();
        }
    }
}
