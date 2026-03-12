using UnityEngine;

/// <summary>
/// Counts enemies that are children of this GameObject.
/// When all have died (via EnemyDeathReporter), notifies StageManager to complete the stage.
/// Enemies must have EnemyDeathReporter; they will notify this counter via GetComponentInParent.
/// </summary>
public class StageEnemyCounter : MonoBehaviour
{
    [Tooltip("Stage index (0-based). E.g. 0 = Stage 1, 1 = Stage 2, 2 = Stage 3 (boss).")]
    public int stageIndex;

    [Tooltip("Leave empty to find StageManager in scene.")]
    public StageManager stageManager;

    private int _remaining;
    private bool _completed;

    private void Start()
    {
        if (stageManager == null)
            stageManager = FindFirstObjectByType<StageManager>();

        _remaining = CountEnemiesInChildren();
        _completed = false;
    }

    /// <summary>Called by EnemyDeathReporter when an enemy in this stage dies.</summary>
    public void NotifyEnemyDied()
    {
        if (_completed) return;
        _remaining--;
        if (_remaining <= 0)
        {
            _completed = true;
            if (stageManager != null)
                stageManager.CompleteStage(stageIndex);
        }
    }

    private int CountEnemiesInChildren()
    {
        EnemyDeathReporter[] reporters = GetComponentsInChildren<EnemyDeathReporter>(true);
        return reporters != null ? reporters.Length : 0;
    }
}
