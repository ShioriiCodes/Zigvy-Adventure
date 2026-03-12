using UnityEngine;

public class ParallaxController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    private ParallaxLayer[] layers;
    private Vector3 lastCamPos;
    private bool warnedMissingCamera;

    private void Awake()
    {
        if (cameraTransform == null)
        {
            Camera cam = Camera.main;
            if (cam != null) cameraTransform = cam.transform;
        }

        // Cache once (FindObjectsOfType is obsolete and expensive per-frame).
        layers = Object.FindObjectsByType<ParallaxLayer>(FindObjectsSortMode.None);

        if (cameraTransform != null)
            lastCamPos = cameraTransform.position;
        else
            warnedMissingCamera = true;
    }

    private void LateUpdate()
    {
        if (cameraTransform == null)
        {
            if (!warnedMissingCamera)
            {
                warnedMissingCamera = true;
                Debug.LogWarning($"{nameof(ParallaxController)}: Missing cameraTransform. Assign it in Inspector.", this);
            }
            return;
        }

        Vector3 delta = cameraTransform.position - lastCamPos;
        lastCamPos = cameraTransform.position;

        if (layers == null || layers.Length == 0) return;

        for (int i = 0; i < layers.Length; i++)
        {
            ParallaxLayer layer = layers[i];
            if (layer != null && layer.enabled)
                layer.ApplyParallax(delta);
        }
    }
}