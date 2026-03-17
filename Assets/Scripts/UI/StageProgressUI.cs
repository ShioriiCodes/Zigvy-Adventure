using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows 3 Zigvy icons for Stage 1–3 using Locked / Completed / Current states.
/// Call UpdateStage(1–3) when the current stage changes.
/// </summary>
public class StageProgressUI : MonoBehaviour
{
    [Header("Stage Icons (left to right = 1, 2, 3)")]
    public Image stage1Icon;
    public Image stage2Icon;
    public Image stage3Icon;

    [Header("Colors")]
    public Color lockedColor = new Color(0.3f, 0.3f, 0.3f, 0.6f);
    public Color completedColor = Color.white;
    public Color currentColor = new Color(1f, 0.9f, 0.4f, 1f);

    [Header("Scales")]
    public float lockedScale = 0.8f;
    public float completedScale = 0.9f;
    public float currentScale = 1.2f;

    [Header("Current stage pulse (optional)")]
    public bool enablePulse = true;
    [Tooltip("How strong the pulse is (0.05–0.2 is usually enough).")]
    public float pulseAmplitude = 0.08f;
    [Tooltip("How fast the pulse animates.")]
    public float pulseSpeed = 4f;

    // 1-based stage index: 1,2,3. 0 = none.
    private int _currentStageIndex;

    private Image[] _icons;

    private void Awake()
    {
        _icons = new[] { stage1Icon, stage2Icon, stage3Icon };
        ApplyStaticState(); // start in default state (all locked)
    }

    private void Update()
    {
        if (!enablePulse) return;
        if (_currentStageIndex < 1 || _currentStageIndex > 3) return;

        int idx = _currentStageIndex - 1;
        Image icon = _icons[idx];
        if (icon == null) return;

        float baseScale = currentScale;
        float t = Mathf.Sin(Time.time * pulseSpeed);
        float scale = baseScale * (1f + pulseAmplitude * t);

        icon.rectTransform.localScale = new Vector3(scale, scale, 1f);
    }

    /// <summary>
    /// Update all three icons based on the current stage (1–3).
    /// Stage 1 current:  (Current, Locked, Locked)
    /// Stage 2 current:  (Completed, Current, Locked)
    /// Stage 3 current:  (Completed, Completed, Current)
    /// </summary>
    public void UpdateStage(int stageIndex)
    {
        _currentStageIndex = Mathf.Clamp(stageIndex, 1, 3);
        ApplyStaticState();
    }

    private void ApplyStaticState()
    {
        // Reset all to locked first.
        SetIconState(stage1Icon, IconState.Locked);
        SetIconState(stage2Icon, IconState.Locked);
        SetIconState(stage3Icon, IconState.Locked);

        switch (_currentStageIndex)
        {
            case 1:
                SetIconState(stage1Icon, IconState.Current);
                break;

            case 2:
                SetIconState(stage1Icon, IconState.Completed);
                SetIconState(stage2Icon, IconState.Current);
                break;

            case 3:
                SetIconState(stage1Icon, IconState.Completed);
                SetIconState(stage2Icon, IconState.Completed);
                SetIconState(stage3Icon, IconState.Current);
                break;
        }
    }

    private enum IconState { Locked, Completed, Current }

    private void SetIconState(Image icon, IconState state)
    {
        if (icon == null) return;
        RectTransform rt = icon.rectTransform;

        switch (state)
        {
            case IconState.Locked:
                icon.color = lockedColor;
                rt.localScale = new Vector3(lockedScale, lockedScale, 1f);
                break;

            case IconState.Completed:
                icon.color = completedColor;
                rt.localScale = new Vector3(completedScale, completedScale, 1f);
                break;

            case IconState.Current:
                icon.color = currentColor;
                rt.localScale = new Vector3(currentScale, currentScale, 1f);
                break;
        }
    }
}

