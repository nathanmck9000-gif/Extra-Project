using UnityEngine;

namespace ArcadeShooter.Assets._Scripts.Players
{
    [CreateAssetMenu(fileName = "PlayerStats", menuName = "ScriptableObjects/PlayerStats")]
    public class PlayerStats : ScriptableObject
    {
        [Header("HP")]
        [field: SerializeField] public int MaxHP { get; private set; } = 5;
        [field: SerializeField] public AudioClip HurtSoundFX { get; private set; }
        [field: SerializeField] public float HurtSoundVolume { get; private set; } = 1f;

        [Header("Invulnerability")]
        [field: SerializeField] public float InvulnerabilitySeconds { get; private set; } = 2f;
        [field: SerializeField] public float FlashInterval { get; private set; } = 0.2f;


        [Header("Movement")]
        [field: SerializeField] public float BaseMoveSpeed { get; private set; } = 5f;

        [Header("Shooting")]
        [field: SerializeField] public float ShootCooldown { get; private set; }             // Currently Unused
        [field: SerializeField] public AudioClip ShootSoundFX { get; private set; }
        [field: SerializeField] public float ShootSoundVolume { get; private set; } = 1f;
    }
}