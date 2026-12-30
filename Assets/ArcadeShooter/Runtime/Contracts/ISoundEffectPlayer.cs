

using UnityEngine;

namespace ArcadeShooter.Contracts.Audio
{
    public interface ISoundEffectPlayer
    {
        void PlaySoundFXClip(AudioClip clip, Vector3 position, float volume = 1f);
    }
}
