using UnityEngine;

/// <summary>
/// Kill / fall zone for enemies: when an enemy with EnemyHealth2D enters this collider,
/// its HP is reduced to 0 so it dies immediately (plays Hit/Die and then disappears).
/// Place this as a BoxCollider2D (IsTrigger) below platforms or under pits, similar to the player DeathZone2D.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class EnemyDeathZone2D : MonoBehaviour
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

        EnemyHealth2D enemy = hit.GetComponent<EnemyHealth2D>();
        if (enemy == null)
            enemy = hit.GetComponentInParent<EnemyHealth2D>();

        if (enemy == null) return;

        // Apply enough damage to force death using existing EnemyHealth2D logic.
        enemy.TakeDamage(enemy.maxHP * 1000f);
    }
}

