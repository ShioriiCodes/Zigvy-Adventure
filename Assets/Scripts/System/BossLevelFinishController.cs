using UnityEngine;

/// <summary>
/// When the boss dies: shows a simple "Game Finished" style message, waits a moment,
/// then returns to the Flutter app with a JSON result via AndroidReturnToFlutter.
/// Attach this to the boss GameObject (the one with EnemyHealth2D).
/// </summary>
public class BossLevelFinishController : MonoBehaviour
{
    [Header("Boss")]
    [Tooltip("Boss health component. Leave empty to find EnemyHealth2D on this object.")]
    public EnemyHealth2D bossHealth;

    [Header("Return to Flutter")]
    [Tooltip("Level index to include in the JSON (e.g. 3 for Stage 3 boss).")]
    public int levelIndex = 3;
    [Tooltip("Seconds to show the 'Game Finished' message before returning.")]
    public float delayBeforeReturn = 2f;

    [Header("Optional: custom overlay UI")]
    [Tooltip("Optional. If set, this GameObject (e.g. a Canvas panel with text) is shown when the boss dies.")]
    public GameObject gameFinishedOverlay;

    private bool _done;

    private void Awake()
    {
        if (bossHealth == null)
            bossHealth = GetComponent<EnemyHealth2D>();
    }

    private void OnEnable()
    {
        if (bossHealth != null)
            bossHealth.OnDeath += OnBossDeath;
    }

    private void OnDisable()
    {
        if (bossHealth != null)
            bossHealth.OnDeath -= OnBossDeath;
    }

    private void OnBossDeath()
    {
        if (_done) return;
        _done = true;

        // Show overlay if provided, or create a very simple default message.
        if (gameFinishedOverlay != null)
        {
            gameFinishedOverlay.SetActive(true);
        }
        else
        {
            CreateDefaultOverlay();
        }

        // Schedule return to Flutter.
        Invoke(nameof(ReturnToFlutter), delayBeforeReturn);
    }

    private void ReturnToFlutter()
    {
        string json = $"{{\\\"level\\\":{levelIndex},\\\"status\\\":\\\"win\\\",\\\"reason\\\":\\\"boss\\\"}}";
        AndroidReturnToFlutter.FinishAndReturn(json);
    }

    private void CreateDefaultOverlay()
    {
        // Very simple full-screen message, similar to RestartOverlay but for "Game Finished".
        GameObject root = new GameObject("BossFinishedOverlay_Canvas");
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9998;
        var scaler = root.AddComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        root.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        GameObject panel = new GameObject("Panel");
        panel.transform.SetParent(root.transform, false);
        var panelRect = panel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        var panelImage = panel.AddComponent<UnityEngine.UI.Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.7f);

        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(panel.transform, false);
        var titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.6f);
        titleRect.anchorMax = new Vector2(0.5f, 0.6f);
        titleRect.anchoredPosition = Vector2.zero;
        titleRect.sizeDelta = new Vector2(900f, 120f);
        var titleText = titleObj.AddComponent<UnityEngine.UI.Text>();
        titleText.text = "Game Finished";
        titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        titleText.fontSize = 72;
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.color = Color.white;

        GameObject subObj = new GameObject("Subtitle");
        subObj.transform.SetParent(panel.transform, false);
        var subRect = subObj.AddComponent<RectTransform>();
        subRect.anchorMin = new Vector2(0.5f, 0.45f);
        subRect.anchorMax = new Vector2(0.5f, 0.45f);
        subRect.anchoredPosition = Vector2.zero;
        subRect.sizeDelta = new Vector2(700f, 60f);
        var subText = subObj.AddComponent<UnityEngine.UI.Text>();
        subText.text = "Returning to level select...";
        subText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        subText.fontSize = 36;
        subText.alignment = TextAnchor.MiddleCenter;
        subText.color = new Color(1f, 1f, 1f, 0.9f);
    }
}

