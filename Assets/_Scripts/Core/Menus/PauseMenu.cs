using UnityEngine;

namespace ArcadeShooter.Assets._Scripts.Core.Menus
{
    public class PauseMenu : Menu
    {
        [SerializeField]
        private GameObject _visual;

        protected override GameObject Visual => _visual;


        public void ResumeGame()
        {
            MenuManager.CloseAllMenus();
        }


        public void OpenOptionsMenu()
        {
            MenuManager.PushMenu(MenuManager.OptionsMenu);
        }


        public void QuitGame()
        {
            Application.Quit();
        }
    }
}