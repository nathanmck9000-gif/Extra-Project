using UnityEngine;

namespace ArcadeShooter.Assets._Scripts.Players
{
    [CreateAssetMenu(fileName = "PlayerStats", menuName = "ScriptableObjects/PlayerStats")]
    public class PlayerStats : ScriptableObject
    {
        public int MaxHP;

        public float BaseMoveSpeed;
    }
}