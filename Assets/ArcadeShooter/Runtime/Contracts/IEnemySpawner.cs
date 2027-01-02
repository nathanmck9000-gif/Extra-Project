using ArcadeShooter.Contracts.Enemies;
using System;
using System.Collections.Generic;

namespace ArcadeShooter.Contracts.Combat
{
    public interface IEnemySpawner
    {
        event Action OnAllEnemiesDefeated;

        void SpawnEnemies(List<IEnemySpawnConfiguration> listOfEnemiesToSpawn);

        void ResetSpawner();
    }
}