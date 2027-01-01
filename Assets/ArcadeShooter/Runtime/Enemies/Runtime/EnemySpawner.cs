using ArcadeShooter.Contracts.Combat;
using ArcadeShooter.Contracts.Enemies;
using ArcadeShooter.Infrastructure.DependencyInjection;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace ArcadeShooter.Enemies
{
    public class EnemySpawner : MonoBehaviour, IEnemySpawner
    {
        private static WaitForSeconds _waitForSeconds2 = new(2f);

        private Coroutine _spawnEnemiesCoroutine;

        public event System.Action OnAllEnemiesDefeated;

        private IEnemyPool _basicEnemyPool;
        private IEnemyPool _chunkyEnemyPool;

        [Inject]
        private IObjectPool<EnemySpawnIndicator> _indicatorPool;

        [Inject]
        private List<IEnemy> _activeEnemies;

        private List<EnemySpawnIndicator> _activeIndicators = new();



        public void Initialize(IEnemyPool basicEnemyPool, IEnemyPool chunkyEnemyPool)
        {
            _basicEnemyPool = basicEnemyPool;
            _chunkyEnemyPool = chunkyEnemyPool;
        }


        public void SpawnEnemies(int amount)
        {
            SpawnEnemiesAtRandomStartPositions(amount);
        }


        private void SpawnEnemiesAtRandomStartPositions(int amount)
        {
            // Stop any existing spawning coroutine.
            if (_spawnEnemiesCoroutine != null)
            {
                StopCoroutine(_spawnEnemiesCoroutine);
                _spawnEnemiesCoroutine = null;
            }

            List<Vector3> spawnPositions = GetRandomSpawnPositions(amount);

            _spawnEnemiesCoroutine = StartCoroutine(SpawnEnemiesCoroutine(spawnPositions));
        }


        private IEnumerator SpawnEnemiesCoroutine(List<Vector3> spawnPositions)
        {
            foreach (Vector3 position in spawnPositions)
            {
                var indicator = _indicatorPool.Get();

                indicator.transform.SetPositionAndRotation(position, Quaternion.identity);

                _activeIndicators.Add(indicator);
            }

            yield return _waitForSeconds2;


            foreach (Vector3 position in spawnPositions)
            {
                var enemy = _basicEnemyPool.Get();

                enemy.GetTransform().SetPositionAndRotation(position, Quaternion.identity);

                _activeEnemies.Add(enemy);
            }

            _spawnEnemiesCoroutine = null;
        }


        public void ResetSpawner()
        {
            // Stop the spawning coroutine if it's active.
            if (_spawnEnemiesCoroutine != null)
            {
                StopCoroutine(_spawnEnemiesCoroutine);
                _spawnEnemiesCoroutine = null;
            }

            ReturnAllEnemiesToPool();
            ReturnAllIndicatorsToPool();
        }


        public void ReturnEnemyToPool(IEnemy enemy)
        {
            // If cannot remove enemy from the list of active enemies, then the enemy has already been returned.
            if (!_activeEnemies.Remove(enemy))
                return;

            enemy.Release();

            if (_activeEnemies.Count == 0)
            {
                OnAllEnemiesDefeated?.Invoke();
            }
        }


        private void ReturnAllEnemiesToPool()
        {
            var enemies = _activeEnemies.ToArray();

            _activeEnemies.Clear();

            foreach (var enemy in enemies)
            {
                enemy.Release();
            }
        }


        public void ReturnIndicatorToPool(EnemySpawnIndicator indicator)
        {
            _activeIndicators.Remove(indicator);

            _indicatorPool.Release(indicator);
        }


        private void ReturnAllIndicatorsToPool()
        {
            var indicators = _activeIndicators.ToArray();

            foreach (var indicator in indicators)
            {
                ReturnIndicatorToPool(indicator);
            }
        }


        private List<Vector3> GetRandomSpawnPositions(int amount)
        {
            List<Vector3> positions = new(amount);

            for (int i = 0; i < amount; i++)
            {
                positions.Add(GetRandomSpawnPosition());
            }

            return positions;
        }


        private static Vector3 GetRandomSpawnPosition()
        {
            int region = Random.Range(0, 4);

            float min = 6f;
            float max = 10f;


            return region switch
            {
                // Top
                0 => new Vector3(Random.Range(-max, max), 0f, Random.Range(min, max)),

                // Bottom
                1 => new Vector3(Random.Range(-max, max), 0f, Random.Range(-min, -max)),

                // Left
                2 => new Vector3(Random.Range(-min, -max), 0f, Random.Range(-max, max)),

                // Right
                3 => new Vector3(Random.Range(min, max), 0f, Random.Range(-max, max)),

                // Default
                _ => new Vector3(10f, 0f, 10f)
            };
        }
    }
}




//[ContextMenu("SpawnEnemyTest")]
//public void SpawnEnemyTest()
//{
//    var enemy = GetEnemyFromPool();
//    Injector.Instance.Inject(enemy);
//    RandomiseStartPosition(enemy);
//}

