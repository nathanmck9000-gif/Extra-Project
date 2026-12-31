using ArcadeShooter.Contracts.Combat;
using System;
using UnityEngine;

namespace ArcadeShooter.Projectiles
{
    public sealed class ProjectileShooter : IProjectileShooter
    {
        public void ShootProjectile(IProjectilePool projectilePool, Vector3 position, Quaternion rotation)
        {
            if (projectilePool == null)
                throw new ArgumentNullException(nameof(projectilePool));


            IProjectile projectile = projectilePool.Get();

            projectile.Launch(position, rotation);
        }
    }
}
