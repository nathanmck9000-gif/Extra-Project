using System;
using ArcadeShooter.Contracts.Combat;
using UnityEngine;

namespace ArcadeShooter.Projectiles
{
    public sealed class ProjectileLauncher : IProjectileLauncher
    {
        public void LaunchProjectile(Vector3 position, Quaternion rotation)
        {
            if (BasicProjectile.Pool == null)
                throw new InvalidOperationException("BasicProjectile pool has not been initialized.");

            Projectile projectile = BasicProjectile.Pool.Get();

            projectile.transform.SetPositionAndRotation(position, rotation);
        }
    }
}
