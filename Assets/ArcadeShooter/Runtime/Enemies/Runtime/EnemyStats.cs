using UnityEngine;

namespace ArcadeShooter.Enemies
{
    [CreateAssetMenu(fileName = "EnemyStats", menuName = "ScriptableObjects/EnemyStats")]
    public class EnemyStats : ScriptableObject
    {
        public float MoveSpeed;

        public int Health;

        public int Damage;

        public int Score;

        public float KnockBackMultiplier;
    }
}