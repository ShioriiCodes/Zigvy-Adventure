using UnityEngine;

/// <summary>
/// Mobile UI input manager: stores current moveX and sends it to PlayerMovement2D.
/// Designed to work with UI button scripts that use IPointerDown/Up/Exit (no EventTrigger required).
/// </summary>
public class MobileInput : MonoBehaviour
{
    [Header("Player")]
    [Tooltip("Assign the GameObject that has PlayerMovement2D (e.g. Player_Zigvy).")]
    public PlayerMovement2D player;

    [Tooltip("Optional. If assigned, Fire button can trigger Animator 'Fire'.")]
    public PlayerAnimatorBridge animatorBridge;

    [Tooltip("Optional. If assigned, Fire button spawns VFX at FirePoint (eye).")]
    public PlayerFire2D fire;

    [Tooltip("Optional. If assigned, Fire queues a projectile shot to spawn on Release animation event.")]
    public PlayerShooter2D shooter;

    [Header("Fire (hold)")]
    [Tooltip("If you hold the Fire button, it will repeat at this interval (seconds). Set 0 to disable repeating.")]
    public float fireRepeatInterval = 0.2f;

    // -1 = left, 0 = no move, 1 = right. Updated by UI button events.
    private float moveX;
    private bool warnedMissingPlayer;
    private bool fireHeld;
    private float fireRepeatTimer;

    void Update()
    {
        if (player == null)
        {
            if (!warnedMissingPlayer)
            {
                warnedMissingPlayer = true;
                Debug.LogWarning($"{nameof(MobileInput)}: '{name}' is missing PlayerMovement2D reference.", this);
            }
            return;
        }

        if (animatorBridge == null)
            animatorBridge = player.GetComponent<PlayerAnimatorBridge>();

        if (fire == null)
            fire = player.GetComponent<PlayerFire2D>();

        if (shooter == null)
        {
            shooter = player.GetComponent<PlayerShooter2D>();
            if (shooter == null)
                shooter = player.GetComponentInChildren<PlayerShooter2D>(true);
        }

        player.SetMoveInput(moveX);

        // Hold-to-fire repeat
        if (fireHeld && fireRepeatInterval > 0f)
        {
            fireRepeatTimer -= Time.deltaTime;
            if (fireRepeatTimer <= 0f)
            {
                DoFire();
                fireRepeatTimer = fireRepeatInterval;
            }
        }
    }

    /// <summary>Set movement direction: -1 left, 0 stop, 1 right.</summary>
    public void SetMove(float x)
    {
        moveX = Mathf.Clamp(x, -1f, 1f);
    }

    /// <summary>Jump once per press.</summary>
    public void JumpPressed()
    {
        if (player != null)
            player.Jump();
    }

    public void FirePressed()
    {
        DoFire();
        if (fireRepeatInterval > 0f)
            fireRepeatTimer = fireRepeatInterval;
    }

    public void SetFireHeld(bool held)
    {
        fireHeld = held;
        if (!held)
            fireRepeatTimer = 0f;
    }

    void DoFire()
    {
        // Re-find shooter on-demand (button can be pressed before Update finds it).
        if (player != null && shooter == null)
            shooter = player.GetComponentInChildren<PlayerShooter2D>(true);

        if (animatorBridge != null)
            animatorBridge.TriggerFire();

        // Prefer using PlayerFire2D (it also queues on the correct FireVfx shooter in Child mode).
        if (fire != null)
        {
            fire.Fire();
            return;
        }

        // Fallback: queue shooter directly if no VFX handler exists.
        if (shooter != null)
            shooter.QueueShot();
    }
}
