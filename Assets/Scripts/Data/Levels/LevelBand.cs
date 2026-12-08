namespace Galaxy.Data.Levels
{
    public enum LevelBand
    {
        Normal = 0,
        Hard = 1,
        VeryHard = 2
    }

    public readonly struct LevelProfile
    {
        public readonly int Level;
        public readonly int CycleIndex;
        public readonly LevelBand Band;
        public readonly PuzzleDifficulty Difficulty;
        public readonly int Seed;

        public LevelProfile(int level, int cycleIndex, LevelBand band, PuzzleDifficulty difficulty, int seed)
        {
            Level = level;
            CycleIndex = cycleIndex;
            Band = band;
            Difficulty = difficulty;
            Seed = seed;
        }

        public bool IsHard => Band != LevelBand.Normal;

        public override string ToString()
            => $"level={Level} cycle={CycleIndex} band={Band} difficulty={Difficulty} seed={Seed}";
    }

    public static class LevelBandResolver
    {
        public const int CycleLength = 10;
      
        public static int SeedFor(int level)
        {
            var safeLevel = level < 1 ? 1 : level;
            return unchecked(safeLevel * 7919 + 17);
        }

        public static LevelProfile Resolve(int level)
        {
            var safeLevel = level < 1 ? 1 : level;
            var cycleIndex = (safeLevel - 1) % CycleLength + 1;

            LevelBand band;
            PuzzleDifficulty difficulty;

            switch (cycleIndex)
            {
                case 5:
                    band = LevelBand.Hard;
                    difficulty = PuzzleDifficulty.Hard;
                    break;

                case 10:
                    band = LevelBand.VeryHard;
                    difficulty = PuzzleDifficulty.Hardcore;
                    break;

                default:
                    band = LevelBand.Normal;

                    if (cycleIndex <= 2)
                        difficulty = PuzzleDifficulty.Training;
                    else if (cycleIndex <= 4)
                        difficulty = PuzzleDifficulty.Easy;
                    else
                        difficulty = PuzzleDifficulty.Medium;

                    break;
            }

            return new LevelProfile(safeLevel, cycleIndex, band, difficulty, SeedFor(safeLevel));
        }
    }
}
