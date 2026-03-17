using UnityEngine;

/// <summary>
/// Passive floating spirit (Santelmo). Stays idle in place with optional bob/float.
/// Uses Idle, Hit, and optional Die animation. EnemyHealth2D triggers "Die"; use destroyAfterDeathSeconds
/// or an Animation Event on the Die clip (DestroySelf) so the death animation plays before the object is removed.
/// Requires EnemyHealth2D, ContactDamage2D, and EnemyDeathReporter.
/// </summary>
[RequireComponent(typeof(EnemyHealth2D))]
public class SantelmoIdleEnemy : MonoBehaviour
{
    [Header("Floating")]
    [Tooltip("Enable gentle vertical bob (floating spirit effect).")]
    public bool useFloating = true;
    [Tooltip("Speed of the float cycle.")]
    public float floatSpeed = 2f;
    [Tooltip("Vertical amplitude in world units.")]
    public float floatAmplitude = 0.1f;

    private float _baseY;
    private EnemyHealth2D _health;

    private void Awake()
    {
        _health = GetComponent<EnemyHealth2D>();
    }

    private void OnEnable()
    {
        if (_health != null)
            _health.OnDeath += OnSantelmoDeath;
    }

    private void OnDisable()
    {
        if (_health != null)
            _health.OnDeath -= OnSantelmoDeath;
    }

    private void Start()
    {
        _baseY = transform.position.y;
    }

    private void Update()
    {
        if (_health != null && _health.IsDead) return; // stop floating when dead so death animation is visible
        if (!useFloating) return;

        Vector3 p = transform.position;
        p.y = _baseY + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = p;
    }

    private void OnSantelmoDeath()
    {
        // Do not destroy here — let EnemyHealth2D handle it after the death animation
        // (destroyAfterDeathSeconds or Animation Event on Die clip calling DestroySelf).
    }
}
