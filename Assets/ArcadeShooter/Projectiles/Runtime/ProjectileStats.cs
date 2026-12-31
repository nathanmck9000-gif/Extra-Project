using UnityEngine;

namespace ArcadeShooter.Projectiles
{
    [CreateAssetMenu(fileName = "ProjectileStats", menuName = "ScriptableObjects/ProjectileStats")]
    public class ProjectileStats : ScriptableObject
    {
        public float MoveSpeed;

        public float LifetimeSeconds;

        public int Damage;

        public float KnockBackForce;
    }
}