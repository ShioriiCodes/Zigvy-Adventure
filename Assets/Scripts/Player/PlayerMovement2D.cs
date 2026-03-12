using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody2D))]
[DefaultExecutionOrder(-100)]
public class PlayerMovement2D : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 8f;

    [Header("Jump")]
    public float jumpForce = 14f;
    public int maxJumps = 2; // 2 = one normal jump + one double jump
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    [Header("Input")]
    [Tooltip("If true: use keyboard (Horizontal + Space) in editor. If false: movement only from mobile buttons.")]
    public bool useKeyboardForTesting = true;

    [Header("Physics Safety")]
    [Tooltip("If Rigidbody2D gravity is <= 0 at runtime, it will be set to this value.")]
    public float defaultGravityScale = 3f;
    [Tooltip("If Physics2D.gravity Y is >= 0 (upward/none), optionally auto-fix it to be downward.")]
    public bool autoFixGlobalGravity = true;
    [Tooltip("If auto-fixing and gravity Y is 0, set it to this downward value.")]
    public float defaultGlobalGravityY = -9.81f;
    [Tooltip("If the player starts intersecting ground colliders, it will be nudged upward until clear.")]
    public int initialOverlapMaxIterations = 25;
    public float initialOverlapStep = 0.02f;

    private Rigidbody2D rb;
    private int jumpsLeft;
    private Collider2D col;

    private float externalMoveX;
    private float moveX;
    private bool jumpRequested;
    private bool prevGrounded;
    private float lastJumpTime = -999f;
    private const float JumpRequestCooldown = 0.2f;

    private bool warnedMissingGroundCheck;
    private bool warnedGroundLayer;
    private bool warnedMissingCollider;

    private readonly Collider2D[] overlapResults = new Collider2D[8];

    /// <summary> -1 = facing left, 1 = facing right. Used for scale flip. </summary>
    public int FacingDirection { get; private set; } = 1;

    public bool IsGrounded { get; private set; }
    public bool IsDoubleJumping { get; private set; }
    public int JumpsLeft { get { return jumpsLeft; } }

    [Header("Debug (read-only)")]
    [SerializeField] private bool debugGrounded;
    [SerializeField] private bool debugOverlapGrounded;
    [SerializeField] private bool debugTouchingGrounded;
    [SerializeField] private float debugRbVelY;
    [SerializeField] private int debugJumpsLeft;
    [SerializeField] private Vector2 debugGroundCheckPos;
    [SerializeField] private float debugGroundCheckRadius;
    [SerializeField] private int debugGroundLayerMaskValue;

    /// <summary> When false, movement and jump are disabled (e.g. hit, death). </summary>
    public bool CanMove { get; set; } = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        // Global gravity sanity check (common cause of "floating up").
        if (Physics2D.gravity.y >= 0f)
        {
            if (autoFixGlobalGravity)
            {
                float newY = (Physics2D.gravity.y == 0f) ? defaultGlobalGravityY : -Mathf.Abs(Physics2D.gravity.y);
                if (newY >= 0f) newY = -9.81f;

                Debug.LogWarning(
                    $"{nameof(PlayerMovement2D)}: Physics2D.gravity is {Physics2D.gravity} (upward/none). Auto-fixing to (x={Physics2D.gravity.x}, y={newY}). " +
                    $"You can also fix this in Project Settings > Physics 2D > Gravity.",
                    this
                );

                Physics2D.gravity = new Vector2(Physics2D.gravity.x, newY);
            }
            else
            {
                Debug.LogWarning(
                    $"{nameof(PlayerMovement2D)}: Physics2D.gravity is {Physics2D.gravity} (upward/none). This will make the player rise. " +
                    $"Fix in Project Settings > Physics 2D > Gravity (Y should be negative).",
                    this
                );
            }
        }

        // Defensive physics setup (prevents "floating up" from invalid gravity / rotation).
        if (rb != null)
        {
            if (rb.gravityScale <= 0f)
            {
                Debug.LogWarning($"{nameof(PlayerMovement2D)}: '{name}' Rigidbody2D gravityScale is {rb.gravityScale}. Setting to {defaultGravityScale}.", this);
                rb.gravityScale = defaultGravityScale;
            }

            rb.constraints |= RigidbodyConstraints2D.FreezeRotation;

            if (rb.bodyType != RigidbodyType2D.Dynamic)
                Debug.LogWarning($"{nameof(PlayerMovement2D)}: '{name}' Rigidbody2D Body Type is {rb.bodyType}. Player should usually be Dynamic.", this);
        }

        // Extra diagnostic: constant forces will cause continuous drifting/floating.
        ConstantForce2D cf = GetComponent<ConstantForce2D>();
        if (cf != null)
        {
            if (Mathf.Abs(cf.force.x) > 0.001f || Mathf.Abs(cf.force.y) > 0.001f)
                Debug.LogWarning($"{nameof(PlayerMovement2D)}: '{name}' has ConstantForce2D force={cf.force}. This can make the player drift/float.", this);
            if (Mathf.Abs(cf.relativeForce.x) > 0.001f || Mathf.Abs(cf.relativeForce.y) > 0.001f)
                Debug.LogWarning($"{nameof(PlayerMovement2D)}: '{name}' has ConstantForce2D relativeForce={cf.relativeForce}. This can make the player drift/float.", this);
        }
    }

    void Start()
    {
        jumpsLeft = maxJumps;
        prevGrounded = CheckGrounded();
        IsGrounded = prevGrounded;
        ResolveInitialOverlapWithGround();
    }

    void Update()
    {
        // Update grounded every frame so Animator can transition immediately on landing.
        UpdateGroundedState();

        // Jump from keyboard (only when keyboard testing is on). Triggers once per press.
        if (useKeyboardForTesting && CanMove && GetKeyboardJumpPressed())
            Jump();

        // Choose keyboard input only when it is actively pressed; otherwise allow mobile to drive input (even in Editor).
        float kbX = useKeyboardForTesting ? GetKeyboardHorizontal() : 0f;
        float chosenX = (useKeyboardForTesting && Mathf.Abs(kbX) > 0.01f) ? kbX : externalMoveX;
        moveX = CanMove ? Mathf.Clamp(chosenX, -1f, 1f) : 0f;

        // Flip player by scale X when moving.
        if (moveX != 0f)
        {
            FacingDirection = moveX > 0f ? 1 : -1;
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * FacingDirection;
            transform.localScale = scale;
        }
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        // Refresh grounded here too (physics can change between Updates).
        UpdateGroundedState();

        // Horizontal movement (physics applies only here).
        Vector2 v = rb.linearVelocity;
        v.x = moveX * moveSpeed;
        rb.linearVelocity = v;

        // Consume jump request once (prevents repeated jumping from held UI).
        if (jumpRequested)
        {
            jumpRequested = false;
            TryJumpInternal();
            lastJumpTime = Time.time;
        }

        // Reset double-jump flag when grounded or falling.
        if (IsGrounded || rb.linearVelocity.y <= 0f)
            IsDoubleJumping = false;

        // Debug snapshots.
        debugRbVelY = rb.linearVelocity.y;
        debugJumpsLeft = jumpsLeft;
    }

    void UpdateGroundedState()
    {
        bool groundedNow = CheckGrounded();
        IsGrounded = groundedNow;

        // Reset jumps ONLY when we LAND (edge detection), not every frame.
        if (groundedNow && !prevGrounded)
        {
            jumpsLeft = maxJumps;
            IsDoubleJumping = false;
        }

        prevGrounded = groundedNow;

        // Debug snapshots.
        debugGrounded = groundedNow;
        debugGroundLayerMaskValue = groundLayer.value;
        debugGroundCheckRadius = groundCheckRadius;
        if (groundCheck != null)
            debugGroundCheckPos = groundCheck.position;
    }

    float GetKeyboardHorizontal()
    {
#if ENABLE_INPUT_SYSTEM
        var k = Keyboard.current;
        if (k == null) return 0f;
        if (k.leftArrowKey.isPressed || k.aKey.isPressed) return -1f;
        if (k.rightArrowKey.isPressed || k.dKey.isPressed) return 1f;
        return 0f;
#else
        return Input.GetAxisRaw("Horizontal");
#endif
    }

    bool GetKeyboardJumpPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var k = Keyboard.current;
        return k != null && k.spaceKey.wasPressedThisFrame;
