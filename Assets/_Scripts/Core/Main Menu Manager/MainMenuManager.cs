using Cysharp.Threading.Tasks;
using DependencyInjection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField]
    private Canvas _mainMenuScreenCanvas;

    [SerializeField]
    private Button _startGameButton;

    [Inject]
    private EventSystem _eventSystem;

    [Inject]
    private Player _player;

    [Inject]
    private EnemySpawner _enemySpawner;

    [Inject]
    private LevelManager _levelManager;

    [Inject]
    private PauseMenuManager _pauseMenuScreen;


    private Scene _gameScene;


    public void Initialize()
    {
        if (_eventSystem == null)
            throw new System.InvalidOperationException("EventSystem dependency was not injected.");

        if (_startGameButton == null)
            throw new System.InvalidOperationException("Start Game Button is not assigned.");

        MenuScreenNavigation.SelectFirst(_mainMenuScreenCanvas, _eventSystem, _startGameButton);
    }


    public async void StartGame()
    {
        // Logic to start the game, e.g., load the first level

        await StartGameLogic();
    }


    public void OpenOptionsMenu()
    {
        // Logic to open the options menu
    }


    public void QuitGame()
    {
        Application.Quit();
    }


    private async UniTask StartGameLogic()
    {
        InputManager.Instance.SwitchToPlayerInputMode();
        // Logic to start the game, e.g., load the first level

        await HandleGameSceneLoading();

        MoveObjectsToGameScene();
        SetGameObjectsActive();

        _mainMenuScreenCanvas.gameObject.SetActive(false);
        _player.SubscribeToInputEvents();
        _levelManager.BeginGame();

        #region HandleGameSceneLoading(), MoveObjectsToGameScene(), & SetGameObjectsActive()
        async UniTask HandleGameSceneLoading()
        {
            await SceneManager.LoadSceneAsync("GameScene", LoadSceneMode.Additive);
            _gameScene = SceneManager.GetSceneByName("GameScene");

            if (!_gameScene.IsValid() || !_gameScene.isLoaded)
                throw new System.InvalidOperationException("GameScene failed to load.");

            SceneManager.SetActiveScene(_gameScene);
        }


        void MoveObjectsToGameScene()
        {
            SceneManager.MoveGameObjectToScene(_player.gameObject, _gameScene);
            SceneManager.MoveGameObjectToScene(_enemySpawner.gameObject, _gameScene);
            SceneManager.MoveGameObjectToScene(_levelManager.gameObject, _gameScene);
            SceneManager.MoveGameObjectToScene(_pauseMenuScreen.gameObject, _gameScene);
        }


        void SetGameObjectsActive()
        {
            _player.gameObject.SetActive(true);
            _enemySpawner.gameObject.SetActive(true);
            _levelManager.gameObject.SetActive(true);
            _pauseMenuScreen.gameObject.SetActive(true);
        }
        #endregion
    }
}
