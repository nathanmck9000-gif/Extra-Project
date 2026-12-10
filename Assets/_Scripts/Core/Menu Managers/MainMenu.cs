using Cysharp.Threading.Tasks;
using DependencyInjection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Core.Menus
{
    public class MainMenu : Menu
    {
        [SerializeField]
        private MenuManager _menuManager;

        [SerializeField]
        private Canvas _mainMenuCanvas;

        protected override Canvas Canvas => _mainMenuCanvas;

        [SerializeField]
        private Button _startGameButton;

        [Inject]
        private Player _player;

        [Inject]
        private EnemySpawner _enemySpawner;

        [Inject]
        private LevelManager _levelManager;


        private Scene _gameScene;



        public override void OpenMenu()
        {
            if (EventSystem == null)
                throw new System.InvalidOperationException("EventSystem dependency was not injected into: " + nameof(MainMenu));

            if (_startGameButton == null)
                throw new System.InvalidOperationException("Start Game Button is not assigned for: " + nameof(MainMenu));

            base.OpenMenu();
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

            MenuManager.Instance.CloseCurrentMenu();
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
            }


            void SetGameObjectsActive()
            {
                _player.gameObject.SetActive(true);
                _enemySpawner.gameObject.SetActive(true);
                _levelManager.gameObject.SetActive(true);
            }
            #endregion
        }
    }
}
