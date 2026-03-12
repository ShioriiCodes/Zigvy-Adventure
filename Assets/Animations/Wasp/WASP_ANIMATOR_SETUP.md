# Wasp Animator Setup (for WaspEnemyAI)

- **No charge** — only a **fire** animation.
- **Power is separate** — the projectile is a separate prefab (spawned by the script), not part of the wasp sprite.

The wasp Animator only needs these **parameters** (Trigger type):

| Parameter | Type   | Used by       | Purpose              |
|-----------|--------|---------------|----------------------|
| **Attack** | Trigger | WaspEnemyAI   | Idle → fire animation |
| **Hit**    | Trigger | EnemyHealth2D | When wasp takes damage |
| **Die**    | Trigger | EnemyHealth2D | When wasp dies       |

## Steps in Unity

1. Open the **Wasp Animator** (e.g. `wasp-idle_0` or the controller on the wasp prefab).
2. In the **Parameters** panel, add (if missing):
   - `Attack` (Trigger)
   - `Hit` (Trigger)
   - `Die` (Trigger)
3. **Attack flow (no charge):**
   - **Wasp_Idle** → **Wasp_Attack**: add a transition; in the transition **Conditions** add **Attack** (Trigger). No exit time needed on this one.
   - **Wasp_Attack** → **Wasp_Idle**: see "Attack → Idle (Exit Time)" below.
4. **Hit / Die:**
   - **Any State** → **Wasp_Hit**: Condition **Hit** (Trigger).
   - **Any State** → **Wasp_Death**: Condition **Die** (Trigger).
   - **Wasp_Hit** → **Wasp_Idle**: add a transition so the hit animation does not get stuck (see "Fix: Hit animation stuck" below).

**Wasp does not chase** — it only flips to face the player when they are in **aggro range**, and stays in place (turret-style). Unlike the mushroom enemy, the wasp never moves toward the player.

The script spawns the **projectile from a separate prefab** at `attackPoint` (or wasp root). The wasp sprite only plays Idle / Fire / Hit / Death; the “power” visual is the projectile prefab.

---

## How to set Wasp_Attack → Wasp_Idle in the Animator (Exit Time)

1. Open **Window → Animation → Animator** (or double-click the wasp controller).
2. You should see your states (e.g. **Wasp_Idle**, **Wasp_Attack**).
3. **Right-click** the **Wasp_Attack** state → **Make Transition**.
4. Click **Wasp_Idle** so the arrow goes **Wasp_Attack** → **Wasp_Idle**.
5. **Click the transition** (the white arrow) to select it.
6. In the **Inspector**:
   - Leave **Conditions** empty (no trigger — we use Exit Time only).
   - Turn **Has Exit Time** ON (checkbox).
   - Set **Exit Time** to **0.9** (leaves when the fire clip is ~90% done). Use **1.0** to wait for the full clip.
   - **Transition Duration** can be **0.1** or **0.25** so the blend to Idle is quick.

When the Attack clip plays, the Animator will go back to Idle near the end of the clip.

---

## Fix: Hit animation stuck

If the wasp stays on the **Hit** animation after taking damage, the **Wasp_Hit** state has no way to exit. Add a transition back to Idle:

1. In the **Animator** window, **right-click** the **Wasp_Hit** state → **Make Transition**.
2. Click **Wasp_Idle** so the arrow goes **Wasp_Hit** → **Wasp_Idle**.
3. **Click that transition** (the white arrow) to select it.
4. In the **Inspector**:
   - Leave **Conditions** empty.
   - Turn **Has Exit Time** ON.
   - Set **Exit Time** to **0.9** or **1.0** (so it leaves when the hit clip is done).
   - **Transition Duration** can be **0.1** or **0.15** so it snaps back to Idle quickly.

Also make sure the **Wasp_Hit** clip is **not** set to loop: in the Animation clip import or the state, disable **Loop Time** for the hit clip so it plays once and then the transition runs.

---

## Syncing attack animation with reload time

So the fire animation and the "reload" (cooldown) stay in sync:

1. **Set Attack Duration**  
   On **WaspEnemyAI**, set **Attack Duration** to the length of your fire clip in seconds (e.g. if the clip is 1.2 s long, use `1.2`). The script uses this so the attack state lasts as long as the animation.

2. **Animation Event at end of fire clip (recommended)**  
   On the **last frame** of your **Wasp_Attack** (fire) clip, add an **Animation Event** and call **OnAttackAnimationComplete** on **WaspEnemyAI**. That makes the script end the attack and start the cooldown exactly when the animation finishes, so reload is always in sync.

---

## Projectile facing (power going the right way)

The projectile always moves toward the player. If its **sprite** looks flipped when going left vs right:

- On the **WaspProjectile** component (on the projectile prefab), set **Sprite Rotation Offset** (degrees).  
  - If the sprite is drawn pointing **right**, use **0**.  
  - If it points **left**, use **180**.  
  - If it points **up**, use **-90** (or **90** depending on your art).

The projectile is spawned in **world space** and is **not** parented to the wasp, so the wasp’s left/right flip does not affect the projectile.

---

## What is Attack Load?

If your attack animation has a **"load"** part (wasp winding up before the shot), that is just the wind-up inside the same fire clip. The script does not use a separate **Attack Load** parameter — only the **Attack** trigger to go Idle → fire state.

- If you have a parameter named **Attack Load** (Float/Bool): **WaspEnemyAI** does not set it. You can leave it unused or use it in a blend tree.
- To spawn the projectile exactly when the wasp "shoots" in the animation: add an **Animation Event** on that frame of the fire clip and call **FireProjectile()** on **WaspEnemyAI**; then the projectile spawns at that moment instead of after `attackDuration`.

---

## Check

- Select the wasp in the scene or prefab. If the Animator is missing **Attack**, the Console will show a warning from `WaspEnemyAI`.

---

## Die animation not destroying the enemy

If the wasp (or any enemy) plays the Die animation but the GameObject never disappears:

1. **Animation Event (recommended)**  
   On the **last frame** of the **Wasp_Death** (Die) clip, add an **Animation Event** and set the function to **DestroySelf** on **EnemyHealth2D**. The enemy will be destroyed when the clip finishes.

2. **Auto-destroy fallback**  
   On the wasp prefab, select the root object and find **EnemyHealth2D**. Set **Destroy After Death Seconds** to the length of your death clip (e.g. **1** or **1.5**). The enemy will be destroyed after that many seconds when it dies, even if you do not add an Animation Event.

---

## Wasp not showing when played

If the wasp is visible in the editor but disappears in Play mode:

1. **Scale** — The script no longer uses a zero scale. Ensure the wasp prefab/object has **Transform Scale** not (0,0,0). If the wasp is a **child** of an object with scale (0,0,0), it will be invisible; move it or fix the parent scale.
2. **Active** — In the Hierarchy, ensure the wasp GameObject (and its parent) have the checkbox **enabled** when the scene runs.
3. **SpriteRenderer** — On the wasp or its child, ensure **Sprite Renderer** is enabled and has a **Sprite** assigned.
4. **Camera** — In the Main Camera, **Culling Mask** must include the layer the wasp is on (e.g. Default or Enemy).
5. **Position** — The wasp must be within the camera view; if it starts far off-screen it will not be seen until the camera moves.
