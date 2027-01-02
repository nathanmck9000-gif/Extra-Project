using UnityEngine;

namespace ArcadeShooter.Audio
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


        public void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}
