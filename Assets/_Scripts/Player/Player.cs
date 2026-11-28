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

    [SerializeField]
    private Projectile _projectilePrefab;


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
        if (_playerMovement == null)
            return;

        _playerMovement.Move(transform, InputManager.Instance.GetMoveInput());

        _playerMovement.Rotate(transform, InputManager.Instance.GetLookInput());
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
