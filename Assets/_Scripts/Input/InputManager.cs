using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;


public class InputManager : InputSystem_Actions.IPlayerActions, InputSystem_Actions.IUIActions, IDisposable
{
    public enum InputMode { None, UI, Player }
    public InputMode CurrentMode { get; private set; } = InputMode.None;
    public static InputManager Instance { get; private set; }

    private const string BindingOverridesKey = "InputBindingOverrides";

    private readonly InputSystem_Actions _inputActions;
    public InputActionAsset ActionsAsset => _inputActions.asset;

    private bool _disposed;

    public event Action OnShootPressed;
    public event Action OnPausePressed;
    public event Action OnBackPressed;

    private InputSystemUIInputModule _uiModule;


    #region Test Actions
    public event Action OnTestAction1Pressed;
    public event Action OnTestAction2Pressed;
    public event Action OnTestAction3Pressed;
    public event Action OnTestAction4Pressed;
    #endregion


    private InputManager()
    {
        _inputActions = new InputSystem_Actions();

        // Restore previously saved bindings.
        LoadBindingOverrides();

        _inputActions.Player.SetCallbacks(this);
        _inputActions.UI.SetCallbacks(this);
    }


    public static void Initialize(EventSystem eventSystem)
    {
        if (eventSystem == null)
            throw new ArgumentNullException(nameof(eventSystem));

        Instance?.Dispose();

        Instance = new InputManager();

        Instance.ConfigureUIInputModule(eventSystem);
        Instance.SwitchToUIInputMode();
        //Instance.LogInputState("After InputManager.Initialize");
    }


    private void LogInputState(string stage)
    {
        InputAction back = _inputActions.asset.FindAction("UI/Back", false);

        Debug.Log(
            $"{stage} | Mode: {CurrentMode} | " +
            $"UI Map: {_inputActions.UI.enabled} | " +
            $"Back: {back?.enabled} | " +
            $"UI Module: {_uiModule?.enabled}"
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


    private void ConfigureUIInputModule(EventSystem eventSystem)
    {
        if (eventSystem == null)
            throw new ArgumentNullException(nameof(eventSystem));

        _uiModule = eventSystem.GetComponent<InputSystemUIInputModule>();

        if (_uiModule == null)
            throw new InvalidOperationException("EventSystem requires InputSystemUIInputModule.");

        _uiModule.actionsAsset = _inputActions.asset;
    }


    public void SwitchToUIInputMode()
    {
        DisablePlayerInputActions();
        EnableUIInputActions();

        CurrentMode = InputMode.UI;
    }

    public void SwitchToPlayerInputMode()
    {
        DisableUIInputActions();
        EnablePlayerInputActions();

        CurrentMode = InputMode.Player;
    }

    public void DisableAllInput()
    {
        DisableUIInputActions();
        DisablePlayerInputActions();

        CurrentMode = InputMode.None;
    }


    private void EnableUIInputActions()
    {
        if (!_inputActions.UI.enabled)
            _inputActions.UI.Enable();

        if (_uiModule != null && !_uiModule.enabled)
            _uiModule.enabled = true;
    }


    private void DisableUIInputActions()
    {
        if (_uiModule != null && _uiModule.enabled)
            _uiModule.enabled = false;

        if(_inputActions.UI.enabled)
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


    public void Dispose()
    {
        if (_disposed)
            return;

        // Save the current binding overrides.
        SaveBindingOverrides();

        _disposed = true;

        _inputActions.Player.Disable();
        _inputActions.UI.Disable();

        if (_uiModule != null)
            _uiModule.enabled = false;

        _inputActions.Dispose();

        if (ReferenceEquals(Instance, this))
            Instance = null;
    }


    public void OnShoot(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnShootPressed?.Invoke();
    }


    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnPausePressed?.Invoke();
    }
    

    public Vector2 GetMoveInput()
    {
        return _inputActions.Player.Move.ReadValue<Vector2>();
    }


    public Vector2 GetLookInput()
    {
        return _inputActions.Player.Look.ReadValue<Vector2>();
    }   


    public void OnMove(InputAction.CallbackContext context) { }
    public void OnLook(InputAction.CallbackContext context) { }



    public void OnNavigate(InputAction.CallbackContext context) { }
    public void OnSubmit(InputAction.CallbackContext context) { }


    public void OnCancel(InputAction.CallbackContext context) 
    {
        if (context.performed)
            OnBackPressed?.Invoke();
    }


    public void OnPoint(InputAction.CallbackContext context) { }
    public void OnClick(InputAction.CallbackContext context) { }
    public void OnRightClick(InputAction.CallbackContext context) { }
    public void OnMiddleClick(InputAction.CallbackContext context) { }
    public void OnScrollWheel(InputAction.CallbackContext context) { }
    public void OnTrackedDevicePosition(InputAction.CallbackContext context) { }
    public void OnTrackedDeviceOrientation(InputAction.CallbackContext context) { }


    #region Test Actions
    public void OnTestAction1(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnTestAction1Pressed?.Invoke();
    }

    public void OnTestAction2(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnTestAction2Pressed?.Invoke();
    }

    public void OnTestAction3(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnTestAction3Pressed?.Invoke();
    }

    public void OnTestAction4(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnTestAction4Pressed?.Invoke();
    }
    #endregion
}
