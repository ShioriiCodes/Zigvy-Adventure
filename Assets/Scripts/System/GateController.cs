using System;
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

    [Header("Gate obstacle then collider")]
    [Tooltip("When > 0, the gate obstacle drops first (OnOpened fires immediately). The collider is disabled after this delay so the player can go to the next stage only after the obstacle has dropped. Set to your gate drop duration (e.g. 0.5).")]
    public float delayColliderDisableSeconds;

    /// <summary>Fired once when Open() is called. Use for gate drop/move-down scripts.</summary>
    public event Action OnOpened;

    private Collider2D _collider;
    private bool _opened;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
        if (animator == null)
            animator = GetComponentInChildren<Animator>(true);
    }

    /// <summary>Opens the gate: fires OnOpened immediately (gate obstacle drops), then disables the collider now or after delay so the player can pass to the next stage.</summary>
    public void Open()
    {
        if (_opened) return;
        _opened = true;

        // First: notify so gate obstacle can drop (OnOpened fires immediately).
        OnOpened?.Invoke();

        if (animator != null && !string.IsNullOrEmpty(openTriggerName))
            animator.SetTrigger(openTriggerName);

        if (_collider == null) return;
        if (delayColliderDisableSeconds > 0f)
            Invoke(nameof(DisableCollider), delayColliderDisableSeconds);
        else
            _collider.enabled = false;
    }

    private void DisableCollider()
    {
        if (_collider != null)
            _collider.enabled = false;
    }
}
