using ArcadeShooter.Contracts.Combat;
using ArcadeShooter.Contracts.Enemies;
using ArcadeShooter.Contracts.GameFlow;
using ArcadeShooter.Enemies;
using ArcadeShooter.GameFlow;
using ArcadeShooter.Player;
using ArcadeShooter.Projectiles;
using ArcadeShooter.UI.Menus;
using Cysharp.Threading.Tasks;
using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ArcadeShooter.Bootstrap
{
    public sealed class GameSessionCoordinator : MonoBehaviour, IGameSession
    {
        private const string GameSceneName = "GameScene";

        private IProjectilePool _basicProjectilePool;
        private IProjectilePool _homingProjectilePool;

        private IEnemyPool _basicEnemyPool;
        private IEnemyPool _chunkyEnemyPool;

        private Player.Player _player;
        private EnemySpawner _enemySpawner;
        private LevelManager _levelManager;
        private MenuManager _menuManager;
        private bool _initialized;


        public void Initialize(Player.Player player, EnemySpawner enemySpawner, LevelManager levelManager,
            MenuManager menuManager, IProjectilePool basicProjectilePool, IProjectilePool homingProjectilePool,
            IEnemyPool basicEnemyPool, IEnemyPool chunkyEnemyPool)
        {
            if (_initialized)
                return;


            if (player == null)
                throw new ArgumentNullException(nameof(player));
            _player = player;

            if (enemySpawner == null)
                throw new ArgumentNullException(nameof(player));
            _enemySpawner = enemySpawner;

            if (levelManager == null)
                throw new ArgumentNullException(nameof(player));
            _levelManager = levelManager;

            if (menuManager == null)
                throw new ArgumentNullException(nameof(player));
            _menuManager = menuManager;

            if (basicProjectilePool == null)
                throw new ArgumentNullException(nameof(basicProjectilePool));

            _basicProjectilePool = basicProjectilePool;

            if (homingProjectilePool == null)
                throw new ArgumentNullException(nameof(homingProjectilePool));

            _homingProjectilePool = homingProjectilePool;

            if (basicEnemyPool == null)
                throw new ArgumentNullException(nameof(basicEnemyPool));

            _basicEnemyPool = basicEnemyPool;

            if (chunkyEnemyPool == null)
                throw new ArgumentNullException(nameof(chunkyEnemyPool));

            _chunkyEnemyPool = chunkyEnemyPool;


            _levelManager.OnGameOver += HandleGameOver;
            _initialized = true;
        }


        public async Task StartGameAsync()
        {
            EnsureInitialized();

            Scene gameScene = SceneManager.GetSceneByName(GameSceneName);
            if (!gameScene.IsValid() || !gameScene.isLoaded)
            {
                await SceneManager.LoadSceneAsync(GameSceneName, LoadSceneMode.Additive).ToUniTask();
                gameScene = SceneManager.GetSceneByName(GameSceneName);
            }

            if (!gameScene.IsValid() || !gameScene.isLoaded)
                throw new InvalidOperationException($"Scene '{GameSceneName}' could not be loaded.");

            SceneManager.SetActiveScene(gameScene);
            MoveToScene(_player.gameObject, gameScene);
            MoveToScene(_enemySpawner.gameObject, gameScene);
            MoveToScene(_levelManager.gameObject, gameScene);

            _player.gameObject.SetActive(true);
            _enemySpawner.gameObject.SetActive(true);
            _levelManager.gameObject.SetActive(true);

            _player.Initialize(_basicProjectilePool, _homingProjectilePool);
            _enemySpawner.Initialize(_basicEnemyPool, _chunkyEnemyPool);
            _menuManager.CloseAllMenus();
            _levelManager.BeginGame();
        }


        public void RestartGame()
        {
            EnsureInitialized();
            _menuManager.CloseAllMenus();
            _levelManager.BeginGame();
        }


        private void HandleGameOver()
        {
            _menuManager.SetActiveMenu(_menuManager.GameOverMenu);
        }


        private void EnsureInitialized()
        {
            if (!_initialized)
                throw new InvalidOperationException("GameSessionCoordinator has not been initialized by GameInitiator.");
        }


        private static void MoveToScene(GameObject target, Scene scene)
        {
            if (target.scene != scene)
                SceneManager.MoveGameObjectToScene(target, scene);
        }


        private void OnDestroy()
        {
            if (_levelManager != null)
                _levelManager.OnGameOver -= HandleGameOver;
        }
    }
}