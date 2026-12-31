

using UnityEngine.Pool;

namespace ArcadeShooter
{
    public interface IProjectile
    {
        IObjectPool<IProjectile> Pool { get; }

        void Initialize(IProjectile prefab);
    }
}
