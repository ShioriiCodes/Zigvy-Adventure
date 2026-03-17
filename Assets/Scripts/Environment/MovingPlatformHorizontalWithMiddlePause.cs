using UnityEngine;

/// <summary>
/// Moves a platform left and right and pauses at the middle for a second (and at left/right).
/// Path: left → middle (pause) → right (pause) → middle (pause) → left (pause) → repeat.
/// Attach to any ground object (with or without Rigidbody2D). Use Kinematic Rigidbody2D so the player moves with the platform.
/// </summary>
public class MovingPlatformHorizontalWithMiddlePause : MonoBehaviour
{
    [Header("Horizontal movement")]
    [Tooltip("Distance in world units from start to right (and start to left). Total range = 2 x this.")]
    public float distance = 2f;
    [Tooltip("Speed when moving between positions.")]
    public float speed = 1f;
    [Tooltip("Seconds to pause at the middle.")]
    public float pauseAtMiddle = 1f;
    [Tooltip("Seconds to pause at the left and right ends.")]
    public float pauseAtEnds = 1f;
    [Tooltip("If true, start from left moving right. If false, start from right moving left.")]
    public bool startFromLeft = true;

    private Vector3 _startPos;   // middle
    private Vector3 _rightPos;
    private Vector3 _leftPos;
    private Rigidbody2D _rb;
    private int _phase;         // 0→1→2→3→4→5→6→7→0: move/pause segments
    private float _phaseTimer;

    private void Awake()
    {
        _startPos = transform.position;
        _rightPos = _startPos + Vector3.right * distance;
        _leftPos = _startPos + Vector3.left * distance;
        _rb = GetComponent<Rigidbody2D>();
        _phase = startFromLeft ? 0 : 4; // 0 = move left→middle, 4 = move right→middle
        _phaseTimer = 0f;
    }

    private void FixedUpdate()
    {
        if (_rb != null && _rb.bodyType == RigidbodyType2D.Kinematic)
            _rb.MovePosition(GetCurrentPosition());
    }

    private void Update()
    {
        if (_rb == null || _rb.bodyType != RigidbodyType2D.Kinematic)
            transform.position = GetCurrentPosition();
    }

    private Vector3 GetCurrentPosition()
    {
        float halfTime = distance / Mathf.Max(0.01f, speed);
        _phaseTimer += Time.deltaTime;

        switch (_phase)
        {
            case 0: // move left → middle
                if (_phaseTimer >= halfTime) { _phase = 1; _phaseTimer = 0f; }
                return Vector3.Lerp(_leftPos, _startPos, Mathf.Clamp01(_phaseTimer / halfTime));
            case 1: // pause at middle
                if (_phaseTimer >= pauseAtMiddle) { _phase = 2; _phaseTimer = 0f; }
                return _startPos;
            case 2: // move middle → right
                if (_phaseTimer >= halfTime) { _phase = 3; _phaseTimer = 0f; }
                return Vector3.Lerp(_startPos, _rightPos, Mathf.Clamp01(_phaseTimer / halfTime));
            case 3: // pause at right
                if (_phaseTimer >= pauseAtEnds) { _phase = 4; _phaseTimer = 0f; }
                return _rightPos;
            case 4: // move right → middle
                if (_phaseTimer >= halfTime) { _phase = 5; _phaseTimer = 0f; }
                return Vector3.Lerp(_rightPos, _startPos, Mathf.Clamp01(_phaseTimer / halfTime));
            case 5: // pause at middle
                if (_phaseTimer >= pauseAtMiddle) { _phase = 6; _phaseTimer = 0f; }
                return _startPos;
            case 6: // move middle → left
                if (_phaseTimer >= halfTime) { _phase = 7; _phaseTimer = 0f; }
                return Vector3.Lerp(_startPos, _leftPos, Mathf.Clamp01(_phaseTimer / halfTime));
            default: // 7: pause at left
                if (_phaseTimer >= pauseAtEnds) { _phase = 0; _phaseTimer = 0f; }
                return _leftPos;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 start = Application.isPlaying ? _startPos : transform.position;
        Vector3 right = start + Vector3.right * distance;
        Vector3 left = start + Vector3.left * distance;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(left, right);
        Gizmos.DrawWireSphere(right, 0.15f);
        Gizmos.DrawWireSphere(left, 0.15f);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(start, 0.2f);
    }
}

