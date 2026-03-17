using UnityEngine;

/// <summary>
/// When the gate opens (stage complete), this object moves UP by a set distance.
/// Use for a boss gate that lifts upward after all non-boss enemies in the stage are defeated.
/// Add to the same GameObject as GateController, or to a child that should slide up.
/// </summary>
public class GateMovesUpWhenOpened : MonoBehaviour
{
    [Header("Gate")]
    [Tooltip("Gate that opens when stage is complete. Leave empty to use GateController on this object.")]
    public GateController gateController;

    [Header("Move up")]
    [Tooltip("Distance in world units to move up when the gate opens.")]
    public float raiseDistance = 4f;
    [Tooltip("Time in seconds to complete the move up.")]
    public float raiseDuration = 0.5f;
    [Tooltip("Color of the raise-distance line in the Scene view (when selected).")]
    public Color gizmoColor = new Color(0.2f, 0.7f, 1f, 0.9f);

    private Vector3 _startPos;
    private bool _moving;
    private float _moveTimer;

    private void Awake()
    {
        if (gateController == null)
            gateController = GetComponent<GateController>();
        if (gateController == null)
            gateController = GetComponentInParent<GateController>();
    }

    private void OnEnable()
    {
        _startPos = transform.position;
        _moving = false;
        _moveTimer = 0f;
        if (gateController != null)
            gateController.OnOpened += OnGateOpened;
    }

    private void OnDisable()
    {
        if (gateController != null)
            gateController.OnOpened -= OnGateOpened;
    }

    private void OnGateOpened()
    {
        _startPos = transform.position;
        _moving = true;
        _moveTimer = 0f;
    }

    private void Update()
    {
        if (!_moving) return;
        if (raiseDuration <= 0f)
        {
            transform.position = _startPos + Vector3.up * raiseDistance;
            _moving = false;
            return;
        }

        _moveTimer += Time.deltaTime;
        float t = Mathf.Clamp01(_moveTimer / raiseDuration);
        transform.position = Vector3.Lerp(_startPos, _startPos + Vector3.up * raiseDistance, t);
        if (t >= 1f)
            _moving = false;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 from = Application.isPlaying ? _startPos : transform.position;
        Vector3 to = from + Vector3.up * raiseDistance;
        Gizmos.color = gizmoColor;
        Gizmos.DrawLine(from, to);
        Gizmos.DrawWireSphere(to, 0.2f);
    }
}

