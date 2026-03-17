using UnityEngine;

/// <summary>
/// Makes the player move along with a moving platform.
/// When the player stands on this platform, set the player as a child of the platform.
/// When the player leaves, remove the parent.
/// Attach this to the same GameObject that has the platform's Collider2D.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class MovingPlatformCarryPlayer : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision == null) return;

        Transform other = collision.transform;
        if (!other.CompareTag("Player")) return;

        // Put the player under this platform in the hierarchy so they move with it.
        other.SetParent(transform);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision == null) return;

        Transform other = collision.transform;
        if (!other.CompareTag("Player")) return;

        // Only unparent if we are the current parent.
        if (other.parent == transform)
            other.SetParent(null);
    }
}

