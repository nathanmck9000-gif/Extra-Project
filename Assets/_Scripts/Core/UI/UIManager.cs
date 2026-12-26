using ArcadeShooter.Assets._Scripts.Core.Menus;
using DependencyInjection;
using ArcadeShooter.Assets._Scripts.Input;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcadeShooter.Assets._Scripts.Core.UI
{
    public class UIManager : MonoBehaviour, IDependencyProvider
    {
        public static UIManager Instance;

        [SerializeField]
        private HUDManager _hUDManager;

        [SerializeField]
        private Canvas _menuCanvas;

        [SerializeField]
        private MenuManager _menuManager;

        private MainMenu _mainMenu => _menuManager.MainMenu;

        [SerializeField]
        private EventSystem _eventSystem;

        [SerializeField]
        private UIInputHandler _uIInputHandler;


        #region Dependencies Provided
        [Provide]
        public EventSystem ProvideEventSystem()
        {
            return _eventSystem;
        }

        [Provide]
        public Canvas ProvideMenuCanvas()
        {
            return _menuCanvas;
        }

        [Provide]
        public MenuManager ProvideMenuManager()
        {
            return _menuManager;
        }
        #endregion


        public void Initialize()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("Multiple UIManagers detected.");
                Destroy(gameObject);
                return;
            }


            //if (_eventSystem.GetComponent<EventSystem>() == null)
            //    throw new System.InvalidOperationException("EventSystem prefab has no EventSystem component.");


            _mainMenu.OnGameStarted += _hUDManager.ShowPlayerHealthBar;

            _hUDManager.Initialize();
            _menuManager.Initialize();

            _uIInputHandler.Initialize(InputManager.Instance);
        }



        private void OnDestroy()
        {
            if (_mainMenu == null || _hUDManager == null)
                return;

            _mainMenu.OnGameStarted -= _hUDManager.ShowPlayerHealthBar;
        }
    }
}
