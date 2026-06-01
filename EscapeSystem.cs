using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class EscapeSystem : MonoBehaviour
{
    [Header("Win Condition")]
    public int requiredItemCount = 3;

    [Header("References")]
    public GameObject winUI;

    [Header("Settings")]
    public float winDelay = 3f;

    private bool _won;

    // ════════════════════════════════════════════════════════
    void Start()
    {
        if (winUI) winUI.SetActive(false);
    }

    // ════════════════════════════════════════════════════════
    void OnTriggerEnter(Collider other)
    {
        if (_won || !other.CompareTag("Player")) return;

        InventorySystem inv =
            other.GetComponent<InventorySystem>();

        // Check player has enough items
        if (requiredItemCount > 0 && inv != null
            && inv.ItemCount < requiredItemCount)
        {
            Debug.Log($"Need {requiredItemCount} items! " +
                      $"Have: {inv.ItemCount}");
            return;
        }

        TriggerWin();
    }

    // ════════════════════════════════════════════════════════
    void TriggerWin()
    {
        _won = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (winUI) winUI.SetActive(true);
        Time.timeScale = 0.5f;
        StartCoroutine(LoadMenuAfterDelay());
    }

    // ════════════════════════════════════════════════════════
    IEnumerator LoadMenuAfterDelay()
    {
        yield return new WaitForSecondsRealtime(winDelay);
        Time.timeScale = 1f;
        // Return to main menu after winning
        SceneManager.LoadScene("MainMenu");
    }
}