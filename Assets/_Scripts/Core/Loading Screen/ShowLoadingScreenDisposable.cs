using System;

namespace ArcadeShooter.Assets._Scripts.Core.LoadingScreen
{
    public class ShowLoadingScreenDisposable : IDisposable
    {
        private readonly LoadingScreen _loadingScreen;


        public ShowLoadingScreenDisposable(LoadingScreen loadingScreen)
        {
            _loadingScreen = loadingScreen;
            _loadingScreen.Show();
        }


        public void SetLoadingBarPercent(float percent)
        {
            _loadingScreen.SetLoadingBarPercent(percent);
        }


        public void Dispose()
        {
            if (_loadingScreen != null)
                _loadingScreen.DestroyInstance();
        }
    }
}