using ArcadeShooter.Assets._Scripts.Core.Interfaces;
using ArcadeShooter.Assets._Scripts.Players;
using ArcadeShooter.Assets._Scripts.Projectiles;
using UnityEngine;
using DependencyInjection;

namespace ArcadeShooter.Assets._Scripts.Enemies
{
    public class Enemy : MonoBehaviour, IProjectileTarget
    {
        [Inject]
        private Transform _playerTransform;

        [Inject]
        private EnemySpawner _enemySpawner;

        [SerializeField]
        private Transform _visual;

        [SerializeField]
        private EnemyStats _stats;

        private float MoveSpeed => _stats.MoveSpeed;

        private int _hp;


        public void Initialize()
        {
            _hp = _stats.Health;
        }


        private Vector3 DirectionToPlayer()
        {
            return (_playerTransform.position - transform.position).normalized;
        }


        private void Update()
        {
            Vector3 lookAtPosition = new(_playerTransform.position.x, 0.5f, _playerTransform.position.z);
            _visual.LookAt(lookAtPosition);
            transform.Translate(Time.deltaTime * MoveSpeed * DirectionToPlayer());
        }


        public void DestroyEnemy()
        {
            _hp = _stats.Health;
            _enemySpawner.ReturnEnemyToPool(this);
        }


        public void OnProjectileHit(Projectile projectile)
        {
            TakeDamage(projectile.Damage);
        }


        private void TakeDamage(int amount)
        {
            _hp -= amount;

            if (_hp <= 0)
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


        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<Player>(out var player))
            {
                player.TakeDamage(_stats.Damage);
            }
        }
    }
}