using ArcadeShooter.Assets._Scripts.Core.LoadingScreen;
using ArcadeShooter.Assets._Scripts.Core.Menus;
using ArcadeShooter.Assets._Scripts.Core.Level_Manager;
using ArcadeShooter.Assets._Scripts.Core.Sounds;
using ArcadeShooter.Assets._Scripts.Core.UI;
using ArcadeShooter.Assets._Scripts.Input;
using ArcadeShooter.Assets._Scripts.Enemies;
using ArcadeShooter.Assets._Scripts.Players;
using ArcadeShooter.Assets._Scripts.Projectiles;
using DependencyInjection;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

namespace ArcadeShooter.Assets._Scripts.GameInitiator
{
    [DefaultExecutionOrder(-999)]
    public class GameInitiator : MonoBehaviour, IDependencyProvider
    {
        public enum StartupPhase { NotStarted, InitializingServices, CreatingRuntimeObjects, RegisteringDependencies, InitializingObjects, PreparingGame, Ready, Failed }
        [SerializeField] private bool _logStartupPhases = true;
        public StartupPhase CurrentStartupPhase { get; private set; }
        public string StartupFailure { get; private set; }
        //private UniTask _startupTask;

        [SerializeField] private Player _playerPrefab;
        private Player _player;

        [SerializeField] private Enemy _enemyPrefab;
        [SerializeField] private EnemySpawnIndicator _enemySpawnIndicatorPrefab;

        [SerializeField] private LoadingScreen _loadingScreenPrefab;
        private LoadingScreen _loadingScreen;

        [SerializeField] private Projectile _basicProjectilePrefab;

        [SerializeField] private EnemySpawner _enemySpawnerPrefab;
        private EnemySpawner _enemySpawner;

        [SerializeField] private LevelManager _levelManagerPrefab;
        private LevelManager _levelManager;

        [SerializeField] private MenuManager _menuManagerPrefab;
        private MenuManager _menuManager;

        [SerializeField] private SoundFXManager _soundFXManagerPrefab;
        private SoundFXManager _soundFXManager;

        [SerializeField] private MusicManager _musicManagerPrefab;
        private MusicManager _musicManager;

        [SerializeField] private UIManager _uIManagerPrefab;
        private UIManager _uIManager;

        [SerializeField] private Camera _mainCameraPrefab;
        private Camera _mainCamera;

        //[SerializeField] private GameObject _directionalLightPrefab;
        //private GameObject _directionalLight;

        [SerializeField] private GameObject _eventSystemPrefab;
        private GameObject _eventSystem;


        private List<Enemy> _activeEnemies = new();


        //private Scene _mainMenuScene;
        private Scene _gameScene;


        //[SerializeField] private LevelUI _levelUIPrefab;
        //private LevelUI _levelUI;

        #region Dependencies Provided
        [Provide]
        public PlayerMovement ProvidePlayerMovement()
        {
            return new PlayerMovement();
        }

        [Provide]
        public Transform ProvidePlayerTransform()
        {
            return _player.transform;
        }

        [Provide]
        public Camera ProvideMainCamera()
        {
            return _mainCamera;
        }

        [Provide]
        public GameObject ProvideEnemyPrefab()
        {
            return _enemyPrefab.gameObject;
        }

        [Provide]
        public EnemySpawner ProvideEnemySpawner()
        {
            return _enemySpawner;
        }

        [Provide]
        public List<Enemy> ProvideActiveEnemiesListPool()
        {
            return _activeEnemies;
        }

        [Provide]
        public LevelManager ProvideLevelManager()
        {
            return _levelManager;
        }

        [Provide]
        public Player ProvidePlayer()
        {
            return _player;
        }

        [Provide]
        public EventSystem ProvideEventSystem()
        {
            return _eventSystem.GetComponent<EventSystem>();
        }
        #endregion

        #region Object Pool Settings
        [Tooltip("Throw an exception if trying to return an existing object that is already in the pool")]
        [SerializeField] private bool _collectionCheck = true;

        [Tooltip("The default number of objects to create in the pool")]
        [SerializeField] private int _defaultPoolSize = 20;

        [Tooltip("The hardcap for the maximum number of objects that can be in the pool")]
        [SerializeField] private int _maxPoolSize = 100;


        [Provide]
        public IObjectPool<Enemy> ProvideEnemyObjectPool()
        {
            return new ObjectPool<Enemy>(
                createFunc: () =>
                {
                    var enemy = Instantiate(_enemyPrefab);
                    enemy.gameObject.SetActive(false);
                    Injector.Instance.Inject(enemy);
                    return enemy;
                },
                actionOnGet: enemy =>
                {
                    enemy.gameObject.SetActive(true);
                    enemy.Initialize();
                    _activeEnemies.Add(enemy);
                },
                actionOnRelease: enemy =>
                {
                    enemy.gameObject.SetActive(false);
                    _activeEnemies.Remove(enemy);
                },
                actionOnDestroy: enemy => Destroy(enemy.gameObject),
                collectionCheck: _collectionCheck,
                defaultCapacity: _defaultPoolSize,
                maxSize: _maxPoolSize
            );
        }


