using ArcadeShooter.Contracts.Combat;
using ArcadeShooter.Contracts.Player;
using ArcadeShooter.Contracts.Enemies;
using ArcadeShooter.Infrastructure.DependencyInjection;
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
            HP = _stats.Health;
            _enemySpawner.ReturnEnemyToPool(this);
        }


        public void OnProjectileHit(int damage)
        {
            TakeDamage(damage);
        }


        public void TakeDamage(int amount)
        {
            HP -= amount;

            if (HP <= 0)
            {
                DestroyEnemy();
                return;
            }

            TakeKnockback();
        }


        private void TakeKnockback()
        {
            Vector3 knockbackDirection = -DirectionToPlayer();
            float knockbackDistance = 1f;
            transform.Translate(knockbackDirection * knockbackDistance, Space.World);
        }


        public Vector3 GetPosition()
        {
            return transform.position;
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