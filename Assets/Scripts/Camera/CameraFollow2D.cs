using UnityEngine;

/// <summary>
/// Makes the camera follow a target (e.g. player) in 2D.
/// Uses LateUpdate so it runs after movement, reducing jitter.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraFollow2D : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("The transform to follow (e.g. Player_Zigvy).")]
    public Transform target;

    [Header("Follow")]
    [Tooltip("Offset from target position (e.g. slightly ahead or above).")]
    public Vector3 offset = new Vector3(0f, 0f, -10f);

    [Tooltip("If > 0, camera smooths toward target. If 0, camera snaps to target every frame.")]
    [Range(0f, 1f)]
    public float smoothTime = 0.2f;

    [Header("Look-ahead (optional)")]
    [Tooltip("When set, camera looks ahead in movement direction so the player sits to one side of the screen.")]
    public PlayerMovement2D playerMovement;
    [Tooltip("How far (world units) the camera looks ahead in the facing direction. Player will be left of center when moving right, right when moving left.")]
    public float lookAheadDistance = 3f;

    [Header("Bounds — limit view to background")]
    [Tooltip("When set, camera is locked to the current stage area. Bounds expand when each stage is completed (StageManager.stageBoundsByIndex). Use this for 3-slice levels so the player doesn't see Stage 2 until Stage 1 is cleared.")]
    public StageManager stageManagerForBounds;
    [Tooltip("Parent object that contains multiple backgrounds. Uses combined bounds of all Renderers (and optionally Collider2Ds) in its hierarchy. Ignored if Stage Manager For Bounds is set.")]
    public Transform boundsFromObject;
    [Tooltip("When using Bounds From Object: also include all Collider2Ds in the hierarchy in the bounds.")]
    public bool boundsObjectIncludeColliders = true;
    [Tooltip("Or assign a single SpriteRenderer / Renderer that covers the play area.")]
    public Renderer boundsFromRenderer;
    [Tooltip("Or use a single 2D collider (e.g. BoxCollider2D) to define the visible area.")]
    public Collider2D boundsFromCollider;
    [Tooltip("If no bounds source is set, use these manual bounds and enable Use Manual Bounds below.")]
    public bool useManualBounds;
    public float boundsMinX = -50f;
    public float boundsMaxX = 50f;
    public float boundsMinY = -50f;
    public float boundsMaxY = 50f;

    private Camera cam;
    private Vector3 velocity;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 goal = target.position + offset;

        if (playerMovement != null && lookAheadDistance > 0f)
            goal.x += lookAheadDistance * playerMovement.FacingDirection;

        goal.z = transform.position.z;

        Vector3 pos;
        if (smoothTime > 0.001f)
        {
            pos = Vector3.SmoothDamp(transform.position, goal, ref velocity, smoothTime, Mathf.Infinity, Time.deltaTime);
            pos.z = transform.position.z;
        }
        else
        {
            pos = goal;
        }

        ApplyBounds(ref pos);
        transform.position = pos;
    }

    private void ApplyBounds(ref Vector3 pos)
    {
        float minX, maxX, minY, maxY;

        Bounds combined;
        if (stageManagerForBounds != null && stageManagerForBounds.GetCombinedBoundsForUnlockedStages(out combined))
        {
            GetCameraCenterLimits(combined, out minX, out maxX, out minY, out maxY);
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            pos.y = Mathf.Clamp(pos.y, minY, maxY);
            return;
        }

        if (stageManagerForBounds != null && stageManagerForBounds.GetBoundsForStage(0, out combined))
        {
            GetCameraCenterLimits(combined, out minX, out maxX, out minY, out maxY);
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            pos.y = Mathf.Clamp(pos.y, minY, maxY);
            return;
        }

        if (boundsFromObject != null && GetCombinedBoundsFromObject(boundsFromObject, boundsObjectIncludeColliders, out combined))
        {
            GetCameraCenterLimits(combined, out minX, out maxX, out minY, out maxY);
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            pos.y = Mathf.Clamp(pos.y, minY, maxY);
            return;
        }

        if (boundsFromRenderer != null)
        {
            Bounds worldBounds = boundsFromRenderer.bounds;
            GetCameraCenterLimits(worldBounds, out minX, out maxX, out minY, out maxY);
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            pos.y = Mathf.Clamp(pos.y, minY, maxY);
            return;
        }

        if (boundsFromCollider != null)
        {
            Bounds worldBounds = boundsFromCollider.bounds;
            GetCameraCenterLimits(worldBounds, out minX, out maxX, out minY, out maxY);
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            pos.y = Mathf.Clamp(pos.y, minY, maxY);
            return;
        }

        if (useManualBounds)
        {
            pos.x = Mathf.Clamp(pos.x, boundsMinX, boundsMaxX);
            pos.y = Mathf.Clamp(pos.y, boundsMinY, boundsMaxY);
        }
    }

    /// <summary>
    /// Given world bounds (e.g. background), compute the allowed camera center range so the viewport stays inside.
    /// </summary>
    private void GetCameraCenterLimits(Bounds worldBounds, out float minX, out float maxX, out float minY, out float maxY)
    {
        if (cam == null) cam = GetComponent<Camera>();
        float halfH = cam != null ? cam.orthographicSize : 5f;
        float halfW = (cam != null && cam.orthographic) ? halfH * (cam.aspect > 0f ? cam.aspect : 16f / 9f) : halfH * 16f / 9f;

        minX = worldBounds.min.x + halfW;
        maxX = worldBounds.max.x - halfW;
        minY = worldBounds.min.y + halfH;
        maxY = worldBounds.max.y - halfH;

        if (minX > maxX) { minX = maxX = (minX + maxX) * 0.5f; }
        if (minY > maxY) { minY = maxY = (minY + maxY) * 0.5f; }
    }

    /// <summary>
    /// Computes combined world bounds from all Renderers (and optionally Collider2Ds) under the given transform.
    /// </summary>
    private static bool GetCombinedBoundsFromObject(Transform root, bool includeColliders, out Bounds combined)
    {
        combined = new Bounds(root.position, Vector3.zero);
        bool hasAny = false;

        Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i].bounds.size.sqrMagnitude < 0.0001f) continue;
            if (!hasAny) { combined = renderers[i].bounds; hasAny = true; }
            else combined.Encapsulate(renderers[i].bounds);
        }

        if (includeColliders)
        {
            Collider2D[] colliders = root.GetComponentsInChildren<Collider2D>(true);
            for (int i = 0; i < colliders.Length; i++)
            {
                Bounds b = colliders[i].bounds;
                if (b.size.sqrMagnitude < 0.0001f) continue;
                if (!hasAny) { combined = b; hasAny = true; }
                else combined.Encapsulate(b);
            }
        }

        return hasAny;
    }
}
