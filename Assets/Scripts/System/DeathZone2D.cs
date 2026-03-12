using UnityEngine;

/// <summary>
/// Kill / fall zone: when Zigvy enters this collider, his HP is set to 0 and the normal death / restart flow runs.
/// Place this as a BoxCollider2D (IsTrigger) below your platforms or around hazards.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class DeathZone2D : MonoBehaviour
{
    [Tooltip("If true, this script will force the attached Collider2D to be a trigger.")]
    public bool forceTrigger = true;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.isTrigger = true;
    }

    private void Awake()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null && forceTrigger)
            col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleKill(other != null ? other.gameObject : null);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision == null) return;
        HandleKill(collision.gameObject);
    }

    private void HandleKill(GameObject hit)
    {
        if (hit == null) return;

        PlayerHealth2D health = hit.GetComponent<PlayerHealth2D>();
        if (health == null)
            health = hit.GetComponentInParent<PlayerHealth2D>();

        if (health != null)
            health.Kill();
    }
}

