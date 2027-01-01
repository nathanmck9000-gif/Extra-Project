using ArcadeShooter.Contracts.Enemies;
using System;

namespace ArcadeShooter.Enemies
{
    public static class EnemySpawnIndicatorPoolFactory
    {
        public static IEnemySpawnIndicatorPool CreatePool<T>(T prefab, bool collectionCheck = true, int defaultCapacity = 20, int maxSize = 100)
            where T : EnemySpawnIndicator
        {
            if (prefab == null)
                throw new ArgumentNullException(nameof(prefab));

            if (defaultCapacity < 0)
                throw new ArgumentOutOfRangeException(nameof(defaultCapacity));

            if (maxSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxSize));


            return new EnemySpawnIndicatorPool<T>(prefab, collectionCheck, defaultCapacity, maxSize);
        }
    }
}