#else
        return Input.GetButtonDown("Jump");
#endif
    }

    bool CheckGrounded()
    {
        if (groundCheck == null)
        {
            if (!warnedMissingGroundCheck)
            {
                warnedMissingGroundCheck = true;
                Debug.LogWarning($"{nameof(PlayerMovement2D)}: '{name}' is missing GroundCheck reference.", this);
            }
            return false;
        }

        if (groundLayer.value == 0)
        {
            if (!warnedGroundLayer)
            {
                warnedGroundLayer = true;
                Debug.LogWarning($"{nameof(PlayerMovement2D)}: '{name}' groundLayer is not set. Grounding will never be detected.", this);
            }
        }

        // Primary: GroundCheck overlap circle.
        bool overlap = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer) != null;
        debugOverlapGrounded = overlap;
        if (overlap) return true;

        // Fallback: feet collider actually touching ground layers (helps if GroundCheck is mis-positioned).
        bool touching = (col != null && groundLayer.value != 0) && col.IsTouchingLayers(groundLayer);
        debugTouchingGrounded = touching;
        return touching;
    }

    void TryJumpInternal()
    {
        if (jumpsLeft <= 0) return;

        // Double-jump flag: airborne AND already used at least one jump since last grounded.
        bool isDoubleJump = (!IsGrounded && jumpsLeft < maxJumps);

        Vector2 v = rb.linearVelocity;
        v.y = 0f;
        rb.linearVelocity = v;
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        jumpsLeft--;

        IsDoubleJumping = isDoubleJump;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }

    // ----- Public API for mobile buttons -----

    /// <summary> Call from mobile input: x = -1 left, 0 stop, 1 right. Movement applies while button is held. </summary>
    public void SetMoveInput(float x)
    {
        externalMoveX = Mathf.Clamp(x, -1f, 1f);
    }

    /// <summary> Backward compatible alias (older scripts may call Move). </summary>
    public void Move(float x) { SetMoveInput(x); }

    /// <summary> Call from keyboard or mobile jump button. Consumed once in FixedUpdate. </summary>
    public void Jump()
    {
        if (!CanMove) return;
        if (Time.time - lastJumpTime < JumpRequestCooldown) return;
        jumpRequested = true;
    }

    void ResolveInitialOverlapWithGround()
    {
        if (col == null)
        {
            if (!warnedMissingCollider)
            {
                warnedMissingCollider = true;
                Debug.LogWarning($"{nameof(PlayerMovement2D)}: '{name}' has no Collider2D. Can't resolve initial overlaps.", this);
            }
            return;
        }

        if (groundLayer.value == 0) return;

        ContactFilter2D filter = new ContactFilter2D();
        filter.useLayerMask = true;
        filter.layerMask = groundLayer;
        filter.useTriggers = false;

        int iterations = Mathf.Max(0, initialOverlapMaxIterations);
        float step = Mathf.Max(0.0001f, initialOverlapStep);

        for (int i = 0; i < iterations; i++)
        {
            int count = col.Overlap(filter, overlapResults);
            if (count == 0)
                return;

            transform.position += Vector3.up * step;
        }

        // Still overlapping after attempts.
        if (col.Overlap(filter, overlapResults) > 0)
            Debug.LogWarning($"{nameof(PlayerMovement2D)}: '{name}' still overlaps ground after {iterations} nudges. Check spawn position/colliders.", this);
    }
}