        [Provide]
        public IObjectPool<EnemySpawnIndicator> ProvideEnemySpawnIndicatorObjectPool()
        {
            return new ObjectPool<EnemySpawnIndicator>(
                createFunc: () =>
                {
                    var indicator = Instantiate(_enemySpawnIndicatorPrefab);
                    indicator.gameObject.SetActive(false);
                    Injector.Instance.Inject(indicator);
                    return indicator;
                },
                actionOnGet: indicator =>
                {
                    indicator.gameObject.SetActive(true);
                    indicator.ResetIndicator();
                },
                actionOnRelease: indicator =>
                {
                    indicator.gameObject.SetActive(false);
                },
                actionOnDestroy: indicator => Destroy(indicator.gameObject),
                collectionCheck: _collectionCheck,
                defaultCapacity: _defaultPoolSize,
                maxSize: _maxPoolSize
            );
        }
        #endregion


        private void Start()
        {
            Bootstrap();
        }


        private void Bootstrap()
        {
            try
            {
                ValidatePrefabReferences();
                SetStartupPhase(StartupPhase.InitializingServices);
                BindObjects();
                InitializeObjects();
                using var loadingScreenDisposable = new ShowLoadingScreenDisposable(_loadingScreen);
                loadingScreenDisposable.SetLoadingBarPercent(0.2f);

                SetStartupPhase(StartupPhase.CreatingRuntimeObjects);
                CreateRuntimeObjects();
                ValidateCreatedObjects();
                loadingScreenDisposable.SetLoadingBarPercent(0.4f);

                SetStartupPhase(StartupPhase.RegisteringDependencies);
                Injector.Instance.RegisterAsDependencyProvider(this);
                InjectObjects();
                loadingScreenDisposable.SetLoadingBarPercent(0.6f);

                SetStartupPhase(StartupPhase.InitializingObjects);
                InitializeCreatedObjects();
                loadingScreenDisposable.SetLoadingBarPercent(0.8f);

                SetStartupPhase(StartupPhase.PreparingGame);
                PrepareGame();
                loadingScreenDisposable.SetLoadingBarPercent(1f);

                SetStartupPhase(StartupPhase.Ready);
            }
            catch (System.Exception exception)
            {
                StartupFailure = exception.ToString();
                var failedPhase = CurrentStartupPhase;
                CurrentStartupPhase = StartupPhase.Failed;
                Debug.LogError($"[GameInitiator] Startup failed during {failedPhase}: {exception.Message}", this);
            }
        }


        private void SetStartupPhase(StartupPhase phase)
        {
            CurrentStartupPhase = phase;

            if (_logStartupPhases)
                Debug.Log($"[GameInitiator] Startup phase: {phase}", this);
        }


        private void ValidatePrefabReferences()
        {
            Require(_playerPrefab, nameof(_playerPrefab));
            Require(_basicProjectilePrefab, nameof(_basicProjectilePrefab));

            Require(_enemySpawnerPrefab, nameof(_enemySpawnerPrefab));
            Require(_enemyPrefab, nameof(_enemyPrefab));
            Require(_enemySpawnIndicatorPrefab, nameof(_enemySpawnIndicatorPrefab));
            Require(_levelManagerPrefab, nameof(_levelManagerPrefab));

            Require(_loadingScreenPrefab, nameof(_loadingScreenPrefab));
            Require(_menuManagerPrefab, nameof(_menuManagerPrefab));
            Require(_soundFXManagerPrefab, nameof(_soundFXManagerPrefab));
            Require(_musicManagerPrefab, nameof(_musicManagerPrefab));
            Require(_uIManagerPrefab, nameof(_uIManagerPrefab));

            Require(_mainCameraPrefab, nameof(_mainCameraPrefab));
            //Require(_directionalLightPrefab, nameof(_directionalLightPrefab));
            Require(_eventSystemPrefab, nameof(_eventSystemPrefab));
        }

        private static void Require(Object value, string fieldName)
        {
            if (value == null) throw new System.InvalidOperationException($"Required reference '{fieldName}' is not assigned.");
        }


        /// <summary>
        /// Binds objects and services to the dependency injection container.
        /// </summary>
        private void BindObjects()
        {
            // Register/provide dependencies and services.
            // Things that need to exist before game objects are created.

            _loadingScreen = Instantiate(_loadingScreenPrefab);
        }


        /// <summary>
        /// Initializes objects and services that need to be set up before game objects are created.
        /// </summary>
        private void InitializeObjects()
        {
            BasicProjectile.Initialize(_basicProjectilePrefab);
        }


