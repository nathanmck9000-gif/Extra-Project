using ArcadeShooter.Contracts.Player;
using ArcadeShooter.Contracts.Combat;
using ArcadeShooter.Infrastructure.DependencyInjection;
using System;
using UnityEngine;

namespace ArcadeShooter.GameFlow
{
    public class LevelManager : MonoBehaviour
    {
        [Inject]
        private IEnemySpawner _enemyWaveSpawner;

        [Inject]
        private IPlayerCharacter _player;

        public event Action OnGameOver;

        private int _currentLevel = 1;
        private bool _initialized;
        private bool _isGameOver;

        public int CurrentLevel => _currentLevel;


        public void Initialize()
        {
            if (_initialized)
                return;

            if (_player == null || _enemyWaveSpawner == null)
                throw new InvalidOperationException("LevelManager dependencies have not been injected.");

            _player.OnPlayerDied += GameOver;
            _enemyWaveSpawner.OnAllEnemiesDefeated += OnAllEnemiesDefeated;
            _initialized = true;
        }


        public void BeginGame()
        {
            if (!_initialized)
                throw new InvalidOperationException("LevelManager must be initialized before the game begins.");

            _currentLevel = 1;
            _isGameOver = false;
            _player.ResetForNewGame();
            _enemyWaveSpawner.ResetSpawner();
            StartNextLevel();
        }


        private void StartNextLevel()
        {
            _enemyWaveSpawner.SpawnEnemies(amount: _currentLevel);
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

            if (_enemyWaveSpawner != null)
                _enemyWaveSpawner.OnAllEnemiesDefeated -= OnAllEnemiesDefeated;
        }
    }
}