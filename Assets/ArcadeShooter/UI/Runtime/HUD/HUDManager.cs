using ArcadeShooter.Infrastructure.DependencyInjection;
using UnityEngine;

namespace ArcadeShooter.UI.HUD
{
    public class HUDManager : MonoBehaviour
    {
        [SerializeField]
        private PlayerHealthBar _playerHealthBar;


        public void Initialize()
        {
            Injector.Instance.Inject(_playerHealthBar);

            _playerHealthBar.Initialize();

            HidePlayerHealthBar();
        }


        public void ShowPlayerHealthBar()
        {
            _playerHealthBar.Visual.gameObject.SetActive(true);
        }


        public void HidePlayerHealthBar()
        {
            _playerHealthBar.Visual.gameObject.SetActive(false);
        }
    }
}
