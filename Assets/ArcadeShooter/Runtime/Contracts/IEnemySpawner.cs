using ArcadeShooter.Contracts.Enemies;
using System;

namespace ArcadeShooter.Contracts.Combat
{
    public interface IEnemySpawner
    {
        event Action OnAllEnemiesDefeated;

        void SpawnEnemies(IEnemyPool enemyType, int amount);

        void ResetSpawner();
    }
}
