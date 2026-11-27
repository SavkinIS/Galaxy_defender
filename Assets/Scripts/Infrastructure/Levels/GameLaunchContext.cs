using Galaxy.Data.Levels;

namespace Galaxy.Infrastructure.Levels
{
   
    public interface IGameLaunchContext
    {
        bool HasLevel { get; }
        int Level { get; }
        int Seed { get; }
        
        void SetLevel(int level);
    }

    public sealed class GameLaunchContext : IGameLaunchContext
    {
        public bool HasLevel { get; private set; }
        public int Level { get; private set; }
        public int Seed { get; private set; }

        public void SetLevel(int level)
        {
            var safeLevel = level < 1 ? 1 : level;

            Level = safeLevel;
            Seed = LevelBandResolver.SeedFor(safeLevel);
            HasLevel = true;
        }
    }
}
