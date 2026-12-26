using UnityEngine;

namespace ArcadeShooter.Assets._Scripts.Enemies
{
    [CreateAssetMenu(fileName = "EnemyStats", menuName = "ScriptableObjects/EnemyStats")]
    public class EnemyStats : ScriptableObject
    {
        public float MoveSpeed;

        public int Health;

        public int Damage;

        public int Score;
    }
}