# "Still no animation" – checklist

Do these in order. After each step, press Play and see if Idle/Run/Jump play.

---

## 1. Where is the Animator?

- Select **Player_Zigvy** in the Hierarchy.
- In the Inspector, check: do you see an **Animator** component on **Player_Zigvy** itself, or only on a **child** (e.g. "Body" or "Sprite")?
- **PlayerAnimatorBridge** must be on the **same GameObject** that has the Animator with **Controller = Zigvy_Controller**.
  - If the Animator is on a **child**: add **PlayerAnimatorBridge** to that **child** too. On that child’s bridge set **Movement** and **Rb** to the **parent** (Player_Zigvy) – drag Player_Zigvy into those slots.
  - If the Animator is on **Player_Zigvy**: keep **PlayerAnimatorBridge** on Player_Zigvy and leave **Animator / Rb / Movement** assigned (or empty so they auto-find).

---

## 2. Animator component

- On the GameObject that has the Animator:
  - **Controller** must be **Zigvy_Controller** (or your main player controller). If it’s "None", animations will not play.
  - **Enabled** must be checked.

---

## 3. Zigvy_Idle state has a clip

- **Window → Animation → Animator**.
- Select your **player** (the one with the Animator).
- Click the **Zigvy_Idle** state (orange = default). In the Inspector, **Motion** must be set to an **Animation Clip** (e.g. Zigvy_Idle). If it’s "None", the character has nothing to play when idle.

---

## 4. Grounded so Idle/Run can play

- If **Grounded** is always false, the Animator stays in Jump and never goes to Idle/Run.
- On **Player_Zigvy** → **Player Animator Bridge**, enable **Debug Params**.
- Press Play, stand on the ground, and watch the Inspector: **Debug Grounded** should be **true** when standing still. If it’s always false:
  - **PlayerMovement2D**: set **Ground Check** to the transform under the feet (e.g. GroundCheck).
  - **Ground Layer**: set to the layer your ground uses (e.g. "Ground").
  - Make sure ground objects use that layer and have a Collider 2D.

---

## 5. Quick test

- With **Debug Params** enabled on **Player Animator Bridge**, press Play.
- In the Console you should see logs when you land/take off and every second with **Speed**, **Grounded**, **YVel**.
- When standing still: **Grounded** should be true, **Speed** 0 → Idle.
- When moving: **Speed** > 0 → Run.
- When in the air: **Grounded** false → Jump/DoubleJump.

If all of the above are correct and you still see no animation, the problem is likely the **Animator** being on a different object than the **Sprite Renderer** that draws the character, or the clips not targeting that renderer. In that case, put the Animator (and PlayerAnimatorBridge) on the **same** GameObject that has the **Sprite Renderer** you want to animate.
