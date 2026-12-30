using UnityEngine.Pool;

namespace ArcadeShooter.Projectiles
{
    public class BasicProjectile : Projectile
    {
        public static IObjectPool<Projectile> Pool;

        public static void Initialize(Projectile prefab)
        {
            Pool = new ObjectPool<Projectile>(
                createFunc: () =>
                {
                    var projectile = Instantiate(prefab);
                    projectile.gameObject.SetActive(false);
                    return projectile;
                },
                actionOnGet: projectile =>
                {
                    projectile.gameObject.SetActive(true);
                    projectile.ResetSelfDestructTime();
                },
                actionOnRelease: projectile => projectile.gameObject.SetActive(false),
                actionOnDestroy: projectile => Destroy(projectile.gameObject),
                collectionCheck: true,
                defaultCapacity: 100,
                maxSize: 1000);
        }
    }
}