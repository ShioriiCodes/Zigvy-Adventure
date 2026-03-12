using UnityEngine;

/// <summary>
/// Fire visual helper at FirePoint (Zigvy eye).
/// Supports two workflows:
/// 1) Prefab mode: spawns a VFX prefab at FirePoint.
/// 2) Child mode (no prefab): plays an existing child object (SpriteRenderer+Animator) under FirePoint.
/// </summary>
[DisallowMultipleComponent]
public class PlayerFire2D : MonoBehaviour
{
    [Header("References")]
    public Transform firePoint;
    public PlayerMovement2D movement;

    [Header("VFX")]
    [Tooltip("Optional. Prefab to spawn at FirePoint (muzzle flash / release effect). Leave null to use Child mode.")]
    public GameObject fireVfxPrefab;
    [Tooltip("Optional. Child object with SpriteRenderer+Animator that already sits at FirePoint. Used when prefab is null.")]
    public GameObject fireVfxObject;
    [Tooltip("Seconds before hiding/destroying VFX. In prefab mode: destroys spawned object. In child mode: disables object.")]
    public float vfxLifetime = 0.35f;
    [Tooltip("If true, VFX is parented to FirePoint (sticks to eye).")]
    public bool parentToFirePoint = true;

    [Header("Advanced")]
    [Tooltip("If true, pressing fire will restart the VFX animation even if it's still playing. If false, it only restarts after it finished.")]
    public bool restartWhilePlaying;

    private bool warnedMissingFirePoint;
    private bool warnedMissingPrefab;
    private bool warnedMissingVfxObject;
    private Animator cachedVfxAnimator;

    void Awake()
    {
        if (movement == null) movement = GetComponent<PlayerMovement2D>();
    }

    void Start()
    {
        // If using Child mode, ensure the VFX isn't visible/stuck on its last frame at scene start.
        if (fireVfxPrefab == null)
        {
            if (fireVfxObject == null && firePoint != null)
            {
                Transform t = firePoint.Find("FireVfx");
                if (t != null)
                    fireVfxObject = t.gameObject;
            }

            if (fireVfxObject != null && fireVfxObject.GetComponent<PlayerMovement2D>() == null)
                fireVfxObject.SetActive(false);
        }
    }

    public void Fire()
    {
        if (firePoint == null)
        {
            if (!warnedMissingFirePoint)
            {
                warnedMissingFirePoint = true;
                Debug.LogWarning($"{nameof(PlayerFire2D)}: '{name}' missing FirePoint reference.", this);
            }
            return;
        }

        // Child mode (no prefab): play an existing child VFX object.
        if (fireVfxPrefab == null)
        {
            GameObject vfxObj = fireVfxObject;
            if (vfxObj == null)
            {
                // Try to auto-find a child named "FireVfx" under FirePoint.
                Transform t = firePoint.Find("FireVfx");
                if (t != null)
                    vfxObj = t.gameObject;
            }

            if (vfxObj == null)
            {
                if (!warnedMissingVfxObject)
                {
                    warnedMissingVfxObject = true;
                    Debug.LogWarning($"{nameof(PlayerFire2D)}: '{name}' has no prefab and no child VFX object. " +
                                     $"Assign '{nameof(fireVfxObject)}' or create FirePoint/FireVfx.", this);
                }
                return;
            }

            if (!vfxObj.activeSelf)
                vfxObj.SetActive(true);

            // IMPORTANT: If your Animation Event is on the FireVfx clip, it will call methods on FireVfx.
            // So we queue the shot on the SAME FireVfx object here (prevents "no shot was queued").
            PlayerShooter2D vfxShooter = vfxObj.GetComponent<PlayerShooter2D>();
            if (vfxShooter != null)
                vfxShooter.QueueShot();

            // Cache animator if possible.
            if (cachedVfxAnimator == null || cachedVfxAnimator.gameObject != vfxObj)
                cachedVfxAnimator = vfxObj.GetComponent<Animator>();

            if (cachedVfxAnimator != null)
            {
                // Only restart if finished (prevents hold-to-fire from restarting before the ShootQueued event frame).
                AnimatorStateInfo st = cachedVfxAnimator.GetCurrentAnimatorStateInfo(0);
                bool finished = st.normalizedTime >= 1f && !cachedVfxAnimator.IsInTransition(0);
                if (restartWhilePlaying || finished)
                {
                    cachedVfxAnimator.Play(0, 0, 0f);
                    cachedVfxAnimator.Update(0f);
                }
            }

            ApplyFacingFlip(vfxObj.transform);

            if (vfxLifetime > 0f)
            {
                CancelInvoke(nameof(HideChildVfx));
                fireVfxObject = vfxObj; // store for hide
                Invoke(nameof(HideChildVfx), vfxLifetime);
            }

            return;
        }

        // Prefab mode: spawn and optionally destroy after lifetime.
        Transform parent = parentToFirePoint ? firePoint : null;
        Vector3 pos = firePoint.position;
        Quaternion rot = firePoint.rotation;

        GameObject vfx = Instantiate(fireVfxPrefab, pos, rot, parent);

        ApplyFacingFlip(vfx.transform);

        if (vfxLifetime > 0f)
            Destroy(vfx, vfxLifetime);
    }

    void HideChildVfx()
    {
        if (fireVfxObject == null) return;
        if (fireVfxObject.GetComponent<PlayerMovement2D>() != null)
        {
            Debug.LogWarning($"{nameof(PlayerFire2D)}: Fire Vfx Object is the player root - not disabling! Assign the FireVfx child, not Player_Zigvy.", this);
            return;
        }
        fireVfxObject.SetActive(false);
    }

    void ApplyFacingFlip(Transform vfxTransform)
    {
        if (movement == null) return;

        int face = movement.FacingDirection;
        if (face == 0) return;

        Vector3 s = vfxTransform.localScale;
        s.x = Mathf.Abs(s.x) * (face > 0 ? 1f : -1f);
        vfxTransform.localScale = s;
    }
}

