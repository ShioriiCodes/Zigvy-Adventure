# Player suddenly disappearing – causes and fixes

## Safeguards added in code

- **PlayerFire2D** will not disable an object that has **PlayerMovement2D**. If **Fire Vfx Object** was set to the player by mistake, the player will no longer be turned off and you’ll get a warning in the Console.
- **Projectile2D** will not destroy an object that has **PlayerMovement2D**. If the player had **Projectile2D** on it by mistake (e.g. lifetime 2 seconds), it would have been destroying the player; that is now blocked.

## What to check in your project

### 1. Fire Vfx Object (most likely)

- Select the object that has **Player Fire 2D** (often **Player_Zigvy** or a child).
- In **Player Fire 2D**, look at **Fire Vfx Object**.
- It must be the **FireVfx** child (the small VFX at the eye), **not** **Player_Zigvy**.
- If it points to the player, the script was disabling the player after **Vfx Lifetime** (e.g. 0.35 s). Change it to the **FireVfx** child.

### 2. Projectile2D on the player

- Select **Player_Zigvy** in the Hierarchy.
- In the Inspector, see if **Projectile 2D (Script)** is on it. It should only be on the **projectile prefab** that is spawned when you shoot.
- If **Projectile 2D** is on the player, remove that component from the player. It has a **lifetime** and was destroying the player after a few seconds.

### 3. Projectile prefab reference

- On the object with **Player Shooter 2D** (e.g. **FireVfx**), check **Projectile Prefab**.
- It must be your **power projectile prefab**, not the **Player_Zigvy** prefab. If it was the player prefab, spawning would create a copy of the player that then gets destroyed when the “projectile” lifetime ends.

### 4. Camera / bounds

- If the player is moved or pushed outside the play area (e.g. by a script or physics), it can look like they “disappeared”. Check **CameraFollow2D** and any moving platforms or one-way colliders.

After fixing, the new safeguards will prevent the player from being disabled or destroyed by these scripts even if something is mis-assigned again.
