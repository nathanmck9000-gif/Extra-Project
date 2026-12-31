using ArcadeShooter.Contracts.Combat;
using System;
using UnityEngine;

namespace ArcadeShooter.Projectiles
{
    public sealed class ProjectileShooter : IProjectileShooter
    {
        public void ShootProjectile(IProjectile projectile, Vector3 position, Quaternion rotation)
        {
            if (projectile == null)
                throw new InvalidOperationException(nameof(projectile));

            if (projectile.Pool == null)
                throw new InvalidOperationException("Projectile pool has not been initialized.");


            IProjectile spawnedProjectile = projectile.Pool.Get();

            ((MonoBehaviour)spawnedProjectile).transform.SetPositionAndRotation(position, rotation);
        }
    }
}
