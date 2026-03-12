# Reconnect Zigvy Animation (one player, no duplicates)

You already have the controller and clips. This sets up **one** player in the scene and hooks the Animator back up.

---

## 1. One player in the scene

- In the **Hierarchy**, delete every duplicate **Player_Zigvy** (or Zigvy) so only **one** remains.
- If there is no player at all: drag your **Player_Zigvy prefab** (or the sprite/character) from the **Project** into the Hierarchy **once**. Rename it to **Player_Zigvy** if needed.

---

## 2. Add / assign the Animator

- Select the **single** **Player_Zigvy** in the Hierarchy.
- In the Inspector:
  - If there is **no Animator** component: click **Add Component** → search **Animator** → add it.
  - In the **Animator** component:
    - **Controller**: assign **Zigvy_Controller** (from `Assets/AnimatorControllers/Zigvy_Controller`).
    - Leave **Avatar** empty (for 2D sprite you usually don’t use an Avatar).
    - **Apply Root Motion**: off is fine for this setup.

---

## 3. Point Player Movement 2D at the Animator

- With **Player_Zigvy** still selected, find **Player Movement 2D (Script)**.
- In **Animator**:
  - If the **Animator** is on **Player_Zigvy** itself: drag **Player_Zigvy** from the Hierarchy into this field.
  - If the **Animator** is on a **child** (e.g. a sprite child): drag that **child** into this field.

So the object in **Animator** must be the same GameObject that has the **Animator** component with **Zigvy_Controller**.

---

## 4. Optional: Animator on a child

If you want the Animator on a **child** (e.g. only the sprite):

- Under **Player_Zigvy**, create or use a child (e.g. “ZigvySprite”).
- Put the **Sprite Renderer** (and any visual) on that child.
- Add **Animator** to that **child** and assign **Zigvy_Controller** to it.
- In **Player Movement 2D**, set **Animator** to that **child** (the one with the Animator).

---

## 5. What you already have (no need to recreate)

- **Controller:** `Assets/AnimatorControllers/Zigvy_Controller.controller`  
  Parameters: **Speed**, **Grounded**, **YVelocity**, **DoubleJumping**, **Fire**, **Hit**, **Die**  
  States: Idle, Run, Jump, DoubleJump, Hit, Fire, Death.

- **Clips** in `Assets/Animations/`: Zigvy_Idle, Zigvy_Run, Zigvy_Jump, Zigvy_DoubleJump, Zigvy_Hit, Zigvy_Fire, Zigvy_Death.

---

## 6. MobileInputManager

- Select **MobileInputManager** and set **Player** to your **single** **Player_Zigvy** (the one that has **Player Movement 2D**).

---

After this you should have: one **Player_Zigvy** with **Animator** (Zigvy_Controller) and **Player Movement 2D** (Animator field set), and **MobileInputManager** pointing at that same player. Animations should play when you move and jump.
