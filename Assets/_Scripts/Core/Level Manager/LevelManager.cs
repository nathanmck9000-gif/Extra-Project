using DependencyInjection;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Inject]
    private EnemySpawner _enemySpawner;

    private int _currentLevel = 1;


    // Get the appropriate number of enemies from the object pool
    // Put these enemies in a list
    // Set their position to a random spawn position


    public void BeginGame()
    {
        StartNextLevel();
    }


    private void StartNextLevel()
    {
        _enemySpawner.SpawnEnemiesAtRandomStartPositions(_currentLevel);
    }


    private void EndCurrentLevel()
    {
        // Logic to end the level, e.g., clear enemies, show UI, etc.

        _currentLevel++;
    }


    public void OnAllEnemiesDefeated()
    {
        EndCurrentLevel();
        StartNextLevel();
    }
}
