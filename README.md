# Zigvy Adventure

A 2D mobile platformer built in **Unity** (Unity 6000.3, URP 2D), designed to run as the gameplay module inside a **Flutter** Android app. The Flutter app handles all UI (splash, menu, level select, login, options); Unity runs only the in-game levels and returns results via Android Intents.

---

## Overview

- **Platform:** Android (Unity as embedded library in Flutter)
- **Pipeline:** Universal Render Pipeline (URP) 2D
- **Player:** Zigvy — run, jump, double jump, and power shot
- **Enemies:** Mushroom (melee chase), Santelmo (passive float), Wasp (ranged, turret-style)
- **Level flow:** Multi-stage levels with gates; kill-all objective per stage; portal appears when complete; finishing the portal returns JSON to Flutter and closes the Unity activity

---

## Project Structure

| Folder / Area        | Description |
|----------------------|-------------|
| `Assets/Scripts/`    | C# scripts: Player, Combat, Enemies, Camera, System (stage, portal, Flutter return) |
| `Assets/Animations/` | Animator controllers and clips (Zigvy, Wasp, Santelmo, Mushroom, VFX) |
| `Assets/Prefabs/`    | Level-1 prefabs (Stage 1–3), Player, enemies, Canvas, StageManager |
| `Assets/Scenes/`     | Gameplay scenes (Unity does not handle menu/level-select UI) |
| `Assets/Animations/Wasp/WASP_ANIMATOR_SETUP.md` | Wasp animator and projectile setup guide |

---

## Requirements

- **Unity:** 6000.3.7f1 (or compatible 6.x with URP 2D)
- **Export:** Android (ARM64); used as a library embedded in a Flutter app

---

## How to Run (Unity Editor)

1. Open the project in Unity 6000.3.
2. Open a gameplay scene (e.g. Level 1 – Stage 1) from `Assets/Scenes/` or the prefab-based level flow you use.
3. Press Play. Use mobile input prefab or keyboard for movement, jump, and fire.

---

## Integration with Flutter

- Unity is launched by the Flutter app with a level/scene identifier.
- On level end (e.g. player enters portal), Unity sends a JSON string back via Android Intent extra **`unity_result`**, e.g.:
  ```json
  {"level":1,"status":"win","reason":"portal"}
  ```
- The Flutter app reads this and returns the user to the level-select (or appropriate) screen.

---

## Main Systems

- **Player:** `PlayerMovement2D`, `PlayerHealth2D`, `PlayerShooter2D` / `PlayerFire2D`, `PlayerAnimatorBridge`
- **Combat:** `IDamageable`, `EnemyHealth2D`, `ContactDamage2D`; player power and melee
- **Enemies:** `WaspEnemyAI` + `WaspProjectile`, `SantelmoIdleEnemy`, `MeleeEnemy2D` (mushroom)
- **Level / stages:** `StageManager`, `StageTrigger`, `GateController`, `StageEnemyCounter`; `LevelObjective_KillAll`; `PortalExitTrigger2D`, `AndroidReturnToFlutter`

---

## License

This project is part of a portfolio. Use and attribution as required by the repository owner.

---

**Repository:** [ShioriiCodes/Zigvy-Adventure](https://github.com/ShioriiCodes/Zigvy-Adventure)
