using UnityEngine;

/// <summary>
/// Implement on any object that can receive damage (e.g. enemies, player).
/// Projectile2D and melee attacks call TakeDamage when they hit.
/// </summary>
public interface IDamageable
{
    void TakeDamage(float amount);
}
