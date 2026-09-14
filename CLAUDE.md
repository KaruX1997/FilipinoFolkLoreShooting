# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## General Rules

- Do not delete existing assets without asking.
- Do not modify unrelated systems.
- Inspect existing code before creating a new system.
- Prefer modifying/reusing existing systems instead of creating duplicates.
- Keep code modular and beginner-friendly.
- Explain significant changes before implementing them.
- Test changes in Unity before considering a feature complete.

## Project overview

A top-down 2D twin-stick-style shooter built in Unity (URP 2D render pipeline), themed around Filipino folklore. The project is in an early prototype stage: gameplay is a single scene with a player, chasing enemies, projectiles, and a periodic item spawner.

- Unity Editor version: `6000.5.10f1` (pinned in `ProjectSettings/ProjectVersion.txt`) — open/build with this exact version to avoid asset reserialization diffs.
- Render pipeline: Universal Render Pipeline (2D Renderer), configured via `Assets/Settings/UniversalRP.asset` and `Assets/Settings/Renderer2D.asset`.
- Input: legacy `Input` manager (`Input.GetAxisRaw`, `Input.GetKeyDown`) is used in scripts today, even though the new Input System package (`com.unity.inputsystem`) is installed and `Assets/Settings/InputSystem_Actions.inputactions` exists. Don't assume the new Input System is wired up — check the specific script before adding input-dependent code.

## Working with this repo

This is a Unity project, not a CLI/library project — there is no separate build/lint/test command line. All iteration happens through the Unity Editor:

- **Open the project**: open `FilipinoFolkLoreShooting/` (the folder containing `Assets/`, `ProjectSettings/`, `Packages/`) in Unity Hub / Unity Editor `6000.5.10f1`.
- **Run the game**: press Play in the Editor on `Assets/Scenes/SampleScene.unity` (the only gameplay scene).
- **Build**: File > Build Profiles in the Editor. Two build profiles exist under `Assets/Settings/Build Profiles/`: `macOS.asset` and `Web.asset`.
- **Tests**: `com.unity.test-framework` is listed as a package dependency, but no test assembly or `Tests/` folder exists yet in `Assets/`. If adding tests, create an Assembly Definition for them and run via Window > General > Test Runner in the Editor (there is no headless CLI test setup in this repo currently).
- **Scripts only** (no scenes/assets touched): a syntax/compile check can be done outside the Editor with the C# compiler if needed, but since script behavior depends on Inspector-wired references (see below), always verify changes by pressing Play in the Editor rather than relying on compilation alone.

## Architecture

All gameplay code lives in `Assets/SCRIPTS/` (note the non-standard all-caps folder name — match it, don't create a new `Scripts/` folder). Each script is a small, single-responsibility `MonoBehaviour` with no shared managers, singletons, or event bus — objects communicate directly via `GetComponent`, Unity tags (`"Player"`, `"Enemy"`), and physics triggers.

- **`PlayerController.cs`** — reads `Horizontal`/`Vertical` axes and moves the player transform directly (`transform.position +=`), independent of physics.
- **`PlayerShooter.cs`** — tracks the last non-zero movement direction (since there's no separate aim input) and, on Space, instantiates `bulletPrefab` offset in that direction, then calls `Bullet.SetDirection`.
- **`Bullet.cs`** — moves itself each frame via `transform.Translate`, self-destroys after `lifetime` seconds, and destroys itself + any `Collider2D` tagged `"Enemy"` on trigger contact (2D trigger collisions, `OnTriggerEnter2D`).
- **`EnemyChase.cs`** — finds the player once via `GameObject.FindGameObjectWithTag("Player")` in `Start()` and steps toward it every frame with `Vector2.MoveTowards`.
- **`EnemyDamage.cs`** — on trigger contact with the `"Player"`, calls `PlayerHealth.TakeDamage` and destroys itself (i.e., an enemy touching the player deals damage once and is consumed).
- **`PlayerHealth.cs`** — owns `currentHealth`, drives a UI `Slider` (`healthBar`) and a `gameOverPanel` directly via public Inspector-assigned references. Destroys the player GameObject at 0 HP.
- **`Spawner.cs`** — generic periodic spawner (`InvokeRepeating`) that instantiates `itemPrefab` at a random position within a fixed rectangle; used for both items and (per prefab wiring) potentially enemies.

Key implications for making changes:
- **Cross-object wiring happens in the Editor, not in code.** Fields like `PlayerHealth.healthBar`, `PlayerHealth.gameOverPanel`, `PlayerShooter.bulletPrefab`, and `Spawner.itemPrefab` are public and assigned via the Inspector on prefabs/scene objects. Renaming or retyping these fields breaks existing scene/prefab serialization — check `Assets/Prefabs/*.prefab` and `Assets/Scenes/SampleScene.unity` (YAML) for existing bindings before changing a public field's name or type.
- **Tag-based dispatch, not interfaces/layers.** Enemy/player identification is done via `CompareTag("Enemy")` / `CompareTag("Player")`, so new enemy or player variants must carry the correct tag (`ProjectSettings/TagManager.asset` currently only declares the custom `Enemy` tag; `Player` is a Unity built-in tag) for existing collision logic to recognize them.
- **Physics is 2D and trigger-based.** Damage and bullet-hit logic relies on `OnTriggerEnter2D`, so new colliders participating in these interactions need `Collider2D` set to `Is Trigger`.
- Only two prefabs exist: `Assets/Prefabs/Bullet.prefab` and `Assets/Prefabs/Spawn_Item.prefab`. **Despite its name, `Spawn_Item.prefab` is the enemy** — it's tagged `Enemy` and carries `EnemyChase` + `EnemyDamage` (plus a child `Enemy_Head` sprite); `Spawner.itemPrefab` is wired to it in the scene. Don't assume "item" prefabs/fields are pickups — check tags and attached components rather than names.
