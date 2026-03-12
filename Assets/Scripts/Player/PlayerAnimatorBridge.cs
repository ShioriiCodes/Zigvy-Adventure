using UnityEngine;

/// <summary>
/// Dedicated animator sync so animation parameters are always updated reliably.
/// Keeps parameter names exactly as required by the Animator Controller.
/// </summary>
[DisallowMultipleComponent]
[DefaultExecutionOrder(0)]
public class PlayerAnimatorBridge : MonoBehaviour
{
    public const string ParamFire = "Fire";
    public const string ParamHit = "Hit";
    public const string ParamDie = "Die";

    [Header("References")]
    public Animator animator;
    public Rigidbody2D rb;
    public PlayerMovement2D movement;

    [Header("Debug")]
    public bool debugParams;

    [Header("Debug (read-only)")]
    [SerializeField] private float debugSpeed;
    [SerializeField] private bool debugGrounded;
    [SerializeField] private float debugYVelocity;
    [SerializeField] private bool debugDoubleJumping;
    [SerializeField] private int debugJumpsLeft;

    private bool warnedMissingAnimator;
    private bool warnedMissingRb;
    private bool warnedMissingMovement;
    private bool prevGrounded;
    private int prevStateHash;
    private float nextDebugTime;

    void Awake()
    {
        // Animator is often on a sprite child in 2D setups.
        if (animator == null) animator = GetComponent<Animator>();
        if (animator == null) animator = GetComponentInChildren<Animator>(true);

        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (movement == null) movement = GetComponent<PlayerMovement2D>();

        if (movement != null)
            prevGrounded = movement.IsGrounded;

        if (animator != null)
        {
            if (animator.runtimeAnimatorController == null)
                Debug.LogWarning($"{nameof(PlayerAnimatorBridge)}: '{name}' Animator has no Controller assigned (set it to Zigvy_Controller).", this);

            // Avoid animations stopping when off-screen (common confusion during testing).
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        }
    }

    void Update()
    {
        if (animator == null)
        {
            if (!warnedMissingAnimator)
            {
                warnedMissingAnimator = true;
                Debug.LogWarning($"{nameof(PlayerAnimatorBridge)}: '{name}' is missing Animator reference.", this);
            }
            return;
        }

        if (rb == null)
        {
            if (!warnedMissingRb)
            {
                warnedMissingRb = true;
                Debug.LogWarning($"{nameof(PlayerAnimatorBridge)}: '{name}' is missing Rigidbody2D reference.", this);
            }
            return;
        }

        if (movement == null)
        {
            if (!warnedMissingMovement)
            {
                warnedMissingMovement = true;
                Debug.LogWarning($"{nameof(PlayerAnimatorBridge)}: '{name}' is missing PlayerMovement2D reference.", this);
            }
            return;
        }

        if (!animator.enabled)
        {
            Debug.LogWarning($"{nameof(PlayerAnimatorBridge)}: '{name}' Animator component is disabled.", this);
            return;
        }

        Vector2 v = rb.linearVelocity;
        float speed = Mathf.Abs(v.x);
        bool grounded = movement.IsGrounded;

        animator.SetFloat("Speed", speed);
        animator.SetBool("Grounded", grounded);
        animator.SetFloat("YVelocity", v.y);
        animator.SetBool("DoubleJumping", movement.IsDoubleJumping);

        // Debug snapshots (Inspector-visible).
        debugSpeed = speed;
        debugGrounded = grounded;
        debugYVelocity = v.y;
        debugDoubleJumping = movement.IsDoubleJumping;
        debugJumpsLeft = movement.JumpsLeft;

        if (debugParams)
        {
            // Log on landing/takeoff.
            if (grounded != prevGrounded)
            {
                prevGrounded = grounded;
                Debug.Log($"{nameof(PlayerAnimatorBridge)} '{name}': Grounded={grounded} Speed={speed:0.00} YVelocity={v.y:0.00} jumpsLeft={movement.JumpsLeft}", this);
            }

            // Log state changes (helps detect being stuck in Jump).
            AnimatorStateInfo st = animator.GetCurrentAnimatorStateInfo(0);
            int stateHash = st.shortNameHash;
            if (stateHash != prevStateHash)
            {
                prevStateHash = stateHash;
                Debug.Log($"{nameof(PlayerAnimatorBridge)} '{name}': StateHash changed to {stateHash}", this);
            }

            // Throttled periodic log (once per second) while debugging.
            if (Time.unscaledTime >= nextDebugTime)
            {
                nextDebugTime = Time.unscaledTime + 1f;
                Debug.Log($"{nameof(PlayerAnimatorBridge)} '{name}': Speed={speed:0.00} Grounded={grounded} YVel={v.y:0.00} DoubleJumping={movement.IsDoubleJumping} jumpsLeft={movement.JumpsLeft}", this);
            }
        }
    }

    public void TriggerFire()
    {
        if (animator == null)
        {
            if (!warnedMissingAnimator)
            {
                warnedMissingAnimator = true;
                Debug.LogWarning($"{nameof(PlayerAnimatorBridge)}: '{name}' is missing Animator reference.", this);
            }
            return;
        }

        animator.SetTrigger(ParamFire);
    }
}

