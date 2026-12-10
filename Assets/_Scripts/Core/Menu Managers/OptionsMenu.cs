using DependencyInjection;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Core.Menus
{
    public class OptionsMenu : Menu
    {
        [SerializeField]
        private MenuManager _menuManager;

        [SerializeField]
        private Canvas _pauseCanvas;

        protected override Canvas Canvas => _pauseCanvas;


        //public void Initialize()
        //{
        //    InputManager.Instance.OnPausePressed += OnPausePressed;

        //    _pauseScreenCanvas.gameObject.SetActive(false);
        //    InputManager.Instance.SwitchToUIInputMode();
        //}
    }
}
