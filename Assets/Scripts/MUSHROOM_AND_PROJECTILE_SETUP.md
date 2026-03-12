# Mushroom: moving, getting hit, and attacking

## Changes made in code

- **Patrol:** If **Use Ground Check** is off, the mushroom always moves left/right. Turn it off if it never moves.
- **Player detection:** If **Player Layer** is not set, the mushroom finds the player by tag **"Player"**. Set the tag on **Player_Zigvy** to **Player**.
- **Attack:** Same: works with Player Layer or with tag "Player". **DoAttackHit()** (Animation Event) will damage the player if they have **PlayerHealth2D** (IDamageable).
- **Rigidbody:** If the mushroom does not move, check the Rigidbody2D **Body Type** is **Kinematic** or **Dynamic** (not Static).

---

## Checklist so the mushroom moves left/right

1. **Mushroom** → **Melee Enemy 2D**  
   - **Use Ground Check** = **false** (so it always patrols; turn on later if you add edges).
2. **Mushroom** → **Rigidbody 2D**  
   - **Body Type** = **Kinematic** (or Dynamic with **Gravity Scale** = 0).

---

## Checklist so the projectile hits the mushroom

1. **Layers:** Create a layer named **Enemy** (e.g. Edit → Project Settings → Tags and Layers). In this project **Enemy** is layer index 11.
2. **Mushroom:** Set the mushroom **root** (or the GameObject that has the Collider2D) **Layer** to **Enemy**. If the collider is on a child, either set that child’s layer to **Enemy** or the root’s layer to **Enemy** (Projectile2D also checks parent layers).
3. **Shooter:** On **Player_Zigvy**, the **Player Shooter 2D** component has **Projectile Hit Layers**. This must include **Enemy** (the prefab is set to Enemy). If you use a scene override, ensure Enemy is still included.
4. **Mushroom:** Must have a **Collider 2D** (e.g. Capsule/Circle). **Is Trigger** can be unchecked (solid) so the projectile hits it.
5. **Mushroom:** Must have **Enemy Health 2D** (implements IDamageable so **TakeDamage** is called).
6. **Physics 2D:** Edit → Project Settings → Physics 2D → Layer Collision Matrix: the projectile’s layer (e.g. Default) and **Enemy** must be set to **collide** (checkbox on).

---

## Checklist so the mushroom attacks the player in aggro range

1. **Player_Zigvy:** Set **Tag** to **Player** (Inspector, top).
2. **OR** set **Melee Enemy 2D** → **Player Layer** to the layer your player is on (e.g. **Default** or **Player** if you created it).
3. **Player_Zigvy:** Add **Player Health 2D** and assign **Animator** and **Movement** so the player can receive damage.
4. **Mushroom Attack clip:** Add an **Animation Event** on the tongue impact frame → Function: **DoAttackHit** (from MeleeEnemy2D).

After this, the mushroom should patrol, get hit by the power projectile, and attack the player when in aggro range.
