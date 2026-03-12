using UnityEngine;
using UnityEngine.SceneManagement;
using System;

/// <summary>
/// Lets Zigvy (player) receive damage from enemies. Implements IDamageable.
/// When HP reaches zero: triggers Die, disables movement, then restarts the game (reloads current scene).
/// </summary>
public class PlayerHealth2D : MonoBehaviour, IDamageable
{
    [Header("Health")]
    public float maxHP = 5f;
    public float invulnTime = 1f;

    [Header("Death & Restart")]
    [Tooltip("Seconds to wait after death before reloading the scene (e.g. to show death animation).")]
    public float restartDelay = 3f;
    [Tooltip("Optional. Shows 'You Died - Restarting...' (or custom UI) while waiting. If null, one is found in scene or a simple one is created at runtime.")]
    public RestartOverlay restartOverlay;
    [Tooltip("Animator trigger name when HP reaches 0. Set to match your Animator (e.g. 'Die', 'Death').")]
    public string deathTriggerName = "Die";

    [Header("References")]
    public Animator animator;
    public PlayerMovement2D movement;

    private float currentHP;
    private float invulnUntil;
    private bool warnedNoAnimator;
    private float restartAtTime = -1f;

    public bool IsDead { get; private set; }
    public float CurrentHP { get { return currentHP; } }

    /// <summary>Fired when HP changes (damage or reset). Parameter is the new current HP.</summary>
    public event Action<float> OnHPChanged;

    private void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (animator == null) animator = GetComponentInChildren<Animator>(true);
        if (movement == null) movement = GetComponent<PlayerMovement2D>();
        if (restartOverlay == null) restartOverlay = FindFirstObjectByType<RestartOverlay>();
        if (restartOverlay == null)
        {
            GameObject go = new GameObject("RestartOverlay");
            restartOverlay = go.AddComponent<RestartOverlay>();
        }
    }

    private void OnEnable()
    {
        if (currentHP <= 0f)
        {
            currentHP = maxHP;
            IsDead = false;
        }
        invulnUntil = 0f;
        OnHPChanged?.Invoke(currentHP);
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;
        if (Time.time < invulnUntil) return;

        currentHP -= amount;
        invulnUntil = Time.time + invulnTime;

        if (animator != null)
            animator.SetTrigger("Hit");
        else if (!warnedNoAnimator)
        {
            warnedNoAnimator = true;
            Debug.LogWarning($"{nameof(PlayerHealth2D)}: '{name}' has no Animator assigned.", this);
        }

        OnHPChanged?.Invoke(currentHP);

        if (currentHP <= 0f)
        {
            ApplyDeath();
        }
    }

    /// <summary>Instantly kills the player (used by fall/kill zones). Ignores invulnerability.</summary>
    public void Kill()
    {
        if (IsDead) return;
        currentHP = 0f;
        invulnUntil = 0f;
        OnHPChanged?.Invoke(currentHP);
        ApplyDeath();
    }

    private void ApplyDeath()
    {
        if (IsDead) return;

        currentHP = 0f;
        IsDead = true;

        if (movement != null)
            movement.CanMove = false;

        if (animator != null && !string.IsNullOrEmpty(deathTriggerName))
            animator.SetTrigger(deathTriggerName);

        if (restartOverlay != null)
            restartOverlay.Show();

        restartAtTime = Time.time + Mathf.Max(0f, restartDelay);
    }

    private void Update()
    {
        if (IsDead && restartAtTime >= 0f && Time.time >= restartAtTime)
        {
            restartAtTime = -1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    /// <summary>Call from game logic or UI to respawn / reset.</summary>
    public void ResetHealth()
    {
        currentHP = maxHP;
        IsDead = false;
        invulnUntil = 0f;
        if (movement != null) movement.CanMove = true;
        OnHPChanged?.Invoke(currentHP);
    }
}
