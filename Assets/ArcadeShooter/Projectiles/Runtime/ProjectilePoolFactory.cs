using ArcadeShooter.Contracts.Combat;
using System;

namespace ArcadeShooter.Projectiles
{
    public static class ProjectilePoolFactory
    {
        public static IProjectilePool CreatePool<T>(T prefab, bool collectionCheck = true, int defaultCapacity = 20, int maxSize = 100)
            where T : Projectile
        {
            if (prefab == null)
                throw new ArgumentNullException(nameof(prefab));

            if (defaultCapacity < 0)
                throw new ArgumentOutOfRangeException(nameof(defaultCapacity));

            if (maxSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxSize));


            return new ProjectilePool<T>(prefab, collectionCheck, defaultCapacity, maxSize);
        }
    }
}