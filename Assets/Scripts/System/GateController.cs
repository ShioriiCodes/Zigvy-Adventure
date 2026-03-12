using UnityEngine;

/// <summary>
/// Invisible gate: blocks the player with a collider until the stage is complete.
/// Open() disables the collider so the player can pass. No sprite or animation needed—
/// use an empty GameObject with Collider2D for a seamless 3-slice map.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class GateController : MonoBehaviour
{
    [Header("Optional (for visible gates only)")]
    [Tooltip("Leave empty for invisible gates. If set, plays this trigger when gate opens.")]
    public string openTriggerName = "Open";
    public Animator animator;

    private Collider2D _collider;
    private bool _opened;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>(true);
    }

    /// <summary>Opens the gate: disables the blocking collider. Optionally plays open animation if Animator is set.</summary>
    public void Open()
    {
        if (_opened) return;
        _opened = true;

        if (_collider != null)
            _collider.enabled = false;

        if (animator != null && !string.IsNullOrEmpty(openTriggerName))
            animator.SetTrigger(openTriggerName);
    }
}
