using ArcadeShooter.Contracts.Combat;
using System;
using UnityEngine;
using UnityEngine.Pool;


namespace ArcadeShooter.Projectiles
{
    public abstract class Projectile : MonoBehaviour, IProjectile
    {
        [SerializeField] private ProjectileStats _stats;

        // This is a C# delegate that holds a reference to a method
        // projectiles will call "_returnToPool(this)"
        private Action<Projectile> _returnToPool;

        protected bool _isReleased = true;

        protected float _selfDestructTime;

        protected float MoveSpeed => _stats.MoveSpeed;

        public int Damage => _stats.Damage;
        public float KnockbackForce => _stats.KnockBackForce;


        private void Update()
        {
            Move();
            HandleLifetime();
        }


        protected virtual void Move()
        {
            transform.Translate(Time.deltaTime * MoveSpeed * Vector3.forward);
        }


        // The pool assigns this callback when creating a projectile.
        internal void SetReturnToPool(Action<Projectile> returnToPool)
        {
            _returnToPool = returnToPool
                ?? throw new ArgumentNullException(nameof(returnToPool));
        }


        // Called whenever this projectile is retrieved from its pool.
        internal void OnPoolGet()
        {
            _isReleased = false;

            ResetSelfDestructTime();

            OnResetForReuse();
        }


        // Allows derived projectiles to reset their own state.
        // This is an optional method for derived projectiles.
        // For example, homing projectiles might need to reset their current target whenever they are reused.
        protected virtual void OnResetForReuse()
        {
            
        }


        public void Launch(Vector3 position, Quaternion rotation)
        {
            if (_isReleased)
                throw new InvalidOperationException("Cannot launch a projectile that has not been retrieved from its pool.");

            transform.SetPositionAndRotation(position, rotation);

            gameObject.SetActive(true);
        }


        private void HandleLifetime()
        {
            if (Time.time >= _selfDestructTime)
                Release();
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


        public void ResetSelfDestructTime()
        {
            _selfDestructTime = Time.time + _stats.LifetimeSeconds;
        }


        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent<IProjectileTarget>(out var target))
            {
                Vector3 knockbackDirection = target.GetPosition() + transform.forward;
                knockbackDirection.y = 0f;
                knockbackDirection.Normalize();

                target.OnProjectileHit(Damage, knockbackDirection, KnockbackForce);
                Release();
                return;
            }

            if (other.CompareTag("ProjectileDespawn"))
                Release();
        }
    }
}