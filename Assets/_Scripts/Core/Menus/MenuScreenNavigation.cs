using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcadeShooter.Assets._Scripts.Core.Menus
{
    /// <summary>Shared focus behavior for MenuScreenBase and its menu variants.</summary>
    public static class MenuScreenNavigation
    {
        public static GameObject SelectFirst(Canvas canvas, EventSystem eventSystem, Selectable preferred = null)
        {
            if (canvas == null)
                throw new ArgumentNullException(nameof(canvas));

            if (eventSystem == null)
                throw new ArgumentNullException(nameof(eventSystem));

            var target = preferred != null && preferred.IsInteractable() && preferred.gameObject.activeInHierarchy
                ? preferred
                : Array.Find(canvas.GetComponentsInChildren<Selectable>(true), item => item != null && item.IsInteractable());

            if (target == null)
                throw new InvalidOperationException($"Menu '{canvas.name}' has no active interactable Selectable.");

            eventSystem.SetSelectedGameObject(null);
            eventSystem.SetSelectedGameObject(target.gameObject);
            return target.gameObject;
        }

        public static void ClearSelection(EventSystem eventSystem)
        {
            if (eventSystem != null) eventSystem.SetSelectedGameObject(null);
        }
    }
}