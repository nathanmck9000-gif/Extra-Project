

namespace ArcadeShooter.Contracts.Combat
{
    public interface IProjectileTarget
    {
        public void OnProjectileHit(int damageAmount);
    }
}