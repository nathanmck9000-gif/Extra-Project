using ArcadeShooter.Assets._Scripts.Players;
using DependencyInjection;
using UnityEngine;
using UnityEngine.UI;

namespace ArcadeShooter.Assets._Scripts.Core.UI
{
    public class PlayerHealthBar : MonoBehaviour
    {
        [SerializeField]
        private Slider _slider;

        [field: SerializeField]
        public GameObject Visual { get; private set; }

        [Inject]
        private Player _player;


        public void Initialize()
        {
            _slider.maxValue = _player.PlayerStats.MaxHP;
            _slider.value = _player.PlayerStats.MaxHP;

            _player.OnPlayerTookDamage += UpdatePlayerHealthBarValue;
            _player.OnPlayerReset += UpdatePlayerHealthBarValue;
        }


        private void UpdatePlayerHealthBarValue()
        {
            _slider.value = _player.HP;
        }


        private void OnDestroy()
        {
            if (_player != null)
            {
                _player.OnPlayerTookDamage -= UpdatePlayerHealthBarValue;
            }
        }
    }
}
