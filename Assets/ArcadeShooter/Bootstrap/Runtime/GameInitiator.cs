using ArcadeShooter.Audio;
using ArcadeShooter.Contracts.Audio;
using ArcadeShooter.Contracts.Combat;
using ArcadeShooter.Contracts.GameFlow;
using ArcadeShooter.Contracts.Input;
using ArcadeShooter.Contracts.Player;
using ArcadeShooter.Enemies;
using ArcadeShooter.GameFlow;
using ArcadeShooter.Infrastructure.DependencyInjection;
using ArcadeShooter.Input;
using ArcadeShooter.Player;
using ArcadeShooter.Projectiles;
using ArcadeShooter.UI;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

namespace ArcadeShooter.Bootstrap
{
    [DefaultExecutionOrder(-999)]
    public class GameInitiator : MonoBehaviour, IDependencyProvider
    {
        public enum StartupPhase
        {
            NotStarted,
            InitializingServices,
            CreatingRuntimeObjects,
            LoadingScenes,
            HandlingInjections,
            InitializingObjects,
            PreparingGame,
            Ready,
            Failed
        }

        private GameSessionCoordinator _gameSessionCoordinator;
        private ProjectileLauncher _projectileLauncher;

        [SerializeField] private bool _logStartupPhases = true;
        public StartupPhase CurrentStartupPhase { get; private set; }
        public string StartupFailure { get; private set; }
        private UniTask _startupTask;

        [SerializeField] private global::ArcadeShooter.Player.Player _playerPrefab;
        private global::ArcadeShooter.Player.Player _player;

        [SerializeField] private Enemy _enemyPrefab;
        [SerializeField] private EnemySpawnIndicator _enemySpawnIndicatorPrefab;

        [SerializeField] private LoadingScreen _loadingScreenPrefab;
        private LoadingScreen _loadingScreen;

        [SerializeField] private Projectile _basicProjectilePrefab;

        [SerializeField] private EnemySpawner _enemySpawnerPrefab;
        private EnemySpawner _enemySpawner;

        [SerializeField] private LevelManager _levelManagerPrefab;
        private LevelManager _levelManager;

        //[SerializeField] private MenuManager _menuManagerPrefab;
        //private MenuManager _menuManager;

        [SerializeField] private SoundFXManager _soundFXManagerPrefab;
        private SoundFXManager _soundFXManager;

        [SerializeField] private MusicManager _musicManagerPrefab;
        private MusicManager _musicManager;

        private UIManager _uIManager;

        [SerializeField] private Camera _mainCameraPrefab;
        private Camera _mainCamera;

        //[SerializeField] private GameObject _directionalLightPrefab;
        //private GameObject _directionalLight;

        //[SerializeField] private GameObject _eventSystemPrefab;
        //private GameObject _eventSystem;


        private List<Enemy> _activeEnemies = new();


        private Scene _uIScene;
        //private Scene _gameScene;


        //[SerializeField] private LevelUI _levelUIPrefab;
        //private LevelUI _levelUI;

        #region Dependencies Provided
        [Provide]
        public PlayerMovement ProvidePlayerMovement()
        {
            return new PlayerMovement();
        }

        [Provide]
        public IPlayerCharacter ProvidePlayerCharacter()
        {
            return _player;
        }

        [Provide]
        public IPlayerHealth ProvidePlayerHealth()
        {
            return _player;
        }

        [Provide]
        public IPlayerInput ProvidePlayerInput()
        {
            return InputManager.Instance;
        }

        [Provide]
        public ISoundEffectPlayer ProvideSoundEffectPlayer()
        {
            return _soundFXManager;
        }

        [Provide]
        public IProjectileLauncher ProvideProjectileLauncher()
        {
            return _projectileLauncher;
        }

        [Provide]
        public IEnemyWaveSpawner ProvideEnemyWaveSpawner()
        {
            return _enemySpawner;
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
        public IGameSession ProvideGameCoordinator()
        {
            return _gameSessionCoordinator;
        }

        //[Provide]
        //public global::ArcadeShooter.Player.Player ProvidePlayer()
        //{
        //    return _player;
        //}

        //[Provide]
        //public EventSystem ProvideEventSystem()
        //{
        //    return _eventSystem.GetComponent<EventSystem>();
        //}

        //[Provide]
        //public Scene ProvideGameScene()
        //{
        //    return _gameScene;
        //}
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
            _startupTask = Bootstrap();
        }


