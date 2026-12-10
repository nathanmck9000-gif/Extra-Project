using UnityEngine;
using UnityEngine.EventSystems;
using DependencyInjection;

namespace Core.Menus
{
    public abstract class Menu : MonoBehaviour
    {
        protected abstract Canvas Canvas { get; }

        [Inject]
        protected EventSystem EventSystem;


        public virtual void OpenMenu()
        {
            // Logic to handle when the menu is opened, e.g., pause the game, show UI, set input mode to menu, etc.

            Canvas.gameObject.SetActive(true);
            MenuScreenNavigation.SelectFirst(Canvas, EventSystem);
            InputManager.Instance.SwitchToUIInputMode();
        }


        public virtual void CloseMenu()
        {
            // Logic to handle when the menu is closed, e.g., resume the game, hide UI, set input mode to game, etc.

            Canvas.gameObject.SetActive(false);
            MenuScreenNavigation.ClearSelection(EventSystem);
            InputManager.Instance.SwitchToPlayerInputMode();
        }
    }
}