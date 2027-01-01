using ArcadeShooter.Contracts.Enemies;
using ArcadeShooter.Infrastructure.DependencyInjection;
using UnityEngine;
using UnityEngine.Pool;

namespace ArcadeShooter.Enemies
{
    public sealed class EnemyPool<T> : IEnemyPool
        where T : Enemy
    {
        private readonly T _prefab;

        private readonly IObjectPool<T> _pool;


        public EnemyPool(T prefab, bool collectionCheck, int defaultCapacity, int maxSize)
        {
            _prefab = prefab;

            _pool = new ObjectPool<T>(
                createFunc: CreatePooledEnemy,
                actionOnGet: OnPoolGet,
                actionOnRelease: OnPoolRelease,
                actionOnDestroy: OnPoolDestroy,
                collectionCheck: collectionCheck,
                defaultCapacity: defaultCapacity,
                maxSize: maxSize
            );
        }


        private T CreatePooledEnemy()
        {
            var enemy = Object.Instantiate(_prefab);

            enemy.gameObject.SetActive(true);

            // Give this enemy a reference to its
            // own pool's return method.
            enemy.SetReturnToPool(ReturnToPool);

            // Inject any dependencies required by this enemy.
            Injector.Instance.Inject(enemy);

            return enemy;
        }


        private void OnPoolGet(T enemy)
        {
            enemy.OnPoolGet();
            enemy.gameObject.SetActive(true);
        }


        private void OnPoolRelease(T enemy)
        {
            enemy.gameObject.SetActive(false);
        }


        private void OnPoolDestroy(T enemy)
        {
            Object.Destroy(enemy.gameObject);
        }


        private void ReturnToPool(Enemy enemy)
        {
            _pool.Release((T)enemy);
        }


        public IEnemy Get()
        {
            return _pool.Get();
        }
    }
}