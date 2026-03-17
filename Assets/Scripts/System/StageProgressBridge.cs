using UnityEngine;

/// <summary>
/// Simple bridge between StageManager (0-based stageIndex) and StageProgressUI (1-based).
/// Attach this to the same GameObject as StageManager, then call OnStageStarted(stageIndex)
/// whenever a new stage begins (0 = Stage 1, 1 = Stage 2, 2 = Stage 3).
/// </summary>
public class StageProgressBridge : MonoBehaviour
{
    [Header("References")]
    public StageManager stageManager;
    public StageProgressUI stageProgressUI;

    /// <summary>
    /// Call this when a stage starts. stageIndex is 0, 1, or 2.
    /// This will update the Zigvy icons: 1-based (1, 2, 3).
    /// </summary>
    public void OnStageStarted(int stageIndex)
    {
        if (stageProgressUI == null) return;
        int uiIndex = stageIndex + 1; // convert 0,1,2 → 1,2,3
        stageProgressUI.UpdateStage(uiIndex);
    }
}

