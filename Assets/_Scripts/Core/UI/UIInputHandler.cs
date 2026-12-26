using ArcadeShooter.Assets._Scripts.Input;
using System;
using UnityEngine;
using UnityEngine.InputSystem.UI;

namespace ArcadeShooter.Assets._Scripts.Core.UI
{
    public class UIInputHandler : MonoBehaviour
    {
        [SerializeField]
        private InputSystemUIInputModule uiInputModule;

        private InputManager _inputManager;


        public void Initialize(InputManager inputManager)
        {
            if (uiInputModule == null)
                throw new InvalidOperationException("UIInputHandler requires an InputSystemUIInputModule.");

            // Unsubscribe from any previously assigned manager.
            if (_inputManager != null)
                _inputManager.OnInputModeChanged -= HandleInputModeChanged;

            _inputManager = inputManager ??
                throw new ArgumentNullException(nameof(inputManager));

            // Connect the UI module to the game's input actions.
            uiInputModule.actionsAsset = _inputManager.ActionsAsset;

            // Listen for input mode changes.
            _inputManager.OnInputModeChanged += HandleInputModeChanged;

            // Synchronize with the current input mode.
            HandleInputModeChanged(_inputManager.CurrentMode);
        }


        private void HandleInputModeChanged(InputManager.InputMode mode)
        {
            uiInputModule.enabled = mode == InputManager.InputMode.UI;
        }


        private void OnDestroy()
        {
            if (_inputManager != null)
                _inputManager.OnInputModeChanged -= HandleInputModeChanged;
        }
    }
}
