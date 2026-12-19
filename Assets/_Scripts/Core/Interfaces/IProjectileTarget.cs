using ArcadeShooter.Assets._Scripts.Projectiles;

namespace ArcadeShooter.Assets._Scripts.Core.Interfaces
{
    public interface IProjectileTarget
    {
        public void OnProjectileHit(Projectile projectile);
    }
}