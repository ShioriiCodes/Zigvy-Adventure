using UnityEngine;
#if UNITY_EDITOR
using UnityEditor.Animations;
#endif

/// <summary>
/// Ranged boss (Kapre): detects player within range, plays attacking animation, releases power projectile, cooldown, repeat.
/// Uses EnemyHealth2D (Hit/Die), EnemyDeathReporter. Logic like Wasp but different character and animations (kapre-attacking, kapre-hit, kapre-die).
/// Does not modify EnemyHealth2D, PlayerHealth2D, ContactDamage2D, EnemyDeathReporter, or Projectile2D.
/// </summary>
[RequireComponent(typeof(EnemyHealth2D))]
public class KapreBossAI : MonoBehaviour
{
    [Header("Detection")]
    [Tooltip("Boss detects player and starts attack when within this distance (units).")]
    public float aggroRange = 9f;
    [Tooltip("Projectile is only spawned when player is within this distance.")]
    public float attackRange = 9f;
    [Tooltip("Optional: if set, detect player by layer. If 0, uses tag 'Player'.")]
    public LayerMask playerLayer;

    [Header("Attack")]
    [Tooltip("Where to spawn the projectile (e.g. child transform). Leave empty to use boss root.")]
    public Transform attackPoint;
    [Tooltip("Projectile prefab (KapreProjectile).")]
    public GameObject projectilePrefab;
    [Tooltip("Scale of the spawned projectile. Lower = smaller on screen (e.g. 0.3–0.5).")]
    [Range(0.2f, 2f)]
    public float projectileScale = 0.35f;
    [Tooltip("Seconds between attack cycles.")]
    public float attackCooldown = 3f;
    [Tooltip("Length of kapre-attacking animation in seconds. Or use Animation Event at end calling OnAttackAnimationComplete().")]
    public float attackDuration = 1f;

    [Header("Facing")]
    [Tooltip("Boss flips to face the player when in aggro range.")]
    public bool facePlayer = true;

    [Header("Chase (horizontal only)")]
    [Tooltip("If true, boss will move left/right to chase the player while in aggro range.")]
    public bool enableChase = false;
    [Tooltip("Horizontal move speed when chasing the player.")]
    public float chaseSpeed = 3f;
    [Tooltip("Boss stops chasing when within this horizontal distance of the player.")]
    public float stopDistanceX = 1.5f;
    [Tooltip("Optional Rigidbody2D for moving the boss. If not set, transform.position is moved directly.")]
    public Rigidbody2D rb;

    [Header("Animator (triggers: Attack, Hit, Die)")]
    [Tooltip("Trigger for attacking animation (kapre-attacking).")]
    public string attackTriggerName = "Attack";

    [Header("References")]
    public Animator animator;
    public EnemyHealth2D health;

    private Transform _player;
    private Collider2D _collider;
    private Vector3 _baseScale;
    private float _cooldownUntil;
    private float _phaseEndTime;
    private int _state; // 0 Idle, 1 Attacking
    private bool _hasFiredThisCycle;

    private void Awake()
    {
        if (health == null) health = GetComponent<EnemyHealth2D>();
        if (animator == null) animator = GetComponent<Animator>();
        if (animator == null) animator = GetComponentInChildren<Animator>(true);
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
        if (attackPoint == null)
        {
            Transform ap = transform.Find("AttackPoint");
            if (ap != null) attackPoint = ap;
        }
    }

    private void Start()
    {
        Vector3 s = transform.localScale;
        _baseScale = new Vector3(
            Mathf.Abs(s.x) > 0.001f ? s.x : 1f,
            Mathf.Abs(s.y) > 0.001f ? s.y : 1f,
            Mathf.Abs(s.z) > 0.001f ? s.z : 1f);
        CachePlayer();
    }

