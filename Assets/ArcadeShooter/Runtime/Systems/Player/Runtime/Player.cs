using ArcadeShooter.Contracts.Player;
using ArcadeShooter.Contracts.Input;
using ArcadeShooter.Contracts.Combat;
using ArcadeShooter.Contracts.Audio;
using ArcadeShooter.Infrastructure.DependencyInjection;
using System;
using System.Collections;
using UnityEngine;

namespace ArcadeShooter.Player
{
    public class Player : MonoBehaviour, IPlayerCharacter, IDamageable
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
        private IPlayerInput _playerInput;

        [Inject]
        private ISoundEffectPlayer _soundEffectPlayer;

        [Inject]
        private IProjectileShooter _projectileShooter;


        private IProjectilePool _basicProjectilePool;
        private IProjectilePool _homingProjectilePool;

        private IProjectilePool _currentProjectilePool;


        public event Action<int, int> OnPlayerHealthChanged;
        public event Action OnPlayerDied;

        public event Action OnPlayerReset;


        private int _hp;

        public int CurrentHealth => _hp;
        public int MaxHealth => _playerStats.MaxHP;
        public bool IsAlive => _hp > 0;


        private float _moveSpeed;

        private Coroutine _invulnCoroutine;
        private bool _initialized;

        private float _invulnSeconds => _playerStats.InvulnerabilitySeconds;
        private float _flashInterval => _playerStats.FlashInterval;
        private float _elapsedSeconds;
        private float _secondsSinceLastFlash;



        public void Initialize(IProjectilePool basicProjectilePool, IProjectilePool homingProjectilePool)
        {
            if (_initialized)
                return;

            _basicProjectilePool = basicProjectilePool
                ?? throw new ArgumentNullException(nameof(basicProjectilePool));

            _homingProjectilePool = homingProjectilePool
                ?? throw new ArgumentNullException(nameof(homingProjectilePool));


            SubscribeToInputEvents();
            InitializeProjectilePools();
            ResetPlayer();
            SetCurrentProjectilePool(_basicProjectilePool);
            _initialized = true;

            void InitializeProjectilePools()
            {
                _basicProjectilePool = basicProjectilePool;
                _homingProjectilePool = homingProjectilePool;
            }
        }


        private void SetCurrentProjectilePool(IProjectilePool projectilePool)
        {
            _currentProjectilePool = projectilePool;
        }


        private void ResetPlayer()
        {
            if (_invulnCoroutine != null)
            {
                StopCoroutine(_invulnCoroutine);
                _invulnCoroutine = null;
            }

            foreach (MeshRenderer meshRenderer in _visualMeshRenderers)
                meshRenderer.enabled = true;

            _boxCollider.enabled = true;

            Respawn();

            ResetStats();
            OnPlayerReset?.Invoke();
        }


        public void ResetForNewGame()
        {
            ResetPlayer();
        }


        public void ResetStats()
        {
            ResetHealthToMax();
            ResetMoveSpeedToBase();
        }


        private void ResetHealthToMax()
        {
            _hp = _playerStats.MaxHP;

            OnPlayerHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        }


        private void ResetMoveSpeedToBase()
        {
            _moveSpeed = _playerStats.BaseMoveSpeed;
        }


        private void SubscribeToInputEvents()
        {
            if (_playerInput == null)
                throw new InvalidOperationException("Player input has not been injected.");

            _playerInput.OnShootPressed += OnShootPressed;

            _playerInput.OnTestAction1Pressed += OnTestAction1Pressed;
            _playerInput.OnTestAction2Pressed += OnTestAction2Pressed;
            _playerInput.OnTestAction3Pressed += OnTestAction3Pressed;
            _playerInput.OnTestAction4Pressed += OnTestAction4Pressed;
        }


        private void UnsubscribeFromInputEvents()
        {
            if (_playerInput == null)
                return;

            _playerInput.OnShootPressed -= OnShootPressed;

            _playerInput.OnTestAction1Pressed -= OnTestAction1Pressed;
            _playerInput.OnTestAction2Pressed -= OnTestAction2Pressed;
            _playerInput.OnTestAction3Pressed -= OnTestAction3Pressed;
            _playerInput.OnTestAction4Pressed -= OnTestAction4Pressed;
        }


        private void Update()
        {
            if (_playerMovement == null || _playerInput == null || !_playerInput.IsGameplayInputEnabled)
                return;

            _playerMovement.Move(transform, _playerInput.MoveInput, _moveSpeed);


            // Choose the appropriate rotation behaviour.
            switch (_playerInput.ControlScheme)
            {
                case PlayerControlScheme.Gamepad:
                    RotateUsingGamepad(_playerInput);
                    break;

                case PlayerControlScheme.KeyboardMouse:
                    RotateUsingMouse(_playerInput);
                    break;
            }
        }


        private void RotateUsingGamepad(IPlayerInput playerInput)
        {
            _playerMovement.Rotate(transform, playerInput.LookInput);
        }


        private void RotateUsingMouse(IPlayerInput playerInput)
        {
            if (_mainCamera == null)
                return;

            // Get the current mouse position.
            if (!playerInput.TryGetMousePosition(out Vector2 mousePosition))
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
            Vector3 spawnPosition = transform.position + transform.forward;
            Quaternion spawnRotation = transform.rotation;

            _projectileShooter.ShootProjectile(_currentProjectilePool, spawnPosition, spawnRotation);

            _soundEffectPlayer.PlaySoundFXClip(_playerStats.ShootSoundFX, transform.position, _playerStats.ShootSoundVolume);
        }


        public void TakeDamage(int amount)
        {
            if (!IsAlive || amount <= 0)
                return;

            _hp = Mathf.Max(0, _hp - amount);

            OnPlayerHealthChanged?.Invoke(CurrentHealth, MaxHealth);

            if (!IsAlive)
                OnPlayerDied?.Invoke();


            _soundEffectPlayer.PlaySoundFXClip(_playerStats.HurtSoundFX, transform.position, _playerStats.HurtSoundVolume);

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


        public Vector3 GetPosition()
        {
            return transform.position;
        }


        public void Respawn()
        {
            transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        }


        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("PlayerHurt"))
            {
                TakeDamage(_playerStats.RespawnDamage);
                Respawn();
            }
        }


        #region Test Actions
        private void OnTestAction1Pressed()
        {
            // DefeatAllEnemies();
        }


        private void OnTestAction2Pressed()
        {
            // Implement functionality for Test Action 2
            SetCurrentProjectilePool(_homingProjectilePool);
            Debug.Log("Switched to Homing Projectiles!");
        }


        private void OnTestAction3Pressed()
        {
            // Implement functionality for Test Action 3
            SetCurrentProjectilePool(_basicProjectilePool);
            Debug.Log("Switched to Basic Projectiles!");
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