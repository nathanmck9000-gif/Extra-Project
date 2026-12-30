using ArcadeShooter.Contracts.Player;
using ArcadeShooter.Infrastructure.DependencyInjection;
using UnityEngine;
using UnityEngine.UI;

namespace ArcadeShooter.UI.HUD
{
    public class PlayerHealthBar : MonoBehaviour
    {
        [SerializeField]
        private Slider _slider;

        [field: SerializeField]
        public GameObject Visual { get; private set; }

        [Inject]
        private IPlayerHealth _playerHealth;


        public void Initialize()
        {
            _playerHealth.OnPlayerHealthChanged += UpdatePlayerHealthBar;
            _slider.wholeNumbers = true;
            _slider.minValue = 0;

            UpdatePlayerHealthBar(_playerHealth.CurrentHealth, _playerHealth.MaxHealth);
        }


        private void UpdatePlayerHealthBar(int playerCurrentHealth, int playerMaxHealth)
        {
            _slider.maxValue = playerMaxHealth;
            _slider.value = playerCurrentHealth;
        }


        private void OnDestroy()
        {
            if (_playerHealth != null)
            {
                _playerHealth.OnPlayerHealthChanged -= UpdatePlayerHealthBar;
            }
        }
    }
}