    private void CachePlayer()
    {
        if (playerLayer.value != 0)
        {
            Collider2D hit = Physics2D.OverlapCircle(transform.position, aggroRange + 2f, playerLayer);
            if (hit != null)
            {
                _player = hit.transform;
                return;
            }
        }
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) _player = p.transform;
        if (_player == null)
        {
            PlayerMovement2D pm = FindFirstObjectByType<PlayerMovement2D>();
            if (pm != null) _player = pm.transform;
        }
    }

    private void Update()
    {
        if (health != null && health.IsDead) return;
        if (health != null && health.IsLocked) return;

        // Ensure we have a player reference.
        if (_player == null || !_player.gameObject.activeInHierarchy)
        {
            CachePlayer();
        }

        // Horizontal chase towards player while inside aggro range.
        if (enableChase && _player != null && _player.gameObject.activeInHierarchy)
        {
            float distToPlayer = Vector2.Distance(transform.position, _player.position);
            if (distToPlayer <= aggroRange)
            {
                float dx = _player.position.x - transform.position.x;
                float absDx = Mathf.Abs(dx);
                if (absDx > stopDistanceX)
                {
                    float dir = Mathf.Sign(dx); // +1 right, -1 left
                    Vector2 velocity = Vector2.right * dir * chaseSpeed;
                    if (rb != null && rb.bodyType == RigidbodyType2D.Dynamic)
                        rb.linearVelocity = new Vector2(velocity.x, rb.linearVelocity.y);
                    else
                        transform.position += new Vector3(velocity.x, 0f, 0f) * Time.deltaTime;
                }
            }
        }

        if (facePlayer && _player != null && _player.gameObject.activeInHierarchy)
        {
            float distToPlayer = Vector2.Distance(transform.position, _player.position);
            if (distToPlayer <= aggroRange)
            {
                float dx = _player.position.x - transform.position.x;
                float face = dx >= 0f ? -1f : 1f;
                float sx = Mathf.Abs(_baseScale.x) * face;
                if (Mathf.Abs(sx) < 0.001f) sx = 1f;
                transform.localScale = new Vector3(sx, _baseScale.y, _baseScale.z);
            }
        }

        if (_state == 1)
        {
            if (Time.time >= _phaseEndTime)
            {
                if (!_hasFiredThisCycle)
                    SpawnProjectile();
                _state = 0;
                _cooldownUntil = Time.time + attackCooldown;
            }
            return;
        }

        if (_state != 0) return;
        if (Time.time < _cooldownUntil) return;

        float dist = Vector2.Distance(transform.position, _player.position);
        if (dist > aggroRange) return;

        _state = 1;
        _hasFiredThisCycle = false;
        _phaseEndTime = Time.time + attackDuration;
        if (animator != null && !string.IsNullOrEmpty(attackTriggerName))
            animator.SetTrigger(attackTriggerName);
    }

    /// <summary>Call from Animation Event on kapre-attacking at the frame when power is released.</summary>
    public void FireProjectile()
    {
        if (_state != 1) return;
        if (_hasFiredThisCycle) return;
        _hasFiredThisCycle = true;
        SpawnProjectile();
    }

    /// <summary>Call from Animation Event at the END of kapre-attacking so cooldown syncs with animation.</summary>
    public void OnAttackAnimationComplete()
    {
        if (_state != 1) return;
        if (!_hasFiredThisCycle)
            SpawnProjectile();
        _state = 0;
        _cooldownUntil = Time.time + attackCooldown;
    }

    private void SpawnProjectile()
    {
        if (projectilePrefab == null) return;
        if (_player == null || !_player.gameObject.activeInHierarchy) return;
        float dist = Vector2.Distance(transform.position, _player.position);
        if (dist > aggroRange) return;

        Transform spawn = attackPoint != null ? attackPoint : transform;
        Vector3 pos = spawn.position;

        GameObject go = Instantiate(projectilePrefab, pos, Quaternion.identity);
        go.transform.SetParent(null);
        go.transform.localScale = Vector3.one * Mathf.Clamp(projectileScale, 0.2f, 2f);
        Collider2D projCol = go.GetComponent<Collider2D>();
        Collider2D myCol = GetComponent<Collider2D>();
        if (projCol != null && myCol != null)
            Physics2D.IgnoreCollision(projCol, myCol, true);

        KapreProjectile kp = go.GetComponent<KapreProjectile>();
        if (kp != null)
            kp.LaunchToward(_player.position);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, aggroRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        Animator a = animator != null ? animator : GetComponent<Animator>();
        if (a == null) a = GetComponentInChildren<Animator>(true);
        if (a == null || a.runtimeAnimatorController == null) return;
        var ac = a.runtimeAnimatorController as AnimatorController;
        if (ac == null) return;
        bool hasAttack = false;
        foreach (var p in ac.parameters)
        {
            if (p.name == attackTriggerName) hasAttack = true;
        }
        if (!hasAttack)
            Debug.LogWarning($"KapreBoss '{name}': Animator is missing trigger '{attackTriggerName}'. Add parameter and transition to attacking state.", this);
    }
#endif
}
