using UnityEngine;

/// <summary>
/// Tracks stages and opens gates when a stage is completed.
/// Activates the portal when the final stage completes.
/// Assign gates and portal in the Inspector.
/// </summary>
public class StageManager : MonoBehaviour
{
    [Header("Stages")]
    [Tooltip("Total number of stages (e.g. 3). Final stage index = totalStages - 1.")]
    public int totalStages = 3;

    [Header("Gates")]
    [Tooltip("One gate per stage. Gate[i] blocks exit from stage i. Leave last slot empty if no gate after final stage.")]
    public GateController[] gates;

    [Header("Portal")]
    [Tooltip("Portal to activate when the final stage completes. Should start disabled.")]
    public GameObject portalToActivate;
    [Tooltip("Level index for portal JSON (e.g. 1 for Level 1).")]
    public int portalLevelIndex = 1;

    [Header("Camera bounds (stage lock)")]
    [Tooltip("One bounds per stage. Camera only shows stages 0..unlocked. Use Collider2D with Is Trigger = ON so it does not block player/enemies. Only used for camera limits.")]
    public Collider2D[] stageBoundsByIndex;

    [Header("Optional")]
    [Tooltip("Optional spawn point to move portal to when activating.")]
    public Transform portalSpawnPoint;

    private int _currentStage;
    private int _maxUnlockedStage;

    private void Start()
    {
        if (stageBoundsByIndex == null) return;
        for (int i = 0; i < stageBoundsByIndex.Length; i++)
        {
            if (stageBoundsByIndex[i] != null)
                stageBoundsByIndex[i].isTrigger = true;
        }
    }

    /// <summary>Called by StageTrigger when the player enters a stage.</summary>
    public void StartStage(int stageIndex)
    {
        if (stageIndex >= 0 && stageIndex < totalStages)
            _currentStage = stageIndex;
    }

    /// <summary>Called by StageEnemyCounter when all enemies in a stage are defeated.</summary>
    public void CompleteStage(int stageIndex)
    {
        if (stageIndex < 0 || stageIndex >= totalStages) return;

        if (gates != null && stageIndex < gates.Length && gates[stageIndex] != null)
            gates[stageIndex].Open();

        _maxUnlockedStage = Mathf.Max(_maxUnlockedStage, stageIndex + 1);

        bool isFinalStage = (stageIndex >= totalStages - 1);
        if (isFinalStage)
            ActivatePortal();
    }

    /// <summary>Returns combined bounds for all unlocked stages (0.._maxUnlockedStage). Used by CameraFollow2D to lock camera to current area.</summary>
    public bool GetCombinedBoundsForUnlockedStages(out Bounds combined)
    {
        combined = default;
        if (stageBoundsByIndex == null || stageBoundsByIndex.Length == 0) return false;
        int last = Mathf.Clamp(_maxUnlockedStage, 0, stageBoundsByIndex.Length - 1);
        bool hasAny = false;
        for (int i = 0; i <= last; i++)
        {
            Collider2D c = stageBoundsByIndex[i];
            if (c == null) continue;
            if (!c.enabled) continue;
            Bounds b = c.bounds;
            if (b.size.sqrMagnitude < 0.0001f) continue;
            if (!hasAny) { combined = b; hasAny = true; }
            else combined.Encapsulate(b);
        }
        // Fallback: if no bounds (e.g. stage 0 collider missing or disabled), use first valid stage collider so camera still has limits
        if (!hasAny)
        {
            for (int i = 0; i < stageBoundsByIndex.Length; i++)
            {
                Collider2D c = stageBoundsByIndex[i];
                if (c == null || !c.enabled) continue;
                Bounds b = c.bounds;
                if (b.size.sqrMagnitude < 0.0001f) continue;
                combined = b;
                return true;
            }
        }
        return hasAny;
    }

    /// <summary>Returns bounds for a single stage (e.g. 0 = stage 1). Used by camera when combined bounds fail.</summary>
    public bool GetBoundsForStage(int stageIndex, out Bounds bounds)
    {
        bounds = default;
        if (stageBoundsByIndex == null || stageIndex < 0 || stageIndex >= stageBoundsByIndex.Length) return false;
        Collider2D c = stageBoundsByIndex[stageIndex];
        if (c == null || !c.enabled) return false;
        Bounds b = c.bounds;
        if (b.size.sqrMagnitude < 0.0001f) return false;
        bounds = b;
        return true;
    }

    private void ActivatePortal()
    {
        if (portalToActivate == null) return;
        portalToActivate.SetActive(true);
        if (portalSpawnPoint != null)
            portalToActivate.transform.SetPositionAndRotation(portalSpawnPoint.position, portalSpawnPoint.rotation);
        PortalExitTrigger2D exit = portalToActivate.GetComponentInChildren<PortalExitTrigger2D>(true);
        if (exit != null)
            exit.level = portalLevelIndex;
#if UNITY_EDITOR
        Debug.Log("[StageManager] Final stage complete. Portal activated.");
#endif
    }
}
