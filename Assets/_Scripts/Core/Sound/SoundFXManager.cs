using UnityEngine;

namespace ArcadeShooter.Assets._Scripts.Core.Sounds
{
    public class SoundFXManager : MonoBehaviour
    {
        public static SoundFXManager Instance { get; private set; }

        [SerializeField]
        private AudioSource _soundFXPrefab;


        public void Initialize()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("Multiple SoundFXManagers detected.");
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }


        public void PlaySoundFXClip(AudioClip audioClip, Transform spawnTransform, float volume = 1f)
        {
            // Spawn in SoundFXPrefab
            AudioSource audioSource = Instantiate(_soundFXPrefab, spawnTransform.position, Quaternion.identity);

            // Assign the AudioClip to the AudioSource
            audioSource.clip = audioClip;

            // Assign the volume to the AudioSource
            audioSource.volume = volume;

            // Play the AudioSource Sound
            audioSource.Play();

            // Get the length of the AudioClip
            float clipLength = audioClip.length;

            // Destroy the GameObject after the clip has finished playing
            Destroy(audioSource.gameObject, clipLength);
        }
    }
}
