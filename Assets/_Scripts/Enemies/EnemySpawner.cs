using DependencyInjection;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class EnemySpawner : MonoBehaviour
{
    private static WaitForSeconds _waitForSeconds2 = new(2f);

    [Inject]
    private IObjectPool<Enemy> _enemyPool;

    [Inject]
    private IObjectPool<EnemySpawnIndicator> _indicatorPool;

    [Inject]
    private List<Enemy> _activeEnemies;

    [Inject]
    private Transform _playerTransform;

    [Inject]
    private LevelManager _levelManager;



    public void SpawnEnemiesAtRandomStartPositions(int amount)
    {
        List<Vector3> spawnPositions = GetRandomSpawnPositions(amount);

        StartCoroutine(SpawnEnemiesCoroutine(spawnPositions));
    }


    private IEnumerator SpawnEnemiesCoroutine(List<Vector3> spawnPositions)
    {
        foreach (Vector3 position in spawnPositions)
        {
            var indicator = _indicatorPool.Get();

            indicator.transform.SetPositionAndRotation(position, Quaternion.identity);
        }

        yield return _waitForSeconds2;


        foreach (Vector3 position in spawnPositions)
        {
            var enemy = _enemyPool.Get();

            enemy.transform.SetPositionAndRotation(position, Quaternion.identity);
        }
    }


    public void ReturnEnemyToPool(Enemy enemy)
    {
        _enemyPool.Release(enemy);


        if (_activeEnemies.Count == 0)
        {
            _levelManager.OnAllEnemiesDefeated();
        }
    }


    public void ReturnIndicatorToPool(EnemySpawnIndicator indicator)
    {
        _indicatorPool.Release(indicator);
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





//[ContextMenu("SpawnEnemyTest")]
//public void SpawnEnemyTest()
//{
//    var enemy = GetEnemyFromPool();
//    Injector.Instance.Inject(enemy);
//    RandomiseStartPosition(enemy);
//}

