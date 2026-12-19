using UnityEngine;

namespace ArcadeShooter.Assets._Scripts.Core.Menus
{
    public class PauseMenu : Menu
    {
        [SerializeField]
        private Canvas _pauseCanvas;

        protected override Canvas Canvas => _pauseCanvas;


        public void ResumeGame()
        {
            MenuManager.Instance.CloseAllMenus();
        }


        public void OpenOptionsMenu()
        {
            MenuManager.Instance.PushMenu(MenuManager.Instance.OptionsMenu);
        }


        public void QuitGame()
        {
            Application.Quit();
        }
    }
}