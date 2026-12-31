using UnityEngine;

namespace ArcadeShooter.Contracts.Combat
{
    public interface IProjectileShooter
    {
        void ShootProjectile(IProjectilePool projectilePool, Vector3 spawnPosition, Quaternion spawnRotation);
    }
}
