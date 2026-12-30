using ArcadeShooter.Contracts.GameFlow;
using ArcadeShooter.Infrastructure.DependencyInjection;
using UnityEngine;

namespace ArcadeShooter.UI.Menus
{
    public class GameOverMenu : Menu
    {
        [SerializeField]
        private GameObject _visual;

        protected override GameObject Visual => _visual;

        [Inject]
        private IGameSession _gameSession;


        public void PlayAgain()
        {
            // Logic to restart the game.

            //_levelManager.RestartGame();

            _gameSession.RestartGame();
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