using UnityEngine;
using UnityEngine.EventSystems;
using DependencyInjection;

namespace Core.Menus
{
    public class PauseMenu : Menu
    {
        [SerializeField]
        private MenuManager _menuManager;

        [SerializeField]
        private Canvas _pauseCanvas;

        protected override Canvas Canvas => _pauseCanvas;


        public void Initialize()
        {
            Canvas.gameObject.SetActive(false);
        }


        public void OpenOptionsMenu()
        {
            // Logic to open the options menu

            Canvas.gameObject.SetActive(false);

        }


        public void QuitGame()
        {
            Application.Quit();
        }
    }
}