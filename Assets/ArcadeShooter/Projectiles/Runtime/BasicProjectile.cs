using UnityEngine.Pool;

namespace ArcadeShooter.Projectiles
{
    public sealed class BasicProjectile : Projectile
    {
        public override IObjectPool<IProjectile> Pool { get; protected set; }


        public override void Initialize(IProjectile prefab)
        {
            ObjectPool<IProjectile> pool = null;

            pool = new ObjectPool<IProjectile>(
                createFunc: () =>
                {
                    var projectile = Instantiate((BasicProjectile)prefab);
                    projectile.gameObject.SetActive(false);
                    projectile.Pool = pool;
                    return projectile;
                },
                actionOnGet: projectile =>
                {
                    var basicProjectile = (BasicProjectile)projectile;

                    basicProjectile._isReleased = false;
                    basicProjectile.gameObject.SetActive(true);
                    basicProjectile.ResetSelfDestructTime();
                },
                actionOnRelease: projectile => ((BasicProjectile)projectile).gameObject.SetActive(false),
                actionOnDestroy: projectile => Destroy(((BasicProjectile)projectile).gameObject),
                collectionCheck: true,
                defaultCapacity: 100,
                maxSize: 1000);

            Pool = pool;
        }


        protected override void Move()
        {
            base.Move();
        }
    }
}