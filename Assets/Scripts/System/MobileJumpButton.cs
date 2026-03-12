using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Attach to a UI Button (Image) to trigger a single jump on press.
/// Uses pointer down so it fires once per tap (no repeat while held).
/// </summary>
public class MobileJumpButton : MonoBehaviour, IPointerDownHandler
{
    [Tooltip("Reference to the MobileInput manager in the scene.")]
    public MobileInput input;

    private bool warnedMissingInput;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (input == null)
        {
            if (!warnedMissingInput)
            {
                warnedMissingInput = true;
                Debug.LogWarning($"{nameof(MobileJumpButton)}: '{name}' is missing MobileInput reference.", this);
            }
            return;
        }

        input.JumpPressed();
    }
}

