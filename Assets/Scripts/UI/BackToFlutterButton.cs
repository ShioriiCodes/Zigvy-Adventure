using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Call from a UI Button's OnClick to return to the Flutter app (closes Unity and sends result via "unity_result" Intent).
/// Use status "back" so Flutter can show the level select / main app UI.
/// Optionally creates a Back button at runtime if no button is assigned.
/// </summary>
public class BackToFlutterButton : MonoBehaviour
{
    [Header("Optional: assign your own button")]
    [Tooltip("If set, this button will call BackToApp when clicked. If not set and CreateButtonAtRuntime is true, a button is created.")]
    public Button backButton;

    [Header("Create button at runtime")]
    [Tooltip("If true and backButton is null, a 'Back' button is created in the top-left corner.")]
    public bool createButtonAtRuntime = true;
    [Tooltip("Label text on the runtime-created button.")]
    public string buttonLabel = "Back";

    [Header("Result sent to Flutter")]
    [Tooltip("Level index to include in the JSON (e.g. which level the user was on). Use 0 for generic 'back to app'.")]
    public int levelInResult = 0;
    [Tooltip("Optional: custom status string. Default is 'back' so Flutter can route to app UI.")]
    public string status = "back";
    [Tooltip("Optional: reason string. Default is 'button'.")]
    public string reason = "button";

    private GameObject _runtimeButton;

    private void Start()
    {
        if (backButton != null)
        {
            backButton.onClick.AddListener(BackToApp);
            return;
        }
        if (createButtonAtRuntime)
            CreateBackButton();
    }

    private void CreateBackButton()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("BackButton_Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;
            canvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        GameObject btnObj = new GameObject("BackToFlutter_Button");
        btnObj.transform.SetParent(canvas.transform, false);

        RectTransform rect = btnObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(24f, -24f);
        rect.sizeDelta = new Vector2(120f, 48f);

        Image img = btnObj.AddComponent<Image>();
        img.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);

        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(BackToApp);

        GameObject labelObj = new GameObject("Text");
        labelObj.transform.SetParent(btnObj.transform, false);
        RectTransform labelRect = labelObj.AddComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        Text labelText = labelObj.AddComponent<Text>();
        labelText.text = buttonLabel;
        labelText.fontSize = 22;
        labelText.alignment = TextAnchor.MiddleCenter;
        labelText.color = Color.white;
        Font defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (defaultFont != null) labelText.font = defaultFont;

        _runtimeButton = btnObj;
    }

    /// <summary>Call this from your Back button's OnClick (Inspector). Returns to Flutter app with JSON result.</summary>
    public void BackToApp()
    {
        string json = $"{{\"level\":{levelInResult},\"status\":\"{status}\",\"reason\":\"{reason}\"}}";
        AndroidReturnToFlutter.FinishAndReturn(json);
    }
}
