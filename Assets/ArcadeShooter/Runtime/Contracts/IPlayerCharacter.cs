using UnityEngine;
using ArcadeShooter.Contracts.Combat;

namespace ArcadeShooter.Contracts.Player
{
    public interface IPlayerCharacter : IPlayerHealth, IDamageable
    {
        void ResetForNewGame();

        Vector3 GetPosition();
    }
}