        private async UniTask Bootstrap()
        {
            try
            {
                ValidatePrefabReferences();
                SetStartupPhase(StartupPhase.InitializingServices);
                BindObjects();
                InitializeServices();
                //using var loadingScreenDisposable = new ShowLoadingScreenDisposable(_loadingScreen);
                //loadingScreenDisposable.SetLoadingBarPercent(0.2f);

                SetStartupPhase(StartupPhase.CreatingRuntimeObjects);
                CreateRuntimeObjects();
                ValidateCreatedObjects();
                //loadingScreenDisposable.SetLoadingBarPercent(0.3f);

                SetStartupPhase(StartupPhase.LoadingScenes);
                await LoadUIScene();
                //loadingScreenDisposable.SetLoadingBarPercent(0.4f);

                SetStartupPhase(StartupPhase.HandlingInjections);
                HandleAllInjections();
                //loadingScreenDisposable.SetLoadingBarPercent(0.6f);

                SetStartupPhase(StartupPhase.InitializingObjects);
                InitializeCreatedObjects();
                //loadingScreenDisposable.SetLoadingBarPercent(0.8f);

                SetStartupPhase(StartupPhase.PreparingGame);
                PrepareGame();
                //loadingScreenDisposable.SetLoadingBarPercent(1f);

                SetStartupPhase(StartupPhase.Ready);
            }
            catch (System.Exception exception)
            {
                StartupFailure = exception.ToString();

                var failedPhase = CurrentStartupPhase;
                CurrentStartupPhase = StartupPhase.Failed;

                Debug.LogError($"[GameInitiator] Startup failed during {failedPhase}.", this);
                Debug.LogException(exception, this);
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
            //Require(_menuManagerPrefab, nameof(_menuManagerPrefab));
            Require(_soundFXManagerPrefab, nameof(_soundFXManagerPrefab));
            Require(_musicManagerPrefab, nameof(_musicManagerPrefab));

            Require(_mainCameraPrefab, nameof(_mainCameraPrefab));
            //Require(_directionalLightPrefab, nameof(_directionalLightPrefab));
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
        private void InitializeServices()
        {
            InputManager.Initialize();
            _projectileLauncher = new ProjectileLauncher();
            BasicProjectile.Initialize(_basicProjectilePrefab);
        }


        private void CreateRuntimeObjects()
        {
            _mainCamera = Instantiate(_mainCameraPrefab);
            //_directionalLight = Instantiate(_directionalLightPrefab);

            _player = Instantiate(_playerPrefab);
            _player.gameObject.SetActive(false);

            _enemySpawner = Instantiate(_enemySpawnerPrefab);
            _enemySpawner.gameObject.SetActive(false);

            _levelManager = Instantiate(_levelManagerPrefab);
            _levelManager.gameObject.SetActive(false);

            //_menuManager = Instantiate(_menuManagerPrefab);
            _soundFXManager = Instantiate(_soundFXManagerPrefab);
            _musicManager = Instantiate(_musicManagerPrefab);

            _gameSessionCoordinator = new GameObject("Game Session Coordinator")
                .AddComponent<GameSessionCoordinator>();
        }


        private void ValidateCreatedObjects()
        {
            Require(_player, nameof(_player));
            Require(_enemySpawner, nameof(_enemySpawner));
            Require(_levelManager, nameof(_levelManager));
            //Require(_menuManager, nameof(_menuManager));
            Require(_soundFXManager, nameof(_soundFXManager));
            Require(_musicManager, nameof(_musicManager));
            Require(_gameSessionCoordinator, nameof(_gameSessionCoordinator));
        }


        /// <summary>
        /// Creates game objects asynchronously, such as loading scenes and instantiating prefabs.
        /// </summary>
        /// <returns></returns>
        private async UniTask LoadUIScene()
        {
            await SceneManager.LoadSceneAsync("UIScene", LoadSceneMode.Additive);
            _uIScene = SceneManager.GetSceneByName("UIScene");

            if (!_uIScene.IsValid() || !_uIScene.isLoaded)
                throw new System.InvalidOperationException("UIScene failed to load.");

            _uIManager = FindUIManager(_uIScene);
            SceneManager.SetActiveScene(_uIScene);
        }


        private static UIManager FindUIManager(Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                var manager = root.GetComponentInChildren<UIManager>(true);
                if (manager != null) return manager;
            }
            throw new System.InvalidOperationException("UIScene has no UIManager.");
        }


        /// <summary>
        /// Injects dependencies into the created game objects using the dependency injection container.
        /// </summary>
        private void HandleAllInjections()
        {
            Injector.Instance.RegisterAsDependencyProvider(this);

            //Injector.Instance.InjectAllDependenciesAndRegisterAllProvidersInScene(_uIScene);

            Injector.Instance.InjectAndRegisterAsProvider(_uIManager);

            Injector.Instance.Inject(_player);
            Injector.Instance.Inject(_enemySpawner);
            Injector.Instance.Inject(_levelManager);
        }


        ///// <summary>
        ///// Registers the dependencies from the dependency providers.
        ///// </summary>
        //private void RegisterSystemProviders()
        //{
        //    Injector.Instance.RegisterAsDependencyProvider(_enemySpawner);

        //    Injector.Instance.RegisterAsDependencyProvider(_levelManager);
        //}


        /// <summary>
        /// Initializes the created game objects, such as setting up their initial state or subscribing to events.
        /// </summary>
        private void InitializeCreatedObjects()
        {
            _soundFXManager.Initialize();
            _musicManager.Initialize();
            _levelManager.Initialize();

            _gameSessionCoordinator.Initialize(
                _player,
                _enemySpawner,
                _levelManager,
                _uIManager.MenuManager);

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