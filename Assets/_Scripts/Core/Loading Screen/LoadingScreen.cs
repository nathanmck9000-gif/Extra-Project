using UnityEngine;
using UnityEngine.UI;

namespace ArcadeShooter.Assets._Scripts.Core.LoadingScreen
{
    public class LoadingScreen : MonoBehaviour
    {
        [SerializeField]
        private Canvas _canvas;

        [SerializeField]
        private Slider _loadingBarSlider;


        public void Show()
        {
            _canvas.gameObject.SetActive(true);
        }


        public void SetLoadingBarPercent(float percent)
        {
            _loadingBarSlider.value = percent;
        }


        public void Hide()
        {
            _canvas.gameObject.SetActive(false);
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