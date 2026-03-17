using UnityEngine;

/// <summary>
/// Moves a platform up and down and pauses at the middle for a second (and at top/bottom).
/// Path: bottom → middle (pause) → top (pause) → middle (pause) → bottom (pause) → repeat.
/// Attach to any ground object (with or without Rigidbody2D). Use Kinematic Rigidbody2D so the player moves with the platform.
/// </summary>
public class MovingPlatformVerticalWithMiddlePause : MonoBehaviour
{
    [Header("Vertical movement")]
    [Tooltip("Distance in world units from start to top (and start to bottom). Total range = 2 x this.")]
    public float distance = 2f;
    [Tooltip("Speed when moving between positions.")]
    public float speed = 1f;
    [Tooltip("Seconds to pause at the middle.")]
    public float pauseAtMiddle = 1f;
    [Tooltip("Seconds to pause at the top and bottom.")]
    public float pauseAtEnds = 1f;
    [Tooltip("If true, start from bottom moving up. If false, start from top moving down.")]
    public bool startFromBottom = true;

    private Vector3 _startPos;   // middle
    private Vector3 _topPos;
    private Vector3 _bottomPos;
    private Rigidbody2D _rb;
    private int _phase;         // 0→1→2→3→4→5→6→7→0: move/pause segments
    private float _phaseTimer;

    private void Awake()
    {
        _startPos = transform.position;
        _topPos = _startPos + Vector3.up * distance;
        _bottomPos = _startPos + Vector3.down * distance;
        _rb = GetComponent<Rigidbody2D>();
        _phase = startFromBottom ? 0 : 4; // 0 = move bottom→middle, 4 = move top→middle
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
            case 0: // move bottom → middle
                if (_phaseTimer >= halfTime) { _phase = 1; _phaseTimer = 0f; }
                return Vector3.Lerp(_bottomPos, _startPos, Mathf.Clamp01(_phaseTimer / halfTime));
            case 1: // pause at middle
                if (_phaseTimer >= pauseAtMiddle) { _phase = 2; _phaseTimer = 0f; }
                return _startPos;
            case 2: // move middle → top
                if (_phaseTimer >= halfTime) { _phase = 3; _phaseTimer = 0f; }
                return Vector3.Lerp(_startPos, _topPos, Mathf.Clamp01(_phaseTimer / halfTime));
            case 3: // pause at top
                if (_phaseTimer >= pauseAtEnds) { _phase = 4; _phaseTimer = 0f; }
                return _topPos;
            case 4: // move top → middle
                if (_phaseTimer >= halfTime) { _phase = 5; _phaseTimer = 0f; }
                return Vector3.Lerp(_topPos, _startPos, Mathf.Clamp01(_phaseTimer / halfTime));
            case 5: // pause at middle
                if (_phaseTimer >= pauseAtMiddle) { _phase = 6; _phaseTimer = 0f; }
                return _startPos;
            case 6: // move middle → bottom
                if (_phaseTimer >= halfTime) { _phase = 7; _phaseTimer = 0f; }
                return Vector3.Lerp(_startPos, _bottomPos, Mathf.Clamp01(_phaseTimer / halfTime));
            default: // 7: pause at bottom
                if (_phaseTimer >= pauseAtEnds) { _phase = 0; _phaseTimer = 0f; }
                return _bottomPos;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 start = Application.isPlaying ? _startPos : transform.position;
        Vector3 top = start + Vector3.up * distance;
        Vector3 bottom = start + Vector3.down * distance;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(bottom, top);
        Gizmos.DrawWireSphere(top, 0.15f);
        Gizmos.DrawWireSphere(bottom, 0.15f);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(start, 0.2f);
    }
}
