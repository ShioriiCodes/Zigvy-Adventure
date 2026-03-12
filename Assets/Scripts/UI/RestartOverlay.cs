using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Simple "You Died - Restarting..." overlay shown when the player dies.
/// Creates a minimal Canvas at runtime if you don't have one assigned (no prefab needed).
/// Assign your own GameObject (e.g. a Canvas) to override the default look.
/// </summary>
public class RestartOverlay : MonoBehaviour
{
    [Header("Optional: your own UI")]
    [Tooltip("If set, this will be shown when the overlay is shown. If not set, a simple default overlay is created at runtime.")]
    public GameObject customOverlay;

    [Header("Default overlay text (used when customOverlay is null)")]
    public string titleText = "You Died";
    public string subtitleText = "Restarting...";

    private GameObject runtimeOverlay;

    /// <summary>Show the overlay (e.g. when player dies). Creates default UI if no custom overlay assigned.</summary>
    public void Show()
    {
        if (customOverlay != null)
        {
            customOverlay.SetActive(true);
            return;
        }

        if (runtimeOverlay != null)
        {
            runtimeOverlay.SetActive(true);
            return;
        }

        CreateDefaultOverlay();
    }

    /// <summary>Hide the overlay (e.g. when respawning without reload).</summary>
    public void Hide()
    {
        if (customOverlay != null)
        {
            customOverlay.SetActive(false);
            return;
        }
        if (runtimeOverlay != null)
            runtimeOverlay.SetActive(false);
    }

    private void CreateDefaultOverlay()
    {
        GameObject root = new GameObject("RestartOverlay_Canvas");
        root.transform.SetParent(transform);

        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999;
        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        root.AddComponent<GraphicRaycaster>();

        GameObject panel = new GameObject("Panel");
        panel.transform.SetParent(root.transform, false);
        RectTransform panelRect = panel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;
        Image panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.75f);

        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(panel.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.6f);
        titleRect.anchorMax = new Vector2(0.5f, 0.6f);
        titleRect.anchoredPosition = Vector2.zero;
        titleRect.sizeDelta = new Vector2(800f, 120f);
        Text titleTextComp = titleObj.AddComponent<Text>();
        titleTextComp.text = titleText;
        titleTextComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        titleTextComp.fontSize = 72;
        titleTextComp.alignment = TextAnchor.MiddleCenter;
        titleTextComp.color = Color.white;

        GameObject subObj = new GameObject("Subtitle");
        subObj.transform.SetParent(panel.transform, false);
        RectTransform subRect = subObj.AddComponent<RectTransform>();
        subRect.anchorMin = new Vector2(0.5f, 0.45f);
        subRect.anchorMax = new Vector2(0.5f, 0.45f);
        subRect.anchoredPosition = Vector2.zero;
        subRect.sizeDelta = new Vector2(600f, 60f);
        Text subTextComp = subObj.AddComponent<Text>();
        subTextComp.text = subtitleText;
        subTextComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        subTextComp.fontSize = 36;
        subTextComp.alignment = TextAnchor.MiddleCenter;
        subTextComp.color = new Color(1f, 1f, 1f, 0.9f);

        runtimeOverlay = root;
        runtimeOverlay.SetActive(true);
    }
}
