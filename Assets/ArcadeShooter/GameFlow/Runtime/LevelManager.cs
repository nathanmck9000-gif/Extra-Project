using ArcadeShooter.Contracts.Player;
using ArcadeShooter.Contracts.Enemies;
using ArcadeShooter.Contracts.Combat;
using ArcadeShooter.Infrastructure.DependencyInjection;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ArcadeShooter.GameFlow
{
    public class LevelManager : MonoBehaviour
    {
        [Inject]
        private IEnemySpawner _enemySpawner;

        [Inject]
        private IPlayerCharacter _player;

        private IEnemySpawnConfiguration _basicEnemySpawnConfig;

        private IEnemySpawnConfiguration _chunkyEnemySpawnConfig;

        private List<IEnemySpawnConfiguration> _enemiesToSpawn = new();

        public event Action OnGameOver;

        private int _currentLevel = 1;
        private bool _initialized;
        private bool _isGameOver;

        public int CurrentLevel => _currentLevel;


        public void Initialize(IEnemySpawnConfiguration basicEnemySpawnConfig, IEnemySpawnConfiguration chunkyEnemySpawnConfig)
        {
            if (_initialized)
                return;

            if (_player == null || _enemySpawner == null)
                throw new InvalidOperationException("LevelManager dependencies have not been injected.");

            _basicEnemySpawnConfig = basicEnemySpawnConfig ??
                throw new ArgumentNullException(nameof(basicEnemySpawnConfig));

            _chunkyEnemySpawnConfig = chunkyEnemySpawnConfig ??
                throw new ArgumentNullException(nameof(chunkyEnemySpawnConfig));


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


        private List<IEnemySpawnConfiguration> GetEnemiesForCurrentLevel()
        {
            _enemiesToSpawn.Clear();

            for (int i = 0; i < _currentLevel; i++)
            {
                int randomNumber = UnityEngine.Random.Range(1, 4);

                if (_currentLevel > 2 && randomNumber == 1)
                {
                    _enemiesToSpawn.Add(_chunkyEnemySpawnConfig);
                }
                else
                {
                    _enemiesToSpawn.Add(_basicEnemySpawnConfig);
                }
            }

            return _enemiesToSpawn;
        }


        private void StartNextLevel()
        {
            _enemySpawner.SpawnEnemies(listOfEnemiesToSpawn: GetEnemiesForCurrentLevel());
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