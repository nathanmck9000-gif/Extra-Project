using UnityEngine;

namespace ArcadeShooter.UI.Menus
{
    public class OptionsMenu : Menu
    {
        [SerializeField]
        private GameObject _visual;

        protected override GameObject Visual => _visual;


        public void OpenKeyboardAndMouseInputRebindMenu()
        {
            MenuManager.PushMenu(MenuManager.KeyboardAndMouseInputRebindMenu);
        }


        public void OpenGamepadInputRebindMenu()
        {
            MenuManager.PushMenu(MenuManager.GamepadInputRebindMenu);
        }


        public void OpenAudioSettingsMenu()
        {
            MenuManager.PushMenu(MenuManager.AudioSettingsMenu);
        }


        public void GoBack()
        {
            MenuManager.GoBack();
        }
    }
}
