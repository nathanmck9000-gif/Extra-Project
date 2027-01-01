using System;

namespace ArcadeShooter.Contracts.Combat
{
    public interface IEnemySpawner
    {
        event Action OnAllEnemiesDefeated;

        void SpawnEnemies(int amount);

        void ResetSpawner();
    }
}
