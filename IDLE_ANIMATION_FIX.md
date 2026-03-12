# Why the character has no idle animation – checklist

## 1. **Reassign your new clip in the Animator (most common)**

If you **created a new** idle animation (e.g. a new .anim file or a new clip):

- Open **Window → Animation → Animator**.
- Select your **Player** (with the Animator that uses **Player_Zigvy** controller).
- In the **Animator** window, click the **Zigvy_Idle** state (orange = default).
- In the **Inspector**, the state shows **Motion: Zigvy_Idle** (or whatever is there).
- Drag your **new idle animation clip** from the Project onto that **Motion** field (or click the circle and choose the clip).

The controller only uses the clip that is **assigned to the Idle state**. Changing the old .anim file or adding a new clip does not update the controller by itself.

---

## 2. **Idle → Jump on first frame (stuck in Jump)**

Your **Zigvy_Idle** state has a transition: **Grounded = false → Zigvy_Jump**.  
If **Grounded** is false for the first frame (e.g. before ground check runs), the Animator goes straight to **Jump** and you may never see Idle.

**Fix:** Ensure **PlayerMovement2D** runs before **PlayerAnimatorBridge** so ground is detected on the first frame:

- Go to **Edit → Project Settings → Script Execution Order**.
- Add **PlayerMovement2D** and set order to **-100** (or lower).
- Add **PlayerAnimatorBridge** and set order to **0** (or higher).  
So movement (and `IsGrounded`) updates before the animator.

---

## 3. **You replaced the sprites inside the same Idle clip**

If you edited **Zigvy_Idle** and changed the sprites in the Animation window:

- The clip stores references to **sprite sub-assets** (by ID). Replacing or reimporting the texture can change those IDs and the clip can show **missing (pink) or wrong sprites**.
- **Fix:** Re‑key the idle animation: open **Window → Animation**, select the **Zigvy_Idle** clip, and re-assign the correct sprite for each keyframe (or recreate the keyframes with your new sprites).

---

## Quick check in Play mode

1. Select the **Player** in the Hierarchy.
2. In the **Animator** component, check **Apply Root Motion** (usually off for 2D).
3. In the **Animator** window while playing, see which **state is active** (highlighted). If it’s **Zigvy_Jump** or **Zigvy_Run** while standing still, it’s the first-frame Grounded/Speed issue (fix #2) or transition thresholds.
4. On **PlayerAnimatorBridge**, enable **Debug Params** and watch **Speed** and **Grounded** in the Inspector. When standing still, **Speed** should be 0 and **Grounded** true so Idle can play.
