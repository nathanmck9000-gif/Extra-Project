using ArcadeShooter.Assets._Scripts.Core.Menus;
using DependencyInjection;
using UnityEngine;

namespace ArcadeShooter.Assets._Scripts.Core.UI
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField]
        private PlayerHealthBar _playerHealthBar;

        [Inject]
        private MainMenu _mainMenu;


        public void Initialize()
        {
            _mainMenu.OnGameStarted += ShowPlayerHealthBar;

            Injector.Instance.Inject(_playerHealthBar);
            _playerHealthBar.Initialize();

            HidePlayerHealthBar();
        }


        public void ShowPlayerHealthBar()
        {
            _playerHealthBar.gameObject.SetActive(true);
        }


        public void HidePlayerHealthBar()
        {
            _playerHealthBar.gameObject.SetActive(false);
        }


        private void OnDestroy()
        {
            if (_mainMenu != null)
            {
                _mainMenu.OnGameStarted -= ShowPlayerHealthBar;
            }
        }
    }
}
