using UnityEngine;

/// <summary>
/// Moves a ground/platform object left and right between two positions.
/// Attach to any ground object (with or without Rigidbody2D). Use Kinematic Rigidbody2D so the player moves with the platform.
/// </summary>
public class MovingPlatformHorizontal : MonoBehaviour
{
    [Header("Horizontal movement")]
    [Tooltip("Distance in world units to move right from the start position (total range is 2 x this).")]
    public float distance = 3f;
    [Tooltip("Speed of movement. Higher = faster travel between ends.")]
    public float speed = 1f;
    [Tooltip("Seconds to pause at the left and right ends before reversing.")]
    public float pauseAtEnds = 1f;
    [Tooltip("If true, start by moving left first instead of right.")]
    public bool startMovingLeft;

    private Vector3 _startPos;
    private Rigidbody2D _rb;
    private int _phase;      // 0 move right, 1 pause at right, 2 move left, 3 pause at left
    private float _phaseTimer;

    private void Awake()
    {
        _startPos = transform.position;
        _rb = GetComponent<Rigidbody2D>();
        _phase = startMovingLeft ? 2 : 0;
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

        if (_phase == 0) // move right
        {
            if (_phaseTimer >= travelTime)
            {
                _phase = 1;
                _phaseTimer = 0f;
            }
            float t = Mathf.Clamp01(_phaseTimer / travelTime);
            return _startPos + Vector3.right * (t * distance * 2f - distance);
        }
        if (_phase == 1) // pause at right
        {
            if (_phaseTimer >= pauseAtEnds)
            {
                _phase = 2;
                _phaseTimer = 0f;
            }
            return _startPos + Vector3.right * distance;
        }
        if (_phase == 2) // move left
        {
            if (_phaseTimer >= travelTime)
            {
                _phase = 3;
                _phaseTimer = 0f;
            }
            float t = Mathf.Clamp01(_phaseTimer / travelTime);
            return _startPos + Vector3.right * (distance - t * distance * 2f);
        }
        // phase 3: pause at left
        if (_phaseTimer >= pauseAtEnds)
        {
            _phase = 0;
            _phaseTimer = 0f;
        }
        return _startPos + Vector3.left * distance;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 start = Application.isPlaying ? _startPos : transform.position;
        Vector3 right = start + Vector3.right * distance;
        Vector3 left = start + Vector3.left * distance;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(left, right);
        Gizmos.DrawWireSphere(right, 0.15f);
        Gizmos.DrawWireSphere(left, 0.15f);
    }
}
