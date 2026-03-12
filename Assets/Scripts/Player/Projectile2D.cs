using UnityEngine;

/// <summary>
/// Simple 2D projectile that flies straight and handles impact on layers.
/// Works with either Trigger colliders (OnTriggerEnter2D) or non-trigger colliders (OnCollisionEnter2D).
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Collider2D))]
public class Projectile2D : MonoBehaviour
{
    [Header("Settings")]
    public float lifetime = 2f;
    public float damage = 2f;
    public LayerMask hitLayers;
    public bool destroyOnHit = true;

    [Header("Impact VFX (optional)")]
    public GameObject impactVfxPrefab;
    public float impactVfxLifetime = 0.5f;
    public bool parentImpactToHit;
    [Tooltip("If true, impact VFX flips left/right based on projectile travel direction.")]
    public bool flipImpactByVelocity = true;

    [Header("Debug")]
    public bool logHits;

    [SerializeField] private float debugTimeAlive;
    [SerializeField] private string debugLastHit;

    private float timeAlive;
    private bool warnedNoHitLayers;

    void OnEnable()
    {
        timeAlive = 0f;
        debugTimeAlive = 0f;
        debugLastHit = "";
    }

    void Update()
    {
        timeAlive += Time.deltaTime;
        debugTimeAlive = timeAlive;

        if (lifetime > 0f && timeAlive >= lifetime)
        {
            if (GetComponent<PlayerMovement2D>() != null)
                return;
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        HandleHit(other, other != null ? other.ClosestPoint(transform.position) : (Vector2)transform.position);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Collider2D other = collision != null ? collision.collider : null;
        Vector2 point = transform.position;
        if (collision != null && collision.contactCount > 0)
            point = collision.GetContact(0).point;

        HandleHit(other, point);
    }

    void HandleHit(Collider2D other, Vector2 point)
    {
        if (other == null) return;

        if (hitLayers.value == 0)
        {
            if (!warnedNoHitLayers)
            {
                warnedNoHitLayers = true;
                Debug.LogWarning($"{nameof(Projectile2D)}: '{name}' hitLayers is not set, projectile will not register impacts.", this);
            }
            return;
        }

        // Accept hit if this object or any parent is on a hit layer (handles collider-on-child).
        int otherLayer = other.gameObject.layer;
        Transform check = other.transform;
        bool layerMatch = false;
        while (check != null)
        {
            if ((hitLayers.value & (1 << check.gameObject.layer)) != 0)
            {
                layerMatch = true;
                break;
            }
            check = check.parent;
        }
        if (!layerMatch)
            return;

        debugLastHit = other.name;
        if (logHits)
            Debug.Log($"{nameof(Projectile2D)} '{name}': Hit '{other.name}' (layer {LayerMask.LayerToName(otherLayer)})", this);

        IDamageable damageable = other.GetComponent<IDamageable>();
        if (damageable == null)
            damageable = other.GetComponentInParent<IDamageable>();
        if (damageable != null)
            damageable.TakeDamage(damage);

        if (impactVfxPrefab != null)
        {
            Transform parent = parentImpactToHit ? other.transform : null;
            GameObject vfx = Instantiate(impactVfxPrefab, point, Quaternion.identity, parent);

            if (flipImpactByVelocity)
                ApplyFacing(vfx.transform);

            if (impactVfxLifetime > 0f)
                Destroy(vfx, impactVfxLifetime);
        }

        if (destroyOnHit)
        {
            if (GetComponent<PlayerMovement2D>() != null)
                return;
            Destroy(gameObject);
        }
    }

    void ApplyFacing(Transform vfxTransform)
    {
        if (vfxTransform == null) return;

        float dir = 0f;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
            dir = rb.linearVelocity.x;

        if (Mathf.Abs(dir) < 0.001f)
            dir = transform.localScale.x;

        if (Mathf.Abs(dir) < 0.001f)
            return;

        // Prefer sprite flip if present.
        SpriteRenderer sr = vfxTransform.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.flipX = dir < 0f;
            return;
        }

        Vector3 s = vfxTransform.localScale;
        s.x = Mathf.Abs(s.x) * (dir < 0f ? -1f : 1f);
        vfxTransform.localScale = s;
    }
}

