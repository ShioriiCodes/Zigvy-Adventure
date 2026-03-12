# Zigvy Adventures – Mobile UI Setup Checklist

Use this after adding the mobile control scripts. Build for Android with **Use Keyboard For Testing** turned off on the player.

**Continue in order:** 1 → 2 → 2b (your PNGs in `Assets/UI/Buttons`) → 3 → 4 → 5 → 6 → 7.

---

## 1. Canvas

- [ ] In Hierarchy: **Right‑click → UI → Canvas**
- [ ] Set Canvas **Render Mode** (e.g. Screen Space - Overlay) and **Canvas Scaler** (e.g. Scale With Screen Size, Reference Resolution 1920×1080, Match 0.5) as needed for your game.

---

## 2. Movement buttons (Left / Right)

- [ ] **Right‑click Canvas → UI → Button - TextMeshPro** (or **Button**) three times. Rename to:
  - **BtnLeft**
  - **BtnRight**
  - **BtnJump**
- [ ] Place **BtnLeft** and **BtnRight** on the bottom‑left area of the screen (where the player’s thumb will be).
- [ ] Place **BtnJump** on the bottom‑right (or your preferred side).

---

## 2b. Use your PNG button art

- [ ] **Import PNGs:** Your button PNGs are in **Assets/UI/Buttons**.
- [ ] **Sprite import:** For each PNG, select it in the Project window. In Inspector:
  - **Texture Type** = **Sprite (2D and UI)**.
  - **Sprite Mode** = Single (or Multiple if you use a sprite sheet).
  - Click **Apply**.
- [ ] **Assign to buttons:**
  - Select **BtnLeft** in the Hierarchy. On the **Image** component (on the Button), set **Source Image** to your left-arrow (or left button) sprite.
  - Select **BtnRight**, set **Source Image** to your right-arrow sprite.
  - Select **BtnJump**, set **Source Image** to your jump sprite.
- [ ] **Optional:** To hide the default background and show only your PNG, set the Image **Color** to white (255,255,255) and leave **Raycast Target** checked so taps still work. If your PNG has transparent areas, the button will look like your art only.
- [ ] **Optional:** Remove or hide the **Text** child on each button if you don’t want labels (select the Text child and disable it or clear the text).

---

## 3. EventTrigger on Left and Right (hold to move)

For **BtnLeft** and **BtnRight** only (not Jump):

- [ ] **Create MobileInputManager first** (see step 5) so you can assign it in the Event Trigger.
- [ ] Select **BtnLeft**. In Inspector: **Add Component → Event Trigger**.
- [ ] In Event Trigger, for **Pointer Down**:
  - Click **+** to add an entry.
  - **Drag MobileInputManager from the Hierarchy** into the object field (do **not** leave BtnLeft there — the script is on MobileInputManager).
  - Click the **dropdown that says "No Function"** → **Mobile Input** → **MoveLeftDown**.
- [ ] Add **Pointer Up**: Add New Event Type → Pointer Up → add entry, target = **MobileInputManager**, function: **Mobile Input → MoveUp**.
- [ ] Add **Pointer Exit**: Add New Event Type → Pointer Exit → add entry, target = **MobileInputManager**, function: **Mobile Input → MoveUp**.
- [ ] Repeat for **BtnRight**: Pointer Down → **MobileInputManager** → **MoveRightDown**; Pointer Up and Pointer Exit → **MoveUp**.

**If the dropdown shows "No Function":** The target object is wrong. It must be **MobileInputManager** (the GameObject that has the **Mobile Input** script), not the button. Drag MobileInputManager from the Hierarchy into the event’s object field, then open the dropdown again — you should see **Mobile Input → MoveLeftDown** (or MoveRightDown / MoveUp).

---

## 4. Jump button (tap to jump)

- [ ] Select **BtnJump**.
- [ ] In the Inspector, find the **Button** component (it’s on the same GameObject as the Image). Inside it you’ll see a section called **On Click ()** — that’s the click event list, not a separate component.
- [ ] Under **On Click ()**: Click **+** to add a listener. Drag **MobileInputManager** into the object field. Open the dropdown (where it says "No Function") → **Mobile Input** → **JumpPressed**.

No EventTrigger needed for Jump; the Button’s built-in On Click is enough.

---

## 5. MobileInputManager and MobileInput script

- [ ] Create empty GameObject: **Right‑click in Hierarchy → Create Empty**. Rename to **MobileInputManager**.
- [ ] With **MobileInputManager** selected: **Add Component → Scripts → Mobile Input** (your `MobileInput.cs`).
- [ ] In **Mobile Input** component:
  - **Player**: Drag **Player_Zigvy** (or whatever GameObject has **PlayerMovement2D**) into this field.

---

## 6. Player (Player_Zigvy) – Inspector

- [ ] **PlayerMovement2D**:
  - **Ground Check**: Assign the transform used for ground detection (e.g. empty under feet).
  - **Ground Layer**: Set to the layer your ground/tiles use.
  - **Animator**: Assign Zigvy’s Animator (if not on same object).
  - **Use Keyboard For Testing**:  
    - **Checked** = use keyboard (Horizontal + Space) in Editor.  
    - **Unchecked** = movement only from mobile buttons (use this for Android build).

---

## 7. Android build

- [ ] For device/APK: Set **Use Keyboard For Testing** to **false** on **PlayerMovement2D** (or use a build define to turn it off in builds).
- [ ] Movement works while holding Left/Right; release or PointerExit stops movement. Jump works on tap. No keyboard required on device.

---

## Quick reference – UI events

| UI element   | Where to set it                    | Call                          |
|-------------|-------------------------------------|--------------------------------|
| BtnLeft     | EventTrigger component              | PointerDown → MoveLeftDown     |
| BtnLeft     | EventTrigger component              | PointerUp, PointerExit → MoveUp |
| BtnRight    | EventTrigger component              | PointerDown → MoveRightDown    |
| BtnRight    | EventTrigger component              | PointerUp, PointerExit → MoveUp |
| BtnJump     | Button component → **On Click ()** | JumpPressed                   |
