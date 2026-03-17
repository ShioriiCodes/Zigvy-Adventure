using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// Shows player lives as hearts in the top-left corner. Syncs with PlayerHealth2D:
/// when the player is hit, one heart disappears. Use your own 5 UI hearts or let the script create placeholders.
/// </summary>
public class PlayerHeartsUI : MonoBehaviour
{
    [Header("Player")]
    public PlayerHealth2D playerHealth;

    [Header("Your 5 Hearts (pick one way)")]
    [Tooltip("Drag the parent that has ONLY your 5 heart objects as direct children. First 5 children = hearts shown/hidden by HP. Do NOT put the jump button or other UI inside this container, or they will disappear when HP drops.")]
    public GameObject heartsContainer;
    [Tooltip("Or assign each heart individually. Ignored if Hearts Container is set.")]
    public GameObject[] heartObjects = new GameObject[5];

    [Header("Size (when using Hearts Container)")]
    [Range(0.25f, 3f)]
    public float containerScale = 1f;

    [Header("Debug")]
    [Tooltip("Log to Console how many hearts were found (helps if hearts don't show).")]
    public bool logSetup;

    [Header("Hearts (only when no container or list assigned)")]
    public Sprite heartSprite;
    public float heartSize = 80f;
    public float spacing = 12f;
    public Color heartFullColor = new Color(1f, 0.3f, 0.3f, 1f);
    public Color heartEmptyColor = new Color(0.4f, 0.4f, 0.4f, 0.5f);
    public Vector2 offset = new Vector2(120f, -80f);

    private GameObject container;
    private GameObject[] heartDisplayTargets;
    private int lastDisplayedHP = -1;
    private Canvas rootCanvas;

