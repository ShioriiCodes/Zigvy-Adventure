using UnityEngine;

/// <summary>
/// Shoots a projectile (power) from FirePoint. Designed to be triggered by an Animation Event
/// placed on the Release clip (so the power spawns exactly when Zigvy releases).
/// </summary>
[DisallowMultipleComponent]
public class PlayerShooter2D : MonoBehaviour
{
    [Header("References")]
    public Transform firePoint;
    public PlayerMovement2D movement;

    [Header("Projectile")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 12f;
    public float projectileLifetime = 2f;
    [Tooltip("Layers the projectile can hit. Must include Enemy so the power damages enemies! Also add Ground so it hits walls/floor.")]
    public LayerMask projectileHitLayers;

    [Header("Debug (read-only)")]
    [SerializeField] private int debugQueuedShots;
    public bool debugLogs;

    [Header("Queue")]
    [Tooltip("How many shots can be queued if you press Fire repeatedly before the Animation Event fires.")]
    public int maxQueuedShots = 50;

    private int queuedShots;
    private bool warnedMissingFirePoint;
    private bool warnedMissingPrefab;
    private bool warnedHitLayersNoEnemy;

    void Awake()
    {
        // Animation Events are usually fired on the same GameObject as the Animator (often a child).
        // So we support being placed either on Player root or on an Animator child.
        if (movement == null) movement = GetComponent<PlayerMovement2D>();
        if (movement == null) movement = GetComponentInParent<PlayerMovement2D>();

        if (firePoint == null)
        {
            // Try find a child named FirePoint under the player root.
            Transform root = transform;
            if (movement != null) root = movement.transform;
            Transform fp = root.Find("FirePoint");
            if (fp == null)
            {
                // Deeper search (one level) for common hierarchy layouts.
                for (int i = 0; i < root.childCount; i++)
                {
                    Transform c = root.GetChild(i);
                    if (c == null) continue;
                    fp = c.Find("FirePoint");
                    if (fp != null) break;
                }
            }

            if (fp != null)
                firePoint = fp;
        }
    }

    /// <summary>Call when the player pressed fire; actual spawn should happen on Release animation event.</summary>
    public void QueueShot()
    {
        if (maxQueuedShots < 1) maxQueuedShots = 1;

        if (queuedShots < maxQueuedShots)
            queuedShots++;

        debugQueuedShots = queuedShots;

        if (debugLogs)
            Debug.Log($"{nameof(PlayerShooter2D)} '{name}': QueueShot() queuedShots={queuedShots}", this);
    }

    /// <summary>
    /// Call from an Animation Event on the Release clip.
    /// Only fires if a shot was queued by input (prevents spam).
    /// </summary>
    public void ShootQueued()
    {
        if (queuedShots <= 0)
        {
            if (debugLogs)
                Debug.Log($"{nameof(PlayerShooter2D)} '{name}': ShootQueued() called but no shot was queued.", this);
            return;
        }
        queuedShots--;
        debugQueuedShots = queuedShots;
        ShootNow();
    }

    /// <summary>Immediate shoot (useful for testing).</summary>
    [ContextMenu("Shoot Now (Test)")]
    public void ShootNow()
    {
        if (debugLogs)
            Debug.Log($"{nameof(PlayerShooter2D)} '{name}': ShootNow() firePoint={(firePoint != null ? firePoint.name : "null")} projectilePrefab={(projectilePrefab != null ? projectilePrefab.name : "null")}", this);

        if (firePoint == null)
        {
            if (!warnedMissingFirePoint)
            {
                warnedMissingFirePoint = true;
                Debug.LogWarning($"{nameof(PlayerShooter2D)}: '{name}' missing FirePoint reference.", this);
            }
            return;
        }

        if (projectilePrefab == null)
        {
            if (!warnedMissingPrefab)
            {
                warnedMissingPrefab = true;
                Debug.LogWarning($"{nameof(PlayerShooter2D)}: '{name}' missing projectilePrefab.", this);
            }
            return;
        }

        GameObject go = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        if (debugLogs)
            Debug.Log($"{nameof(PlayerShooter2D)} '{name}': Spawned '{go.name}' at {firePoint.position}", go);

        // Prevent projectile from immediately interacting with Zigvy's own collider.
        Collider2D projCol = go.GetComponent<Collider2D>();
        if (projCol != null)
        {
            Collider2D playerCol = null;
            if (movement != null)
                playerCol = movement.GetComponent<Collider2D>();
            if (playerCol == null)
                playerCol = GetComponentInParent<Collider2D>();

            if (playerCol != null)
                Physics2D.IgnoreCollision(projCol, playerCol, true);
        }

        // Face direction.
        float dir = 1f;
        if (movement != null && movement.FacingDirection < 0)
            dir = -1f;

        // Flip projectile visuals to match direction (so it looks correct left/right).
        ApplyFacing(go.transform, dir);

        // Set projectile velocity if it has a Rigidbody2D.
        Rigidbody2D prb = go.GetComponent<Rigidbody2D>();
        if (prb != null)
        {
            prb.gravityScale = 0f;
            prb.linearVelocity = new Vector2(dir * projectileSpeed, 0f);
        }
        else
        {
            // No rigidbody: just move it by giving it a velocity-like component via transform (not recommended).
            Debug.LogWarning($"{nameof(PlayerShooter2D)}: projectilePrefab has no Rigidbody2D. Add one for proper physics.", go);
        }

        // Configure optional Projectile2D behaviour.
        Projectile2D proj = go.GetComponent<Projectile2D>();
        if (proj != null)
        {
            proj.lifetime = projectileLifetime;
            proj.hitLayers = projectileHitLayers;
            if (!warnedHitLayersNoEnemy && projectileHitLayers.value != 0)
            {
                int enemyLayer = LayerMask.NameToLayer("Enemy");
                if (enemyLayer >= 0 && (projectileHitLayers.value & (1 << enemyLayer)) == 0)
                {
                    warnedHitLayersNoEnemy = true;
                    Debug.LogWarning($"{nameof(PlayerShooter2D)}: Projectile Hit Layers does not include Enemy - the power will not damage enemies! On the shooter (e.g. FireVfx), set Projectile Hit Layers to include Enemy.", this);
                }
            }
        }
    }

    void ApplyFacing(Transform t, float dir)
    {
        if (t == null) return;
        if (dir == 0f) return;

        // Prefer sprite flip if present (keeps collider scale stable).
        SpriteRenderer sr = t.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.flipX = dir < 0f;
            return;
        }

        Vector3 s = t.localScale;
        s.x = Mathf.Abs(s.x) * (dir < 0f ? -1f : 1f);
        t.localScale = s;
    }
}

