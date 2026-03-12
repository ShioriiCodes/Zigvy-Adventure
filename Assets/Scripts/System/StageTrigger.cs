using UnityEngine;

/// <summary>
/// When the player enters this trigger, starts the corresponding stage via StageManager.
/// Place at the entrance of each stage area.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class StageTrigger : MonoBehaviour
{
    [Tooltip("Stage index (0-based). E.g. 0 = Stage 1, 1 = Stage 2, 2 = Stage 3.")]
    public int stageIndex;

    [Tooltip("Leave empty to find StageManager in scene.")]
    public StageManager stageManager;

    private void Awake()
    {
        Collider2D c = GetComponent<Collider2D>();
        if (c != null && !c.isTrigger)
            c.isTrigger = true;
    }

    private void Start()
    {
        if (stageManager == null)
            stageManager = FindFirstObjectByType<StageManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null) return;
        if (!other.CompareTag("Player") && other.GetComponentInParent<PlayerMovement2D>() == null) return;
        if (stageManager == null) return;

        stageManager.StartStage(stageIndex);
    }
}
