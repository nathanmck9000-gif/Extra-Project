using ArcadeShooter.Contracts.Enemies;
using ArcadeShooter.Infrastructure.DependencyInjection;
using System;
using UnityEngine;

namespace ArcadeShooter.Enemies
{
    public class EnemySpawnIndicator : MonoBehaviour, IEnemySpawnIndicator
    {
        [Inject]
        private EnemySpawner _enemySpawner;

        [SerializeField]
        private MeshRenderer _meshRenderer;

        // This is a C# delegate that holds a reference to a method
        // spawn indicators will call "_returnToPool(this)"
        private Action<EnemySpawnIndicator> _returnToPool;

        protected bool _isReleased = true;


        private readonly float _indicatorDuration = 2f;
        private readonly float _flashInterval = 0.2f;
        private float _elapsedSeconds;
        private float _secondsSinceLastFlash;


        public void ResetIndicator()
        {
            _elapsedSeconds = 0f;
            _secondsSinceLastFlash = 0f;
            _meshRenderer.enabled = true;
        }


        private void Update()
        {
            Flash();
            CheckReturnTimer();
        }


        private void Flash()
        {
            _elapsedSeconds += Time.deltaTime;
            _secondsSinceLastFlash += Time.deltaTime;

            if (_secondsSinceLastFlash >= _flashInterval)
            {
                _secondsSinceLastFlash = 0f;
                _meshRenderer.enabled = !_meshRenderer.enabled;
            }
        }


        private void CheckReturnTimer()
        {
            if (_elapsedSeconds < _indicatorDuration)
                return;

            _elapsedSeconds = 0f;
            _secondsSinceLastFlash = 0f;

            _enemySpawner.ReturnIndicatorToPool(this);
        }


        // Called whenever this enemy is retrieved from its pool.
        internal void OnPoolGet()
        {
            _isReleased = false;

            ResetIndicator();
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


        // The pool assigns this callback when creating an enemy.
        internal void SetReturnToPool(Action<EnemySpawnIndicator> returnToPool)
        {
            _returnToPool = returnToPool
                ?? throw new ArgumentNullException(nameof(returnToPool));
        }


        public Transform GetTransform()
        {
            return transform;
        }
    }
}