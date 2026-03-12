using UnityEngine;

/// <summary>
/// Simple touch damage: when the player (Zigvy) collides with this object,
/// it calls PlayerHealth2D.TakeDamage(damage). Uses the player's invulnerability
/// window, so holding contact will not drain all HP instantly.
/// Put this on enemies like the mushroom. Leaves the collider as-is (do NOT set
/// it to Trigger), so the enemy still collides with the ground.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class ContactDamage2D : MonoBehaviour
{
    [Tooltip("How much damage Zigvy takes on contact.")]
    public float damage = 1f;

    [Tooltip("Optional: if set, only GameObjects on these layers can be damaged. If empty, any object with PlayerHealth2D will be damaged.")]
    public LayerMask targetLayers;

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleHit(other != null ? other.gameObject : null);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision == null) return;
        HandleHit(collision.gameObject);
    }

    private void HandleHit(GameObject hit)
    {
        if (hit == null) return;

        if (targetLayers.value != 0)
        {
            int layer = hit.layer;
            if ((targetLayers.value & (1 << layer)) == 0)
                return;
        }

        PlayerHealth2D health = hit.GetComponent<PlayerHealth2D>();
        if (health == null)
            health = hit.GetComponentInParent<PlayerHealth2D>();

        if (health != null)
            health.TakeDamage(damage);
    }
}

