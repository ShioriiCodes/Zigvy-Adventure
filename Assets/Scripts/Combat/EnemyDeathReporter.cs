using UnityEngine;

/// <summary>
/// Attach to each enemy. Registers with LevelObjective_KillAll once when enabled;
/// reports death exactly once when EnemyHealth2D dies (via OnDeath event).
/// Safe when enemy is destroyed/disabled after death.
/// </summary>
public class EnemyDeathReporter : MonoBehaviour
{
    [Tooltip("Leave empty to auto-find on this object or parent.")]
    public EnemyHealth2D enemyHealth;

    private LevelObjective_KillAll _objective;
    private bool _reported;

    private void Awake()
    {
        if (enemyHealth == null)
            enemyHealth = GetComponent<EnemyHealth2D>();
        if (enemyHealth == null)
            enemyHealth = GetComponentInParent<EnemyHealth2D>();
    }

    private void OnEnable()
    {
        if (enemyHealth == null) return;

        if (_objective == null)
            _objective = FindFirstObjectByType<LevelObjective_KillAll>();

        if (_objective != null)
            _objective.RegisterEnemy(this);

        enemyHealth.OnDeath += OnEnemyDeath;
    }

    private void OnDisable()
    {
        if (enemyHealth != null)
            enemyHealth.OnDeath -= OnEnemyDeath;
    }

    private void OnEnemyDeath()
    {
        if (_reported) return;
        _reported = true;
        if (_objective != null)
            _objective.NotifyEnemyKilled(this);

        StageEnemyCounter stageCounter = GetComponentInParent<StageEnemyCounter>();
        if (stageCounter != null)
            stageCounter.NotifyEnemyDied();
    }
}
