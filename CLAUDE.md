# CLAUDE.md

Project memory for Claude Code. **Read this instead of re-analyzing the codebase** — it reflects the project as of 2026-12-10. Update the "Current state" and "Architecture" sections whenever a feature lands, so it stays the single source of truth.

## General Rules

- Do not delete existing assets without asking.
- Do not modify unrelated systems.
- Inspect existing code before creating a new system.
- Prefer modifying/reusing existing systems instead of creating duplicates.
- Keep code modular and beginner-friendly.
- Explain significant changes before implementing them.
- Test changes in Unity before considering a feature complete.

## Game (from the GDD)

**Kris & Curse!!!** — top-down 2D(HD) pixel-art bullet-hell roguelike dungeon crawler, Filipino-folklore themed (refs: Soul Knight, Enter the Gungeon). PC, single player.
- Run = 2 levels (dungeons); each level = normal rooms + boss room. Clear all rooms to advance.
- Controls: WASD move, Space attack, E skill, Q weapon switch (Q currently used for skills — see below).
- In-run economy: relics (dropped by enemies) buy loot boxes → random buff or new weapon.
- Planned, not built: quest-based character unlocks, random room layouts/branching, real folklore art, audio.
- GDD file: `/Users/karu/Library/CloudStorage/OneDrive-Personal/gamedev/02Game_Overview3.docx` (read with `textutil -convert txt -stdout <file>`). Its "Engine: RPG Paper Maker" line is outdated — the game is Unity.

## Environment

- Unity `6000.5.10f1` (pinned in `ProjectSettings/ProjectVersion.txt`), URP 2D Renderer (`Assets/Settings/UniversalRP.asset`, `Renderer2D.asset`).
- Input: **legacy `Input` manager** everywhere (`Input.GetAxisRaw`, `Input.GetKeyDown`). The new Input System package is installed but not wired up.
- No CLI build/test. Run = press Play on `Assets/Scenes/SampleScene.unity` (the only scene). Build profiles: `Assets/Settings/Build Profiles/macOS.asset`, `Web.asset`. No test assembly exists.
- **Compile check without Unity**: `dotnet build` on a throwaway csproj (kept in the session scratchpad, recreate if gone) that compiles `Assets/SCRIPTS/**/*.cs` against `/Applications/Unity/Hub/Editor/6000.5.10f1/Unity.app/Contents/Resources/Scripting/Managed/UnityEngine/*.dll`, `.../Scripting/NetStandard/ref/2.1.0/netstandard.dll`, and `Library/ScriptAssemblies/UnityEngine.UI.dll` + `Unity.TextMeshPro.dll` (netstandard2.1, NoStdLib). 4 pre-existing CS0618 obsolete-API warnings in EnemyChase/EnemyHealth are known.
- Claude has no live Editor access: scene/prefab changes are hand-edited YAML. After editing, check for duplicate fileIDs (`grep -o "&-\?[0-9]*" file | sort | uniq -d` must be empty) and ask the user to verify in the Editor.
- Git remote is HTTPS with no auth on this machine — commit locally, the user pushes.

## Current state (2026-12-10)

Working prototype of the full run loop: character select → safe base room → rooms → boss → level 2 → run complete.

**Heroes** (picked with keys 1/2/3 in `CharacterSelectManager`, which enables/disables per-hero components on the single Player object). Skills are placeholders and don't match the GDD yet — the user will redesign them later; don't "fix" them unasked.

| Hero | Space | Q | E | Resource |
|---|---|---|---|---|
| 1 Bagani | `MeleeAttack` sword swing | `MeleeAttack` special slash (energy, uses `slashPool`) | `PlayerShield` (blocks damage) | Energy 200 |
| 2 Pintados | `PlayerShooter` arrows (`CharacterSelectManager.pintadosWeapon` → `Bullet_Arrow`, `Bullet.rotateToDirection`) | `PintadosSkill` dual-wield | `PoisonThrowSkill` flask → `PoisonZone` | Energy 100 |
| 3 Babaylan | `PlayerShooter` wand | `BabaylanSkill` heal | `SummonPetSkill` → `PetBear` | Mana 100 |

