

namespace ArcadeShooter.Contracts.Enemies
{
    public interface IEnemySpawnConfiguration
    {
        IEnemyPool EnemyPool { get; }
        IEnemySpawnIndicatorPool SpawnIndicatorPool { get; }
    }
}
