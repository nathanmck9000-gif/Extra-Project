using ArcadeShooter.Contracts.Audio;
using UnityEngine;

namespace ArcadeShooter.Audio
{
    public class SoundFXManager : MonoBehaviour, ISoundEffectPlayer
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


        public void PlaySoundFXClip(AudioClip audioClip, Vector3 position, float volume = 1f)
        {
            if (audioClip == null)
                return;

            // Spawn in SoundFXPrefab
            AudioSource audioSource = Instantiate(_soundFXPrefab, position, Quaternion.identity);

            // Assign the AudioClip to the AudioSource
            audioSource.clip = audioClip;

            // Assign the volume to the AudioSource
            audioSource.volume = volume;

            // Play the AudioSource Sound
            audioSource.Play();

            // Destroy the GameObject after the clip has finished playing
            Destroy(audioSource.gameObject, audioClip.length);
        }


        public void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}
