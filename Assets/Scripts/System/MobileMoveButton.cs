using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Attach to a UI Button (Image) to drive left/right movement while held.
/// Uses pointer events so no EventTrigger setup is required.
/// </summary>
public class MobileMoveButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [Tooltip("Set to -1 for Left, +1 for Right.")]
    public float direction = -1f;

    [Tooltip("Reference to the MobileInput manager in the scene.")]
    public MobileInput input;

    private bool warnedMissingInput;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (input == null)
        {
            WarnMissingInput();
            return;
        }

        input.SetMove(direction);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (input == null)
        {
            WarnMissingInput();
            return;
        }

        input.SetMove(0f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (input == null)
        {
            WarnMissingInput();
            return;
        }

        input.SetMove(0f);
    }

    void OnDisable()
    {
        // If the button gets disabled while held, stop movement.
        if (input != null)
            input.SetMove(0f);
    }

    void WarnMissingInput()
    {
        if (warnedMissingInput) return;
        warnedMissingInput = true;
        Debug.LogWarning($"{nameof(MobileMoveButton)}: '{name}' is missing MobileInput reference.", this);
    }
}