        private void CreateRuntimeObjects()
        {
            _gameScene = SceneManager.GetSceneByName("GameScene");
            _mainCamera = Instantiate(_mainCameraPrefab);
            //_directionalLight = Instantiate(_directionalLightPrefab);
            _eventSystem = Instantiate(_eventSystemPrefab);

            _player = Instantiate(_playerPrefab);
            _player.gameObject.SetActive(false);

            _enemySpawner = Instantiate(_enemySpawnerPrefab);
            _enemySpawner.gameObject.SetActive(false);

            _levelManager = Instantiate(_levelManagerPrefab);
            _levelManager.gameObject.SetActive(false);

            _menuManager = Instantiate(_menuManagerPrefab);
            _soundFXManager = Instantiate(_soundFXManagerPrefab);
            _musicManager = Instantiate(_musicManagerPrefab);

            _uIManager = Instantiate(_uIManagerPrefab);
        }


        private void ValidateCreatedObjects()
        {
            Require(_player, nameof(_player));
            Require(_enemySpawner, nameof(_enemySpawner));
            Require(_levelManager, nameof(_levelManager));
            Require(_menuManager, nameof(_menuManager));
            Require(_eventSystem, nameof(_eventSystem));
            Require(_soundFXManager, nameof(_soundFXManager));
            Require(_musicManager, nameof(_musicManager));
            Require(_uIManager, nameof(_uIManager));


            //if (!_mainMenuScene.IsValid() || !_mainMenuScene.isLoaded)
            //    throw new System.InvalidOperationException("MainMenuScene did not finish loading.");

            if (_eventSystem.GetComponent<EventSystem>() == null)
                throw new System.InvalidOperationException("EventSystem prefab has no EventSystem component.");
        }


        ///// <summary>
        ///// Creates game objects asynchronously, such as loading scenes and instantiating prefabs.
        ///// </summary>
        ///// <returns></returns>
        //private async UniTask LoadMainMenuScene()
        //{
        //    await SceneManager.LoadSceneAsync("MainMenuScene", LoadSceneMode.Additive);
        //    _mainMenuScene = SceneManager.GetSceneByName("MainMenuScene");

        //    if (!_mainMenuScene.IsValid() || !_mainMenuScene.isLoaded)
        //        throw new System.InvalidOperationException("MainMenuScene failed to load.");

        //    SceneManager.SetActiveScene(_mainMenuScene);
        //    _mainMenuScreen = FindMainMenuManager(_mainMenuScene);
        //}


        //private static MainMenu FindMainMenuManager(Scene scene)
        //{
        //    foreach (var root in scene.GetRootGameObjects())
        //    {
        //        var manager = root.GetComponentInChildren<MainMenu>(true);
        //        if (manager != null) return manager;
        //    }
        //    throw new System.InvalidOperationException("MainMenuScene has no MainMenuManager.");
        //}


        /// <summary>
        /// Injects dependencies into the created game objects using the dependency injection container.
        /// </summary>
        private void InjectObjects()
        {
            Injector.Instance.Inject(_player);
            Injector.Instance.Inject(_enemySpawner);
            Injector.Instance.Inject(_levelManager);

            //Injector.Instance.InjectAllDependenciesInScene(_mainMenuScene);

            Injector.Instance.InjectAndRegisterAsProvider(_menuManager);
            Injector.Instance.Inject(_uIManager);

            //Injector.Instance.InjectAllDependenciesInScene(_gameScene);
        }

        ///// <summary>
        ///// Registers the dependencies from the dependency providers.
        ///// </summary>
        //private void RegisterSystemProviders()
        //{
        //    Injector.Instance.RegisterAsDependencyProvider(_enemySpawner);

        //    // Injector.Instance.RegisterAsDependencyProvider(_levelManager);
        //}


        /// <summary>
        /// Initializes the created game objects, such as setting up their initial state or subscribing to events.
        /// </summary>
        private void InitializeCreatedObjects()
        {
            var eventSystem = _eventSystem.GetComponent<EventSystem>();
            InputManager.Initialize(eventSystem);

            _menuManager.Initialize();
            _levelManager.Initialize();
            _soundFXManager.Initialize();
            _musicManager.Initialize();
            _uIManager.Initialize();
        }


        /// <summary>
        /// Prepares the game for play, such as moving the player to the starting position, setting up the level, and updating the UI.
        /// </summary>
        private void PrepareGame()
        {
            // _player.MoveToStartPosition();
            // _player.SetStartingWeapon();

            // _enemySpawner.SpawnAllEnemiesAroundPoint(_player.GetPosition());
            // _enemySpawner.HideAllEnemies();

            // _levelUI.UpdateLevelText(_levelManager.CurrentLevel.Index);
        }


        //private async UniTask BeginGame()
        //{
        // Start the game loop, such as enabling player input, starting enemy AI, and updating the UI.

        //await _levelUI.ShowLevelAnimation();
        //_enemySpawner.ShowAllEnemies();
        //}


        private void OnDestroy()
        {
            InputManager.Instance?.Dispose();
        }
    }
}