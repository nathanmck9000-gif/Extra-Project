using ArcadeShooter.Contracts.GameFlow;
using ArcadeShooter.Infrastructure.DependencyInjection;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace ArcadeShooter.UI.Menus
{
    public class MainMenu : Menu
    {
        [SerializeField]
        private GameObject _visual;

        protected override GameObject Visual => _visual;

        [SerializeField]
        private Button _startGameButton;

        [Inject]
        private IGameSession _gameSession;

        public event Action OnGameStarted;

        public override void Initialize()
        {
            base.Initialize();

            if (_startGameButton == null)
                throw new InvalidOperationException("Start Game Button is not assigned for: " + nameof(MainMenu));
        }

        public override void OpenMenu(Menu menu)
        {
            if (_startGameButton == null)
                throw new InvalidOperationException("Start Game Button is not assigned for: " + nameof(MainMenu));

            base.OpenMenu(this);
        }

        public async void StartGame()
        {
            _startGameButton.interactable = false;
            try
            {
                await _gameSession.StartGameAsync();
                OnGameStarted?.Invoke();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
            }
            finally
            {
                if (_startGameButton != null)
                    _startGameButton.interactable = true;
            }
        }

        public void OpenOptionsMenu()
        {
            MenuManager.PushMenu(MenuManager.OptionsMenu);
        }

        public void QuitGame()
        {
            Application.Quit();
        }


        //private async UniTask StartGameLogic()
        //{
        //    // Logic to start the game, e.g., load the first level

        //    Scene gameScene = await HandleGameSceneLoading();

        //    MoveObjectsToGameScene(gameScene);
        //    SetGameObjectsActive();

        //    MenuManager.SetActiveMenu(null);

        //    _player.Initialize();
        //    _levelManager.BeginGame();

        //    OnGameStarted?.Invoke();

        //    #region HandleGameSceneLoading(), MoveObjectsToGameScene(), & SetGameObjectsActive()
        //    async UniTask<Scene> HandleGameSceneLoading()
        //    {
        //        await SceneManager.LoadSceneAsync("GameScene", LoadSceneMode.Additive);

        //        Scene gameScene = SceneManager.GetSceneByName("GameScene");

        //        if (!gameScene.IsValid() || !gameScene.isLoaded)
        //            throw new System.InvalidOperationException("GameScene failed to load.");

        //        SceneManager.SetActiveScene(gameScene);

        //        return gameScene;
        //    }


        //    void MoveObjectsToGameScene(Scene gameScene)
        //    {
        //        SceneManager.MoveGameObjectToScene(_player.gameObject, gameScene);
        //        SceneManager.MoveGameObjectToScene(_enemySpawner.gameObject, gameScene);
        //        SceneManager.MoveGameObjectToScene(_levelManager.gameObject, gameScene);
        //    }


        //    void SetGameObjectsActive()
        //    {
        //        _player.gameObject.SetActive(true);
        //        _enemySpawner.gameObject.SetActive(true);
        //        _levelManager.gameObject.SetActive(true);
        //    }
        //    #endregion
        //}
    }
}
