using ArcadeShooter.Assets._Scripts.Core.Menus;
using ArcadeShooter.Assets._Scripts.Core.Sounds;
using ArcadeShooter.Assets._Scripts.Input;
using ArcadeShooter.Assets._Scripts.Projectiles;
using DependencyInjection;
using System;
using System.Collections;
using UnityEngine;

namespace ArcadeShooter.Assets._Scripts.Players
{
    public class Player : MonoBehaviour
    {
        [SerializeField]
        private PlayerStats _playerStats;

        public PlayerStats PlayerStats => _playerStats;

        [SerializeField]
        private MeshRenderer[] _visualMeshRenderers;

        [SerializeField]
        private BoxCollider _boxCollider;

        [Inject]
        private PlayerMovement _playerMovement;

        [Inject]
        private Camera _mainCamera;

        [Inject]
        private MenuManager _menuManager;

        public event Action OnPlayerTookDamage;

        public event Action OnPlayerDied;

        public event Action OnPlayerReset;

        private int _hP;

        public int HP => _hP;

        private float _moveSpeed;


        private Coroutine _invulnCoroutine;

        private float _invulnSeconds => _playerStats.InvulnerabilitySeconds;
        private float _flashInterval => _playerStats.FlashInterval;
        private float _elapsedSeconds;
        private float _secondsSinceLastFlash;



        public void Initialize()
        {
            SubscribeToInputEvents();
            ResetPlayer();
        }


        public void ResetPlayer()
        {
            if (_invulnCoroutine != null)
            {
                StopCoroutine(_invulnCoroutine);
                _invulnCoroutine = null;
            }

            foreach (MeshRenderer meshRenderer in _visualMeshRenderers)
                meshRenderer.enabled = true;

            _boxCollider.enabled = true;

            transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

            ResetStats();
            OnPlayerReset?.Invoke();

        }


        public void ResetStats()
        {
            ResetHealthToMax();
            ResetMoveSpeedToBase();
        }


        private void ResetHealthToMax()
        {
            _hP = _playerStats.MaxHP;
        }


        private void ResetMoveSpeedToBase()
        {
            _moveSpeed = _playerStats.BaseMoveSpeed;
        }


        private void SubscribeToInputEvents()
        {
            InputManager.Instance.OnShootPressed += OnShootPressed;

            InputManager.Instance.OnTestAction1Pressed += OnTestAction1Pressed;
            InputManager.Instance.OnTestAction2Pressed += OnTestAction2Pressed;
            InputManager.Instance.OnTestAction3Pressed += OnTestAction3Pressed;
            InputManager.Instance.OnTestAction4Pressed += OnTestAction4Pressed;
        }


        private void UnsubscribeFromInputEvents()
        {
            if (InputManager.Instance == null)
                return;

            InputManager.Instance.OnShootPressed -= OnShootPressed;

            InputManager.Instance.OnTestAction1Pressed -= OnTestAction1Pressed;
            InputManager.Instance.OnTestAction2Pressed -= OnTestAction2Pressed;
            InputManager.Instance.OnTestAction3Pressed -= OnTestAction3Pressed;
            InputManager.Instance.OnTestAction4Pressed -= OnTestAction4Pressed;
        }


        private void Update()
        {
            if (_playerMovement == null || InputManager.Instance == null || _menuManager.ActiveMenu != null)
                return;

            _playerMovement.Move(transform, InputManager.Instance.GetMoveInput(), _moveSpeed);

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
            Plane groundPlane = new(Vector3.up, new Vector3(0f, transform.position.y, 0f));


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

            SoundFXManager.Instance.PlaySoundFXClip(_playerStats.ShootSoundFX, transform, _playerStats.ShootSoundVolume);
        }


        public void TakeDamage(int amount)
        {
            _hP -= amount;

            OnPlayerTookDamage?.Invoke();

            SoundFXManager.Instance.PlaySoundFXClip(_playerStats.HurtSoundFX, transform, _playerStats.HurtSoundVolume);

            if (_hP <= 0)
                OnPlayerDied?.Invoke();

            _elapsedSeconds = 0f;
            _secondsSinceLastFlash = 0f;
            _invulnCoroutine = StartCoroutine(InvulnerabilityCoroutine());
        }


        private IEnumerator InvulnerabilityCoroutine()
        {
            _boxCollider.enabled = false;

            _elapsedSeconds += Time.deltaTime;
            _secondsSinceLastFlash += Time.deltaTime;

            while (_elapsedSeconds < _invulnSeconds)
            {
                _elapsedSeconds += Time.deltaTime;
                _secondsSinceLastFlash += Time.deltaTime;

                if (_secondsSinceLastFlash >= _flashInterval)
                {
                    _secondsSinceLastFlash = 0f;

                    foreach (MeshRenderer meshRenderer in _visualMeshRenderers)
                        meshRenderer.enabled = !meshRenderer.enabled;
                }

                yield return null;
            }

            _elapsedSeconds = 0f;
            _secondsSinceLastFlash = 0f;

            foreach (MeshRenderer meshRenderer in _visualMeshRenderers)
            {
                meshRenderer.enabled = true;
            }

            _boxCollider.enabled = true;

            _invulnCoroutine = null;
        }


        #region Test Actions
        private void OnTestAction1Pressed()
        {
            // DefeatAllEnemies();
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


        public void OnDestroy()
        {
            UnsubscribeFromInputEvents();
        }
    }
}