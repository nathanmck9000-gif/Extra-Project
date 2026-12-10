using UnityEngine;
using UnityEngine.EventSystems;
using DependencyInjection;

namespace Core.Menus
{
    public class MenuManager : MonoBehaviour
    {
        public static MenuManager Instance { get; private set; }

        [Inject] public EventSystem EventSystem { get; set; }

        [field: SerializeField]
        public MainMenu MainMenu { get; private set; }

        [field: SerializeField]
        public PauseMenu PauseMenu { get; private set; }

        [field: SerializeField]
        public OptionsMenu OptionsMenu { get; private set; }

        private Menu _activeMenu;


        public void Initialize()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Debug.LogWarning("Multiple instances of MenuManager detected. Destroying duplicate.");
                Destroy(gameObject);
                return;
            }

            Injector.Instance.Inject(MainMenu);
            Injector.Instance.Inject(PauseMenu);
            Injector.Instance.Inject(OptionsMenu);

            InputManager.Instance.OnPausePressed += OnPausePressed;

            SetActiveMenu(MainMenu);
        }


        public void CloseCurrentMenu()
        {
            if (_activeMenu == null)
                return;

            _activeMenu.CloseMenu();
            _activeMenu = null;

            Time.timeScale = 1f;
        }


        private void OnPausePressed()
        {
            SetActiveMenu(PauseMenu);
        }


        private void SetActiveMenu(Menu menu)
        {
            if (menu == null)
                throw new System.InvalidOperationException("Cannot activate a menu because the supplied menu reference is null.");

            CloseCurrentMenu();
            OpenMenu(menu);
            Time.timeScale = 0f;

            void OpenMenu(Menu menu)
            {
                menu.OpenMenu();
                _activeMenu = menu;
            }
        }
    }
}