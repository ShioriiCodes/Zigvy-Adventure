# Zigvy damage + Enemy with no Idle

## 1) Zigvy (player) can take damage

A new script **PlayerHealth2D** was added so the player implements **IDamageable** and can be damaged by the mushroom’s **DoAttackHit()**.

**What to do:**

1. Select **Player_Zigvy** in the Hierarchy.
2. Add component **Player Health 2D (Script)**.
3. Set **Max HP** (e.g. 5) and **Invuln Time** (e.g. 1).
4. Assign **Animator** (same object or child that has the Zigvy Animator).
5. Assign **Movement** (the **Player Movement 2D** on Player_Zigvy).

When the mushroom hits Zigvy, **TakeDamage** runs, **Hit** trigger is set on the Animator, and if HP ≤ 0, **Die** is set and **CanMove** is set to false.  
You can show HP in UI by reading **PlayerHealth2D.CurrentHP** and **maxHP**.  
To respawn, call **PlayerHealth2D.ResetHealth()**.

---

## 2) Mushroom enemy: no Idle, only Patrol

You want the enemy to have **no Idle** state and only be **Patrol** (walking) when not attacking/hit/dead.

**What to do in the Mushroom Animator:**

1. **States:** Keep only **Patrol**, **Attack**, **Hit**, **Die**. Delete or don’t use **Idle**.
2. **Default state:** Set **Patrol** as the default (orange) state.
3. **Transitions:**
   - **Attack → Patrol:** Exit Time ON (e.g. 0.9). No condition. So after the attack clip, it goes back to Patrol.
   - **Hit → Patrol:** Exit Time ON. So after the hit clip, it goes back to Patrol.
   - **Any State → Attack:** Condition **Attack** (trigger). Exit Time OFF.
   - **Any State → Hit:** Condition **Hit** (trigger). Exit Time OFF.
   - **Any State → Die:** Condition **Die** (trigger). Exit Time OFF. No transition out of Die.

When the enemy is moving, **MeleeEnemy2D** sets **Speed** > 0 so the Patrol clip plays. When it’s stopped (attacking, hit, or dead), **Speed** is 0 but the state is still Patrol (or Attack/Hit/Die). So you never need an Idle state.
