using ArcadeShooter.Assets._Scripts.Core.Level_Manager;
using ArcadeShooter.Assets._Scripts.Enemies;
using ArcadeShooter.Assets._Scripts.Players;
using Cysharp.Threading.Tasks;
using DependencyInjection;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ArcadeShooter.Assets._Scripts.Core.Menus
{
    public class MainMenu : Menu
    {
        [SerializeField]
        private GameObject _visual;

        protected override GameObject Visual => _visual;

        [SerializeField]
        private Button _startGameButton;

        [Inject]
        private Player _player;

        [Inject]
        private EnemySpawner _enemySpawner;

        [Inject]
        private LevelManager _levelManager;


        public event Action OnGameStarted;


        public override void Initialize()
        {
            base.Initialize();

            if (_startGameButton == null)
                throw new System.InvalidOperationException("Start Game Button is not assigned for: " + nameof(MainMenu));
        }


        public override void OpenMenu(Menu menu)
        {
            if (_startGameButton == null)
                throw new System.InvalidOperationException("Start Game Button is not assigned for: " + nameof(MainMenu));

            base.OpenMenu(this);
        }


        public async void StartGame()
        {
            // Logic to start the game, e.g., load the first level

            await StartGameLogic();
        }


        public void OpenOptionsMenu()
        {
            MenuManager.PushMenu(MenuManager.OptionsMenu);
        }


        public void QuitGame()
        {
            Application.Quit();
        }


        private async UniTask StartGameLogic()
        {
            // Logic to start the game, e.g., load the first level

            Scene gameScene = await HandleGameSceneLoading();

            MoveObjectsToGameScene(gameScene);
            SetGameObjectsActive();

            MenuManager.SetActiveMenu(null);

            _player.Initialize();
            _levelManager.BeginGame();

            OnGameStarted?.Invoke();

            #region HandleGameSceneLoading(), MoveObjectsToGameScene(), & SetGameObjectsActive()
            async UniTask<Scene> HandleGameSceneLoading()
            {
                await SceneManager.LoadSceneAsync("GameScene", LoadSceneMode.Additive);

                Scene gameScene = SceneManager.GetSceneByName("GameScene");

                if (!gameScene.IsValid() || !gameScene.isLoaded)
                    throw new System.InvalidOperationException("GameScene failed to load.");

                SceneManager.SetActiveScene(gameScene);

                return gameScene;
            }


            void MoveObjectsToGameScene(Scene gameScene)
            {
                SceneManager.MoveGameObjectToScene(_player.gameObject, gameScene);
                SceneManager.MoveGameObjectToScene(_enemySpawner.gameObject, gameScene);
                SceneManager.MoveGameObjectToScene(_levelManager.gameObject, gameScene);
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
