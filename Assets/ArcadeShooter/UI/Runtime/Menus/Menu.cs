using ArcadeShooter.Infrastructure.DependencyInjection;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcadeShooter.UI.Menus
{
    public abstract class Menu : MonoBehaviour
    {
        [Inject]
        protected MenuManager MenuManager { get; private set; }

        [Inject]
        protected Canvas Canvas { get; private set; }

        [Inject]
        protected EventSystem EventSystem { get; private set; }


        protected abstract GameObject Visual { get; }



        public virtual void Initialize()
        {
            if (MenuManager == null)
                throw new System.NullReferenceException($"{name} was not initialized with a MenuManager reference");

            if (Canvas == null)
                throw new System.InvalidOperationException($"Canvas reference is missing from menu: {name}");

            if (EventSystem == null)
                throw new System.InvalidOperationException($"EventSystem dependency was not injected into: {name}");

            Visual.SetActive(false);
        }


        public virtual void OpenMenu(Menu menu)
        {
            menu.Visual.SetActive(true);
            MenuScreenNavigation.SelectFirst(Canvas, EventSystem);
        }


        public virtual void CloseMenu(Menu menu)
        {
            MenuScreenNavigation.ClearSelection(EventSystem);
            menu.Visual.SetActive(false);
        }
    }
}