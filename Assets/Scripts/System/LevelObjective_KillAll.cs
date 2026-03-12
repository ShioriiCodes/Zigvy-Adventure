using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Level objective: kill all enemies. When remaining = 0, spawns portal once.
/// Enemies register via EnemyDeathReporter; no FindObjects every frame.
/// </summary>
public class LevelObjective_KillAll : MonoBehaviour
{
    [Header("Objective")]
    [Tooltip("Level index for JSON result (e.g. 1 for Level 1).")]
    public int levelNumber = 1;

    [Header("Portal")]
    [Tooltip("Option B: Prefab to instantiate when all enemies dead. Ignored if Option A (portalExistingInScene) is set.")]
    public GameObject portalPrefab;
    [Tooltip("Where to spawn or move the portal.")]
    public Transform portalSpawnPoint;
    [Tooltip("Option A: Portal already in scene (disabled). When all enemies dead, enabled and moved to portalSpawnPoint. If set, portalPrefab is not used.")]
    public GameObject portalExistingInScene;

    [Header("Optional")]
    [Tooltip("Optional: play when portal spawns. No clip needed for basic setup.")]
    public AudioSource spawnSfx;

    private readonly HashSet<EnemyDeathReporter> _registered = new HashSet<EnemyDeathReporter>();
    private readonly HashSet<EnemyDeathReporter> _killed = new HashSet<EnemyDeathReporter>();
    private bool _portalSpawned;

    /// <summary>Called by EnemyDeathReporter when it enables. Registers this enemy.</summary>
    public void RegisterEnemy(EnemyDeathReporter reporter)
    {
        if (reporter == null) return;
        _registered.Add(reporter);
    }

    /// <summary>Called by EnemyDeathReporter when its enemy dies. One-shot per reporter.</summary>
    public void NotifyEnemyKilled(EnemyDeathReporter reporter)
    {
        if (reporter == null) return;
        if (_killed.Contains(reporter)) return;
        _killed.Add(reporter);

        if (_killed.Count < _registered.Count) return;
        SpawnPortal();
    }

    private void SpawnPortal()
    {
        if (_portalSpawned) return;
        _portalSpawned = true;

        if (portalExistingInScene != null)
        {
            portalExistingInScene.SetActive(true);
            if (portalSpawnPoint != null)
            {
                portalExistingInScene.transform.SetPositionAndRotation(portalSpawnPoint.position, portalSpawnPoint.rotation);
            }
            PortalExitTrigger2D exitTrigger = portalExistingInScene.GetComponentInChildren<PortalExitTrigger2D>(true);
            if (exitTrigger != null)
                exitTrigger.level = levelNumber;
            if (spawnSfx != null)
                spawnSfx.Play();
#if UNITY_EDITOR
            Debug.Log($"[LevelObjective_KillAll] Portal shown (was hidden). All {_registered.Count} enemies defeated.");
#endif
            return;
        }

        if (portalPrefab == null)
        {
            Debug.LogWarning($"{nameof(LevelObjective_KillAll)}: Assign portalPrefab or portalExistingInScene.", this);
            return;
        }
        if (portalSpawnPoint == null)
        {
            Debug.LogWarning($"{nameof(LevelObjective_KillAll)}: portalSpawnPoint not assigned.", this);
            return;
        }

        GameObject portal = Instantiate(portalPrefab, portalSpawnPoint.position, portalSpawnPoint.rotation);

        PortalExitTrigger2D exit = portal.GetComponentInChildren<PortalExitTrigger2D>(true);
        if (exit != null)
            exit.level = levelNumber;

        if (spawnSfx != null)
            spawnSfx.Play();

#if UNITY_EDITOR
        Debug.Log($"[LevelObjective_KillAll] Portal spawned. All {_registered.Count} enemies defeated.");
#endif
    }
}
