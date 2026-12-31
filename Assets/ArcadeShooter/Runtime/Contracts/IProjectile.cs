using UnityEngine;


namespace ArcadeShooter.Contracts.Combat
{
    public interface IProjectile
    {
        void Launch(Vector3 position, Quaternion rotation);

        void Release();
    }
}
