namespace Galaxy.Infrastructure.Levels
{
   
    public interface IEnemySelector
    {
        
        int ResolveTypeIndex(int level, int seed, int typesCount, int lastIndex);
    }

    public sealed class EnemySelector : IEnemySelector
    {
        public int ResolveTypeIndex(int level, int seed, int typesCount, int lastIndex)
        {
            if (typesCount <= 0)
                return -1;

            
            if (typesCount == 1)
                return 0;

            var safeLevel = level < 1 ? 1 : level;

            if (safeLevel <= typesCount)
                return safeLevel - 1;

            var random = new System.Random(seed);
            var candidate = random.Next(typesCount);

            if (candidate == lastIndex)
                candidate = (candidate + 1) % typesCount;

            return candidate;
        }
    }
}
