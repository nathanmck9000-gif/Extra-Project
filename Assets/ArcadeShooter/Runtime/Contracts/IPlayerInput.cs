using UnityEngine;
using System;

namespace ArcadeShooter.Contracts.Input
{
    public enum PlayerControlScheme { KeyboardMouse, Gamepad }

    public interface IPlayerInput
    {
        Vector2 MoveInput { get; }
        Vector2 LookInput { get; }

        PlayerControlScheme ControlScheme { get; }

        bool IsGameplayInputEnabled { get; }

        bool TryGetMousePosition(out Vector2 position);

        event Action OnShootPressed;
    }
}
