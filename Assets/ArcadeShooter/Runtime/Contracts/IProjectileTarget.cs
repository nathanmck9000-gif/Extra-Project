using UnityEngine;

namespace ArcadeShooter.Contracts.Combat
{
    public interface IProjectileTarget
    {
        public void OnProjectileHit(int damageAmount, Vector3 knockbackDirection, float knockbackForce);

        public Vector3 GetPosition();
    }
}