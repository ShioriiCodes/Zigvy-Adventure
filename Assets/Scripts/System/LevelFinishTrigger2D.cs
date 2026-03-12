using UnityEngine;

/// <summary>
/// When the player enters the trigger, waits briefly then returns level result to Flutter and closes Unity (Android).
/// Use CompareTag("Player"). One-shot; no duplicate triggers.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class LevelFinishTrigger2D : MonoBehaviour
{
    [Tooltip("Level index to report (e.g. 1 for Level 1).")]
    public int level = 1;

    [Tooltip("Seconds to wait before returning to Flutter.")]
    public float delaySeconds = 0.5f;

    private bool _triggered;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null && !col.isTrigger)
            col.isTrigger = true;
    }

    private void Awake()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null && !col.isTrigger)
            col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null) return;
        if (!other.CompareTag("Player")) return;
        if (_triggered) return;

        _triggered = true;
        Invoke(nameof(ReturnToFlutter), delaySeconds);
    }

    private void ReturnToFlutter()
    {
        string json = $"{{\"level\":{level},\"status\":\"win\"}}";
        AndroidReturnToFlutter.FinishAndReturn(json);
    }
}
