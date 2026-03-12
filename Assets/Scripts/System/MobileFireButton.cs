using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Attach to BtnFire to trigger Fire.
/// Supports tap and optional hold-to-fire (via MobileInput.fireRepeatInterval).
/// </summary>
public class MobileFireButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public MobileInput input;

    private bool warnedMissingInput;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (input == null)
        {
            if (!warnedMissingInput)
            {
                warnedMissingInput = true;
                Debug.LogWarning($"{nameof(MobileFireButton)}: '{name}' missing MobileInput reference.", this);
            }
            return;
        }

        input.FirePressed();
        input.SetFireHeld(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (input != null) input.SetFireHeld(false);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (input != null) input.SetFireHeld(false);
    }

    void OnDisable()
    {
        if (input != null) input.SetFireHeld(false);
    }
}

