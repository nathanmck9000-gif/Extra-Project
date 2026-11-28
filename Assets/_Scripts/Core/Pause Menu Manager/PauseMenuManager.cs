using UnityEngine;
using UnityEngine.EventSystems;
using DependencyInjection;

public class PauseMenuManager : MonoBehaviour
{
    public static bool IsPaused { get; private set; } = false;

    [SerializeField]
    private Canvas _pauseScreenCanvas;

    [Inject]
    private EventSystem _eventSystem;


    public void Initialize()
    {
        InputManager.Instance.OnPausePressed += OnPausePressed;

        _pauseScreenCanvas.gameObject.SetActive(false);
    }


    private void OnPausePressed()
    {
        TogglePausedState();
    }


    public void TogglePausedState()
    {
        IsPaused = !IsPaused;
        Time.timeScale = IsPaused ? 0f : 1f;

        _pauseScreenCanvas.gameObject.SetActive(IsPaused);
    }


    public void OpenOptionsMenu()
    {
        // Logic to open the options menu
    }


    public void QuitGame()
    {
        Application.Quit();
    }
}
