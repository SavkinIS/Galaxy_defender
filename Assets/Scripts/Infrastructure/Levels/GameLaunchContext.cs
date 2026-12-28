using Galaxy.Data.Levels;

namespace Galaxy.Infrastructure.Levels
{
   
    public interface IGameLaunchContext
    {
        bool HasLevel { get; }

        int Level { get; }

        int Seed { get; }

        bool HasMapOverride { get; }

        int MapOverride { get; }

        bool HasDifficultyOverride { get; }

        PuzzleDifficulty DifficultyOverride { get; }

        void SetLevel(int level);

        void SetCheatOverrides(int mapIndex, PuzzleDifficulty difficulty);

        void ClearCheatOverrides();
    }

    public sealed class GameLaunchContext : IGameLaunchContext
    {
        private int _mapOverride = -1;

        public bool HasLevel { get; private set; }

        public int Level { get; private set; }

        public int Seed { get; private set; }

        public bool HasMapOverride => _mapOverride >= 0;

        public int MapOverride => _mapOverride;

        public bool HasDifficultyOverride { get; private set; }

        public PuzzleDifficulty DifficultyOverride { get; private set; }

        public void SetLevel(int level)
        {
            var safeLevel = level < 1 ? 1 : level;

            Level = safeLevel;
            Seed = LevelBandResolver.SeedFor(safeLevel);
            HasLevel = true;
        }

        public void SetCheatOverrides(int mapIndex, PuzzleDifficulty difficulty)
        {
            _mapOverride = mapIndex;
            HasDifficultyOverride = true;
            DifficultyOverride = difficulty;
        }

        public void ClearCheatOverrides()
        {
            _mapOverride = -1;
            HasDifficultyOverride = false;
        }
    }
}
