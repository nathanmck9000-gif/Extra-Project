using ArcadeShooter.Assets._Scripts.Input;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Samples.RebindUI;

namespace ArcadeShooter.Assets._Scripts.Core.Menus
{
    public class InputRebindMenu : Menu
    {
        private InputActionAsset ActionsAsset => InputManager.Instance.ActionsAsset;

        [SerializeField]
        private MenuManager _menuManager;

        [SerializeField]
        private Canvas _inputRebindCanvas;

        protected override Canvas Canvas => _inputRebindCanvas;


        // Holds the runtime-created action references so that
        // they can be destroyed when this menu is destroyed.
        private readonly List<InputActionReference> _runtimeReferences = new();

        // Tracks the UI components to which we attach listeners.
        private readonly List<RebindActionUI> _rebindUIs = new();


        public override void Initialize()
        {
            base.Initialize();

            if (InputManager.Instance == null)
                throw new System.InvalidOperationException("InputManager must be initialized before InputRebindMenu.");

            // Get every RebindActionUI (including those on inactive objects).
            RebindActionUI[] rebindUIs = GetComponentsInChildren<RebindActionUI>(true);


            foreach (RebindActionUI rebindUI in rebindUIs)
            {
                // This is the action reference configured in the Inspector.
                InputActionReference originalReference =
                    rebindUI.actionReference;

                if (originalReference == null || originalReference.action == null)
                {
                    Debug.LogWarning($"No InputActionReference configured on {rebindUI.name}.", rebindUI);
                    continue;
                }

                // Get the original action's unique ID.
                string actionId = originalReference.action.id.ToString();

                // Find the equivalent action in InputManager's runtime asset.
                InputAction runtimeAction = ActionsAsset.FindAction(actionId, false);


                if (runtimeAction == null)
                {
                    Debug.LogError($"Could not find runtime action with ID {actionId}.", rebindUI);
                    continue;
                }

                // Create a reference pointing to the actual runtime action.
                InputActionReference runtimeReference = InputActionReference.Create(runtimeAction);

                _runtimeReferences.Add(runtimeReference);

                // Replace the Inspector-configured reference.
                rebindUI.actionReference = runtimeReference;

                // Save overrides whenever rebinding finishes or is cancelled.
                rebindUI.stopRebindEvent.AddListener(OnRebindStopped);

                _rebindUIs.Add(rebindUI);

                Debug.Assert(rebindUI.actionReference.action.actionMap.asset == InputManager.Instance.ActionsAsset,
                    "RebindActionUI is not referencing InputManager's runtime asset!");
            }
        }


        private void OnRebindStopped(RebindActionUI rebindUI, InputActionRebindingExtensions.RebindingOperation operation)
        {
            InputManager.Instance?.SaveBindingOverrides();
        }


        private void OnDestroy()
        {
            // Remove event listeners.
            foreach (RebindActionUI rebindUI in _rebindUIs)
            {
                if (rebindUI != null)
                    rebindUI.stopRebindEvent.RemoveListener(OnRebindStopped);
            }

            // Destroy the runtime-created InputActionReferences.
            foreach (InputActionReference reference in _runtimeReferences)
            {
                if (reference != null)
                    Destroy(reference);
            }

            _runtimeReferences.Clear();
            _rebindUIs.Clear();
        }


        public void GoBack()
        {
            MenuManager.Instance.GoBack();
        }


        public void ResetAllBindings()
        {
            
        }
    }
}