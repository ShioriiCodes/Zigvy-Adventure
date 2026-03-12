using UnityEngine;
using System;

/// <summary>
/// Handles HP, hit reaction, and death for enemies.
/// Use with IDamageable. Animator triggers: Hit, Die.
/// Call DestroySelf() from Animation Event at end of Die clip.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class EnemyHealth2D : MonoBehaviour, IDamageable
{
    [Header("Health")]
    public float maxHP = 3f;
    public float invulnTime = 0.5f;
    public float hitLockTime = 0.25f;
    [Tooltip("Seconds after death before destroying (0 = only if Die clip calls DestroySelf via Animation Event). Use e.g. 1.5 so the corpse disappears after the death animation.")]
    public float destroyAfterDeathSeconds = 2f;

    [Header("References")]
    public Animator animator;

    /// <summary>Fired once when this enemy dies (HP reaches 0). Use for objectives, scoring, etc.</summary>
    public event Action OnDeath;

    private float currentHP;
    private float invulnUntil;
    private float lockUntil;
    private Collider2D col;
    private bool warnedNoAnimator;

    public bool IsDead { get; private set; }
    public bool IsLocked { get { return !IsDead && Time.time < lockUntil; } }

    private void Awake()
    {
        col = GetComponent<Collider2D>();
        if (animator == null) animator = GetComponent<Animator>();
        if (animator == null) animator = GetComponentInChildren<Animator>(true);
    }

    private void OnEnable()
    {
        currentHP = maxHP;
        IsDead = false;
        invulnUntil = 0f;
        lockUntil = 0f;
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;
        if (Time.time < invulnUntil) return;

        currentHP -= amount;
        invulnUntil = Time.time + invulnTime;
        lockUntil = Time.time + hitLockTime;

        if (animator != null)
            animator.SetTrigger("Hit");
        else if (!warnedNoAnimator)
        {
            warnedNoAnimator = true;
            Debug.LogWarning($"{nameof(EnemyHealth2D)}: '{name}' has no Animator assigned.", this);
        }

        if (currentHP <= 0f)
        {
            currentHP = 0f;
            IsDead = true;
            if (col != null) col.enabled = false;
            if (animator != null) animator.SetTrigger("Die");
            OnDeath?.Invoke();
            if (destroyAfterDeathSeconds > 0f)
                Invoke(nameof(DestroySelf), destroyAfterDeathSeconds);
        }
    }

    /// <summary>Call from Animation Event at the end of the Die clip.</summary>
    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}
