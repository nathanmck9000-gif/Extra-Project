

using UnityEngine;

namespace ArcadeShooter.Contracts.Enemies
{
    public interface IEnemySpawnIndicator
    {
        void Release();

        Transform GetTransform();
    }
}
