using UnityEngine;
using UnityEngine.Audio;

namespace ArcadeShooter.Assets._Scripts.Core.Menus
{
    public class AudioSettingsMenu : Menu
    {
        [SerializeField]
        private GameObject _visual;

        protected override GameObject Visual => _visual;


        [SerializeField]
        private AudioMixer _audioMixer;


        public void SetMasterVolume(float level)
        {
            SetMixerVolume("masterVolume", level);
        }


        public void SetSoundFXVolume(float level)
        {
            SetMixerVolume("soundFXVolume", level);
        }


        public void SetMusicVolume(float level)
        {
            SetMixerVolume("musicVolume", level);
        }


        public void GoBack()
        {
            MenuManager.GoBack();
        }


        private void SetMixerVolume(string mixerName, float level)
        {
            _audioMixer.SetFloat(mixerName, Mathf.Log10(level) * 20f);
        }
    }
}
