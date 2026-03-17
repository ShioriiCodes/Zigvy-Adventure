# Kapre Boss Setup (KapreBossAI + KapreProjectile)

The Kapre boss uses the same logic as the Wasp: detect player within range (9 units), play attacking animation, release a power projectile, cooldown, repeat. It uses **EnemyHealth2D** (Hit/Die), **EnemyDeathReporter**, and does not modify existing combat systems.

---

## 1. Systems Used (do not modify)

| System | Role |
|--------|------|
| **EnemyHealth2D** | HP, invuln, hit lock; sets Animator triggers **Hit** and **Die**; fires **OnDeath**. |
| **PlayerHealth2D** | Receives damage from KapreProjectile via `TakeDamage(damage)`. |
| **ContactDamage2D** | Optional on boss for touch damage (same as other enemies). |
| **EnemyDeathReporter** | Subscribes to `EnemyHealth2D.OnDeath`; reports to LevelObjective_KillAll and StageEnemyCounter. |
| **Projectile2D** | Not used by Kapre; Kapre uses **KapreProjectile** which damages PlayerHealth2D directly. |

Enemy death/damage flow: **EnemyHealth2D.TakeDamage** → Hit/Die triggers → **OnDeath** → **EnemyDeathReporter** notifies objectives. Projectile damage: **KapreProjectile** OnTrigger/OnCollision → **PlayerHealth2D.TakeDamage(damage)**.

---

## 2. Animations

Use these clips in the Kapre Animator:

| Clip | Purpose |
|------|---------|
| **kapre-attacking** | Ranged attack; script sets **Attack** trigger. Optional: Animation Event to call `FireProjectile()` when power is released, and `OnAttackAnimationComplete()` on last frame. |
| **kapre-hit** | Played by EnemyHealth2D when boss takes damage (**Hit** trigger). |
| **kapre-die** | Played when HP reaches 0 (**Die** trigger). Use Animation Event to call `DestroySelf()` on EnemyHealth2D, or set **Destroy After Death Seconds** on EnemyHealth2D. |
| **kapre-power** | Visual for the **projectile prefab** (KapreProjectile), not a state on the boss. The boss only has Idle / Attacking / Hit / Die. |

---

## 3. Animator setup

1. Open the **Kapre Animator** (on the boss prefab or in Assets/Animations/Kapre).
2. Add **Parameters** (Trigger type):
   - **Attack** — used by KapreBossAI for attacking.
   - **Hit** — used by EnemyHealth2D when damaged.
   - **Die** — used by EnemyHealth2D when killed.

3. **States and transitions:**
   - **Kapre_Idle** (or default state).
   - **Kapre_Attacking** — clip: `kapre-attacking`.
   - **Kapre_Hit** — clip: `kapre-hit`.
   - **Kapre_Die** — clip: `kapre-die`.

4. **Transitions:**
   - **Any State** → **Kapre_Hit**: Condition **Hit** (Trigger). **Important:** Uncheck **Has Exit Time** and set **Transition Duration** to **0** so the Hit trigger can interrupt immediately (see “Hit animation not triggering” below).
   - **Any State** → **Kapre_Die**: Condition **Die** (Trigger). Same: **Has Exit Time** OFF, **Transition Duration** 0 so Die interrupts immediately.
   - **Kapre_Idle** → **Kapre_Attacking**: Condition **Attack** (Trigger).
   - **Kapre_Attacking** → **Kapre_Idle**: no condition; **Has Exit Time** ON, Exit Time ~0.9–1.0, short Transition Duration (e.g. 0.1).
   - **Kapre_Hit** → **Kapre_Idle**: **Has Exit Time** ON so hit doesn’t get stuck (Exit Time ~0.9, Transition Duration ~0.1). Ensure `kapre-hit` is not looping.

5. **Optional Animation Events on kapre-attacking:**
   - At the frame when the “power” is released: call **FireProjectile** on **KapreBossAI**.
   - On the last frame: call **OnAttackAnimationComplete** on **KapreBossAI** so cooldown matches the clip length.

---

## 4. Prefab structure

### Boss prefab (e.g. `Enemy_KapreBoss`)

| Component / Child | Notes |
|-------------------|--------|
| **Transform** | Position in level. |
| **SpriteRenderer** | Kapre sprite. |
| **Animator** | Controller with Attack, Hit, Die; states above. |
| **Collider2D** | e.g. CapsuleCollider2D or BoxCollider2D; **Is Trigger** = false if using ContactDamage2D for touch damage. |
| **Rigidbody2D** | Optional; if present, Body Type = Kinematic if boss doesn’t move. |
| **EnemyHealth2D** | maxHP, invulnTime, hitLockTime, destroyAfterDeathSeconds; Animator assigned. Triggers: Hit, Die. |
| **EnemyDeathReporter** | No config; auto-finds EnemyHealth2D, registers with LevelObjective_KillAll. |
| **ContactDamage2D** | Optional; damage amount if boss should hurt player on contact. |
| **KapreBossAI** | aggroRange = 9, attackRange = 9, attackPoint, projectilePrefab = KapreProjectile prefab, attackCooldown, attackDuration, attackTriggerName = "Attack". Assign Animator and Health. |
| **Child: AttackPoint** (empty Transform) | Optional; where projectile spawns (e.g. hand). If missing, projectile spawns at root. |

**Layer:** e.g. **Enemy**. **Tag:** optional (script finds Player by tag or PlayerMovement2D).

### Projectile prefab (e.g. `KapreProjectile`)

