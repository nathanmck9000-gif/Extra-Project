using ArcadeShooter.Contracts.Input;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ArcadeShooter.Input
{
    public class InputManager : InputSystem_Actions.IPlayerActions, InputSystem_Actions.IUIActions, IDisposable, IPlayerInput
    {
        public static InputManager Instance { get; private set; }

        public enum InputMode { None, UI, Player }
        public InputMode CurrentMode { get; private set; } = InputMode.None;

        public PlayerControlScheme CurrentControlScheme { get; private set; }

        private const string BindingOverridesKey = "InputBindingOverrides";

        private readonly InputSystem_Actions _inputActions;
        public InputActionAsset ActionsAsset => _inputActions.asset;

        private bool _disposed;

        public event Action OnShootPressed;
        public event Action OnPausePressed;
        public event Action OnBackPressed;

        public event Action<InputMode> OnInputModeChanged;

        private const float InputActivityThreshold = 0.01f;


        #region Test Action Events
        public event Action OnTestAction1Pressed;
        public event Action OnTestAction2Pressed;
        public event Action OnTestAction3Pressed;
        public event Action OnTestAction4Pressed;
        #endregion


        public Vector2 MoveInput => GetMoveInput();

        public Vector2 LookInput => GetLookInput();

        public PlayerControlScheme ControlScheme => CurrentControlScheme;

        public bool IsGameplayInputEnabled =>
            CurrentMode == InputMode.Player;


        private InputManager()
        {
            _inputActions = new InputSystem_Actions();

            // Restore previously saved bindings.
            LoadBindingOverrides();

            _inputActions.Player.SetCallbacks(this);
            _inputActions.UI.SetCallbacks(this);

            // Select the initial input device.
            CurrentControlScheme = IsGamepadConnected()
                ? PlayerControlScheme.Gamepad
                : PlayerControlScheme.KeyboardMouse;

            // Listen for devices being connected or disconnected.
            InputSystem.onDeviceChange += OnDeviceChange;
        }


        public static void Initialize()
        {
            Instance?.Dispose();

            Instance = new InputManager();

            Instance.SwitchToUIInputMode();
            //Instance.LogInputState("After InputManager.Initialize");
        }


        private void LogInputState(string stage)
        {
            InputAction back = _inputActions.asset.FindAction("UI/Back", false);

            Debug.Log(
                $"{stage} | Mode: {CurrentMode} | " +
                $"UI Map: {_inputActions.UI.enabled} | " +
                $"Back: {back?.enabled} | "
                );

            if (back != null)
            {
                foreach (var binding in back.bindings)
                    Debug.Log($"Back binding: {binding.effectivePath}");
            }
        }


        #region Loading & Saving Binding Overrides
        private void LoadBindingOverrides()
        {
            string rebinds = PlayerPrefs.GetString(BindingOverridesKey, string.Empty);

            if (string.IsNullOrEmpty(rebinds))
                return;

            _inputActions.LoadBindingOverridesFromJson(rebinds);
        }


        public void SaveBindingOverrides()
        {
            string rebinds = _inputActions.SaveBindingOverridesAsJson();

            PlayerPrefs.SetString(BindingOverridesKey, rebinds);

            PlayerPrefs.Save();
        }
        #endregion


        private void OnDeviceChange(InputDevice device, InputDeviceChange change)
        {
            if (device is not Gamepad)
                return;

            switch (change)
            {
                case InputDeviceChange.Added:
                case InputDeviceChange.Reconnected:

                    SetControlScheme(PlayerControlScheme.Gamepad);
                    break;

                case InputDeviceChange.Removed:
                case InputDeviceChange.Disconnected:

                    if (!IsGamepadConnected())
                        SetControlScheme(PlayerControlScheme.KeyboardMouse);

                    break;
            }
        }


        private void SetControlScheme(PlayerControlScheme device)
        {
            CurrentControlScheme = device;
            // Debug.Log($"Control scheme changed to: {CurrentControlScheme}");
        }


        private void TrackInputDevice(InputAction.CallbackContext context)
        {
            if (!context.performed || context.control == null)
                return;

            InputDevice device = context.control.device;

            if (device is Gamepad)
            {
                SetControlScheme(PlayerControlScheme.Gamepad);
            }
            else if (device is Keyboard || device is Mouse)
            {
                SetControlScheme(PlayerControlScheme.KeyboardMouse);
            }
        }


        public bool TryGetMousePosition(out Vector2 position)
        {
            if (Mouse.current == null)
            {
                position = Vector2.zero;
                return false;
            }

            position = Mouse.current.position.ReadValue();
            return true;
        }


        public void SwitchToUIInputMode()
        {
            DisablePlayerInputActions();
            EnableUIInputActions();

            SetInputMode(InputMode.UI);
        }

        public void SwitchToPlayerInputMode()
        {
            DisableUIInputActions();
            EnablePlayerInputActions();

            SetInputMode(InputMode.Player);
        }

        public void DisableAllInput()
        {
            DisableUIInputActions();
            DisablePlayerInputActions();

            SetInputMode(InputMode.None);
        }

        private void SetInputMode(InputMode mode)
        {
            if (CurrentMode == mode)
                return;

            CurrentMode = mode;

            OnInputModeChanged?.Invoke(CurrentMode);
        }


        private void EnableUIInputActions()
        {
            if (!_inputActions.UI.enabled)
                _inputActions.UI.Enable();
        }


        private void DisableUIInputActions()
        {
            if (_inputActions.UI.enabled)
                _inputActions.UI.Disable();
        }


        private void EnablePlayerInputActions()
        {
            if (_inputActions.Player.enabled)
                return;

            _inputActions.Player.Enable();
        }


        private void DisablePlayerInputActions()
        {
            if (!_inputActions.Player.enabled)
                return;

            _inputActions.Player.Disable();
        }


        private static bool IsGamepadConnected()
        {
            foreach (var device in InputSystem.devices)
            {
                if (device is Gamepad)
                    return true;
            }

            return false;
        }


        public void Dispose()
        {
            if (_disposed)
                return;

            // Save the current binding overrides.
            SaveBindingOverrides();

            InputSystem.onDeviceChange -= OnDeviceChange;

            _disposed = true;

            _inputActions.Player.Disable();
            _inputActions.UI.Disable();

            _inputActions.Dispose();

            if (ReferenceEquals(Instance, this))
                Instance = null;
        }

        #region Input Action Callbacks
        public void OnShoot(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                TrackInputDevice(context);
                OnShootPressed?.Invoke();
            }
        }


        public void OnPause(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                TrackInputDevice(context);
                OnPausePressed?.Invoke();
            }
        }


        public Vector2 GetMoveInput()
        {
            return _inputActions.Player.Move.ReadValue<Vector2>();
        }


        public Vector2 GetLookInput()
        {
            return _inputActions.Player.Look.ReadValue<Vector2>();
        }


        public void OnMove(InputAction.CallbackContext context)
        {
            if (context.performed &&
                context.ReadValue<Vector2>().sqrMagnitude > InputActivityThreshold)
            {
                TrackInputDevice(context);
            }
        }


        public void OnLook(InputAction.CallbackContext context)
        {
            if (context.performed &&
                context.ReadValue<Vector2>().sqrMagnitude > InputActivityThreshold)
            {
                TrackInputDevice(context);
            }
        }


        public void OnMouseDelta(InputAction.CallbackContext context)
        {
            if (context.performed &&
                context.ReadValue<Vector2>().sqrMagnitude > InputActivityThreshold)
            {
                TrackInputDevice(context);
            }
        }


        public void OnNavigate(InputAction.CallbackContext context)
        {
            if (context.performed &&
               context.ReadValue<Vector2>().sqrMagnitude > InputActivityThreshold)
            {
                TrackInputDevice(context);
            }
        }


        public void OnSubmit(InputAction.CallbackContext context)
        {
            if (context.performed)
                TrackInputDevice(context);
        }


        public void OnCancel(InputAction.CallbackContext context)
        {
            if (context.performed)
                OnBackPressed?.Invoke();
        }


        public void OnClick(InputAction.CallbackContext context)
        {
            if (context.performed)
                TrackInputDevice(context);
        }


        public void OnRightClick(InputAction.CallbackContext context)
        {
            if (context.performed)
                TrackInputDevice(context);
        }


        public void OnMiddleClick(InputAction.CallbackContext context)
        {
            if (context.performed)
                TrackInputDevice(context);
        }


        public void OnPoint(InputAction.CallbackContext context) { }
        public void OnScrollWheel(InputAction.CallbackContext context) { }
        public void OnTrackedDevicePosition(InputAction.CallbackContext context) { }
        public void OnTrackedDeviceOrientation(InputAction.CallbackContext context) { }


        #region Test Actions
        public void OnTestAction1(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                TrackInputDevice(context);
                OnTestAction1Pressed?.Invoke();
            }
        }

        public void OnTestAction2(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                TrackInputDevice(context);
                OnTestAction2Pressed?.Invoke();
            }
        }

        public void OnTestAction3(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                TrackInputDevice(context);
                OnTestAction3Pressed?.Invoke();
            }
        }

        public void OnTestAction4(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                TrackInputDevice(context);
                OnTestAction4Pressed?.Invoke();
            }
        }
        #endregion
        #endregion
    }
}