    private void Awake()
    {
        if (playerHealth == null) playerHealth = FindFirstObjectByType<PlayerHealth2D>();
        if (playerHealth == null)
        {
            Debug.LogWarning($"{nameof(PlayerHeartsUI)}: No PlayerHealth2D found. Hearts will not update.", this);
            return;
        }
        SetupHearts();
    }

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.OnHPChanged += OnPlayerHPChanged;
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnHPChanged -= OnPlayerHPChanged;
    }

    private void OnPlayerHPChanged(float newHP)
    {
        if (heartDisplayTargets == null) return;
        int visible = Mathf.Max(0, Mathf.RoundToInt(newHP));
        lastDisplayedHP = visible;
        SetHeartsVisible(visible);
    }

    private void Start()
    {
        if (heartDisplayTargets == null) return;
        int maxHP = heartDisplayTargets.Length;
        SetHeartsVisible(maxHP);
        EnsureHeartsContainerActive();
        if (logSetup)
            Debug.Log($"{nameof(PlayerHeartsUI)}: Start refresh - {maxHP} hearts, ensuring active.", this);
    }

    private void SetupHearts()
    {
        if (UseExistingHearts())
            return;
        EnsureCanvas();
        BuildHearts();
    }

    private bool UseExistingHearts()
    {
        int maxHP = playerHealth != null ? Mathf.Max(1, Mathf.RoundToInt(playerHealth.maxHP)) : 5;
        var list = new List<GameObject>();

        if (heartsContainer != null)
        {
            heartsContainer.SetActive(true);
            SetActiveUpToCanvas(heartsContainer.transform);
            Transform t = heartsContainer.transform;

            if (t.childCount >= maxHP)
            {
                for (int i = 0; i < maxHP; i++)
                    list.Add(t.GetChild(i).gameObject);
                if (t.childCount > maxHP && logSetup)
                    Debug.LogWarning($"{nameof(PlayerHeartsUI)}: Hearts Container has {t.childCount} children but only first {maxHP} are used as hearts. Extra children (e.g. Jump button) will be HIDDEN when HP drops. Move the jump button and other UI outside this container.", this);
            }
            else
            {
                Image[] images = heartsContainer.GetComponentsInChildren<Image>(true);
                for (int i = 0; i < images.Length && list.Count < maxHP; i++)
                    list.Add(images[i].gameObject);
            }

            if (list.Count > 0)
            {
                heartDisplayTargets = list.ToArray();
                MoveUnderCanvasIfNeeded(heartsContainer);
                EnsureHeartsContainerVisible(heartsContainer);
                RectTransform rt = heartsContainer.GetComponent<RectTransform>();
                if (rt != null)
                    rt.localScale = Vector3.one * Mathf.Clamp(containerScale, 0.25f, 3f);
                SetHeartsVisible(heartDisplayTargets.Length);
                if (logSetup)
                    Debug.Log($"{nameof(PlayerHeartsUI)}: Using Hearts Container - {heartDisplayTargets.Length} hearts.", this);
                return true;
            }
        }

        for (int i = 0; i < heartObjects.Length && list.Count < maxHP; i++)
        {
            if (heartObjects[i] == null) continue;
            list.Add(heartObjects[i]);
        }
        if (list.Count == 0)
        {
            if (logSetup)
                Debug.LogWarning($"{nameof(PlayerHeartsUI)}: No hearts found. Assign Hearts Container (parent of 5 heart objects) or fill Heart Objects array.", this);
            return false;
        }
        heartDisplayTargets = list.ToArray();
        SetHeartsVisible(heartDisplayTargets.Length);
        if (logSetup)
            Debug.Log($"{nameof(PlayerHeartsUI)}: Using heart objects list - {heartDisplayTargets.Length} hearts.", this);
        return true;
    }

    private void SetActiveUpToCanvas(Transform from)
    {
        Transform current = from;
        while (current != null)
        {
            current.gameObject.SetActive(true);
            if (current.GetComponent<Canvas>() != null) break;
            current = current.parent;
        }
    }

    private void EnsureHeartsContainerActive()
    {
        if (heartsContainer != null)
        {
            heartsContainer.SetActive(true);
            SetActiveUpToCanvas(heartsContainer.transform);
        }
    }

    /// <summary>If the hearts container is not under a Canvas, move it under the first Canvas so UI can render.</summary>
    private void MoveUnderCanvasIfNeeded(GameObject heartsContainerObj)
    {
        if (heartsContainerObj == null) return;
        if (heartsContainerObj.GetComponentInParent<Canvas>() != null) return;

        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            if (logSetup)
                Debug.LogWarning($"{nameof(PlayerHeartsUI)}: No Canvas in scene - hearts will not show. Add a Canvas (GameObject -> UI -> Canvas).", this);
            return;
        }
        heartsContainerObj.transform.SetParent(canvas.transform, true);
        if (logSetup)
            Debug.Log($"{nameof(PlayerHeartsUI)}: HeartObject was not under a Canvas - moved under '{canvas.name}' so hearts can show.", this);
    }

    /// <summary>Ensure the hearts container has a visible RectTransform (top-left, non-zero size) so hearts show on screen.</summary>
    private void EnsureHeartsContainerVisible(GameObject heartsContainerObj)
    {
        if (heartsContainerObj == null) return;
        RectTransform rt = heartsContainerObj.GetComponent<RectTransform>();
        if (rt == null)
        {
            WrapContainerUnderCanvas(heartsContainerObj);
            return;
        }
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = offset;
        if (rt.sizeDelta.x < 10f || rt.sizeDelta.y < 10f)
            rt.sizeDelta = new Vector2(400f, 100f);
    }

    /// <summary>If container has no RectTransform, create a UI wrapper under Canvas and move the 5 hearts into it so they render.</summary>
    private void WrapContainerUnderCanvas(GameObject heartsContainerObj)
    {
        Canvas canvas = heartsContainerObj.GetComponentInParent<Canvas>();
        if (canvas == null) return;

        GameObject wrapper = new GameObject(heartsContainerObj.name + "_HeartsWrapper");
        wrapper.transform.SetParent(canvas.transform, false);
        Image img = wrapper.AddComponent<Image>();
        img.color = new Color(0, 0, 0, 0);
        img.raycastTarget = false;
        RectTransform wrapperRT = wrapper.transform as RectTransform;
        if (wrapperRT != null)
        {
            wrapperRT.anchorMin = new Vector2(0f, 1f);
            wrapperRT.anchorMax = new Vector2(0f, 1f);
            wrapperRT.pivot = new Vector2(0f, 1f);
            wrapperRT.anchoredPosition = offset;
            wrapperRT.sizeDelta = new Vector2(400f, 100f);
        }
        while (heartsContainerObj.transform.childCount > 0)
        {
            Transform child = heartsContainerObj.transform.GetChild(0);
            child.SetParent(wrapper.transform, true);
        }
        heartsContainerObj.transform.SetParent(canvas.transform, true);
        heartsContainerObj.SetActive(false);
        if (logSetup)
            Debug.Log($"{nameof(PlayerHeartsUI)}: HeartObject had no RectTransform - created wrapper so hearts show in top-left.", this);
    }

    private void SetHeartsVisible(int visibleCount)
    {
        if (heartDisplayTargets == null) return;
        for (int i = 0; i < heartDisplayTargets.Length; i++)
        {
            if (heartDisplayTargets[i] != null)
                heartDisplayTargets[i].SetActive(i < visibleCount);
        }
        lastDisplayedHP = visibleCount;
    }

    private void EnsureCanvas()
    {
        rootCanvas = GetComponentInParent<Canvas>();
        if (rootCanvas != null) return;

        gameObject.SetActive(true);
        GameObject canvasObj = new GameObject("HeartsCanvas");
        canvasObj.transform.SetParent(transform);
        canvasObj.SetActive(true);
        rootCanvas = canvasObj.AddComponent<Canvas>();
        rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        rootCanvas.sortingOrder = 100;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObj.AddComponent<GraphicRaycaster>();
    }

    private void BuildHearts()
    {
        if (playerHealth == null) return;

        int maxHP = Mathf.Max(1, Mathf.RoundToInt(playerHealth.maxHP));
        if (container != null) Destroy(container);

        Transform parent = rootCanvas != null ? rootCanvas.transform : transform;
        container = new GameObject("HeartsContainer");
        container.transform.SetParent(parent, false);
        container.SetActive(true);

        RectTransform containerRect = container.AddComponent<RectTransform>();
        containerRect.anchorMin = new Vector2(0f, 1f);
        containerRect.anchorMax = new Vector2(0f, 1f);
        containerRect.pivot = new Vector2(0f, 1f);
        containerRect.anchoredPosition = offset;
        containerRect.sizeDelta = new Vector2(maxHP * (heartSize + spacing) - spacing, heartSize);

        HorizontalLayoutGroup layout = container.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = spacing;
        layout.childAlignment = TextAnchor.MiddleLeft;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        heartDisplayTargets = new GameObject[maxHP];
        Sprite sprite = heartSprite != null ? heartSprite : CreatePlaceholderSprite();

        for (int i = 0; i < maxHP; i++)
        {
            GameObject heartObj = new GameObject($"Heart_{i}");
            heartObj.transform.SetParent(container.transform, false);
            RectTransform rect = heartObj.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(heartSize, heartSize);
            Image img = heartObj.AddComponent<Image>();
            img.sprite = sprite;
            img.color = heartFullColor;
            img.raycastTarget = false;
            heartDisplayTargets[i] = heartObj;
        }

        SetHeartsVisible(maxHP);
    }

    private static Sprite placeholderSprite;

    private static Sprite CreatePlaceholderSprite()
    {
        if (placeholderSprite != null) return placeholderSprite;
        Texture2D tex = new Texture2D(64, 64);
        Color clear = new Color(0, 0, 0, 0);
        Color white = Color.white;
        float cx = 32f, cy = 32f, r = 30f;
        for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
            {
                float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                tex.SetPixel(x, y, d <= r ? white : clear);
            }
        tex.Apply();
        tex.filterMode = FilterMode.Bilinear;
        placeholderSprite = Sprite.Create(tex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
        return placeholderSprite;
    }

    private void Update()
    {
        if (playerHealth == null || heartDisplayTargets == null) return;

        int currentHP = Mathf.Max(0, Mathf.RoundToInt(playerHealth.CurrentHP));
        if (lastDisplayedHP == -1 && currentHP <= 0)
            currentHP = Mathf.RoundToInt(playerHealth.maxHP);
        lastDisplayedHP = currentHP;
        SetHeartsVisible(currentHP);
    }
}
