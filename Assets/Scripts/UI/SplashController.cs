using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// Shows splash screen for a minimum time, then loads the main menu.
/// Optional: assign a CanvasGroup for fade-out before loading.
/// </summary>
public class SplashController : MonoBehaviour
{
    [Header("Timing")]
    [Tooltip("Minimum seconds to show splash before loading next scene.")]
    public float minSplashTime = 2f;

    [Header("Next scene")]
    [Tooltip("Scene name to load after splash (e.g. Scene_MainMenu).")]
    public string nextSceneName = "Scene_MainMenu";

    [Header("Optional fade")]
    [Tooltip("If set, fades out this CanvasGroup before loading next scene.")]
    public CanvasGroup canvasGroup;

    private void Start()
    {
        StartCoroutine(WaitThenLoad());
    }

    private IEnumerator WaitThenLoad()
    {
        yield return new WaitForSeconds(minSplashTime);

        if (canvasGroup != null)
        {
            float duration = 0.5f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = Mathf.Clamp01(1f - elapsed / duration);
                yield return null;
            }
            canvasGroup.alpha = 0f;
        }

        if (!string.IsNullOrEmpty(nextSceneName))
            SceneManager.LoadScene(nextSceneName);
        else
            Debug.LogWarning("SplashController: nextSceneName is empty. Assign it in the Inspector.");
    }
}
