using ArcadeShooter.Contracts.Enemies;
using System;

namespace ArcadeShooter.Contracts.Combat
{
    public interface IEnemySpawner
    {
        event Action OnAllEnemiesDefeated;

        void SpawnEnemies(IEnemySpawnConfiguration config, int amount);

        void ResetSpawner();
    }
}