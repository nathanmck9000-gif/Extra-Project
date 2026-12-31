using ArcadeShooter.Contracts.Combat;
using ArcadeShooter.Infrastructure.DependencyInjection;
using UnityEngine;
using UnityEngine.Pool;

namespace ArcadeShooter.Projectiles
{
    internal sealed class ProjectilePool<T> : IProjectilePool
        where T : Projectile
    {
        private readonly T _prefab;

        private readonly IObjectPool<T> _pool;


        public ProjectilePool(T prefab, bool collectionCheck, int defaultCapacity, int maxSize)
        {
            _prefab = prefab;

            _pool = new ObjectPool<T>(
                createFunc: CreatePooledProjectile,

                actionOnGet: OnPoolGet,

                actionOnRelease: OnPoolRelease,

                actionOnDestroy: OnPoolDestroy,

                collectionCheck: collectionCheck,

                defaultCapacity: defaultCapacity,

                maxSize: maxSize
            );
        }


        private T CreatePooledProjectile()
        {
            var projectile = Object.Instantiate(_prefab);

            projectile.gameObject.SetActive(false);

            // Give this projectile a reference to its
            // own pool's return method.
            projectile.SetReturnToPool(ReturnToPool);

            // Inject any dependencies required by this projectile.
            Injector.Instance.Inject(projectile);

            return projectile;
        }


        private void OnPoolGet(T projectile)
        {
            projectile.OnPoolGet();
        }


        private void OnPoolRelease(T projectile)
        {
            projectile.gameObject.SetActive(false);
        }


        private void OnPoolDestroy(T projectile)
        {
            Object.Destroy(projectile.gameObject);
        }


        private void ReturnToPool(Projectile projectile)
        {
            _pool.Release((T)projectile);
        }


        public IProjectile Get()
        {
            return _pool.Get();
        }
    }
}
