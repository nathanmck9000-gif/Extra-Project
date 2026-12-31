using ArcadeShooter.Contracts.Combat;
using UnityEngine;
using UnityEngine.Pool;


namespace ArcadeShooter.Projectiles
{
    public abstract class Projectile : MonoBehaviour, IProjectile
    {
        [SerializeField] private ProjectileStats _stats;

        protected bool _isReleased;

        protected float _selfDestructTime;

        protected float MoveSpeed => _stats.MoveSpeed;
        public int Damage => _stats.Damage;


        public abstract IObjectPool<IProjectile> Pool { get; protected set; }
        public abstract void Initialize(IProjectile prefab);


        private void Update()
        {
            Move();
            HandleLifetime();
        }


        protected virtual void Move()
        {
            transform.Translate(Time.deltaTime * MoveSpeed * Vector3.forward);
        }


        private void HandleLifetime()
        {
            if (Time.time >= _selfDestructTime)
                Release();
        }


        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<IProjectileTarget>(out var target))
            {
                target.OnProjectileHit(Damage);
                Release();
                return;
            }

            if (other.CompareTag("ProjectileDespawn"))
                Release();
        }


        protected void Release()
        {
            if (_isReleased)
                return;

            if (Pool == null)
            {
                Debug.LogError($"{GetType().Name}: Cannot release projectile because its pool is null.", this);
                return;
            }

            _isReleased = true;
            Pool.Release(this);
        }


        public void ResetSelfDestructTime()
        {
            _selfDestructTime = Time.time + _stats.LifetimeSeconds;
        }
    }
}