using UnityEngine;

namespace Core.Menus
{
    public class OptionsMenu : Menu
    {
        [SerializeField]
        private MenuManager _menuManager;

        [SerializeField]
        private Canvas _pauseCanvas;

        protected override Canvas Canvas => _pauseCanvas;


        public void OpenRebindInputsMenu()
        {
            MenuManager.Instance.PushMenu(MenuManager.Instance.InputRebindMenu);
        }


        public void GoBack()
        {
            MenuManager.Instance.GoBack();
        }
    }
}
