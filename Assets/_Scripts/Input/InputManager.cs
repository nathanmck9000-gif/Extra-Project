using System;
using UnityEngine;
using UnityEngine.InputSystem;
using static InputSystem_Actions;


public class InputManager : IPlayerActions
{
    public static InputManager Instance { get; private set; }

    private readonly InputSystem_Actions _inputActions;

    public event Action OnShootPressed;
    public event Action OnPausePressed;

    #region Test Actions
    public event Action OnTestAction1Pressed;
    public event Action OnTestAction2Pressed;
    public event Action OnTestAction3Pressed;
    public event Action OnTestAction4Pressed;
    #endregion


    private InputManager()
    {
        _inputActions = new InputSystem_Actions();
        _inputActions.Player.SetCallbacks(this);
        EnablePlayerInputActions();
    }


    public static void Initialize()
    {
        if (Instance != null)
            return;

        Instance = new InputManager();
    }


    public void EnablePlayerInputActions()
    {
        _inputActions.Player.Enable();
    }


    public void DisablePlayerInputActions()
    {
        _inputActions.Player.Disable();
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
