using UnityEngine;

/// <summary>
/// When all enemies in the stage are defeated: first the gate obstacle (this object) drops down, then the gate collider is disabled so the player can go to the next stage.
/// Add to the gate obstacle (visual) or same GameObject as GateController. Set GateController.delayColliderDisableSeconds to match this Drop Duration so the collider opens after the obstacle has dropped.
/// </summary>
public class GateMovesDownWhenOpened : MonoBehaviour
{
    [Header("Gate")]
    [Tooltip("Gate that opens when stage is complete. Leave empty to use GateController on this object.")]
    public GateController gateController;

    [Header("Move down")]
    [Tooltip("Distance in world units to move down when the gate opens.")]
    public float dropDistance = 4f;
    [Tooltip("Time in seconds to complete the move down.")]
    public float dropDuration = 0.5f;
    [Tooltip("Color of the drop-distance line in the Scene view (when selected).")]
    public Color dropDistanceGizmoColor = new Color(0.2f, 0.8f, 0.3f, 0.9f);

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
        if (dropDuration <= 0f)
        {
            transform.position = _startPos + Vector3.down * dropDistance;
            _moving = false;
            return;
        }
        _moveTimer += Time.deltaTime;
        float t = Mathf.Clamp01(_moveTimer / dropDuration);
        transform.position = Vector3.Lerp(_startPos, _startPos + Vector3.down * dropDistance, t);
        if (t >= 1f)
            _moving = false;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 from = transform.position;
        Vector3 to = from + Vector3.down * dropDistance;
        Gizmos.color = dropDistanceGizmoColor;
        Gizmos.DrawLine(from, to);
        Gizmos.DrawWireSphere(to, 0.2f);
    }
}
