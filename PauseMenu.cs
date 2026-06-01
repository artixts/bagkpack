using UnityEngine;
using UnityEngine.SceneManagement;
 
public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
 
    private PlayerInputActions _input;
    private bool _paused;
 
    void Awake()
    {
        _input = new PlayerInputActions();
        _input.Player.Enable();
        if (pausePanel) pausePanel.SetActive(false);
    }
 
    void Update()
    {
        if (_input.Player.Pause.WasPressedThisFrame()) TogglePause();
    }
 
    public void TogglePause()
    {
        _paused = !_paused;
        Time.timeScale = _paused ? 0f : 1f;
        if (pausePanel) pausePanel.SetActive(_paused);
        Cursor.lockState = _paused
            ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = _paused;
    }
 
    // Wire these to UI buttons
    public void Resume()     => TogglePause();
    public void QuitToMenu() { Time.timeScale = 1f;
                               SceneManager.LoadScene(0); }
    public void QuitGame()   => Application.Quit();
 
    void OnDestroy() => _input?.Player.Disable();
}
