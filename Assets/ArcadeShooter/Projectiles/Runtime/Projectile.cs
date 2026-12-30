using ArcadeShooter.Contracts.Combat;
using UnityEngine;

namespace ArcadeShooter.Projectiles
{
    public abstract class Projectile : MonoBehaviour
    {
        [SerializeField] private ProjectileStats _stats;

        protected float _selfDestructTime;

        private float MoveSpeed => _stats.MoveSpeed;
        public int Damage => _stats.Damage;


        private void Update()
        {
            Move();
            HandleLifetime();
        }


        private void Move()
        {
            transform.Translate(Time.deltaTime * MoveSpeed * Vector3.forward);
        }


        private void HandleLifetime()
        {
            if (Time.time >= _selfDestructTime)
                BasicProjectile.Pool.Release(this);
        }


        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<IProjectileTarget>(out var target))
            {
                target.OnProjectileHit(Damage);
                BasicProjectile.Pool.Release(this);
                return;
            }

            if (other.CompareTag("ProjectileDespawn"))
                BasicProjectile.Pool.Release(this);
        }


        public void ResetSelfDestructTime()
        {
            _selfDestructTime = Time.time + _stats.LifetimeSeconds;
        }
    }
}