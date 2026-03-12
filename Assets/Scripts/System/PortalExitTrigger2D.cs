using UnityEngine;

/// <summary>
/// Portal exit: when player enters, returns win JSON to Flutter and closes Unity (Android).
/// One-shot; no duplicate triggers. Only works after level objective shows this portal.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class PortalExitTrigger2D : MonoBehaviour
{
    [Tooltip("Level index for JSON (e.g. 1). Set by LevelObjective when showing/spawning.")]
    public int level = 1;

    [Tooltip("Seconds before returning to Flutter.")]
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
        TryFinish(other);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision != null && collision.collider != null)
            TryFinish(collision.collider);
    }

    private void TryFinish(Collider2D other)
    {
        if (other == null) return;
        if (!IsPlayer(other)) return;
        if (_triggered) return;

        _triggered = true;
#if UNITY_EDITOR
        Debug.Log("[PortalExitTrigger2D] Player entered portal. Returning to Flutter in " + delaySeconds + "s.");
#endif
        Invoke(nameof(ReturnToFlutter), delaySeconds);
    }

    private static bool IsPlayer(Collider2D other)
    {
        if (other.CompareTag("Player")) return true;
        if (other.GetComponentInParent<PlayerMovement2D>() != null) return true;
        return false;
    }

    private void ReturnToFlutter()
    {
        string json = $"{{\"level\":{level},\"status\":\"win\",\"reason\":\"portal\"}}";
        AndroidReturnToFlutter.FinishAndReturn(json);
    }
}
