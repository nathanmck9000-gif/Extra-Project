using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;
using DependencyInjection;
using Cysharp.Threading.Tasks;
using UnityEngine.EventSystems;


[DefaultExecutionOrder(-999)]
public class GameInitiator : MonoBehaviour, IDependencyProvider
{
    public enum StartupPhase { NotStarted, InitializingServices, LoadingMenu, CreatingRuntimeObjects, RegisteringDependencies, InitializingObjects, Ready, Failed }
    [SerializeField] private bool _logStartupPhases = true;
    public StartupPhase CurrentStartupPhase { get; private set; }
    public string StartupFailure { get; private set; }
    private UniTask _startupTask;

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

    [SerializeField] private PauseMenuManager _pauseMenuScreenPrefab;
    private PauseMenuManager _pauseMenuScreen;

    private MainMenuManager _mainMenuScreen;

    [SerializeField] private Camera _mainCameraPrefab;
    private Camera _mainCamera;

    [SerializeField] private GameObject _directionalLightPrefab;
    private GameObject _directionalLight;

    [SerializeField] private GameObject _eventSystemPrefab;
    private GameObject _eventSystem;


    private List<Enemy> _activeEnemies = new();


    private Scene _mainMenuScene;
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
    public PauseMenuManager ProvidePauseMenuManager()
    {
        return _pauseMenuScreen;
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
        _startupTask = BootstrapAsync();
    }

    private async UniTask BootstrapAsync()
    {
        try
        {
            ValidatePrefabReferences();
            SetStartupPhase(StartupPhase.InitializingServices);
            BindObjects();
            InitializeObjects();

            using var loadingScreenDisposable = new ShowLoadingScreenDisposable(_loadingScreen);
            SetStartupPhase(StartupPhase.LoadingMenu);
            loadingScreenDisposable.SetLoadingBarPercent(0.2f);
            await LoadMainMenuScene();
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
            _mainMenuScreen.Initialize();
            loadingScreenDisposable.SetLoadingBarPercent(0.8f);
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
        if (_logStartupPhases) Debug.Log($"[GameInitiator] Startup phase: {phase}", this);
    }

    private void ValidatePrefabReferences()
    {
        Require(_playerPrefab, nameof(_playerPrefab)); Require(_enemyPrefab, nameof(_enemyPrefab));
        Require(_enemySpawnIndicatorPrefab, nameof(_enemySpawnIndicatorPrefab)); Require(_loadingScreenPrefab, nameof(_loadingScreenPrefab));
        Require(_basicProjectilePrefab, nameof(_basicProjectilePrefab)); Require(_enemySpawnerPrefab, nameof(_enemySpawnerPrefab));
        Require(_levelManagerPrefab, nameof(_levelManagerPrefab)); Require(_pauseMenuScreenPrefab, nameof(_pauseMenuScreenPrefab));
        Require(_mainCameraPrefab, nameof(_mainCameraPrefab)); Require(_directionalLightPrefab, nameof(_directionalLightPrefab));
        Require(_eventSystemPrefab, nameof(_eventSystemPrefab));
    }

    private static void Require(Object value, string fieldName)
    {
        if (value == null) throw new System.InvalidOperationException($"Required reference '{fieldName}' is not assigned.");
    }

    private void ValidateCreatedObjects()
    {
        Require(_player, nameof(_player)); Require(_enemySpawner, nameof(_enemySpawner));
        Require(_levelManager, nameof(_levelManager)); Require(_pauseMenuScreen, nameof(_pauseMenuScreen));
        Require(_mainMenuScreen, nameof(_mainMenuScreen));
        if (!_mainMenuScene.IsValid() || !_mainMenuScene.isLoaded)
            throw new System.InvalidOperationException("MainMenuScene did not finish loading.");
        if (_eventSystem.GetComponent<EventSystem>() == null)
            throw new System.InvalidOperationException("EventSystem prefab has no EventSystem component.");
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


    /// <summary>
    /// Creates game objects asynchronously, such as loading scenes and instantiating prefabs.
    /// </summary>
    /// <returns></returns>
    private async UniTask LoadMainMenuScene()
    {
        await SceneManager.LoadSceneAsync("MainMenuScene", LoadSceneMode.Additive);
        _mainMenuScene = SceneManager.GetSceneByName("MainMenuScene");

        if (!_mainMenuScene.IsValid() || !_mainMenuScene.isLoaded)
            throw new System.InvalidOperationException("MainMenuScene failed to load.");

        SceneManager.SetActiveScene(_mainMenuScene);
        _mainMenuScreen = FindMainMenuManager(_mainMenuScene);
    }

    private void CreateRuntimeObjects()
    {
        _gameScene = SceneManager.GetSceneByName("GameScene");
        _mainCamera = Instantiate(_mainCameraPrefab);
        _directionalLight = Instantiate(_directionalLightPrefab);
        _eventSystem = Instantiate(_eventSystemPrefab);

        _player = Instantiate(_playerPrefab);
        _player.gameObject.SetActive(false);

        _enemySpawner = Instantiate(_enemySpawnerPrefab);
        _enemySpawner.gameObject.SetActive(false);

        _levelManager = Instantiate(_levelManagerPrefab);
        _levelManager.gameObject.SetActive(false);

        _pauseMenuScreen = Instantiate(_pauseMenuScreenPrefab);
        _pauseMenuScreen.gameObject.SetActive(false);
    }

    private static MainMenuManager FindMainMenuManager(Scene scene)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            var manager = root.GetComponentInChildren<MainMenuManager>(true);
            if (manager != null) return manager;
        }
        throw new System.InvalidOperationException("MainMenuScene has no MainMenuManager.");
    }


    /// <summary>
    /// Injects dependencies into the created game objects using the dependency injection container.
    /// </summary>
    private void InjectObjects()
    {
        //Injector.Instance.Inject(_player);
        //Injector.Instance.Inject(_enemySpawner);
        //Injector.Instance.Inject(_levelManager);

        Injector.Instance.InjectAllDependenciesInScene(_mainMenuScene);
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
        InputManager.Initialize(_eventSystem.GetComponent<EventSystem>());
        _pauseMenuScreen.Initialize();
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
        if (_player != null)
            _player.UnsubscribeFromInputEvents();

        InputManager.Instance?.Dispose();
    }
}
