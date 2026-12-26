using ArcadeShooter.Assets._Scripts.Core.Level_Manager;
using DependencyInjection;
using UnityEngine;

namespace ArcadeShooter.Assets._Scripts.Core.Menus
{
    public class GameOverMenu : Menu
    {
        [SerializeField]
        private GameObject _visual;

        protected override GameObject Visual => _visual;


        [Inject]
        private LevelManager _levelManager;


        public void PlayAgain()
        {
            // Logic to restart the game.

            _levelManager.RestartGame();
        }


        public void OpenOptionsMenu()
        {
            MenuManager.PushMenu(MenuManager.OptionsMenu);
        }


        public void QuitToMainMenu()
        {
            MenuManager.SetActiveMenu(MenuManager.MainMenu);
        }

    }
}