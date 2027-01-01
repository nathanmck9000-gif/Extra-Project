using ArcadeShooter.Contracts.Enemies;
using ArcadeShooter.Infrastructure.DependencyInjection;
using UnityEngine;
using UnityEngine.Pool;

namespace ArcadeShooter.Enemies
{
    public sealed class EnemySpawnIndicatorPool<T> : IEnemySpawnIndicatorPool
        where T : EnemySpawnIndicator
    {
        private readonly T _prefab;

        private readonly IObjectPool<T> _pool;


        public EnemySpawnIndicatorPool(T prefab, bool collectionCheck, int defaultCapacity, int maxSize)
        {
            _prefab = prefab;

            _pool = new ObjectPool<T>(
                createFunc: CreatePooledEnemySpawnIndicator,
                actionOnGet: OnPoolGet,
                actionOnRelease: OnPoolRelease,
                actionOnDestroy: OnPoolDestroy,
                collectionCheck: collectionCheck,
                defaultCapacity: defaultCapacity,
                maxSize: maxSize
            );
        }


        private T CreatePooledEnemySpawnIndicator()
        {
            T enemySpawnIndicator = Object.Instantiate(_prefab);

            enemySpawnIndicator.gameObject.SetActive(false);

            // Give this enemySpawnIndicator a reference to its
            // own pool's return method.
            enemySpawnIndicator.SetReturnToPool(ReturnToPool);

            // Inject any dependencies required by this enemySpawnIndicator.
            Injector.Instance.Inject(enemySpawnIndicator);

            return enemySpawnIndicator;
        }


        private void OnPoolGet(T enemySpawnIndicator)
        {
            enemySpawnIndicator.OnPoolGet();
            enemySpawnIndicator.gameObject.SetActive(true);
        }


        private void OnPoolRelease(T enemySpawnIndicator)
        {
            enemySpawnIndicator.gameObject.SetActive(false);
        }


        private void OnPoolDestroy(T enemySpawnIndicator)
        {
            Object.Destroy(enemySpawnIndicator.gameObject);
        }


        private void ReturnToPool(EnemySpawnIndicator enemySpawnIndicator)
        {
            _pool.Release((T)enemySpawnIndicator);
        }


        public IEnemySpawnIndicator Get()
        {
            return _pool.Get();
        }
    }
}