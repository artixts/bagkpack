using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameOverSystem : MonoBehaviour
{
    [Header("References")]
    public GameObject gameOverUI;

    [Header("Settings")]
    public float catchDistance = 1.2f;
    public float restartDelay = 3f;

    private EnemyDetection[] _enemies;
    private Transform _playerTransform;
    private bool _gameOver;

    // ════════════════════════════════════════════════════════
    void Start()
    {
        _enemies = FindObjectsOfType<EnemyDetection>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p) _playerTransform = p.transform;
        if (gameOverUI) gameOverUI.SetActive(false);
    }

    // ════════════════════════════════════════════════════════
    void Update()
    {
        if (_gameOver || _playerTransform == null) return;

        foreach (var e in _enemies)
        {
            if (!e.IsChasing) continue;
            float dist = Vector3.Distance(
                e.transform.position,
                _playerTransform.position);

            if (dist <= catchDistance)
            {
                TriggerGameOver();
                return;
            }
        }
    }

    // ════════════════════════════════════════════════════════
    void TriggerGameOver()
    {
        _gameOver = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (gameOverUI) gameOverUI.SetActive(true);
        Time.timeScale = 0.3f;
        StartCoroutine(RestartAfterDelay());
    }

    // ════════════════════════════════════════════════════════
    IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSecondsRealtime(restartDelay);
        Time.timeScale = 1f;
        // Auto return to main menu after delay
        SceneManager.LoadScene("MainMenu");
    }

    // ════════════════════════════════════════════════════════
    // Retry button — goes through loading screen
    public void RestartNow()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LoadingScreen");
    }

    // ════════════════════════════════════════════════════════
    // Quit to menu button
    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}