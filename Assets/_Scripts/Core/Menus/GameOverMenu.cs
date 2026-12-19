using ArcadeShooter.Assets._Scripts.Core.Level_Manager;
using DependencyInjection;
using UnityEngine;

namespace ArcadeShooter.Assets._Scripts.Core.Menus
{
    public class GameOverMenu : Menu
    {
        [SerializeField]
        private Canvas _gameOverCanvas;

        protected override Canvas Canvas => _gameOverCanvas;

        [Inject]
        private LevelManager _levelManager;


        public void PlayAgain()
        {
            // Logic to restart the game.

            _levelManager.RestartGame();
        }


        public void OpenOptionsMenu()
        {
            MenuManager.Instance.PushMenu(MenuManager.Instance.OptionsMenu);
        }


        public void QuitToMainMenu()
        {
            MenuManager.Instance.SetActiveMenu(MenuManager.Instance.MainMenu);
        }

    }
}