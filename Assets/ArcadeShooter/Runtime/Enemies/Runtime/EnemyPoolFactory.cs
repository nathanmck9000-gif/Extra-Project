using ArcadeShooter.Contracts.Enemies;
using System;

namespace ArcadeShooter.Enemies
{
    public static class EnemyPoolFactory
    {
        public static IEnemyPool CreatePool<T>(T prefab, bool collectionCheck = true, int defaultCapacity = 20, int maxSize = 100)
            where T : Enemy
        {
            if (prefab == null)
                throw new ArgumentNullException(nameof(prefab));

            if (defaultCapacity < 0)
                throw new ArgumentOutOfRangeException(nameof(defaultCapacity));

            if (maxSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxSize));


            return new EnemyPool<T>(prefab, collectionCheck, defaultCapacity, maxSize);
        }
    }
}