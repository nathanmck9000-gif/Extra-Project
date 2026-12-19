using UnityEngine;

namespace ArcadeShooter.Assets._Scripts.Projectiles
{
    [CreateAssetMenu(fileName = "ProjectileStats", menuName = "ScriptableObjects/ProjectileStats")]
    public class ProjectileStats : ScriptableObject
    {
        public float MoveSpeed;

        public float LifetimeSeconds;

        public int Damage;
    }
}