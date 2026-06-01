using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class LoadingScreen : MonoBehaviour
{
    [Header("UI References")]
    public Slider progressBar;
    public TextMeshProUGUI loadingText;
    public TextMeshProUGUI tipsText;

    [Header("Settings")]
    public int gameSceneIndex = 2;

    private string[] _tips = new string[]
    {
        "Tip: Drop items to distract enemies",
        "Tip: Crouch to make less noise",
        "Tip: Darker backpack = safer",
        "Tip: Enemies detect brighter light easier",
        "Tip: Sprint only when necessary",
        "Tip: Throw items to lure enemies away",
        "Tip: Find 3 items then reach the exit",
    };

    // ════════════════════════════════════════════════════════
    void Start()
    {
        if (tipsText != null)
            tipsText.text = _tips[Random.Range(0, _tips.Length)];

        StartCoroutine(LoadGameAsync());
    }

    // ════════════════════════════════════════════════════════
    IEnumerator LoadGameAsync()
    {
        yield return new WaitForSeconds(6f);

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(gameSceneIndex);
        operation.allowSceneActivation = false;

        float displayProgress = 0f;
        float dotTimer = 0f;
        int dotCount = 0;

        while (!operation.isDone)
        {
            float targetProgress =
                Mathf.Clamp01(operation.progress / 0.9f);

            displayProgress = Mathf.MoveTowards(
                displayProgress,
                targetProgress,
                Time.deltaTime * 0.8f
            );

            if (progressBar != null)
                progressBar.value = displayProgress;

            // Animate loading dots
            dotTimer += Time.deltaTime;
            if (dotTimer >= 0.4f)
            {
                dotTimer = 0f;
                dotCount = (dotCount + 1) % 4;
                if (loadingText != null)
                    loadingText.text =
                        "LOADING" + new string('.', dotCount);
            }

            // Rotate tips every 3 seconds
            if (Time.frameCount % 180 == 0 && tipsText != null)
                tipsText.text =
                    _tips[Random.Range(0, _tips.Length)];

            // Scene fully loaded
            if (operation.progress >= 0.9f)
            {
                displayProgress = 1f;
                if (progressBar != null)
                    progressBar.value = 1f;
                if (loadingText != null)
                    loadingText.text = "READY!";

                yield return new WaitForSeconds(0.8f);
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}