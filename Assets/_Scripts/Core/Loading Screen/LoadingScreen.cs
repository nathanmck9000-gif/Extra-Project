using UnityEngine;
using UnityEngine.UI;

namespace ArcadeShooter.Assets._Scripts.Core.LoadingScreen
{
    public class LoadingScreen : MonoBehaviour
    {
        [SerializeField] private Slider _loadingBarSlider;


        public void Show()
        {
            gameObject.SetActive(true);
        }


        public void SetLoadingBarPercent(float percent)
        {
            _loadingBarSlider.value = percent;
        }


        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public void DestroyInstance()
        {
            Destroy(gameObject);
        }


        public void Destroy()
        {
            DestroyInstance();
        }
    }
}