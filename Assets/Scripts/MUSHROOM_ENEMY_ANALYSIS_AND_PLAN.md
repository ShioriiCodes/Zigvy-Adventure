# Step 1 — Analysis Summary

## A) Projectile2D

- **Collision detection:** Uses both `OnTriggerEnter2D(Collider2D other)` and `OnCollisionEnter2D(Collision2D collision)`. Both funnel into `HandleHit(other, point)`.
- **Method:** `HandleHit(other, point)`:
  - Returns if `hitLayers.value == 0`.
  - Uses `(hitLayers.value & (1 << otherLayer)) == 0` to test if `other.gameObject.layer` is in the mask.
  - Spawns impact VFX if assigned, then `Destroy(gameObject)` if `destroyOnHit`.
- **Layers/tags:** Only **LayerMask hitLayers** is used (no tag checks). Projectile prefab’s **hitLayers** must include the **Enemy** layer so enemies get hit.
- **Damage insertion:** In `HandleHit`, after the layer check and before/with VFX and destroy: get `IDamageable` from `other.GetComponent<IDamageable>()` (or root), and if not null call `TakeDamage(damageAmount)`. Add `public float damage = 1f` to Projectile2D.

## B) Damage interface

- **IDamageable:** Does **not** exist. Create `Assets/Scripts/Combat/IDamageable.cs` with `void TakeDamage(float amount)` (and optional `Vector2 damageSource` for knockback later).

## C) Namespace

- No namespaces used in project; keep scripts in global namespace.

## D) Rigidbody2D

- Project uses **`linearVelocity`** (Unity 6). Melee enemy movement will use `rb.linearVelocity` for horizontal movement.

## E) Layers

- **Player:** Referenced by scripts but not by name; Ground uses **LayerMask groundLayer** (e.g. "Ground"). For enemies: use a layer such as **Enemy** and add it to projectile **hitLayers**. Player layer used for aggro can be a **Player** layer or tag.

---

# Step 2 — Implementation Plan

## New scripts

1. **Assets/Scripts/Combat/IDamageable.cs** – interface `TakeDamage(float amount)`.
2. **Assets/Scripts/Combat/EnemyHealth2D.cs** – HP, invuln, hit lock, Hit/Die triggers, Disable collider on death, `DestroySelf()` for animation event.
3. **Assets/Scripts/Enemies/Melee/MeleeEnemy2D.cs** – patrol (range/waypoints), aggro OverlapCircle, attack cooldown, `DoAttackHit()` for animation event, Animator Speed + Attack, ground/wall raycasts, movement lock when attacking/hit/dead.

## Existing scripts to modify (minimal)

- **Projectile2D.cs:** Add `public float damage = 1f`. In `HandleHit`, after layer check, get `IDamageable` from `other.GetComponent<IDamageable>()` (or `other.GetComponentInParent<IDamageable>()`), call `TakeDamage(damage)` if not null. Keep all existing behavior (VFX, destroy).

## Inspector / setup

- **Enemy prefab:** Rigidbody2D (Kinematic or Dynamic), Collider2D (not trigger for solid, or trigger for overlap), layer **Enemy**. Add **EnemyHealth2D** (maxHP, invuln, hitLock, Animator refs Hit/Die). Add **MeleeEnemy2D** (patrol range, aggro/attack ranges, player layer, ground layer, Animator).
- **Projectile prefab:** **hitLayers** includes **Enemy** (and Ground if desired). Optionally set **damage**.
- **Animator:** Parameters Speed (float), Attack (trigger), Hit (trigger), Die (trigger). States Idle, Patrol, Attack, Hit, Die with transitions as specified.

## Default values (suggested)

- **EnemyHealth2D:** maxHP 3, invulnTime 0.5f, hitLockTime 0.25f.
- **MeleeEnemy2D:** patrol range 3f, aggroRadius 5f, attackRange 1.2f, attackCooldown 1.5f, moveSpeed 2f, playerLayer = Player, groundLayer = Ground.

---

# Step 3 — Implementation

Done. Scripts created:
- `Assets/Scripts/Combat/IDamageable.cs`
- `Assets/Scripts/Combat/EnemyHealth2D.cs`
- `Assets/Scripts/Enemies/Melee/MeleeEnemy2D.cs`
- `Assets/Scripts/Player/Projectile2D.cs` (minimal: added `damage`, and `IDamageable.TakeDamage` in `HandleHit`).

---

# Unity Inspector setup

## Layers
- Create layer **Enemy** (or use existing). Assign enemy GameObject to this layer.
- Create layer **Player** if missing. Assign Player_Zigvy to it.
- **Projectile prefab:** set **Hit Layers** to include **Enemy** (and Ground if you want projectile to disappear on ground). Set **Damage** (e.g. 1).

## Mushroom enemy prefab
1. **Rigidbody2D:** Body Type = Kinematic (or Dynamic with gravity 0). Freeze Rotation Z. Collision Detection = Discrete.
2. **Collider2D:** e.g. Capsule/Circle, not trigger (so projectile can hit). Layer = Enemy.
3. **EnemyHealth2D:** Max HP 3, Invuln Time 0.5, Hit Lock Time 0.25. Assign **Animator** (same object or child).
4. **MeleeEnemy2D:** Patrol Mode Range, Patrol Range 3, Move Speed 2. Aggro Radius 5, Attack Range 1.2. **Player Layer** = Player, **Ground Layer** = Ground. Attack Cooldown 1.5, Attack Damage 1. Assign **Animator**, **Health** (EnemyHealth2D). Ground Check / Wall Check created automatically if null.
5. **Animator:** Controller with states Idle, Patrol, Attack, Hit, Die. Parameters: **Speed** (float), **Attack** (trigger), **Hit** (trigger), **Die** (trigger).

## Animator transitions (short)
- Idle ↔ Patrol: Speed > 0.1 → Patrol, Speed ≤ 0.1 → Idle (Exit Time OFF).
- AnyState → Attack: condition **Attack** trigger, Exit Time OFF.
- Attack → Idle: Exit Time ON (e.g. 0.9).
- AnyState → Hit: condition **Hit** trigger, Exit Time OFF.
- Hit → Idle: Exit Time ON.
- AnyState → Die: condition **Die** trigger, Exit Time OFF. No transitions out of Die.

## Animation events
- On **Attack** clip, at tongue impact frame: call **DoAttackHit()** on the same GameObject (MeleeEnemy2D).
- On **Die** clip, at last frame: call **DestroySelf()** on the same GameObject (EnemyHealth2D).
