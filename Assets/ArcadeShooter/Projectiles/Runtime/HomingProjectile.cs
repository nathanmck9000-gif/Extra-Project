using ArcadeShooter.Contracts.Combat;
using ArcadeShooter.Infrastructure.DependencyInjection;
using ArcadeShooter.Projectiles;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace ArcadeShooter.Projectiles
{
    public sealed class HomingProjectile : Projectile
    {
        //public bool _foundTarget;

        //[Inject]
        //private List<Enemy> _activeEnemies;

        //private List<Enemy> _potentialTargets;


        public override IObjectPool<IProjectile> Pool { get; protected set; }



        public override void Initialize(IProjectile prefab)
        {
            ObjectPool<IProjectile> pool = null;

            pool = new ObjectPool<IProjectile>(
                createFunc: () =>
                {
                    var projectile = Instantiate((HomingProjectile)prefab);
                    projectile.gameObject.SetActive(false);
                    projectile.Pool = pool;
                    return projectile;
                },
                actionOnGet: projectile =>
                {
                    var homingProjectile = (HomingProjectile)projectile;

                    homingProjectile._isReleased = false;
                    homingProjectile.gameObject.SetActive(true);
                    homingProjectile.ResetSelfDestructTime();

                    ((HomingProjectile)projectile).gameObject.SetActive(true);
                    ((HomingProjectile)projectile).ResetSelfDestructTime();
                },
                actionOnRelease: projectile =>
                {
                    ((HomingProjectile)projectile).gameObject.SetActive(false);
                    //_foundTarget = false;
                },
                actionOnDestroy: projectile => Destroy(((HomingProjectile)projectile).gameObject),
                collectionCheck: true,
                defaultCapacity: 100,
                maxSize: 1000);

            Pool = pool;
        }


        //protected override void Move()
        //{
        //    FindBestTarget();

        //    if (!_foundTarget)
        //    {
        //        base.Move();
        //        return;
        //    }

        //    Vector3 target = transform.position;

        //    transform.Translate(Time.deltaTime * MoveSpeed * target);
        //}


        private void FindBestTarget()
        {
            // Logic To Find The Best Target

            // foreach enemy in activeEnemiesList




            //foreach (Enemy enemy in _activeEnemies)
            //{
            //    Vector3 emenyPosition = enemy.transform.position;
            //}

            //_foundTarget = true;
        }
    }
}