using UnityEngine;

namespace ArcadeShooter.Contracts.Combat
{
    public interface IProjectileLauncher
    {
        void LaunchProjectile(Vector3 position, Quaternion rotation);
    }
}
