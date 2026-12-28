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

        public override string ToString()
            => $"level={Level} cycle={CycleIndex} band={Band} difficulty={Difficulty} seed={Seed}";
    }

    public static class LevelBandResolver
    {
        public const int CycleLength = 10;

        private const int MinLevel = 1;

        private const int SeedMultiplier = 7919;

        private const int SeedOffset = 17;

        private const int HardCycleIndex = 5;

        private const int VeryHardCycleIndex = CycleLength;

        private const int TrainingMaxCycleIndex = 2;

        private const int EasyMaxCycleIndex = 4;

        public static int SeedFor(int level)
        {
            var safeLevel = level < MinLevel ? MinLevel : level;
            return unchecked(safeLevel * SeedMultiplier + SeedOffset);
        }

        public static LevelProfile Resolve(int level)
        {
            var safeLevel = level < MinLevel ? MinLevel : level;
            var cycleIndex = (safeLevel - 1) % CycleLength + 1;

            LevelBand band;
            PuzzleDifficulty difficulty;

            switch (cycleIndex)
            {
                case HardCycleIndex:
                    band = LevelBand.Hard;
                    difficulty = PuzzleDifficulty.Hard;
                    break;

                case VeryHardCycleIndex:
                    band = LevelBand.VeryHard;
                    difficulty = PuzzleDifficulty.Hardcore;
                    break;

                default:
                    band = LevelBand.Normal;

                    if (cycleIndex <= TrainingMaxCycleIndex)
                        difficulty = PuzzleDifficulty.Training;
                    else if (cycleIndex <= EasyMaxCycleIndex)
                        difficulty = PuzzleDifficulty.Easy;
                    else
                        difficulty = PuzzleDifficulty.Medium;

                    break;
            }

            return new LevelProfile(safeLevel, cycleIndex, band, difficulty, SeedFor(safeLevel));
        }
    }
}
