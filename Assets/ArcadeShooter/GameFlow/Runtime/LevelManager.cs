using ArcadeShooter.Contracts.Player;
using ArcadeShooter.Contracts.Enemies;
using ArcadeShooter.Contracts.Combat;
using ArcadeShooter.Infrastructure.DependencyInjection;
using System;
using UnityEngine;

namespace ArcadeShooter.GameFlow
{
    public class LevelManager : MonoBehaviour
    {
        [Inject]
        private IEnemySpawner _enemySpawner;

        [Inject]
        private IPlayerCharacter _player;

        private IEnemyPool _basicEnemyPool;

        private IEnemyPool _chunkyEnemyPool;

        public event Action OnGameOver;

        private int _currentLevel = 1;
        private bool _initialized;
        private bool _isGameOver;

        public int CurrentLevel => _currentLevel;


        public void Initialize(IEnemyPool basicEnemyPool, IEnemyPool chunkyEnemyPool)
        {
            if (_initialized)
                return;

            if (_player == null || _enemySpawner == null)
                throw new InvalidOperationException("LevelManager dependencies have not been injected.");

            _basicEnemyPool = basicEnemyPool ?? throw new ArgumentNullException(nameof(basicEnemyPool));
            _chunkyEnemyPool = chunkyEnemyPool ?? throw new ArgumentNullException(nameof(chunkyEnemyPool));

            _player.OnPlayerDied += GameOver;
            _enemySpawner.OnAllEnemiesDefeated += OnAllEnemiesDefeated;
            _initialized = true;
        }


        public void BeginGame()
        {
            if (!_initialized)
                throw new InvalidOperationException("LevelManager must be initialized before the game begins.");

            _currentLevel = 1;
            _isGameOver = false;
            _player.ResetForNewGame();
            _enemySpawner.ResetSpawner();
            StartNextLevel();
        }


        private void StartNextLevel()
        {
            _enemySpawner.SpawnEnemies(enemyType: _basicEnemyPool, amount: _currentLevel);
        }


        private void EndCurrentLevel()
        {
            _currentLevel++;
        }


        private void OnAllEnemiesDefeated()
        {
            if (_isGameOver)
                return;

            EndCurrentLevel();
            StartNextLevel();
        }


        private void GameOver()
        {
            if (_isGameOver)
                return;

            _isGameOver = true;
            OnGameOver?.Invoke();
        }


        private void OnDestroy()
        {
            if (_player != null)
                _player.OnPlayerDied -= GameOver;

            if (_enemySpawner != null)
                _enemySpawner.OnAllEnemiesDefeated -= OnAllEnemiesDefeated;
        }
    }
}