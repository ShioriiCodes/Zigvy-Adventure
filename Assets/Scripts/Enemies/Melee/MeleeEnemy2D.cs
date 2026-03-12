using UnityEngine;

/// <summary>
/// Mushroom melee enemy: patrol, aggro, attack with cooldown.
/// Animator: Speed (float), Attack (trigger). Hit/Die handled by EnemyHealth2D.
/// Call DoAttackHit() from Animation Event on tongue impact frame.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class MeleeEnemy2D : MonoBehaviour
{
    public enum PatrolMode { Range, Waypoints }

    [Header("Patrol")]
    public PatrolMode patrolMode = PatrolMode.Range;
    public float patrolRange = 3f;
    public Transform[] waypoints;
    public float moveSpeed = 2f;

    [Header("Detection")]
    public float aggroRadius = 5f;
    public float attackRange = 1.2f;
    [Tooltip("Set to the layer your player (Zigvy) is on. If not set, will try tag 'Player'.")]
    public LayerMask playerLayer;
    [Tooltip("Ground layer for edge/wall checks. When no ground is detected ahead, mushroom turns back (left/right).")]
    public LayerMask groundLayer;
    [Tooltip("How far ahead (in move direction) to check for ground. No ground = turn around.")]
    public float groundCheckForward = 0.35f;
    [Tooltip("How far down to raycast for ground. Increase if mushroom is tall or ground is below.")]
    public float groundCheckDist = 0.6f;
    public float wallCheckDist = 0.3f;
    [Tooltip("When true: if no ground ahead (or wall), turn back. When false: always move, never turn at edges.")]
    public bool useGroundCheck = true;

    [Header("Attack")]
    public float attackCooldown = 1.5f;
    public float attackDamage = 1f;
    [Tooltip("Optional. Assign a child transform at the tongue/hit point. Damage only applies when this point is near the player.")]
    public Transform attackPoint;
    [Tooltip("Radius around the attack point (or mushroom center if no attack point) that can hit the player. Keep small so only the actual attack connects.")]
    public float attackHitRadius = 0.5f;

    [Header("Facing")]
    [Tooltip("If patrol/attack animation appears backwards (facing wrong way), check this to flip.")]
    public bool flipFacing;

    [Header("References")]
    public Animator animator;
    public EnemyHealth2D health;
    public Transform groundCheck;
    public Transform wallCheck;

    private Rigidbody2D rb;
    private float startX;
    private int waypointIndex;
    private float patrolDir = 1f;
    private Transform playerTarget;
    private float attackCooldownUntil;
    private bool warnedNoHealth;
    private bool warnedNoAnimator;
    private bool warnedStaticRb;
    private Transform cachedPlayerByTag;

    private const string ParamSpeed = "Speed";
    private const string ParamAttack = "Attack";

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (health == null) health = GetComponent<EnemyHealth2D>();
        if (animator == null) animator = GetComponent<Animator>();
        if (animator == null) animator = GetComponentInChildren<Animator>(true);
        startX = transform.position.x;
        if (groundCheck == null)
        {
            GameObject go = new GameObject("GroundCheck");
            go.transform.SetParent(transform);
            go.transform.localPosition = new Vector3(0f, -0.5f, 0f);
            groundCheck = go.transform;
        }
        if (wallCheck == null)
        {
            GameObject go = new GameObject("WallCheck");
            go.transform.SetParent(transform);
            go.transform.localPosition = new Vector3(0.3f, 0f, 0f);
            wallCheck = go.transform;
        }
        if (rb != null && rb.bodyType == RigidbodyType2D.Static && !warnedStaticRb)
        {
            warnedStaticRb = true;
            Debug.LogWarning($"{nameof(MeleeEnemy2D)}: '{name}' Rigidbody2D is Static - enemy cannot move. Set Body Type to Kinematic or Dynamic.", this);
        }
    }

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) cachedPlayerByTag = player.transform;
    }

    private void FixedUpdate()
    {
        if (health != null && health.IsDead)
        {
            rb.linearVelocity = Vector2.zero;
            if (animator != null) animator.SetFloat(ParamSpeed, 0f);
            return;
        }

        if (health != null && health.IsLocked)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            if (animator != null) animator.SetFloat(ParamSpeed, 0f);
            return;
        }

        playerTarget = DetectPlayer();

        if (playerTarget != null)
        {
            float dist = Mathf.Abs(playerTarget.position.x - transform.position.x);
            if (dist <= attackRange && Time.time >= attackCooldownUntil)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
                float faceDir = Mathf.Sign(playerTarget.position.x - transform.position.x);
                SetFacing(faceDir);
                if (animator != null) animator.SetTrigger(ParamAttack);
                if (animator != null) animator.SetFloat(ParamSpeed, 0f);
                attackCooldownUntil = Time.time + attackCooldown;
                return;
            }
            if (dist > attackRange)
            {
                float moveX = Mathf.Sign(playerTarget.position.x - transform.position.x);
                MoveHorizontal(moveX);
                return;
            }
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            if (animator != null) animator.SetFloat(ParamSpeed, 0f);
            return;
        }

        if (patrolMode == PatrolMode.Range)
            PatrolRange();
        else
            PatrolWaypoints();
    }

    private Transform DetectPlayer()
    {
        if (playerLayer.value != 0)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, aggroRadius, playerLayer);
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i] != null && hits[i].gameObject != gameObject)
                    return hits[i].transform;
            }
        }
        if (cachedPlayerByTag != null && cachedPlayerByTag.gameObject.activeInHierarchy)
        {
            float dist = Vector2.Distance(transform.position, cachedPlayerByTag.position);
            if (dist <= aggroRadius) return cachedPlayerByTag;
        }
        return null;
    }

    private void PatrolRange()
    {
        float dx = transform.position.x - startX;
        if (dx >= patrolRange) patrolDir = -1f;
        else if (dx <= -patrolRange) patrolDir = 1f;
        MoveHorizontal(patrolDir);
    }

    private void PatrolWaypoints()
    {
        if (waypoints == null || waypoints.Length == 0) return;
        Transform target = waypoints[waypointIndex];
        if (target == null) return;
        float dx = target.position.x - transform.position.x;
        if (Mathf.Abs(dx) < 0.1f)
        {
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
            target = waypoints[waypointIndex];
            if (target != null) dx = target.position.x - transform.position.x;
        }
        float moveX = Mathf.Sign(dx);
        MoveHorizontal(moveX);
    }

    private void MoveHorizontal(float moveX)
    {
        if (useGroundCheck && (!HasGroundAhead(moveX) || HasWallAhead(moveX)))
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            if (patrolMode == PatrolMode.Range) patrolDir = -patrolDir;
            if (animator != null) animator.SetFloat(ParamSpeed, 0f);
            return;
        }

        rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);
        if (animator != null) animator.SetFloat(ParamSpeed, Mathf.Abs(moveSpeed));
        SetFacing(moveX);
    }

    private void SetFacing(float moveX)
    {
        if (moveX == 0f) return;
        float sign = flipFacing ? -Mathf.Sign(moveX) : Mathf.Sign(moveX);
        Vector3 scale = transform.localScale;
        if (Mathf.Sign(scale.x) != Mathf.Sign(sign))
        {
            scale.x = Mathf.Abs(scale.x) * sign;
            transform.localScale = scale;
        }
    }

    private bool HasGroundAhead(float dir)
    {
        if (groundCheck == null || groundLayer.value == 0) return true;
        Vector2 origin = groundCheck.position + (Vector3)(Vector2.right * dir * groundCheckForward);
        return Physics2D.Raycast(origin, Vector2.down, groundCheckDist, groundLayer);
    }

    private bool HasWallAhead(float dir)
    {
        if (wallCheck == null || groundLayer.value == 0) return false;
        Vector2 origin = wallCheck.position;
        return Physics2D.Raycast(origin, Vector2.right * dir, wallCheckDist, groundLayer);
    }

    /// <summary>Call from Animation Event on the tongue impact frame. Only damages if player is within attackHitRadius of the attack point.</summary>
    public void DoAttackHit()
    {
        if (health != null && health.IsDead) return;

        Vector2 hitOrigin = attackPoint != null ? attackPoint.position : transform.position;
        float radius = attackHitRadius;

        if (playerLayer.value != 0)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(hitOrigin, radius, playerLayer);
            for (int i = 0; i < hits.Length; i++)
            {
                if (hits[i] == null) continue;
                IDamageable d = hits[i].GetComponent<IDamageable>();
                if (d == null) d = hits[i].GetComponentInParent<IDamageable>();
                if (d != null)
                {
                    d.TakeDamage(attackDamage);
                    return;
                }
            }
        }
        if (cachedPlayerByTag != null && cachedPlayerByTag.gameObject.activeInHierarchy)
        {
            float dist = Vector2.Distance(hitOrigin, cachedPlayerByTag.position);
            if (dist <= radius)
            {
                IDamageable d = cachedPlayerByTag.GetComponent<IDamageable>();
                if (d == null) d = cachedPlayerByTag.GetComponentInParent<IDamageable>();
                if (d != null) d.TakeDamage(attackDamage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, aggroRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Vector3 hitOrigin = attackPoint != null ? attackPoint.position : transform.position;
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(hitOrigin, attackHitRadius);
    }
}
