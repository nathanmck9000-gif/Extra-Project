using ArcadeShooter.Contracts.Combat;
using ArcadeShooter.Contracts.Enemies;
using ArcadeShooter.Contracts.Player;
using ArcadeShooter.Infrastructure.DependencyInjection;
using System;
using UnityEngine;

namespace ArcadeShooter.Enemies
{
    public class Enemy : MonoBehaviour, IEnemy, IDamageable, IProjectileTarget
    {
        [Inject]
        private IPlayerCharacter _player;

        [Inject]
        private EnemySpawner _enemySpawner;

        [SerializeField]
        private Transform _visual;

        [SerializeField]
        private EnemyStats _stats;

        private float MoveSpeed => _stats.MoveSpeed;

        public int HP { get; private set; }

        // This is a C# delegate that holds a reference to a method
        // projectiles will call "_returnToPool(this)"
        private Action<Enemy> _returnToPool;

        protected bool _isReleased = true;


        public void Initialize()
        {
            HP = _stats.Health;
        }


        private Vector3 DirectionToPlayer()
        {
            return (_player.GetPosition() - transform.position).normalized;
        }


        private void Update()
        {
            Vector3 lookAtPosition = new(_player.GetPosition().x, 0.5f, _player.GetPosition().z);
            _visual.LookAt(lookAtPosition);
            transform.Translate(Time.deltaTime * MoveSpeed * DirectionToPlayer());
        }


        public void DestroyEnemy()
        {
            _enemySpawner.ReturnEnemyToPool(this);
        }


        public void OnProjectileHit(int damage, Vector3 knockbackDirection, float knockbackForce)
        {
            TakeDamage(damage);
            TakeKnockback(knockbackDirection, knockbackForce);
        }


        public void TakeDamage(int amount)
        {
            HP -= amount;

            if (HP <= 0)
            {
                DestroyEnemy();
                return;
            }
        }


        private void TakeKnockback(Vector3 knockbackDirection, float knockbackForce)
        {
            transform.Translate(knockbackDirection * knockbackForce, Space.World);
        }


        public Vector3 GetPosition()
        {
            return transform.position;
        }


        public Transform GetTransform()
        {
            return transform;
        }


        // The pool assigns this callback when creating an enemy.
        internal void SetReturnToPool(Action<Enemy> returnToPool)
        {
            _returnToPool = returnToPool
                ?? throw new ArgumentNullException(nameof(returnToPool));
        }


        // Called whenever this enemy is retrieved from its pool.
        internal void OnPoolGet()
        {
            _isReleased = false;

            Initialize();

            OnResetForReuse();
        }


        // Allows derived enemies to reset their own state.
        // This is an optional method for derived enemies.
        // For example, an exploding enemy might need to reset its explosion state whenever it is reused.
        protected virtual void OnResetForReuse()
        {

        }


        public void Release()
        {
            if (_isReleased)
                return;

            if (_returnToPool == null)
            {
                Debug.LogError($"{GetType().Name}: Cannot release projectile because it has no pool.", this);
                return;
            }

            _isReleased = true;
            _returnToPool(this);
        }


        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<IDamageable>(out var damagable))
            {
                damagable.TakeDamage(_stats.Damage);
            }
        }
    }
}