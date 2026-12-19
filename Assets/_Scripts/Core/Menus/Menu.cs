using DependencyInjection;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcadeShooter.Assets._Scripts.Core.Menus
{
    public abstract class Menu : MonoBehaviour
    {
        protected abstract Canvas Canvas { get; }

        [Inject]
        protected EventSystem EventSystem;


        public virtual void Initialize()
        {
            if (EventSystem == null)
                throw new System.InvalidOperationException($"EventSystem dependency was not injected into: {name}");

            if (Canvas == null)
                throw new System.InvalidOperationException($"Canvas reference is missing from menu: {name}");

            Canvas.gameObject.SetActive(false);
        }


        public virtual void OpenMenu()
        {
            Canvas.gameObject.SetActive(true);
            MenuScreenNavigation.SelectFirst(Canvas, EventSystem);
        }


        public virtual void CloseMenu()
        {
            Canvas.gameObject.SetActive(false);
            MenuScreenNavigation.ClearSelection(EventSystem);
        }
    }
}