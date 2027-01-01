using ArcadeShooter.Contracts.Enemies;

namespace ArcadeShooter.Enemies
{
    public class EnemySpawnConfiguration : IEnemySpawnConfiguration
    {
        public IEnemyPool EnemyPool { get; }
        public IEnemySpawnIndicatorPool SpawnIndicatorPool { get; }


        public EnemySpawnConfiguration(IEnemyPool enemyPool, IEnemySpawnIndicatorPool spawnIndicatorPool)
        {
            EnemyPool = enemyPool;
            SpawnIndicatorPool = spawnIndicatorPool;
        }
    }
}