using UnityEngine;

namespace ArcadeShooter.Contracts.Combat
{
    public interface IProjectileShooter
    {
        void ShootProjectile(IProjectile projectile, Vector3 spawnPosition, Quaternion spawnRotation);
    }
}
