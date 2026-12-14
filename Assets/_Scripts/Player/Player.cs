using DependencyInjection;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Inject]
    private PlayerMovement _playerMovement;

    [Inject]
    private List<Enemy> _activeEnemies;

    [Inject]
    private Camera _mainCamera;


    public void SubscribeToInputEvents()
    {
        InputManager.Instance.OnShootPressed += OnShootPressed;

        InputManager.Instance.OnTestAction1Pressed += OnTestAction1Pressed;
        InputManager.Instance.OnTestAction2Pressed += OnTestAction2Pressed;
        InputManager.Instance.OnTestAction3Pressed += OnTestAction3Pressed;
        InputManager.Instance.OnTestAction4Pressed += OnTestAction4Pressed;
    }


    public void UnsubscribeFromInputEvents()
    {
        InputManager.Instance.OnShootPressed -= OnShootPressed;

        InputManager.Instance.OnTestAction1Pressed -= OnTestAction1Pressed;
        InputManager.Instance.OnTestAction2Pressed -= OnTestAction2Pressed;
        InputManager.Instance.OnTestAction3Pressed -= OnTestAction3Pressed;
        InputManager.Instance.OnTestAction4Pressed -= OnTestAction4Pressed;
    }


    private void Update()
    {
        if (_playerMovement == null || InputManager.Instance == null)
            return;

        _playerMovement.Move(transform, InputManager.Instance.GetMoveInput());

        _playerMovement.Rotate(transform, InputManager.Instance.GetLookInput());

        // Choose the appropriate rotation behaviour.
        switch (InputManager.Instance.CurrentControlScheme)
        {
            case InputManager.ControlScheme.Gamepad:

                RotateUsingGamepad(InputManager.Instance);
                break;


            case InputManager.ControlScheme.KeyboardMouse:

                RotateUsingMouse(InputManager.Instance);
                break;
        }
    }


    private void RotateUsingGamepad(InputManager inputManager)
    {
        _playerMovement.Rotate(transform, inputManager.GetLookInput());
    }


    private void RotateUsingMouse(InputManager inputManager)
    {
        if (_mainCamera == null)
            return;

        // Get the current mouse position.
        if (!inputManager.TryGetMousePosition(out Vector2 mousePosition))
            return;


        // Convert the mouse screen position into a world-space ray.
        Ray ray = _mainCamera.ScreenPointToRay(mousePosition);


        // Create a horizontal plane at the player's height.
        Plane groundPlane = new (Vector3.up, new Vector3(0f, transform.position.y, 0f));


        // Find where the mouse ray intersects the ground plane.
        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 mouseWorldPosition = ray.GetPoint(distance);

            // Rotate towards the mouse's world position.
            _playerMovement.RotateTowardsPosition(transform, mouseWorldPosition);
        }
    }


    private void OnShootPressed()
    {
        FireProjectile();
    }


    private void FireProjectile()
    {
        var projectile = BasicProjectile.Pool.Get();

        projectile.transform.SetPositionAndRotation(transform.position + transform.forward, transform.rotation);
    }


    public void TakeDamage()
    {
        // Implement player damage logic here
    }


    #region Test Actions
    private void OnTestAction1Pressed()
    {
        DefeatAllEnemies();
    }


    private void OnTestAction2Pressed()
    {
        // Implement functionality for Test Action 2
    }


    private void OnTestAction3Pressed()
    {
        // Implement functionality for Test Action 3
    }


    private void OnTestAction4Pressed()
    {
        // Implement functionality for Test Action 4
    }
    #endregion


    private void DefeatAllEnemies()
    {
        // for each enemy that has been spawned from the pool, call OnDefeated() to return it to the pool

        var enemies = _activeEnemies.ToList();

        foreach (var enemy in enemies)
        {
            enemy.DestroyEnemy();
        }
    }
}
