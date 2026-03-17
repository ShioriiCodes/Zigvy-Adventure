using UnityEngine;

/// <summary>
/// Moves a ground/platform object up and down between two positions.
/// Attach to any ground object (with or without Rigidbody2D). Use Kinematic Rigidbody2D so the player moves with the platform.
/// </summary>
public class MovingPlatformVertical : MonoBehaviour
{
    [Header("Vertical movement")]
    [Tooltip("Distance in world units to move up from the start position (total range is 2 x this).")]
    public float distance = 2f;
    [Tooltip("Speed of movement. Higher = faster travel between ends.")]
    public float speed = 1f;
    [Tooltip("Seconds to pause at the top and bottom before reversing.")]
    public float pauseAtEnds = 1f;
    [Tooltip("If true, start by moving down first instead of up.")]
    public bool startMovingDown;

    private Vector3 _startPos;
    private Rigidbody2D _rb;
    private int _phase;      // 0 move to end1, 1 pause at end1, 2 move to end2, 3 pause at end2
    private float _phaseTimer;

    private void Awake()
    {
        _startPos = transform.position;
        _rb = GetComponent<Rigidbody2D>();
        _phase = startMovingDown ? 2 : 0;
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
        float travelTime = distance / Mathf.Max(0.01f, speed);
        _phaseTimer += Time.deltaTime;

        if (_phase == 0) // move up
        {
            if (_phaseTimer >= travelTime)
            {
                _phase = 1;
                _phaseTimer = 0f;
            }
            float t = Mathf.Clamp01(_phaseTimer / travelTime);
            return _startPos + Vector3.up * (t * distance * 2f - distance);
        }
        if (_phase == 1) // pause at top
        {
            if (_phaseTimer >= pauseAtEnds)
            {
                _phase = 2;
                _phaseTimer = 0f;
            }
            return _startPos + Vector3.up * distance;
        }
        if (_phase == 2) // move down
        {
            if (_phaseTimer >= travelTime)
            {
                _phase = 3;
                _phaseTimer = 0f;
            }
            float t = Mathf.Clamp01(_phaseTimer / travelTime);
            return _startPos + Vector3.up * (distance - t * distance * 2f);
        }
        // phase 3: pause at bottom
        if (_phaseTimer >= pauseAtEnds)
        {
            _phase = 0;
            _phaseTimer = 0f;
        }
        return _startPos + Vector3.down * distance;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 start = Application.isPlaying ? _startPos : transform.position;
        Vector3 up = start + Vector3.up * distance;
        Vector3 down = start + Vector3.down * distance;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(down, up);
        Gizmos.DrawWireSphere(up, 0.15f);
        Gizmos.DrawWireSphere(down, 0.15f);
    }
}
