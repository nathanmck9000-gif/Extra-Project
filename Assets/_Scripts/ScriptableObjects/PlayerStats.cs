using UnityEngine;

namespace ArcadeShooter.Assets._Scripts.Players
{
    [CreateAssetMenu(fileName = "PlayerStats", menuName = "ScriptableObjects/PlayerStats")]
    public class PlayerStats : ScriptableObject
    {
        public int MaxHP;

        public float BaseMoveSpeed;

        [Header("Shooting")]
        public float ShootCooldown;
        public AudioClip ShootSoundFX;
        public float ShootSoundVolume = 1f;
    }
}