using UnityEngine;

namespace ArcadeShooter.Assets._Scripts.Core.Menus
{
    public class OptionsMenu : Menu
    {
        [SerializeField]
        private Canvas _pauseCanvas;

        protected override Canvas Canvas => _pauseCanvas;


        public void OpenKeyboardAndMouseInputRebindMenu()
        {
            MenuManager.Instance.PushMenu(MenuManager.Instance.KeyboardAndMouseInputRebindMenu);
        }


        public void OpenGamepadInputRebindMenu()
        {
            MenuManager.Instance.PushMenu(MenuManager.Instance.GamepadInputRebindMenu);
        }


        public void OpenAudioSettingsMenu()
        {
            MenuManager.Instance.PushMenu(MenuManager.Instance.AudioSettingsMenu);
        }


        public void GoBack()
        {
            MenuManager.Instance.GoBack();
        }
    }
}
