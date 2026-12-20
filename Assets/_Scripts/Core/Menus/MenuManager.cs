using ArcadeShooter.Assets._Scripts.Input;
using DependencyInjection;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcadeShooter.Assets._Scripts.Core.Menus
{
    public class MenuManager : MonoBehaviour, IDependencyProvider
    {
        public static MenuManager Instance { get; private set; }

        [Inject]
        public EventSystem EventSystem { get; set; }

        private Menu[] _menus;

        [field: SerializeField]
        public MainMenu MainMenu { get; private set; }

        [field: SerializeField]
        public PauseMenu PauseMenu { get; private set; }

        [field: SerializeField]
        public OptionsMenu OptionsMenu { get; private set; }

        [field: SerializeField]
        public AudioSettingsMenu AudioSettingsMenu { get; private set; }

        [field: SerializeField]
        public GameOverMenu GameOverMenu { get; private set; }

        [field: SerializeField]
        public InputRebindMenu KeyboardAndMouseInputRebindMenu { get; private set; }

        [field: SerializeField]
        public InputRebindMenu GamepadInputRebindMenu { get; private set; }


        public Menu ActiveMenu => _activeMenu;

        public bool IsMenuOpen => _activeMenu != null;

        private Menu _activeMenu;

        // Stores menus that can be returned to using Back.
        private readonly Stack<Menu> _menuHistory = new();


        public void Initialize()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("Multiple MenuManagers detected.");
                Destroy(gameObject);
                return;
            }

            Instance = this;

            _menus = GetComponentsInChildren<Menu>(true);

            InjectMenus();
            InitializeMenus();
            SubscribeToInputManagerEvents();

            SetActiveMenu(MainMenu);


            void InjectMenus()
            {
                foreach (Menu menu in _menus)
                {
                    Injector.Instance.Inject(menu);
                }
            }

            void InitializeMenus()
            {
                foreach (Menu menu in _menus)
                {
                    menu.Initialize();
                }
            }

            void SubscribeToInputManagerEvents()
            {
                InputManager.Instance.OnPausePressed += TogglePauseMenu;
                InputManager.Instance.OnBackPressed += GoBack;
            }
        }


        private void OnDestroy()
        {
            if (Instance != this)
                return;

            if (InputManager.Instance != null)
            {
                InputManager.Instance.OnPausePressed -= TogglePauseMenu;
                InputManager.Instance.OnBackPressed -= GoBack;
            }

            Instance = null;
        }


        // Replaces the current menu.
        // Passing null closes the current menu, clears the navigation history, resets Time.timeScale to 1, and switches to player input mode.
        // Use this when transitioning from the Main Menu into gameplay.
        public void SetActiveMenu(Menu menu)
        {
            CloseCurrentMenu();
            _menuHistory.Clear();

            if (menu != null)
            {
                _activeMenu = menu;
                _activeMenu.OpenMenu();
            }

            ToggleInputAndTimeScale();
        }


        // Opens another menu while remembering the previously active menu.
        public void PushMenu(Menu menu)
        {
            if (menu == null)
                return;

            if (_activeMenu != null)
                _menuHistory.Push(_activeMenu);

            CloseCurrentMenu();

            _activeMenu = menu;
            _activeMenu.OpenMenu();

            ToggleInputAndTimeScale();
        }


        // Returns to the previously active menu.
        public void GoBack()
        {
            if (_menuHistory.Count == 0)
            {
                if (_activeMenu == MainMenu)
                    return;

                CloseAllMenus();
                return;
            }

            CloseCurrentMenu();

            _activeMenu = _menuHistory.Pop();
            _activeMenu.OpenMenu();

            ToggleInputAndTimeScale();
        }


        // Closes the current menu without restoring a previous menu.
        public void CloseAllMenus()
        {
            SetActiveMenu(null);
        }


        public void CloseCurrentMenu()
        {
            if (_activeMenu == null)
                return;

            _activeMenu.CloseMenu();
            _activeMenu = null;
        }


        private void ToggleInputAndTimeScale()
        {
            bool menuOpen = IsMenuOpen;
            Time.timeScale = menuOpen ? 0f : 1f;

            if (menuOpen)
                InputManager.Instance.SwitchToUIInputMode();
            else
                InputManager.Instance.SwitchToPlayerInputMode();
        }


        // Handles the Pause input action.
        private void TogglePauseMenu()
        {
            if (_activeMenu == null)
                PushMenu(PauseMenu);

            else /*if (_activeMenu == PauseMenu || _activeMenu == OptionsMenu)*/
                CloseAllMenus();
        }


        [Provide]
        public MainMenu ProvideMainMenu()
        {
            return MainMenu;
        }
    }
}