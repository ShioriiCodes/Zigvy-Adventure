using UnityEngine;

/// <summary>
/// Kapre boss power projectile: moves toward a target position, damages PlayerHealth2D on hit, destroys on ground or timeout.
/// Call LaunchToward(worldPosition) after spawn. Uses trigger collider. Does not modify Projectile2D or other systems.
/// </summary>
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class KapreProjectile : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 8f;
    public float spriteRotationOffset;
    [Tooltip("Rotate and flip sprite to face direction of travel.")]
    public bool faceDirectionOfTravel = true;

    [Header("Damage")]
    [Tooltip("Damage passed to PlayerHealth2D.TakeDamage. Each point = 1 heart lost in the heart UI (e.g. 2 = two hearts). Set this on the PREFAB.")]
    public float damage = 2f;

    [Header("Lifetime")]
    public float lifetime = 4f;

    [Header("Layers")]
    [Tooltip("Layers that destroy the projectile (e.g. Ground).")]
    public LayerMask groundLayer;

    private Rigidbody2D _rb;
    private SpriteRenderer _sprite;
    private float _spawnTime;
    private bool _launched;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        if (_rb != null)
            _rb.gravityScale = 0f;
        _sprite = GetComponent<SpriteRenderer>();
        if (_sprite == null) _sprite = GetComponentInChildren<SpriteRenderer>(true);
        Collider2D c = GetComponent<Collider2D>();
        if (c != null)
            c.isTrigger = true;
    }

    private void OnEnable()
    {
        _spawnTime = Time.time;
        _launched = false;
    }

    /// <summary>Call after Instantiate to set velocity toward a world position (e.g. player).</summary>
    public void LaunchToward(Vector2 worldPosition)
    {
        if (_rb == null) _rb = GetComponent<Rigidbody2D>();
        if (_rb == null) return;
        Vector2 dir = (worldPosition - (Vector2)transform.position).normalized;
        if (dir.sqrMagnitude < 0.01f) dir = Vector2.right;
        _rb.linearVelocity = dir * speed;
        SetRotationToDirection(dir);
        _launched = true;
    }

    private void SetRotationToDirection(Vector2 dir)
    {
        if (!faceDirectionOfTravel) return;
        // Assume the sprite artwork points LEFT by default.
        // We rotate around so that:
        // - moving left  (dir.x < 0)  => sprite points left
        // - moving right (dir.x > 0)  => sprite points right
        //
        // Adding 180° converts Unity's 0°=right reference into 0°=left for the art.
        float angleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 180f + spriteRotationOffset;
        transform.rotation = Quaternion.Euler(0f, 0f, angleDeg);
    }

    private void Update()
    {
        if (lifetime > 0f && Time.time - _spawnTime >= lifetime)
            Destroy(gameObject);
        if (_launched && _rb != null && _rb.linearVelocity.sqrMagnitude > 0.01f)
            SetRotationToDirection(_rb.linearVelocity.normalized);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null) return;

        PlayerHealth2D player = other.GetComponent<PlayerHealth2D>();
        if (player == null) player = other.GetComponentInParent<PlayerHealth2D>();
        if (player != null)
        {
            player.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        if (groundLayer != 0 && ((1 << other.gameObject.layer) & groundLayer) != 0)
            Destroy(gameObject);
        else if (other.CompareTag("Player"))
        {
            player = other.GetComponentInParent<PlayerHealth2D>();
            if (player != null) player.TakeDamage(damage);
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision == null || collision.collider == null) return;
        GameObject other = collision.gameObject;
        PlayerHealth2D player = other.GetComponent<PlayerHealth2D>();
        if (player == null) player = other.GetComponentInParent<PlayerHealth2D>();
        if (player != null)
        {
            player.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }
        if (groundLayer != 0 && ((1 << other.layer) & groundLayer) != 0)
            Destroy(gameObject);
    }
}
