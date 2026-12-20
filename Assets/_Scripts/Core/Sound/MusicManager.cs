using UnityEngine;

namespace ArcadeShooter.Assets._Scripts.Core.Sounds
{
    public class MusicManager : MonoBehaviour
    {
        public static MusicManager Instance;


        public void Initialize()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("Multiple MusicManagers detected.");
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }
    }
}
