using ArcadeShooter.Assets._Scripts.Core.Menus;
using ArcadeShooter.Assets._Scripts.Enemies;
using ArcadeShooter.Assets._Scripts.Players;
using DependencyInjection;
using UnityEngine;

namespace ArcadeShooter.Assets._Scripts.Core.Level_Manager
{
    public class LevelManager : MonoBehaviour
    {
        [Inject]
        private EnemySpawner _enemySpawner;

        [Inject]
        private Player _player;

        private int _currentLevel = 1;


        // Get the appropriate number of enemies from the object pool
        // Put these enemies in a list
        // Set their position to a random spawn position


        public void Initialize()
        {
            _player.OnPlayerDied += GameOver;
            _enemySpawner.OnAllEnemiesDefeated += OnAllEnemiesDefeated;
            Debug.Log("Level Manager initialized.");
        }


        public void BeginGame()
        {
            _currentLevel = 1;

            _player.ResetPlayer();
            _enemySpawner.ResetSpawner();

            MenuManager.Instance.SetActiveMenu(null);

            StartNextLevel();
        }


        private void StartNextLevel()
        {
            Debug.Log($"Starting Level {_currentLevel}");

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


        public void GameOver()
        {
            Debug.Log("Game Over!");
            MenuManager.Instance.SetActiveMenu(MenuManager.Instance.GameOverMenu);
        }


        public void RestartGame()
        {
            BeginGame();
        }


        public void OnDestroy()
        {
            if (_player != null)
                _player.OnPlayerDied -= GameOver;

            if (_enemySpawner != null)
                _enemySpawner.OnAllEnemiesDefeated -= OnAllEnemiesDefeated;
        }
    }
}