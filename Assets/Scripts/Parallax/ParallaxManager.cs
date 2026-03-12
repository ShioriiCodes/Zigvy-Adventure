using UnityEngine;

public class ParallaxManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    private ParallaxLayer[] layers;
    private Vector3 lastCamPos;
    private bool warnedMissingCamera;

    void Awake()
    {
        if (cameraTransform == null)
        {
            Camera cam = Camera.main;
            if (cam != null) cameraTransform = cam.transform;
        }

        // Cache layers once (no FindObjectsOfType per frame).
        layers = GetComponentsInChildren<ParallaxLayer>(true);

        if (cameraTransform != null)
            lastCamPos = cameraTransform.position;
        else
            warnedMissingCamera = true;
    }

    void LateUpdate()
    {
        if (cameraTransform == null)
        {
            if (!warnedMissingCamera)
            {
                warnedMissingCamera = true;
                Debug.LogWarning($"{nameof(ParallaxManager)}: Missing cameraTransform. Assign it in Inspector.", this);
            }
            return;
        }

        Vector3 camPos = cameraTransform.position;
        Vector3 delta = camPos - lastCamPos;
        lastCamPos = camPos;

        if (layers == null || layers.Length == 0) return;

        for (int i = 0; i < layers.Length; i++)
        {
            ParallaxLayer layer = layers[i];
            if (layer != null && layer.enabled)
                layer.ApplyParallax(delta);
        }
    }
}

