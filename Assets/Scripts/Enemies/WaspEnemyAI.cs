using UnityEngine;
#if UNITY_EDITOR
using UnityEditor.Animations;
#endif

/// <summary>
/// Long-range flying wasp: hovers in place, detects player in range, plays fire animation, spawns projectile (separate prefab), cooldown.
/// No charge phase — only firing. Power/projectile is separate from the wasp sprite. Uses EnemyHealth2D (Hit/Die) and EnemyDeathReporter.
/// </summary>
[RequireComponent(typeof(EnemyHealth2D))]
public class WaspEnemyAI : MonoBehaviour
{
    [Header("Detection (wasp above, player below)")]
    [Tooltip("Aggro range: wasp only starts attack when player is within this distance.")]
    public float aggroRange = 7f;
    [Tooltip("Firing range: wasp only fires when player is within this distance. Projectile aims at player position at fire time and does not follow (dodgeable).")]
    public float attackRange = 7f;
    [Tooltip("Optional: if set, detect player by layer (OverlapCircle). If 0, uses tag 'Player' only.")]
    public LayerMask playerLayer;

    [Header("Attack (projectile is separate prefab, not part of wasp sprite)")]
    [Tooltip("Where to spawn the projectile (e.g. child transform at mouth/stinger). Leave empty to use wasp root.")]
    public Transform attackPoint;
    [Tooltip("Projectile prefab — separate from wasp sprite (e.g. WaspProjectile).")]
    public GameObject projectilePrefab;
    [Tooltip("Scale of the spawned projectile (e.g. 0.5 = half size).")]
    [Range(0.2f, 2f)]
    public float projectileScale = 0.5f;
    [Tooltip("Seconds between attack cycles (reload time).")]
    public float attackCooldown = 3f;
    [Tooltip("Length of your fire animation in seconds. Set this to match your Attack clip so reload syncs. Or use Animation Event at end of clip calling OnAttackAnimationComplete().")]
    public float attackDuration = 1f;

    [Header("Facing (flip toward player in aggro range only; wasp does not chase, stays still)")]
    [Tooltip("When the player is in aggro range, the wasp flips to face the player. It never chases — stays in place like a turret.")]
    public bool facePlayer = true;

    [Header("Animator (wasp sprite only — no charge, only fire)")]
    [Tooltip("Trigger name for fire animation. Animator needs only this + Hit/Die for health.")]
    public string attackTriggerName = "Attack";

    [Header("References")]
    public Animator animator;
    public EnemyHealth2D health;

    private Transform _player;
    private Vector3 _baseScale;
    private float _cooldownUntil;
    private float _phaseEndTime;
    private int _state; // 0 Idle, 1 Attacking (firing)
    private bool _hasFiredThisCycle;

    private void Awake()
    {
        if (health == null) health = GetComponent<EnemyHealth2D>();
        if (animator == null) animator = GetComponent<Animator>();
        if (animator == null) animator = GetComponentInChildren<Animator>(true);
        if (attackPoint == null)
        {
            Transform ap = transform.Find("AttackPoint");
            if (ap != null) attackPoint = ap;
        }
    }

    private void Start()
    {
        Vector3 s = transform.localScale;
        // Avoid zero scale so the wasp stays visible when facing the player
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

        // Flip to face the player only when in aggro range; wasp never chases (stays still)
        if (facePlayer && _player != null && _player.gameObject.activeInHierarchy)
        {
            float distToPlayer = Vector2.Distance(transform.position, _player.position);
            if (distToPlayer <= aggroRange)
            {
                float dx = _player.position.x - transform.position.x;
                // Original wasp art faces left: player on left → face left (1), player on right → face right (-1)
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

        if (_player == null || !_player.gameObject.activeInHierarchy)
        {
            CachePlayer(); // try every frame so we find the player as soon as they exist
            if (_player == null) return;
            if (!_player.gameObject.activeInHierarchy) return;
        }

        float dist = Vector2.Distance(transform.position, _player.position);
        if (dist > aggroRange) return;

        _state = 1;
        _hasFiredThisCycle = false;
        _phaseEndTime = Time.time + attackDuration;
        if (animator != null && !string.IsNullOrEmpty(attackTriggerName))
            animator.SetTrigger(attackTriggerName);
    }

    /// <summary>Call from an Animation Event on the fire clip to spawn the projectile in sync with the animation (optional; otherwise spawned after attackDuration).</summary>
    public void FireProjectile()
    {
        if (_state != 1) return;
        if (_hasFiredThisCycle) return;
        _hasFiredThisCycle = true;
        SpawnProjectile();
    }

    /// <summary>Call from an Animation Event at the END of the fire clip so the attack state and cooldown (reload) stay in sync with the animation.</summary>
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
        // Allow spawn if still in aggro range (we already committed to attack); avoid no projectile when player barely steps out of attackRange
        if (dist > aggroRange) return;

        Transform spawn = attackPoint != null ? attackPoint : transform;
        Vector3 pos = spawn.position; // world position so projectile is not affected by wasp scale/flip

        GameObject go = Instantiate(projectilePrefab, pos, Quaternion.identity);
        go.transform.SetParent(null);
        go.transform.localScale = Vector3.one * Mathf.Clamp(projectileScale, 0.2f, 2f); // small size, no flip
        Collider2D projCol = go.GetComponent<Collider2D>();
        Collider2D myCol = GetComponent<Collider2D>();
        if (projCol != null && myCol != null)
            Physics2D.IgnoreCollision(projCol, myCol, true);

        WaspProjectile wp = go.GetComponent<WaspProjectile>();
        if (wp != null)
            wp.LaunchToward(_player.position);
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
            Debug.LogWarning($"Wasp '{name}': Animator is missing trigger '{attackTriggerName}'. Add parameter (Trigger) and transition: Idle → Fire/Attack state. Power is separate prefab.", this);
    }
#endif
}
