using ArcadeShooter.Infrastructure.DependencyInjection;
using UnityEngine;

namespace ArcadeShooter.Enemies
{
    public class EnemySpawnIndicator : MonoBehaviour
    {
        [Inject]
        private EnemySpawner _enemySpawner;

        [SerializeField]
        private MeshRenderer _meshRenderer;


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
    }
}