**Art:** Pintados = pack's blue **Archer**, Babaylan = blue **Monk** (`.aseprite` dragged under Player, driven by `HeroSpriteAnimator`; added 2026-12-07, pending user's Editor setup/test). Babaylan's Monk holds the placeholder wand (HeroSpriteAnimator `heldWeaponSprite`, static offset) and fires her own `Fire Bolt` pool (`CharacterSelectManager.babaylanWeapon` → `Bullet_Fire.prefab`, animated by `Combat/SpriteFlipbook` over Fire_02 frames 2-4). `Particle FX/Fire_02.png` was re-sliced to a clean 10×64px grid; other Particle FX PNGs are still mis-sliced. Bagani now uses the pack's blue **Warrior** (2026-12-11, user's request): `CharacterSelectManager.baganiSprite` (scene PrefabInstance 999904001, HeroSpriteAnimator 999904004: attack "Attack 1", skill "Guard" for 2 s); `MeleeAttack` plays Attack 1 / "Attack 2" (special), `PlayerShield` plays Guard. The painted rig stays as a fallback when `baganiSprite` is empty. HeroSpriteAnimator faces by movement when the shooter is disabled. Enemies (2026-12-07): basic enemy `Spawn_Item` = **Red Warrior**, `Boss` = **Black Lancer** (visualScale 1.2). Each prefab has a `Sprite` child with `EnemySpriteAnimator` (Sprite[] idle/run/attack frames from regridded PNG sheets, flips by movement, red hurt flash; EnemyDamage/BossRangedAttack call `PlayAttack`, EnemyHealth calls `PlayHurt`). Old block-rig renderers + EnemyWalkAnimator are disabled, not deleted. The pack has no monsters — only human soldier teams (Blue = heroes). Bagani who has a painted part-rig (`Assets/Sprites/Bagani/`, PPU 440, inside a SortingGroup; sword/shield props still placeholder). Placeholder weapon sprites live in `Assets/Sprites/`.

**Sprite pack:** `Assets/Game Sprite/` is a third-party pixel-art pack (Buildings, Units ×5 colors, Terrain/Tileset, UI Elements, Particle FX — 410 sliced PNGs + 18 duplicate `.aseprite` sources; use the PNGs for static art; for animated units use the `.aseprite` files in `Units/Units (aseprite in Blue only)/` — several PNG sheets are mis-sliced (e.g. Warrior_Attack1, Monk/Heal). The .aseprite importer auto-generates clips + an Animator Controller with states named after tags (Archer's run tag is `"Run "` with a trailing space). No Hurt/Death animations exist in the pack). Imports are already set to Point filter, compression None, max size 4096, no mipmaps. **PPU is 64 for the whole pack** (1 tile = 1 unit; set 2026-12-07). Pixel Perfect Camera not added yet. Camera: orthographic size 5.

**Room art (2026-12-07):** floors/walls use the pack tileset. `Tilemap_color1..5.png` are grid-sliced 9×6 (names `Tilemap_colorN_<row>_<col>`, row 0 = top; grass = `_1_1`, cliff wall = `_4_7`), mesh type Full Rect. Ground + wall templates are SpriteRenderers in **Tiled** draw mode; `RoomManager.SetBlock` sizes tiled renderers + BoxCollider2D instead of scaling. Each RoomConfig has `groundSprite` (Forest=color3, Cave=color5, Ember=color4; base=color1, boss=color4 + red tint). `wallThickness` = 1. `RoomManager.decorationPrefabs` scatters visual-only props from `Assets/Prefabs/Decorations/` (Deco_Bush/Bush2/Tree/Tree2 animated via SpriteFlipbook, Deco_Rock/Rock2) — 8 per normal room, 4 in boss room, none in base. Sorting: ground -2, decorations -1, everything else 0.

**Uncommitted work (as of this writing):** Bagani painted rig, `PropFollowHand.cs`, `CharacterSelectManager` per-hero `HeroStats`, the `Game Sprite` pack.

**Hero select screen (2026-12-07):** `CharacterSelectPanel` (Canvas, Constant Pixel Size 800×600 ref) = tiled grass Image + Shade + `Board` (UI_WoodBoard, Tiled) + `TitleRibbon` (UI_RibbonRed, Sliced) + 3 `HeroCard_*` (UI_Paper + Button → `CharacterSelectManager.SelectHero(1..3)`, children Portrait/Name/Description/KeyBadge) + `Hint`. All laid out with proportional anchors (no fixed sizes). `Assets/Sprites/UI/` holds 9-slice frames composited with PIL from the pack's gapped piece sheets (borders set in meta). Old `CharacterSelectText` is deactivated, not deleted. Keys 1/2/3 still work.

**Map look (2026-12-11):** each `DungeonConfig.decorationPrefabs` is a unique set (45 new `Deco_*` prefabs from unused pack sprites: sheep, tools, meat, wood, gold stones, coloured buildings, clouds-as-fog, Water Foam as `Deco_Bog`, Fire_01). `RoomManager.SpawnDecorations(size, offset, count, props, area, keepClear, stageTint)` picks a random `DecorPattern` per room, caps each prefab at `maxSameDecorationPerRoom` (2), rejects overlapping bounds, random flipX. `startRoomDecorations` (blue camp), `shopRoomDecorations` (yellow market), `treasureRoomDecorations` (gold glitter). Loot boxes give no HP: `LootBox.Reward.Relics` (+15 × amount), Damage is labelled "WEAPON UP", `ApplyRandomBuff` skips max HP. Babaylan stays the Monk until the user supplies a female sprite.

**Balance (2026-12-11):** combat foundation built: `HeroStats.maxHealth/armorBlockChance` → `PlayerHealth.SetMaxHealth` + armor block chance + `invincibleTime` 0.8 s blink; `BulletPool.fireCooldown/maxRange` (Arrows 0.7 s + arrow speed 10, Fire 0.8 s; slow on purpose; `PlayerShooter/MeleeAttack.cooldownMultiplier` lowered by the `LootBox.Reward.AttackSpeed` / `PlayerBuffs.ApplyBuff(4)` buff, ×0.85 per pick, min 0.4) (hold Space, `Bullet` tracks distance); `MeleeAttack.normalRange` 2.6, wider circle; `PlayerShield` push; `EnemyChase.detectionRadius` 6 (bosses 8) + `AlertGroup()` called from `EnemyHealth.TakeDamage`. Stage ramp, boss HP and buff values = later tuning pass (see Docs/Stage_Design.md).

**Banners:** per-room "ROOM CLEARED!" is off (`RoomManager.showRoomClearedBanner = false`); only `DungeonCompletePanel` ("STAGE CLEAR!") shows when a stage is finished, and `RunCompletePanel` at the end. The user calls dungeons "stages".

**Stage design doc:** `Docs/Stage_Design.md` = the full stage/path/loot design + a **"WHERE WE ARE" step tracker**. Read it first for any stage/room/loot/hazard/boss work, and update its tracker when a step is built or approved. The user wants one step at a time: build → they test → they say "next".

**Level layout (Step 1, built 2026-12-10, awaiting user test):** Chapter 1 "Gubat" = 5 `dungeons` entries (4 fight rooms before boss each; HP ×1/1.12/1.24/1.36/1.48). Each stage: Start room (`baseRoomSize` 10×8, safe) → 4 fights chosen via COMBAT/ELITE portals (+ one SHOP side room per stage) → Boss → heal 50% + STAGE CLEAR + boss drops 3 pick-1 reward boxes (`SpawnRewardChoice`) → STAGE N portal → next stage's Start room. Rules: see Docs/Stage_Design.md §B. Stage 5 `isChapterBoss` → `Boss_Kapre`; after it `RunCompletePanel`. Each stage gets darker/creepier through its DungeonConfig look fields (ground tile/tint, wall/decor tint, decoration list, Global Light 2D color/intensity, player lantern Light2D, camera bg): Forest Edge → Deep Woods → Abandoned Village (ruined black houses) → Haunted Swamp (purple, lantern) → Kapre's Heart (blood red, unlit embers). Enemies: S1 Red Warrior/Black Lancer (defaults), S2 `Enemy_Stage2`/`Boss_Stage2` (Yellow Warrior/Archer), S3 `Enemy_Stage3`/`Boss_Stage3` (Purple Warrior/Lancer), S4 `Enemy_Stage4`/`Boss_Stage4` (Black Warrior/Archer), S5 `Enemy_Stage5` (red-tinted Black Warrior) / `Boss_Kapre` (giant brown Black Lancer, 90 HP). Debug: F1 overlay, F2 kill all (`StageDebugKeys` on the RoomManager object).
**Art direction:** the theme is **aswang / Filipino folklore monsters**. All soldier sprites on enemies are temporary — the user is sourcing monster sprites online (wanted: skeleton-like grunt for stage 1, bat boss for stage 1). New enemy art only needs new idle/run/attack frames in the prefab's `Sprite` child. Only Chapter 1 is built; Chapter 2 (stages 6–10) is Step 8 in the design doc.

## Architecture

All gameplay code is in `Assets/SCRIPTS/` (all caps — don't create `Scripts/`), split into subfolders. Small single-responsibility MonoBehaviours, **no singletons/managers/event bus**: objects talk via public Inspector references, `GetComponent`, tags (`"Player"`, `"Enemy"`), and 2D trigger colliders (`OnTriggerEnter2D`/`Stay2D`, colliders must be `Is Trigger`).

- **Player/** — `PlayerController` (moves transform directly), `PlayerShooter` (fires from a `BulletPool[] weapons`, aims in last move direction; Q weapon-switch is commented out because Q is a skill key; `AddWeapon` used by loot), `MeleeAttack` (Bagani), `PlayerHealth` (UI Slider + game-over panel, `Heal`), `PlayerEnergy` (energy/mana, `TrySpend`, regen, +energy per kill, `SetRegenPaused`), `PlayerBuffs` (random speed/HP/damage/regen buff), `PlayerCurrency` (relics), `PlayerWalkAnimator` (procedural limb swing + shoot recoil + shield lift), `PropFollowHand` (pins a prop to a hand transform), `HeroSpriteAnimator` (on a pixel-art hero sprite child: plays Animator states by .aseprite tag name — Idle/Run/attack/skill, flips to face aim, counter-scales the Player, red hurt-flash placeholder; PlayerShooter, PlayerHealth and the 4 Pintados/Babaylan skill scripts call `PlayAttack/PlaySkill/PlayHurt` via `GetComponentInChildren`), `CameraFollow`.
- **Combat/** — `Bullet` (moves, lifetime, damages `Enemy`), `BulletPool` (one per weapon, scene objects, `displayName` shown on HUD), `EnemyBullet`, `DamagePopup`, `HealthBarDisplay` (sprite bar over enemies/pet).
- **Enemies/** — `EnemyChase` (idle until player within `detectionRadius`, then chases nearest of player/pet; `speedMultiplier` for slows), `EnemyDamage` (continuous contact damage every `tickInterval`), `EnemyHealth` (drops relic, notifies `RoomManager.EnemyDefeated()` with a double-death guard), `BossRangedAttack`, `EnemyWalkAnimator` (disabled on current prefabs), `EnemySpriteAnimator`.
- **Hazards/** — `SpikeTrap`, `ArrowTrap` + `TrapArrow` (moves along its own right, range-limited, hits Player only), `PoisonSwamp` (tick dmg + `PlayerController.speedMultiplier`, Babaylan immune via enabled `BabaylanSkill`), `ThornBush` (`Hit()` called from `Bullet` and `MeleeAttack`; 3 hits), `TreasureRoomBuilder` (static; builds trap strips at runtime from `RoomManager.hazards` = `HazardSettings` sprites). Treasure = `RoomType.Treasure`, side room unlocked by the stage's `Room/SecretSpot` (random kind: BaleteTree hit 3×, HiddenStone step, Bush walk-in; faint sparkle; re-spawned in every fight room until found; `RoomManager.SecretFound` adds the Treasure portal), reward = `SpawnRewardChoice(..., treasureBuffAmount 2)` using `LootBox.amount`. F3 = debug treasure portal.
- **Skills/** — `PlayerShield`, `PintadosSkill`, `BabaylanSkill`, `PoisonThrowSkill`, `SummonPetSkill`, `PetBear`.
- **Items/** — `LootBox` (costs relics → weapon or buff), `RelicPickup`, `PoisonFlask`, `PoisonZone`.
- **Room/** — `RoomManager` (the run's brain: `RoomConfig[]` room shapes + `DungeonConfig[]` stages + `PathRules`; every room is a closed 4-wall box built `roomSpacing` (60) apart; choosing a portal deletes the old room (`currentRoomObjects`), builds the new one and teleports player + PetBear to its left side (`EntryPoint`, camera `SnapToTarget`); enemies spawn ≥ `entrySafeDistance` from the entry; after a clear it spawns runtime-built `Portal`s (ring sprite `Assets/Sprites/Portal.png` on Sprite-Unlit-Default + pack icon + TMP label) near the right wall; rooms by `RoomType`: Combat (30% paid loot box), Elite (+1 enemy ×3 HP, ×1.5 size via `EnemySpriteAnimator.SetTint/visualScale`, free gold loot box on clear), Shop (side room, not a fight: 3 paid boxes + `Shrine`; heal OR buy via `LootBox.onOpened`/`Shrine.onUsed`), Boss (heals `bossHealPercent`, then `SpawnRewardChoice`: 3 free fixed-`LootBox.Reward` boxes with TMP labels in the arena, pick 1, then the NextStage portal). RoomType.Loot/Shrine exist but aren't offered. `PathRules` (`PlanStage` picks 1-2 elite depths + 1 shop depth per stage; `GenerateOffer` = Combat + Elite/Shop when planned, `noCombatChance` drops Combat next to Elite), `RoomType` enum, `Portal` (stand 0.5 s), `Shrine`, `StageDebugKeys`, `Spawner` (`StartSpawning(count, area, hpMult, dmgMult, prefabOverride)`), `Door` (unused, the template door stays hidden).
- **UI/** — `CharacterSelectManager` (hero pick, per-hero `HeroStats`, starts `RoomManager.BeginRun()`), `PlayerHUD` (TMP text for energy, both skills, weapon, room, relics, dungeon), `RestartOnKey` (R).

**Prefabs** (`Assets/Prefabs/`): Bullets/ (`Bullet`, `Bullet_Heavy`, `Bullet_Sniper`, `Bullet_Sword`, `Bullet_Fire`), Enemies/ (`Spawn_Item` = **the basic enemy** despite its name, `Boss`, `Enemy_Stage2..5`, `Boss_Stage2..4`, `Boss_Kapre` — all cloned from each other by YAML, same internal fileIDs, different guids), Decorations/ (Bush/Tree/Rock + `Deco_Stump1-4`, `Deco_RuinHouse1-3`, `Deco_RuinTower`, `Deco_SwampRocks1/3` (animated), `Deco_Ember` (unlit, glows in dark stages)), Skills/ (`PoisonFlask`, `PoisonZone`, `EnemyBullet`), Companions/`PetBear`, Pickups/ (`LootBox`, `RelicPickup`, `RelicPickup_Boss`), Effects/`DamagePopup`.

**Gotchas**
- Hero sprite children sit at local position (0, -1.05) under Player (feet are ~0.57u above the .aseprite frame's bottom pivot). Objects the user drags in can land at wild positions (Archer/Monk landed at x 2507) — check `m_LocalPosition` overrides first when something "doesn't show".
- The user is new to the Unity Inspector: give exact click-by-click steps, and prefer wiring scene references by YAML edit (then ask them to Reload the scene) over asking them to wire fields. They once added `CharacterSelectManager` as a new component instead of filling the existing one.
- Cross-object wiring is done in the Inspector. Renaming/retyping a public field breaks scene/prefab serialization — grep `SampleScene.unity` and `Assets/Prefabs/**/*.prefab` before changing one.
- New enemies need the `Enemy` tag (only custom tag in `TagManager.asset`); the player is `Player`.
- Stage lighting: all sprites use Sprite-Lit-Default, so `RoomManager.globalLight` (the scene's Global Light 2D) darkens everything; UI is unaffected. Things that must stay visible in the dark use `glowMaterial` (Sprite-Unlit-Default, guid 9dfc825aed78fcd4ba02077103263b40).
- Weapons (`BulletPool`) are scene objects, not prefabs, so `RoomManager.weaponRewards` hands them to each spawned `LootBox`.
- Player object has non-uniform scale (0.55×0.85); Bagani's rig counter-scales it (1.818×1.176).
- Limbs rotate around their own center, not proper joints.

## Backlog (deferred, not built)

Q weapon switching (needs a non-conflicting key) · real flask throw animation · joint-pivot limbs · enemies aggroing the pet from range · real folklore art for all heroes/enemies/rooms · loot from chests/boss kills · room obstacles + varied shapes/random layout · character unlock quests · PetBear limb rig · HUD icons · balance pass (contact damage, kill energy) · audio · skill redesign to match GDD.
