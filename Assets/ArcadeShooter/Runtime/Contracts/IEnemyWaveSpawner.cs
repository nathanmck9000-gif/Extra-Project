using System;

namespace ArcadeShooter.Contracts.Combat
{
    public interface IEnemyWaveSpawner
    {
        event Action OnAllEnemiesDefeated;

        void SpawnWave(int enemyCount);

        void ResetSpawner();
    }
}
