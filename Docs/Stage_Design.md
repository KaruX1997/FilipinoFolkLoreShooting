# Kris & Curse!!! — Stage, Path & Loot Design

The game's full stage/room/loot design, plus a tracker showing which parts are built.
Based on the design another AI drafted (Dec 2026), adjusted to fit this project.

**How we work:** one step at a time. Claude builds a step, then you test it in Unity, and only then do we start the next step.

---

## 📍 WHERE WE ARE

| Step | What | Status |
|---|---|---|
| 1 | Chapter 1 layout: 5 stages + portal path choice + room types (Combat, Elite, Loot, Shop, Shrine, Boss) + darker look each stage | ✅ **Done — tested by you (Dec 2026)** |
| 2 | Hazards: spikes, arrow traps, poison swamp, thorn bushes (crumbling floor later) + secret-unlocked **Treasure room** | 🔨 **Built — waiting for your test** |
| 2b | **Unique maps** (every stage its own sprite set, varied room layouts) + **loot without HP** (gold, weapon up, buffs) | ✅ **Done — tested by you (Dec 2026)** |
| 2c | **Combat foundation balance** (hero HP/armor, hit invincibility, fire cooldown + range, enemy sight/wake) | 🔨 **Built — waiting for your test** |
| 2d | **Loading screen** + **YOU DIED screen** with pack sprites (stage + room name, hero runs along the stage path) | 🔨 **Built — waiting for your test** |
| 2e | **Gold + energy drops**, no automatic energy | ✅ **Done — tested by you (Dec 2026)** |
| 2f | **SHRINE portal**: Rest (full HP + energy) or pop-up Shop + **potion slots** (keys 1 / 2 / 3, incl. Speed Potion) | 🔨 **Built — waiting for your test** |
| 2g | **Hero info "?"**, new left HUD, skill timers + splash card, Pintados Lambat (net) (slow only) | 🔨 **Built — waiting for your test** |
| — | **Babaylan as a girl**: red-hooded girl from `sprite2/babaylan` (idle, run, cast, spell, hurt) | 🔨 **Built — waiting for your test** |
| 3 | Event rooms: disasters (earthquake, fog, darkness), puzzles, escape room | ⏳ Not started |
| 4 | Loot & Ginto: coins, pickups, chests, weapon rarity, weapon swap | ⏳ Not started |
| 5 | Buffs, real Shop, real Shrine choice, boss reward (pick 1 of 3) | ⏳ Not started |
| 6 | Boss framework: phases, attack patterns, boss HP bar, real Kapre | ⏳ Not started |
| 7 | UI polish: HUD hearts/shield, path bar, portal tooltips, summary screens, hit feedback | ⏳ Not started |
| 8 | Chapter 2 "Kasanaan" (stages 6–10) + final boss Sitan | ⏳ Not started |
| 9 | **Stage retry:** if you die, you can re-run the current stage instead of the whole run (your idea, Dec 2026) | 💡 Idea — details to decide |
| 10 | **Gear vs hazards:** equip/unequip items to fit a stage's hazards (e.g. boots vs spikes, a charm vs poison) | 💡 Idea — needs Step 2 hazards first |
| 11 | **Bag upgrade:** sold in the shop, lets you carry more potions (now 3 of each; `PotionBar.maxPerSlot`). Gets its own shop card | 💡 Idea — price and size to decide |
| 12 | **Explosive arrow buff** for Pintados: arrows do area damage (same system as Babaylan's fire bolt) | 💡 Idea — your plan for later |
| 13 | **Lambat (net) upgrade** for Pintados: add damage or a stronger slow | 💡 Idea — your plan for later |
| 14 | **HP ×10 scale** (heroes 150/120/100, enemy hit 10) — first step of the Progression plan below | 🔨 **Built — waiting for your test** |
| 15 | **Potion tiers by stage** (Mini/Greater/Large/Full) for HP, Spirit, Speed + **Lunas Elixir** (HP + energy), icons from your potion pack; locked sizes shown in the shop | 🔨 **Built — waiting for your test** |
| 16 | **STR / INT / DEX + permanent stat potions** in the shop (black / blue / white, 3 sizes, price rises each buy) + enemy HP ×10 — see "Stats & gear plan" | 🔨 **Built — waiting for your test** |
| 16b | **Gear part 1:** weapons (sword/bow/staff), shield (Bagani), belt (crit), amulet (regen, all heroes); rarity + stage scaling; drops from Elite/Boss/Treasure; BAG screen (I) in cleared rooms; INT = skills/summons/magic | 🔨 **Built — waiting for your test** |
| 16b-2 | **Gear part 2:** every sword/bow has a Q special: 6 slashes (fire burn, water push, lightning stun, poison, wind knock-up, legendary 360°) + 5 arrows (fire burst, ice freeze, poison cloud, lightning pierce, earth knock-up), using your `skills&Effects` sprites | 🔨 **Built — waiting for your test** |
| 16d | **Elite/Boss rewards = gear + gold + auto 50% HP / 30% energy**; new **STAGE CLEAR** banner (fades away, different ribbon/props/boss per stage); treasure = gear + gold | 🔨 **Built — waiting for your test** |
| 16f | **No rarity:** all gear equally strong, unique by element; lightning bow pure damage (45 energy); Kalasag + Tungkod elements; hero aura + glowing drops | 🔨 **Built — waiting for your test** |
| 16g | **Gear catalog (56 named items), belt/amulet powers, Bisa element sets, move speed stat, Magic Book (B): hero page + library + sets page** | 🔨 **Built — waiting for your test** |
| 16h | **Guaranteed 1 Elite + 1 Boss room per stage** (Elite can't be skipped) | 🔨 **Built — waiting for your test** |
| 16i | **Gear wave 2:** 111 items; new elements Dark / Death / Blood / Spirit (+ more Light); 9 new Q skills, 8 new belt/amulet powers; library paging | 🔨 **Built — waiting for your test** |
| 16e | **Permanent move speed:** SPD stat potion (STATS tab) + belts that roll move speed, total cap +40% | 💡 Proposed — waiting for your OK |
| 16b-3 | **Gear part 3:** Babaylan summons tamed from Elites/Bosses, each with its own skills, chosen in the **magic book** (swap only in safe rooms) | ⏳ After part 2 |
| 16c | **Babaylan spirit pets:** beat an Elite or Boss → chance to tame it as a summon (bear stays the first pet) | 💡 Idea — when monster sprites are in |
| 17 | **Equipment** (permanent gear with stats, ties into step 10) | 💡 Later |
| 18 | **Save game + progress between runs** (meta upgrades, unlocks; decide: levels/XP or stat points) | 💡 Later, after Chapter 2 |
| — | Monster art (aswang theme), hero skill redesign, unlock quests, audio | Later, when you're ready |
| 19 | **Stage Gate** in every start room (right of the shop): pop-up lists all 12 planned stages; built ones have START / FIGHT / ELITE / BOSS buttons to jump straight there (`UI/StageGateScreen`, `RoomManager.JumpToStage`) | 🔨 **Built — waiting for your test** |
| 25 | **Bug fix + MAPA:** invisible / outside-the-wall monsters fixed at the root (the monster import gave every Slime/Plant/Orc frame a pivot 3 frames too high, so the picture was drawn ~7 units below the real monster); also monsters no longer vanish inside wide low bushes (every prop ≥0.6u tall fades to 30% when someone stands behind it), monsters are pulled back inside the walls every frame (warning in the Console if one was far out); weak/resist line removed from the loading card; Magic Book **MAPA** bookmark = all 12 stages with a mini map (ground, river, props, monsters, elite, boss), monsters, hazards, WEAK/RESIST, boss twist | 🔨 **Built — waiting for your test** |
| 24 | **Rivers + bridges + crystals/minerals:** rivers with a themed bridge in fight rooms (wading is slow), more bushes/trees/crystals/minerals per stage colour; fixed monsters walking out of the map and hiding behind trees (tall props fade) | 🔨 **Built — waiting for your test** |
| 23 | **Bug fix + tidy maps:** monsters no longer float (Y depth sorting, feet + shadows) or vanish under fog; rooms laid out as tree line + open trail + groves / lane / clearing instead of random scatter | 🔨 **Built — waiting for your test** |
| 22 | **Element chart:** every stage's monsters are weak to 2 elements (x1.5) and resist 2 (x0.6), shown on the Stage Gate + loading screen; bosses can add a twist; matching shield/belt/amulet halves hazard damage; 7 new weapons so every hero has every element | 🔨 **Built — waiting for your test** |
| 21 | **Living stages:** field hazards in fight rooms per stage, ambient life (leaves / fireflies...), villagers + houses in start camps, monsters wander until they see you, repeats allowed when best fit. Forest: S1 thorns + poison, S2 thorns + spikes + dart traps | 🔨 **Built — waiting for your test** |
| 20 | **Theme 1 Forest (stages 1-2):** real monsters via `Tools/monster_import.py`; stage 1 Forest Edge = Slime1 + Plant1, Elite Orc1, Boss Vine Weep; stage 2 Enchanted Forest = Plant2 + Plant3, Elite Orc2, Boss Kapre (Orc3, giant + brown); rooms ×1.8 with ×1.8 enemies spread apart; forest-pack decorations via `Tools/deco_import.py` | 🔨 **Built — waiting for your test** (rivers + bridges next) |

### 12-stage plan (user, Dec 2026)
Two stages per theme; every boss unique, never repeated; an old Elite may come back as a normal monster later.

| # | Theme | Normal | Elite | Boss |
|---|---|---|---|---|
| 1 | Forest Edge | Slime1, Plant1 | Orc1 | Vine Weep |
| 2 | Enchanted Forest | Plant2, Plant3 | Orc2 | Kapre (Orc3) |
| 3 | Old Ruins | Lizard?, tribal (vector art, undecided) | Lizard king | Medusa |
| 4 | Cave Ruins | Orc grunts | ? | ? (Jinn moved to ice) |
| 5 | Volcano Slopes | Fire slime (Slime3) | Gotoku | Santelmo |
| 6 | Lava Core | Fire slime, small dragon | Small dragon | Dragon (red) |
| 7 | Graveyard | Skeleton | Giant skeleton | Onre |
| 8 | Catacombs | Skeleton, ghouls | Vampire1 | Yurei |
| 9 | Snow Field | Frost slime (Slime2) | recolour | Jinn (blue = ice, user's pick) |
| 10 | Frozen Cave | Slime2 + recolours | recolour | needs a sprite (placeholder for now) |
| 11 | Curse Land | dark plants | Vampire3 | Demon |
| 12 | Dracula's Castle | armoured skeletons | ? | Dracula (Vampire2) |

Each step ends with a test checklist. Update this table when a step is tested and approved.

### What we chose not to do from the original plan
- **Phase 0 (rebuild):** we keep the current setup instead: `Assets/SCRIPTS`, the old Input Manager, our CLAUDE.md and the scripts that already work.
- **Phase 1 (player core):** the player already works.
- **Phase 3 (room prefabs):** rooms are built in code, not as prefabs. Room shapes come from `RoomManager → Room Configs`. Like the plan, only one room exists at a time: a portal **teleports** you into a new closed room and the old one is deleted.

---

## A. Run structure

A full run is planned as 2 chapters × 5 stages = 10 stages. **Right now only Chapter 1 is built.**

| Stage | Chapter / biome | Rooms before boss | Look (it gets creepier) | Boss |
|---|---|---|---|---|
| 1 | Ch1 Gubat — *Forest Edge* | 4 | Bright grass, daylight | Mini-boss |
| 2 | Gubat — *Deep Woods* | 4 | Dense trees, dusk | Mini-boss |
| 3 | Gubat — *Abandoned Village* | 5 | Ruined dark houses, grey light | Mini-boss |
| 4 | Gubat — *Haunted Swamp* | 5 | Teal ground, purple night, lantern light | Mini-boss |
| 5 | Gubat — *Kapre's Heart* | 5 | Blood-red darkness, burning embers | **Chapter boss: Kapre** |
| 6–10 | Ch2 Kasanaan (fiery underworld) | proposed **5,5,6,6,7** fights (decide at Step 8) | Lava, fire vents, earthquakes, escape rooms | Mini-bosses, **final boss Sitan** on 10 |

- Mini-bosses are strong elite enemies, so they're cheap to make. Only Kapre and Sitan get a full boss design.
- Each stage, enemy HP goes up about 12%.
- **Hazard ideas per stage (Step 2+):**
  - Stage 1: spike traps
  - Stage 2: poison swamp, thorn bushes
  - Stage 3: puzzle rooms
  - Stage 4: darkness / fog event

## B. How one stage works (path choice) — *updated after testing, Dec 2026*

```
[Start] → fight 1 → fight 2 → fight 3 → fight 4 → [BOSS] → pick 1 of 3 boss rewards → next stage
              ↑ portals between fights: COMBAT / ELITE / SHOP (side room)
```
- **Each stage = 4 fight rooms + the boss.** Only fights count. The Shop is a side room.
- **Between fights** you choose a portal. Stand in it for 0.5 s.
  - **COMBAT:** a normal fight. It's in almost every offer.
  - **ELITE (changed 2026-12-12, main plan):** **exactly 1 Elite room per stage, guaranteed**, at a random depth (never the first fight). At that depth the Elite portal is the only fight portal (the Shop may sit next to it). Every stage also ends in exactly 1 Boss room.
  - **SHOP:** shows up **once per stage**, at a random point (it can even sit next to the Boss portal). Skip it and it's gone for this stage. After the Shop you get the same fight choice again.
- **TREASURE** *(secret)*: every stage hides **one secret**, and its kind is random:
  - a **Balete tree**: hit it 3 times
  - a **hidden stone**: step on it
  - a **bush**: walk into it
  
  It twinkles faintly every few seconds. If you miss it, a new one appears in **every fight room** until you find it or reach the boss. Stages you don't find it in are simply lost; the next stage hides a fresh one.
  
  Once you find it ("Something stirs..."), a gold **TREASURE** portal joins your choices after that room is cleared. It stays offered until you take it or the stage ends.
  
  The Treasure room is a side room, not a fight. You get through a gauntlet of traps, then **pick 1 of 3 stronger rewards** (buffs ×2, or a new weapon), and then the fight choice comes back.
- **After the last fight:** the BOSS portal.
- **After the boss:**
  - You heal **50% of max HP**.
  - The boss **drops 3 labelled reward boxes** in the arena (a weapon if you're missing one, plus different buffs). Take 1 and the others vanish.
  - Then the **NEXT STAGE** portal opens in the middle of the arena. There's no separate Loot room anymore.
  - *Later (Step 5):* rewards get specific, for example a 1-of-3 buff choice, rarities and exp.

Settings: `RoomManager → Path Rules`:
- Min/max elites per stage
- Earliest elite fight
- No-combat chance
- Shop each stage

Fights per stage are set in `RoomManager → Dungeons → Rooms Before Boss`.

## C. Room types

| Type | Final design | Built now |
|---|---|---|
| Combat | 2–3 waves; reward Ginto + 30% small chest | One wave; 30% chance of a loot box that costs relics |
| Elite | Strong enemy; more Ginto + guaranteed weapon chest | Normal wave + 1 big Elite (3× HP, 1.5× damage, bigger, orange tint). Clearing it gives a **free** loot box |
| Shop | Choices that matter: heal OR buy OR upgrade (Step 5 adds real buffs/upgrades/potions for Ginto) | Side room, once per stage. **Choose one:** heal to full at the shrine, OR buy loot boxes (8 relics each). Heal first and the boxes vanish; buy first and the shrine closes |
| Boss reward | Pick 1 of 3 buffs + Ginto | 3 free labelled boxes drop in the boss arena (new weapon / +speed / +max HP / +damage / +energy). Take 1 and the others vanish |
| Boss | Mini-boss / chapter boss | Mini-boss or the Kapre placeholder. Heals 50%, drops the reward choice, then the NEXT STAGE portal |
| Event | Hazard / puzzle / escape room | Not built yet (Step 3) |

Shop and Loot rooms have no enemies and don't count as fights.

## D. Hazards & disasters (Step 2 & 3)

**Static hazards:**
- Spikes that go up and down on a timer
- Lava (damage every 0.5 s)
- Poison swamp (1 dmg/s and 30% slow; Babaylan is immune)
- Thorn bushes (can be shot down with 3 hits)
- Crumbling floor (falling sends you back to the last safe spot and costs 1 HP)

**Disaster events** (start mid-fight and warn you first):
- Earthquake: shadows show where rocks will fall
- Fire vent eruption: the vent glows, then bursts
- Poison fog that spreads
- Darkness: your view shrinks to a circle

**Puzzle rooms:**
- Step on pressure plates in the right order
- Shoot braziers in a sequence

**Escape and survival rooms:**
- Escape: lava rises from one side and you run to the exit
- Survival: last 30 s while the floor crumbles

**Damage rule:** damage hits the shield first, then HP. Every hazard warns you before it can hurt you.

## E. Loot, currency & shop (Step 4 & 5)

**Ginto (coins):**
- Lasts for one run only.
- Enemies drop 1–3.
- Room clear bonus: Combat 10, Elite 25, rising 10% each stage.

**Pickups:**
- Energy orb (+20 energy, 15% drop chance)
- Heart (+1 HP, 2% drop chance)

**Weapon rarity:**
- Tiers: Common / Rare / Epic / Legendary
- Chapter 1 drop chances: 60/30/9/1 %
- Chapter 2 drop chances: 35/40/20/5 %

**Weapon swap:** you hold a primary and a secondary weapon. Picking up a new one drops your current one. *Q is a skill key now, so swapping needs a different key.*

**Shop:**
- Sells 3 random buffs, 1 weapon and 1 heal potion (+2 HP for 25 Ginto).
- Buff prices: Common 30, Rare 60, Epic 100.
- Reroll costs 15 Ginto, then 5 more each time.

**Shrine:** choose "Heal to full" OR "Lose 2 HP, get a random Rare buff".

**Buff examples:**
- +20% damage
- +1 max shield
- Skill cooldown −25%
- Bullets pierce 1 enemy
- +15% move speed
- Heal 1 HP on room clear
- Hazard damage −50%
- Ginto drops +30%

## F. Bosses (Step 6)

- **Mini-boss:** an Elite enemy with 2 attack patterns and 3× HP.
- **Kapre (stage 5):**
  - Phase 1: radial bullet bursts, plus smoke clouds that hide bullets.
  - Phase 2 (at 50% HP): summons 4 minions and fires faster bursts.
- **Sitan (stage 10):** 3 phases, spawns lava pools, spiral bullet patterns, summons.
- **Boss HP bar** at the top of the screen. When a boss is beaten: Ginto, a buff choice, and a portal to the next stage.

---

## Step 1 — what was built (Dec 2026)

**Code** (`Assets/SCRIPTS/Room/`):
- `RoomType.cs`: the room type enum.
- `PathRules.cs`: the portal rules and weights above.
- `Portal.cs`: you stand in it to choose a room.
- `Shrine.cs`: heals you once.
- `StageDebugKeys.cs`: F1 shows debug info, F2 clears the room.
- `RoomManager.cs`: reworked to run stages with depth, portals and room types. Each stage has its own look.

**Stage looks** are set per stage in `RoomManager → Dungeons`:
- ground tile and tint
- wall and prop tint
- props (decorations)
- global light color and brightness
- the player's lantern light
- camera background

**Enemies per stage:**

| Stage | Grunt | Boss |
|---|---|---|
| 1 | Red Warrior | Black Lancer |
| 2 | Yellow Warrior | Yellow Archer |
| 3 | Purple Warrior | Purple Lancer |
| 4 | Black Warrior | Black Archer |
| 5 | Blood-tinted Black Warrior | **Kapre** placeholder (giant dark Lancer) |

All soldier art is temporary until the monster sprites arrive.

**Fix round 1 (after your first test):**
- Portals teleport you into a separate room instead of opening a wall.
- Path rules 6–8 above were added.
- Pintados now shoots arrows (`Bullet_Arrow` uses the pack's Archer arrow sprite).

**Fix round 2:** the new path rules in section B replace the earlier weight-based rules (rules 1–8). Shrine is now part of the Shop room. The Loot room only comes after a boss. Every stage has 4 fights.

**Tweak 3:** the boss now drops the reward choice in the arena, and the LOOT portal and room are removed.

## Ideas to design later (from you, Dec 2026)
- **Treasure room with hazards:** the first Event room, built in Step 3. Cross a trap-filled room to reach the chest.
- **Stage retry (Step 9):** if a stage is too hard, re-run that stage instead of the whole run. Not decided yet:
  - Do you keep the HP and buffs you had when the stage started?
  - Is there a limit on retries?
- **Gear vs hazards (Step 10):** each stage warns which hazards are coming, and you equip gear to match (for example, spike boots or a poison charm). This makes the shop and boss choices matter even more.

## Step 2 — Hazards + Treasure room (Dec 2026)
- **Traps** (`Assets/SCRIPTS/Hazards/`, sprites in `Assets/Sprites/Hazards/`):
  - `SpikeTrap`: hidden → tips peek (warning, 0.6 s) → up (1 damage).
  - `ArrowTrap` + `TrapArrow`: a wall turret whose red eye flashes, then it shoots the pack's arrow across the room.
  - `PoisonSwamp`: 1 damage per second and 30% slower; Babaylan is immune.
  - `ThornBush`: hurts and pushes you back; shoot or slash it 3 times to break it.
- **Treasure room layout** (`TreasureRoomBuilder`): a 26×9 room. You land on the left; traps fill the middle in strips:
  - a spike column (sometimes rising as a wave)
  - arrow turrets on the top and bottom walls
  - a poison puddle
  - a wall of thorns
  - Stage 1 has 3 strips, rising to 6 strips later, and traps get faster each stage.
- **Reward:** the treasure on the right is a pick-1-of-3: each buff ×2, or a new weapon.
- **How to unlock it:** find the stage's secret (see section B; `Room/SecretSpot.cs`, sprites in `RoomManager → Secrets`).
- **Settings:**
  - `RoomManager → Treasure Room Size / Treasure Buff Amount / Hazards`

**Debug keys:** F1 shows the stage, depth, room type and path so far. F2 kills every enemy in the current room. F3 spawns a TREASURE portal in the middle of the room.

## Step 2b — Unique maps + loot without HP (Dec 2026)
- **Loot boxes no longer give HP.** Healing comes only from the boss kill (50%) and the Shop's shrine.
  - Box rewards are now: NEW WEAPON, WEAPON UP (damage), +SPEED, +ENERGY, or +15 RELICS (gold). The Treasure room gives double (+30 relics, x2 buffs).
  - Random paid boxes pick speed, damage or energy (no max HP).
- **Every stage has its own props** (`RoomManager → Dungeons → Decoration Prefabs`, all in `Assets/Prefabs/Decorations/`):

  | Stage | Props |
  |---|---|
  | 1 Forest Edge | green trees, bushes, rocks, grazing sheep, wood piles |
  | 2 Deep Woods | pines, autumn trees, new bushes, stumps, drifting dust |
  | 3 Abandoned Village | black ruins, red houses, barracks, archery range, scattered tools, meat, small fires |
  | 4 Haunted Swamp | water rocks 1–4, bog puddles, sunken purple monastery/house, purple fog |
  | 5 Kapre's Heart | black and red castles, black monastery, cursed gold stones, embers |
  | Start room | blue camp (houses, tower, archery, a sheep) |
  | Shop | yellow market (houses, barracks, tower, meat, wood) |
  | Treasure | glittering gold piles around the reward |

- **No copy-paste rooms:**
  - each prop appears at most **2 times per room**;
  - every room picks a random layout: scattered, clusters, along the walls, or one side;
  - props are randomly mirrored and never stack on each other;
  - the shrine, shop boxes, rewards and portals always stay clear.
- **Settings:** `RoomManager → Max Same Decoration Per Room`, plus the `Start/Shop/Treasure Room Decorations` lists and counts.

## Balance — combat foundation BUILT (Dec 2026, waiting for your test)
**Built now:**
- **Hero HP:** Bagani 10 HP with armor (25% chance a hit is fully blocked; shows "BLOCK"), Pintados 7, Babaylan 6. Set in `CharacterSelectManager → Bagani/Pintados/Babaylan Stats`.
- **Invincibility after a hit:** 0.8 s, and the hero blinks. This also covers traps.
- **Ranged attacks:** hold Space to fire.

  | Weapon | Cooldown between shots | Range |
  |---|---|---|
  | Arrows | 0.7 s (arrow flies at 10, was 14) | 9 |
  | Fire Bolt | 0.8 s | 9 |
  | Light | 0.7 s | 9 |
  | Heavy | 0.75 s | 9 |
  | Sniper | 0.9 s | 12 |

  These start slow on purpose, so attack speed is something you earn from loot.
- **+ATTACK SPEED reward** (loot boxes, boss and treasure picks): each pick makes attacks come 15% sooner (shots, and Bagani's sword). It's capped at 0.4× the base cooldown, so attacks never become unlimited again. Settings: `PlayerBuffs → Attack Speed Step / Min Cooldown Multiplier`.

  Settings: `BulletPool → Fire Cooldown / Max Range`.
- **Bagani:** sword range 2.6, wider hit area. Raising the shield shoves enemies within 2.5 units back by 1.5 units.
- **Enemies:** they see you from 6 units (bosses 8). Hitting one wakes it and every enemy within 6 units.

**Left for the final tuning pass, after Steps 4–6:**
- items 5–7 below (stage ramp, boss HP, camera / glowing eyes)
- buff strengths (buffs will make armor, HP and the rest grow)

### Original brief (Dec 2026)

### What the numbers are today
| Thing | Now | Problem |
|---|---|---|
| Player HP | 5 | Enemy touch = 1 dmg every 0.5 s, so 2.5 s of contact kills you; boss touch kills in ~1 s |
| Getting hit | no invincibility frames | several enemies stacking on you shred HP instantly |
| Ranged shots (Arrows, Fire Bolt) | 1 dmg, **no fire cooldown** (tap as fast as you can), range **28–30 units** | screen is only ~18 × 10 units, so you kill enemies off-screen before they see you |
| Enemy sight | 4 units, and they don't wake up when shot | snipers clear rooms with zero risk |
| Bagani sword | 3 dmg, range 2 | must walk into enemies that see him at 4 → far harder than ranged heroes |
| Stage scaling | HP ×1.12 / 1.24 / 1.36 / 1.48, damage ×1 | rounding makes 3 HP × 1.12 = still 3, so stage 2 = stage 1; nothing else changes |
| Enemies per room | 5–7, the same in every stage | no rise in intensity |
| Bosses | 30 HP for stages 1–4, Kapre 90 | stage 4 boss ≈ stage 1 boss |
| Camera | size 5 (see ~9 units each side) | dark stages + lantern 7 radius are fine; ranges are the issue |

### Proposed changes
1. **Player survives fairer:** HP 5 → **8**, plus **0.8 s invincibility after a hit** (sprite blinks). Touch damage stays 1.
2. **Ranged weapons get a rhythm and a reach:**
   - hold Space to fire, with a per-weapon cooldown (Arrows 0.25 s, Fire Bolt 0.35 s, Heavy 0.5 s, Sniper 0.6 s);
   - range is capped to about one screen: Arrows/Fire **~9 units**, Sniper ~12.
3. **Enemies wake up:** sight 4 → **6**, and any enemy that's hit starts chasing (the whole group nearby too). No more free sniping.
4. **Bagani is worth playing:** sword range 2 → **2.6**, swing hits everything in the arc; shield also pushes enemies back.
5. **Stages really get harder** (each step adds something, not just tiny HP bumps):

   | Stage | Enemies/room | Enemy HP | Enemy speed | New pressure |
   |---|---|---|---|---|
   | 1 | 5 | 3 | 2.0 | – |
   | 2 | 6 | 4 | 2.1 | – |
   | 3 | 7 | 4 | 2.2 | 1–2 **ranged enemies** per room (archers shoot slow arrows) |
   | 4 | 8 | 5 | 2.3 | ranged + darkness (lantern) |
   | 5 | 9 | 6 | 2.5 | ranged + faster grunts, touch damage 2 |

6. **Bosses scale:** 40 / 55 / 70 / 85 HP, **Kapre 150**; their shooting speeds up each stage (2.0 s → 1.0 s).
7. **Visibility:** camera 5 → **5.5** (a little more view); in dark stages, enemies get faint glowing eyes, so you can still see threats in the dark.

### Rough targets
- A normal room takes about 30–45 s; an elite room about 60 s; a boss 60–90 s.
- Without buffs, a careless player should die around stage 3; a good player with buffs should finish stage 5.

---

## Potion plan for 10 stages (OLD proposal — replaced by the Progression plan below)

Rules: potions restore a **percent of the bar**, so they stay fair when max energy grows. Estimated income is about 45 gold per stage (about 450 over 10 stages).

| Potion level | Stages | HP | Spirit | Speed | HP and Spirit price | Speed price | Upgrade cost (once, all potions) |
|---|---|---|---|---|---|---|---|
| Small | 1-3 | 30% | 40% | 5 s | 8 | 10 | - |
| Medium | 4-6 | 50% | 65% | 7 s | 11 | 13 | 30 |
| Large | 7-10 | 75% | 100% | 9 s | 14 | 16 | 60 |

Bag: 3 of each, then 4 (20 gold, from stage 2), then 5 (40 gold, from stage 5). This replaces the earlier 5/7 idea, because large potions are much stronger.

Build order: percent potions first; upgrades and bag with Step 5 (buffs and shop); final numbers after Chapter 2 (Step 8) is playable.

## Progression plan (agreed direction, Dec 12 2026 — numbers not final, not built)

**Why:** later stages have stronger, tankier monsters, so the hero must grow too. Three layers of growth, built in this order:

| Layer | What | Lasts | When |
|---|---|---|---|
| 1. Potions | HP, Spirit (energy/mana), Speed, **Lunas Elixir** (HP + energy), later Attack | One use | Steps 14–15 |
| 2. Run upgrades | +Max HP, +Max Energy/Mana, +Attack, +Attack speed, +Move speed from boss/treasure rewards and the shop | Until the run ends | Step 16 |
| 3. Saved progress | Equipment and/or permanent stats kept between runs (levels/XP vs stat points: **not decided**) | Forever (save file) | Steps 17–18 |

### Step 14 — HP ×10 scale
Everything ×10 so numbers read well and upgrades can grow in small steps (feel stays the same).

| Hero | HP | Energy/Mana |
|---|---|---|
| Bagani | 150 (+25% block) | 120 |
| Pintados | 120 | 90 |
| Babaylan | 100 | 100 |

Basic enemy hit 10, boss hit 20, traps/swamp/thorns ×10, Babaylan heal 25, bear 150 HP, Shrine full heal, boss heal 50%.

**HP growth target over 10 stages** (from run upgrades): about +15 HP per upgrade, roughly 1 upgrade per stage → Pintados ~120 at stage 1, ~250 by stage 10. Enemy damage grows from 10 (stage 1) to about 25 (stage 10); enemy HP keeps the stage multiplier.

### Step 15 — Potion tiers unlock by stage
Higher tiers are for higher maps, so they **unlock by stage**. Lower tiers stay in the shop and stay cheap, so a strong hero can still buy small potions.

| Tier | Unlocks | HP | Spirit | Lunas (HP + energy) | Price HP/Spirit | Price Lunas |
|---|---|---|---|---|---|---|
| Mini | Stage 1 | +25 | +25 | +15 / +15 | 8 | 14 |
| Greater | Stage 3 | +45 | +45 | +30 / +30 | 12 | 20 |
| Large | Stage 6 | +70 | +70 | +50 / +50 | 16 | 26 |
| Full | Stage 9 | full | full | both full | 22 | 34 |

Only Chapter 1 (stages 1–5) exists, so for now only Mini and Greater can appear; Large/Full turn on when Chapter 2 is built. Icons: 12 new pixel bottles, bigger and fancier per tier (red HP, rainbow Spirit, red+rainbow swirl Lunas). Keys: 1 HP, 2 Spirit, 3 Speed, 4 Lunas. Bag upgrade (idea 11) still applies.

### Open questions (decide later)
- Levels/XP **or** just stat upgrades? (Recommendation: stat upgrades only during a run; decide meta progression with the save system.)
- Equipment slots and what stats gear gives.
- What the save file keeps between runs.

## Stats & gear plan (proposal, Dec 12 2026 — numbers not final, not built)

### Three simple stats
| Stat | Potion colour | What 1 point gives |
|---|---|---|
| **STR** (strength) | Black | +5% damage (all attacks and skills) |
| **INT** (intelligence) | Blue | +5 max energy/mana |
| **DEX** (dexterity) | White | +3% attack speed |

Every hero starts at 0 in each; points last until the run ends.

### Permanent stat potions (shop)
Cheap at first, **price goes up every time you buy one**, so you can buy often early and still feel yourself getting stronger every stage.

| Size | Gives | Start price | Icons (tools/potions 2) |
|---|---|---|---|
| Small | +1 point | 10 | STR 4, INT 3, DEX 5 |
| Medium | +2 points | 18 | STR 16, INT 15, DEX 17 |
| Large | +3 points | 26 | STR 28, INT 27, DEX 29 |

Each stat potion bought adds +2 gold to the next stat potion's price. (Medium/Large may also unlock by stage like the healing potions.)

### Gear (from your packs: tools/shield, tools/belt, tools/bow, tools/swords, magic Book)
| Slot | Stat | Who | Icons |
|---|---|---|---|
| **Shield / charm** | Armor = % less damage taken (cap 50%) | Everyone | shield 1–36 (shields), 37–48 (charms, good for Babaylan) |
| **Belt** | Critical chance (crit = double damage) | Everyone, best for Pintados | belt 1–48 |
| **Weapon** | Damage / attack speed | Pintados bows, Bagani swords, Babaylan magic books | bow 1–48, swords, magic Book icons |

Rarity by drop source: Elite = common/rare, Treasure room = rare/epic, Boss = epic/legendary. Gear needs a small equipment screen (step 16b).

### Gear per hero (proposal, Dec 12 2026)
What's in the packs: `tools/shield` 1–11 round shields, 12–36 kite/tower shields, **37–48 charms & sceptres** (37/39/40/42/47 amulets, 38/43–46/48 sceptres/wands); `tools/bow` 1–24 bows, **25–48 crossbows**, **33–36 staffs**; `tools/swords` 70 swords; `magic Book` spellbooks; `tools/belt` 48 belts.

| Hero | Weapon | Off-hand | Belt (everyone) |
|---|---|---|---|
| Bagani | Sword: damage | **Shield**: armor + block chance; special: thorns (hurt attackers), bash-stun on block, heal on block | crit chance |
| Pintados | **Bow**: attack speed + damage; special (one per bow): explosive AoE, frost (slow chance), stun chance, poison, pierce. **Crossbow**: slow, big hits, knockback | (later: quiver) | crit chance (best for him) |
| Babaylan | **Staff** (bow pack 33–36, shield 38/43–46/48): fire bolt damage + INT | **Amulet** (shield 37/39/40/42/47) or spellbook: mana regen, longer summons, stronger pets | crit chance |

Rarity adds the special effect: common = stats only, rare = 1 small effect, epic = stronger effect, legendary = 2 effects.

### Stat rule change (proposal)
STR = normal attacks, **INT = max mana/energy + skill & summon power** (all heroes' Q/E), DEX = attack speed. Then INT is Babaylan's main stat.

### Summons (proposal)
- Summons **cost mana and last a set time** (not unlimited, no mana drain): small pet 50 mana / 20 s, dragon ~80 mana / 8–10 s. One summon at a time.
- Power scales with **INT and the stage** (pet damage x (1 + 5% per INT) x stage multiplier), so pets stay useful later without a dragon being OP.
- Mana regen only from **amulets** (small, e.g. +1/s), since normal regen is off on purpose.
- Amulets: +summon time, +pet HP, -summon cost.

### Babaylan pets (idea)
Beating an Elite or Boss gives Babaylan a chance to tame its spirit as a new summon (choose which one to summon). Wait for the monster sprites.

### Note
With STR adding % damage, enemy HP should also move to a bigger scale (x10 like the player) so % bonuses show up as clear numbers. Do this together with step 16.

## Element chart (built 2026-12-12)

Weak = x1.5 damage, status effects last x1.4. Resist = x0.6 damage, statuses x0.5. Nothing is immune.

| # | Stage | Weak | Resist | Boss twist |
|---|---|---|---|---|
| 1 | Forest Edge | Fire, Wind | Poison, Water | Vine Weep: also weak Earth, resists Wind |
| 2 | Enchanted Forest | Dark, Death | Light, Spirit | Forest Kapre: also weak Fire, resists Dark |
| 3 | Old Ruins | Ice, Water | Earth, Poison | |
| 4 | Cave Ruins | Light, Poison | Dark, Earth | |
| 5 | Volcano Slopes | Water, Ice | Fire, Wind | |
| 6 | Lava Core | Ice, Earth | Fire, Lightning | |
| 7 | Graveyard | Light, Spirit | Poison, Death | |
| 8 | Catacombs | Earth, Fire | Blood, Death | |
| 9 | Snow Field | Fire, Lightning | Ice, Water | |
| 10 | Frozen Cave | Lightning, Blood | Ice, Wind | |
| 11 | Curse Land | Spirit, Wind | Dark, Death | |
| 12 | Dracula's Castle | Light, Water | Blood, Dark | |

Hazard wards (shield / belt / amulet element halves the hazard): same element, or Water/Ice vs Fire, Fire vs Ice, Light vs Poison and Dark, Wind vs Earth, Earth vs Wind. Current hazards: poison pond = Poison, spikes + thorns = Earth, dart turret = Wind. Future lava = Fire, snow/ice = Ice.

