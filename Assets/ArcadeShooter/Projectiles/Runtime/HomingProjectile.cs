using ArcadeShooter.Contracts.Enemies;
using ArcadeShooter.Infrastructure.DependencyInjection;
using System.Collections.Generic;
using UnityEngine;

namespace ArcadeShooter.Projectiles
{
    public sealed class HomingProjectile : Projectile
    {
        [SerializeField] private float _turnSpeed = 360f;

        private Vector3 _currentTarget;

        [Inject]
        private IReadOnlyList<IEnemy> _activeEnemies;


        protected override void Move()
        {
            IEnemy bestTarget = FindBestTarget();

            if (bestTarget == null)
            {
                base.Move();
                return;
            }

            // Calculate direction towards the target.
            Vector3 directionToTarget = bestTarget.GetPosition() - transform.position;
            directionToTarget.y = 0f;

            // Avoid attempting to rotate towards a zero-length direction.
            if (directionToTarget.sqrMagnitude < 0.0001f)
            {
                base.Move();
                return;
            }

            directionToTarget.Normalize();

            // Calculate the desired projectile rotation.
            Quaternion targetRotation = Quaternion.LookRotation(directionToTarget, Vector3.up);

            // Gradually rotate towards the target.
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, (_turnSpeed * Time.deltaTime));

            // Continue using the base projectile movement.
            base.Move();
        }


        protected override void OnResetForReuse()
        {
            // Reset homing-specific state here.
        }


        private IEnemy FindBestTarget()
        {
            if (_activeEnemies == null || _activeEnemies.Count == 0)
                return null;

            IEnemy bestTarget = null;

            float closestDistanceSqr = float.MaxValue;

            foreach (IEnemy enemy in _activeEnemies)
            {
                if (enemy == null)
                    continue;

                Vector3 enemyPosition = enemy.GetPosition();

                // If the enemy is not in front the projectile, then stop here and evaluate the next enemy.
                if (!IsInFrontOfProjectile(enemyPosition))
                    continue;

                Vector3 directionToEnemy = enemyPosition - transform.position;
                directionToEnemy.y = 0f;

                float distanceSqr = directionToEnemy.sqrMagnitude;

                // Enemy is the best target if it is the closest target.
                if (distanceSqr < closestDistanceSqr)
                {
                    closestDistanceSqr = distanceSqr;
                    bestTarget = enemy;
                }
            }

            return bestTarget;
        }

        private bool IsInFrontOfProjectile(Vector3 targetPosition)
        {
            Vector3 directionToTarget = targetPosition - transform.position;
            directionToTarget.y = 0f;

            // If the Vector3 directionToEnemy is too small, then stop here and evaluate the next enemy.
            if (directionToTarget.sqrMagnitude < 0.01f)
                return false;

            directionToTarget.Normalize();

            Vector3 projectileForward = transform.forward;
            projectileForward.y = 0f;
            projectileForward.Normalize();

            // If dot product < 0 (i.e. angle from facing direction > 90 degrees), then stop here and evaluate the next enemy.
            // So essentially, ignore enemies that are more than 90 degrees from the projectile's forward direction.
            float dot = Vector3.Dot(projectileForward, directionToTarget);

            return dot >= 0f;
        }
    }
}