using UnityEngine;

namespace ArcadeShooter.Player
{
    [CreateAssetMenu(fileName = "PlayerStats", menuName = "ScriptableObjects/PlayerStats")]
    public class PlayerStats : ScriptableObject
    {
        [Header("HP")]
        [field: SerializeField] public int MaxHP { get; private set; }
        [field: SerializeField] public int RespawnDamage { get; private set; }
        [field: SerializeField] public AudioClip HurtSoundFX { get; private set; }
        [field: SerializeField] public float HurtSoundVolume { get; private set; }

        [Header("Invulnerability")]
        [field: SerializeField] public float InvulnerabilitySeconds { get; private set; }
        [field: SerializeField] public float FlashInterval { get; private set; }


        [Header("Movement")]
        [field: SerializeField] public float BaseMoveSpeed { get; private set; }

        [Header("Shooting")]
        [field: SerializeField] public float ShootCooldown { get; private set; }             // Currently Unused
        [field: SerializeField] public AudioClip ShootSoundFX { get; private set; }
        [field: SerializeField] public float ShootSoundVolume { get; private set; }
    }
}