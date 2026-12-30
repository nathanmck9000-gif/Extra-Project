using System;

namespace ArcadeShooter.Contracts.Player
{
    public interface IPlayerHealth
    {
        int CurrentHealth { get; }
        int MaxHealth { get; }
        bool IsAlive { get; }

        event Action<int, int> OnPlayerHealthChanged;
        event Action OnPlayerDied;
    }
}
