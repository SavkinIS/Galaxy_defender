using System.Collections.Generic;
using UnityEngine;

namespace Galaxy.Data.Levels
{
    
    [CreateAssetMenu(fileName = "LevelCatalog", menuName = "Galaxy/Level Catalog")]
    public sealed class LevelCatalogSO : ScriptableObject
    {
        [SerializeField] private List<LevelDataSO> _enemies = new();

        public IReadOnlyList<LevelDataSO> Enemies => _enemies;
        public int Count => _enemies?.Count ?? 0;

        public LevelDataSO Get(int index)
        {
            if (_enemies == null || index < 0 || index >= _enemies.Count)
                return null;

            return _enemies[index];
        }
    }
}