| Component | Notes |
|-----------|--------|
| **Transform** | No parent at runtime (spawned by boss). |
| **SpriteRenderer** | e.g. kapre-power sprite. |
| **Rigidbody2D** | Gravity Scale = 0. |
| **Collider2D** | **Is Trigger** = true; used for player/ground. |
| **KapreProjectile** | speed, damage (e.g. 2), lifetime, groundLayer = Ground; faceDirectionOfTravel, spriteRotationOffset as needed. |

**Layer:** e.g. **Projectile** or **Default**. Physics: **Projectile ↔ Player** and **Projectile ↔ Enemy** (or Ground) set to collide as in your project; KapreProjectile ignores the boss via `Physics2D.IgnoreCollision` in KapreBossAI.

---

## 5. Unity Editor setup instructions

### Boss in scene

1. Add the **Enemy_KapreBoss** prefab to the level (or create from scratch with the structure above).
2. Set **Layer** to **Enemy** (or your enemy layer).
3. **EnemyHealth2D:** Assign **Animator**; set **Destroy After Death Seconds** (e.g. 2) if you don’t use an Animation Event on `kapre-die` to call `DestroySelf()`.
4. **KapreBossAI:** Set **Aggro Range** and **Attack Range** to **9**. Assign **Attack Point** (child transform) if used. Assign **Projectile Prefab** to the KapreProjectile prefab. Set **Attack Cooldown** (e.g. 3) and **Attack Duration** to the length of `kapre-attacking` in seconds (or use Animation Event `OnAttackAnimationComplete`). Set **Attack Trigger Name** to `"Attack"`. Assign **Animator** and **Health**.
5. **Physics 2D:** Ensure **Player ↔ Enemy** and **Projectile ↔ Enemy** (and Projectile ↔ Ground) collide as desired; no need to change existing Projectile2D or other systems.

### Projectile prefab

1. Create empty GameObject, name **KapreProjectile**.
2. Add **SpriteRenderer** (assign kapre-power or placeholder sprite).
3. Add **Rigidbody2D**: Gravity Scale = 0.
4. Add **Collider2D** (e.g. CircleCollider2D): **Is Trigger** = true.
5. Add **KapreProjectile** script: set **Damage**, **Speed**, **Lifetime**, **Ground Layer** (e.g. Ground).
6. Save as prefab; assign this prefab to **KapreBossAI → Projectile Prefab**.

### Optional: AttackPoint

1. On the boss GameObject, create empty child **AttackPoint**.
2. Move it to the spawn point (e.g. hand).
3. Assign this transform to **KapreBossAI → Attack Point**.

---

## 6. Quick test checklist

- [ ] Boss has EnemyHealth2D, EnemyDeathReporter, KapreBossAI; Animator has Attack, Hit, Die.
- [ ] KapreBossAI aggro/attack range = 9; projectile prefab assigned; attackPoint optional.
- [ ] KapreProjectile prefab has Rigidbody2D (gravity 0), trigger Collider2D, KapreProjectile script; damage and groundLayer set.
- [ ] Player has tag **Player** (or layer in KapreBossAI playerLayer); Physics 2D allows projectile vs player.
- [ ] Enter Play; get within 9 units: boss faces player, plays attacking, spawns projectile; projectile damages player and is destroyed on hit or ground.
- [ ] Damage boss: hit animation plays; kill boss: die plays, EnemyDeathReporter fires, objective/portal updated if used.

---

## 7. Troubleshooting

### Attack / projectile almost fills the screen (too big)

- On the **KapreBossAI** component, lower **Projectile Scale** (e.g. **0.25**–**0.4**). Default is now **0.35**.
- Optionally scale down the **KapreProjectile prefab** itself: select the prefab, set **Transform → Scale** (e.g. 0.3, 0.3, 0.3). The script multiplies by **Projectile Scale** on top of that, so both affect final size.

### Hit animation not triggering

**EnemyHealth2D** calls `animator.SetTrigger("Hit")` when the boss takes damage. If the hit animation never plays:

1. **Parameter name must be exactly `"Hit"`** (capital H). In the Animator **Parameters** panel, the trigger must be named **Hit** — not "hit", "HitReact", or "Hurt".
2. **EnemyHealth2D → Animator:** The **EnemyHealth2D** component must have the **Animator** reference assigned (same Animator that has the Kapre states). If it’s empty, the script can’t set the trigger.
3. **Any State → Kapre_Hit transition:**  
   - **Conditions:** only **Hit** (Trigger).  
   - **Uncheck "Has Exit Time"** — if this is on, the Animator waits for the current state to reach its exit time before checking the trigger, so Hit often never fires.  
   - Set **Transition Duration** to **0** (or very small) so it switches to Hit right away.
4. **Order of transitions:** If you have both **Any State → Kapre_Hit** and **Any State → Kapre_Die**, both with no exit time, that’s fine; **Die** will override when HP reaches 0.
5. Confirm the boss is actually taking damage (e.g. player power or melee hitting the boss’s collider, layer/physics set so damage is applied).

### Boss damage is 2 but only 1 heart decreases

The heart UI shows **1 heart = 1 HP**. So 2 damage should remove 2 hearts. If only 1 heart disappears, the projectile is only dealing **1 damage**.

- **Fix:** Select the **KapreProjectile prefab** (not the boss). In the **KapreProjectile** component, set **Damage** to **2**. The prefab overrides the script default, so the prefab may still be 1.
- To have the boss take 2 hearts per hit, keep **Damage = 2** on the projectile prefab.
