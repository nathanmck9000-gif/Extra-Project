

using UnityEngine;

namespace ArcadeShooter.Contracts.Enemies
{
    public interface IEnemy
    {
        Vector3 GetPosition();

        Transform GetTransform();

        void Release();
    }
}
