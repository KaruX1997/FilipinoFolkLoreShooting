#!/usr/bin/env python3
"""Monster importer: turns the monster sprite packs into enemy prefabs.

For every monster in MONSTERS it
  1. slices its PNG sheets into frames (writes the .png.meta: Multiple sprites, point filter,
     no compression, PPU 64, pivot = centre of the idle pose so animations don't jump),
  2. writes a prefab in Assets/Prefabs/Enemies/ cloned from Spawn_Item.prefab (normal / elite)
     or Boss.prefab (boss), with the frames on its Sprite child (EnemySpriteAnimator),
     HP / speed, a collider that fits the body and the HP bar above its head.

Sheet layouts:
  grid  = 4 rows (down, up, left, right) of `cell`-px frames; row 3 faces right (slimes, plants, orcs, vampires)
  strip = one row, frame width = sheet height (Skeleton, Santelmo, Vine Weep, ghosts, Babaylan)
  frames = one PNG per frame (Walk1.png, Walk2.png ...; lizard, medusa): anims give the file prefix; they are
           joined into a strip per monster under <folder>/_strips/<Name>/ and then read as `strip`
  seq    = CraftPix "PNG Sequences/<Anim>/*.png" (900 px vector frames; minotaur, oracle, reapers, golems):
           every frame of every anim is trimmed to one shared box, padded square, shrunk to `cell` px
           (smooth resize, bilinear filter) and joined into strips under <folder>/_strips/<Name>/

Run from the project folder:  python3 Tools/monster_import.py [MonsterName ...]
Re-running is safe: guids are derived from the names, so prefabs/sprites keep their ids.
Add a new monster = add an entry to MONSTERS. Needs Pillow (pip install pillow).
"""
import hashlib
import os
import re
import sys

from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
MON = os.path.join(ROOT, 'Assets/sprite2/Monster')
PREFABS = os.path.join(ROOT, 'Assets/Prefabs/Enemies')
META_TEMPLATE = os.path.join(ROOT, 'Assets/sprite2/babaylan/Hurt.png.meta')   # known-good sliced-sheet meta
PPU = 64

SLIME = 'normal monster/slime 123 normal/PNG'
PLANT = 'normal monster/plant 1 2 3 normal mobs/PNG'
ORC = 'mini BOsses/Orcs 1 2 3/PNG'
VAMP = 'big boss/12vampire as Boss/PNG'

MONSTERS = {
    # ---- Stage 1: Forest Edge
    'Mob_Slime1': dict(role='normal', layout='grid', cell=64, folder=SLIME + '/Slime1/Without_shadow',
                       anims=dict(idle='Slime1_Idle_without_shadow.png', run='Slime1_Walk_without_shadow.png',
                                  attack='Slime1_Attack_without_shadow.png'),
                       scale=2.2, hp=30, speed=1.8, fps=10),
    'Mob_Plant1': dict(role='normal', layout='grid', cell=64, folder=PLANT + '/Plant1/Without_shadow',
                       anims=dict(idle='Plant1_Idle_without_shadow.png', run='Plant1_Walk_without_shadow.png',
                                  attack='Plant1_Attack_without_shadow.png'),
                       scale=2.0, hp=40, speed=1.5, fps=9),
    'Elite_Orc1': dict(role='elite', layout='grid', cell=64, folder=ORC + '/Orc1/Without_shadow',
                       anims=dict(idle='orc1_idle_without_shadow.png', run='orc1_walk_without_shadow.png',
                                  attack='orc1_attack_without_shadow.png'),
                       scale=2.0, hp=40, speed=2.0, fps=10),
    'Boss_VineWeep': dict(role='boss', layout='strip', folder='big boss/5santel/vineWEEP Plant',
                          anims=dict(idle='Idle.png', run='Walk.png', attack='Attack_1.png'),
                          scale=2.6, hp=300, speed=1.0, fps=9,
                          weak=['Poison'], resist=['Light']),   # rot eats its heartwood; it drinks the sunlight
    # ---- Stage 3: Old Ruins
    'Mob_Lizard': dict(role='normal', layout='frames', folder='mini BOsses/lizard',
                       anims=dict(idle='Idle', run='Walk', attack='Attack'),
                       scale=1.15, hp=55, speed=1.9, fps=9),
    'Elite_LizardKing': dict(role='elite', layout='frames', folder='mini BOsses/lizard',
                       anims=dict(idle='Idle', run='Walk', attack='Attack'),
                       scale=1.3, hp=60, speed=1.9, fps=9, tint=(1.0, 0.78, 0.5)),
    'Boss_Medusa': dict(role='boss', layout='frames', folder='big boss/3medusa',
                       anims=dict(idle='Idle', run='Walk', attack='Attack'),
                       scale=2.8, hp=450, speed=1.1, fps=9,
                       weak=['Death'], resist=['Dark']),   # in the old myth she was the one mortal gorgon; her curse shrugs off Dark
    # ---- Stage 4: Cave Ruins (orc tribe; tinted copies so they don't look like the forest orcs)
    'Mob_CaveOrc1': dict(role='normal', layout='grid', cell=64, folder=ORC + '/Orc1/Without_shadow', own_copy=True,
                       anims=dict(idle='orc1_idle_without_shadow.png', run='orc1_run_without_shadow.png',
                                  attack='orc1_attack_without_shadow.png'),
                       scale=2.0, hp=60, speed=2.1, fps=11, tint=(0.72, 0.8, 0.9)),
    'Mob_CaveOrc2': dict(role='normal', layout='grid', cell=64, folder=ORC + '/Orc2/Without_shadow', own_copy=True,
                       anims=dict(idle='orc2_idle_without_shadow.png', run='orc2_run_without_shadow.png',
                                  attack='orc2_attack_without_shadow.png'),
                       scale=2.1, hp=70, speed=1.9, fps=11, tint=(0.8, 0.76, 0.7)),
    'Elite_OrcBrute': dict(role='elite', layout='grid', cell=64, folder=ORC + '/Orc2/Without_shadow', own_copy=True,
                       anims=dict(idle='orc2_idle_without_shadow.png', run='orc2_walk_without_shadow.png',
                                  attack='orc2_attack_without_shadow.png'),
                       scale=2.3, hp=70, speed=1.9, fps=10, tint=(0.95, 0.55, 0.5)),
    'Boss_OrcChieftain': dict(role='boss', layout='grid', cell=64, folder=ORC + '/Orc3/Without_shadow', own_copy=True,
                       anims=dict(idle='orc3_idle_without_shadow.png', run='orc3_walk_without_shadow.png',
                                  attack='orc3_attack_without_shadow.png'),
                       scale=4.0, hp=500, speed=1.15, fps=9, tint=(0.62, 0.66, 0.78),
                       weak=['Lightning'], resist=['Fire']),   # iron armour draws lightning; a forge-born chief shrugs off fire
    # ---- Stage 5: Volcano Slopes
    'Mob_FireSlime': dict(role='normal', layout='grid', cell=64, folder=SLIME + '/Slime3/Without_shadow',
                       anims=dict(idle='Slime3_Idle_without_shadow.png', run='Slime3_Walk_without_shadow.png',
                                  attack='Slime3_Attack_without_shadow.png'),
                       scale=2.3, hp=70, speed=1.8, fps=10),
    'Mob_EmberSlime': dict(role='normal', layout='grid', cell=64, folder=SLIME + '/Slime3/Without_shadow', own_copy=True,
                       anims=dict(idle='Slime3_Idle_without_shadow.png', run='Slime3_Run_without_shadow.png',
                                  attack='Slime3_Attack_without_shadow.png'),
                       scale=1.8, hp=50, speed=2.6, fps=12, tint=(1.0, 0.72, 0.5)),
    'Elite_Gotoku': dict(role='elite', layout='strip', folder='mini BOsses/ghost mini boss/Gotoku',
                       anims=dict(idle='Idle.png', run='Walk.png', attack='Attack_1.png'),
                       scale=1.6, hp=80, speed=1.9, fps=10),
    'Boss_Santelmo': dict(role='boss', layout='strip', folder='big boss/5santel/SanTelmo',
                       anims=dict(idle='Idle.png', run='Run.png', attack='Attack.png'),
                       scale=4.0, hp=550, speed=1.2, fps=10,
                       weak=['Earth'], resist=['Spirit']),   # earth smothers the flame; it is a soul already
    # ---- Stage 6: Lava Core (Mob_FireSlime from stage 5 is re-used as the second mob)
    'Mob_SmallDragon': dict(role='normal', layout='frames', folder='mini BOsses/small_dragon',
                       anims=dict(idle='Idle', run='Walk', attack='Attack'),
                       scale=1.5, hp=80, speed=2.0, fps=9, tint=(1.0, 0.62, 0.5)),
    'Elite_DrakeLord': dict(role='elite', layout='frames', folder='mini BOsses/small_dragon',
                       anims=dict(idle='Idle', run='Walk', attack='Attack'),
                       scale=1.7, hp=90, speed=2.0, fps=11, tint=(0.95, 0.4, 0.32)),
    'Boss_RedDragon': dict(role='boss', layout='frames', folder='big boss/6dragon',
                       anims=dict(idle='Idle', run='Walk', attack='Attack'),
                       scale=1.9, hp=650, speed=1.2, fps=10, tint=(1.0, 0.42, 0.36),
                       weak=['Water'], resist=['Ice']),   # steam douses its fire; frost melts on its scales
    # ---- Stage 7: Graveyard
    'Mob_Skeleton': dict(role='normal', layout='strip', folder='normal monster/Skeleton',
                       anims=dict(idle='Idle.png', run='Walk.png', attack='Attack_1.png'),
                       scale=1.5, hp=85, speed=1.9, fps=10),
    'Mob_BoneRunner': dict(role='normal', layout='strip', folder='normal monster/Skeleton', own_copy=True,
                       anims=dict(idle='Idle.png', run='Run.png', attack='Attack_2.png'),
                       scale=1.35, hp=65, speed=2.7, fps=12, tint=(0.75, 0.9, 0.78)),
    'Elite_GiantSkeleton': dict(role='elite', layout='strip', folder='normal monster/Skeleton', own_copy=True,
                       anims=dict(idle='Idle.png', run='Walk.png', attack='Special_attack.png'),
                       scale=1.8, hp=100, speed=1.7, fps=9, tint=(0.95, 0.88, 0.7)),
    'Boss_Onre': dict(role='boss', layout='strip', folder='mini BOsses/ghost mini boss/Onre',
                       anims=dict(idle='Idle.png', run='Flight.png', attack='Attack_1.png'),
                       scale=2.6, hp=700, speed=1.3, fps=10,
                       weak=['Fire'], resist=['Dark']),   # funeral fire sends her on; she was born of the dark
    # ---- Stage 8: Catacombs (Mob_Skeleton from stage 7 is re-used as the second mob)
    'Mob_Ghoul': dict(role='normal', layout='grid', cell=64, folder=VAMP + '/Vampires1/Without_shadow', own_copy=True,
                       anims=dict(idle='Vampires1_Idle_without_shadow.png', run='Vampires1_Run_without_shadow.png',
                                  attack='Vampires1_Attack_without_shadow.png'),
                       scale=2.2, hp=90, speed=2.4, fps=11, tint=(0.62, 0.75, 0.62)),
    'Elite_Vampire': dict(role='elite', layout='grid', cell=64, folder=VAMP + '/Vampires1/Without_shadow',
                       anims=dict(idle='Vampires1_Idle_without_shadow.png', run='Vampires1_Walk_without_shadow.png',
                                  attack='Vampires1_Attack_without_shadow.png'),
                       scale=2.5, hp=110, speed=2.1, fps=10),
    'Boss_Yurei': dict(role='boss', layout='strip', folder='mini BOsses/ghost mini boss/Yurei',
                       anims=dict(idle='Idle.png', run='Walk.png', attack='Attack_3.png'),
                       scale=2.6, hp=750, speed=1.35, fps=10,
                       weak=['Light'], resist=['Ice']),   # daylight drives her off; the cold of the tomb is hers
    # ---- Stage 9: Snow Field
    'Mob_FrostSlime': dict(role='normal', layout='grid', cell=64, folder=SLIME + '/Slime2/Without_shadow',
                       anims=dict(idle='Slime2_Idle_without_shadow.png', run='Slime2_Walk_without_shadow.png',
                                  attack='Slime2_Attack_without_shadow.png'),
                       scale=2.3, hp=95, speed=1.8, fps=10, tint=(0.75, 0.92, 1.0)),
    'Mob_SnowSlime': dict(role='normal', layout='grid', cell=64, folder=SLIME + '/Slime2/Without_shadow', own_copy=True,
                       anims=dict(idle='Slime2_Idle_without_shadow.png', run='Slime2_Run_without_shadow.png',
                                  attack='Slime2_Attack_without_shadow.png'),
                       scale=1.8, hp=70, speed=2.7, fps=12, tint=(0.95, 0.98, 1.0)),
    'Elite_FrostKing': dict(role='elite', layout='grid', cell=64, folder=SLIME + '/Slime2/Without_shadow', own_copy=True,
                       anims=dict(idle='Slime2_Idle_without_shadow.png', run='Slime2_Walk_without_shadow.png',
                                  attack='Slime2_Attack_without_shadow.png'),
                       scale=2.8, hp=120, speed=1.7, fps=9, tint=(0.55, 0.8, 1.0)),
    'Boss_IceJinn': dict(role='boss', layout='frames', folder='big boss/9jinn',
                       anims=dict(idle='Idle', run='Flight', attack='Attack'),
                       scale=2.2, hp=800, speed=1.4, fps=9,
                       weak=['Dark'], resist=['Water']),   # a jinn of winter light fears the dark; it is made of frozen water
    # ---- Stage 10: Frozen Cave (no frost-boss sprite in the packs: the big dragon in ice colours = Frost Wyrm)
    'Mob_IceWhelp': dict(role='normal', layout='frames', folder='mini BOsses/small_dragon',
                       anims=dict(idle='Idle', run='Walk', attack='Attack'),
                       scale=1.5, hp=105, speed=2.1, fps=9, tint=(0.62, 0.85, 1.0)),
    'Mob_CrystalSlime': dict(role='normal', layout='grid', cell=64, folder=SLIME + '/Slime2/Without_shadow', own_copy=True,
                       anims=dict(idle='Slime2_Idle_without_shadow.png', run='Slime2_Walk_without_shadow.png',
                                  attack='Slime2_Attack_without_shadow.png'),
                       scale=2.2, hp=100, speed=1.9, fps=10, tint=(0.85, 0.7, 1.0)),
    'Elite_FrostDrake': dict(role='elite', layout='frames', folder='mini BOsses/small_dragon',
                       anims=dict(idle='Idle', run='Walk', attack='Attack'),
                       scale=1.8, hp=130, speed=2.0, fps=11, tint=(0.9, 0.97, 1.0)),
    'Boss_FrostWyrm': dict(role='boss', layout='frames', folder='big boss/6dragon',
                       anims=dict(idle='Idle', run='Walk', attack='Attack'),
                       scale=1.9, hp=850, speed=1.25, fps=10, tint=(0.55, 0.82, 1.0),
                       weak=['Fire'], resist=['Water']),   # fire melts the ice scales; water just freezes on it
    # ---- Stage 11: Curse Land
    'Mob_CursePlant': dict(role='normal', layout='grid', cell=64, folder=PLANT + '/Plant2/Without_shadow', own_copy=True,
                       anims=dict(idle='Plant2_Idle_without_shadow.png', run='Plant2_Walk_without_shadow.png',
                                  attack='Plant2_Attack_without_shadow.png'),
                       scale=2.1, hp=115, speed=1.7, fps=9, tint=(0.62, 0.42, 0.72)),
    'Mob_BloodPlant': dict(role='normal', layout='grid', cell=64, folder=PLANT + '/Plant3/Without_shadow', own_copy=True,
                       anims=dict(idle='Plant3_Idle_without_shadow.png', run='Plant3_Walk_without_shadow.png',
                                  attack='Plant3_Attack_without_shadow.png'),
                       scale=2.1, hp=125, speed=1.8, fps=9, tint=(0.85, 0.35, 0.38)),
    'Elite_VampireCountess': dict(role='elite', layout='grid', cell=64, folder=VAMP + '/Vampires3/Without_shadow',
                       anims=dict(idle='Vampires3_Idle_without_shadow.png', run='Vampires3_Walk_without_shadow.png',
                                  attack='Vampires3_Attack_without_shadow.png'),
                       scale=2.5, hp=140, speed=2.2, fps=10),
    'Boss_Demon': dict(role='boss', layout='frames', folder='big boss/11demon',
                       anims=dict(idle='Idle', run='Walk', attack='Attack'),
                       scale=2.3, hp=1200, speed=1.35, fps=9,   # final boss (stage 12)
                       weak=['Light'], resist=['Blood']),   # holy light burns him; blood is his offering
    # ---- Stage 12: Dracula's Castle
    'Mob_ArmoredSkeleton': dict(role='normal', layout='strip', folder='normal monster/Skeleton', own_copy=True,
                       anims=dict(idle='Idle.png', run='Walk.png', attack='Attack_3.png'),
                       scale=1.6, hp=140, speed=1.8, fps=10, tint=(0.66, 0.7, 0.8)),
    'Mob_Thrall': dict(role='normal', layout='grid', cell=64, folder=VAMP + '/Vampires2/Without_shadow', own_copy=True,
                       anims=dict(idle='Vampires2_Idle_without_shadow.png', run='Vampires2_Run_without_shadow.png',
                                  attack='Vampires2_Attack_without_shadow.png'),
                       scale=2.1, hp=110, speed=2.5, fps=11, tint=(0.75, 0.68, 0.72)),
    'Elite_BloodKnight': dict(role='elite', layout='strip', folder='normal monster/Skeleton', own_copy=True,
                       anims=dict(idle='Idle.png', run='Walk.png', attack='Special_attack.png'),
                       scale=1.9, hp=160, speed=1.8, fps=9, tint=(0.9, 0.4, 0.42)),
    'Boss_Dracula': dict(role='boss', layout='grid', cell=64, folder=VAMP + '/Vampires2/Without_shadow',
                       anims=dict(idle='Vampires2_Idle_without_shadow.png', run='Vampires2_Walk_without_shadow.png',
                                  attack='Vampires2_Attack_without_shadow.png'),
                       scale=5.0, hp=1000, speed=1.5, fps=10,   # stage 11 boss
                       weak=['Fire'], resist=['Poison']),   # fire ends him for good; poison is nothing to dead blood
    # ---- Stage 2: Enchanted Forest
    'Mob_Plant2': dict(role='normal', layout='grid', cell=64, folder=PLANT + '/Plant2/Without_shadow',
                       anims=dict(idle='Plant2_Idle_without_shadow.png', run='Plant2_Walk_without_shadow.png',
                                  attack='Plant2_Attack_without_shadow.png'),
                       scale=2.0, hp=45, speed=1.5, fps=9),
    'Mob_Plant3': dict(role='normal', layout='grid', cell=64, folder=PLANT + '/Plant3/Without_shadow',
                       anims=dict(idle='Plant3_Idle_without_shadow.png', run='Plant3_Walk_without_shadow.png',
                                  attack='Plant3_Attack_without_shadow.png'),
                       scale=2.0, hp=50, speed=1.6, fps=9),
    'Elite_Orc2': dict(role='elite', layout='grid', cell=64, folder=ORC + '/Orc2/Without_shadow',
                       anims=dict(idle='orc2_idle_without_shadow.png', run='orc2_walk_without_shadow.png',
                                  attack='orc2_attack_without_shadow.png'),
                       scale=2.0, hp=45, speed=2.0, fps=10),
    'Boss_ForestKapre': dict(role='boss', layout='grid', cell=64, folder=ORC + '/Orc3/Without_shadow',
                       anims=dict(idle='orc3_idle_without_shadow.png', run='orc3_walk_without_shadow.png',
                                  attack='orc3_attack_without_shadow.png'),
                       scale=4.0, hp=400, speed=1.0, fps=9, tint=(0.78, 0.6, 0.45),
                       weak=['Fire'], resist=['Dark']),
    # ---- New bosses / elites (2026-12-13, user): CraftPix PNG-sequence chibis
    'Mob_Minotaur': dict(role='normal', layout='seq', cell=128, folder='big boss/2minotor stage',
                       anims=dict(idle='Idle', run='Walking', attack='Slashing', hurt='Hurt', death='Dying'),
                       scale=1.25, hp=110, speed=1.5, fps=14),   # stage 2's boss as Medusa's helper (stage 3)
    'Elite_EarthGolem': dict(role='elite', layout='seq', cell=128, folder='mini BOsses/golem2 elite earth',
                       anims=dict(idle='Idle', run='Walking', attack='Slashing', hurt='Hurt', death='Dying'),
                       scale=1.35, hp=95, speed=1.5, fps=14),   # stage 4 elite
    'Mob_Medusa': dict(role='normal', layout='frames', folder='big boss/3medusa',
                       anims=dict(idle='Idle', run='Walk', attack='Attack'),
                       scale=1.7, hp=140, speed=1.3, fps=9),   # stage 3's boss as the Dark Oracle's helper (stage 4)
    'Mob_LavaGolem': dict(role='normal', layout='seq', cell=128, folder='mini BOsses/golem3 lava',
                       anims=dict(idle='Idle', run='Walking', attack='Slashing', hurt='Hurt', death='Dying'),
                       scale=1.1, hp=110, speed=1.6, fps=14),   # stage 6 normal monster (lava-proof by name)
    'Elite_BlueDrake': dict(role='elite', layout='frames', folder='mini BOsses/small_dragon',
                       anims=dict(idle='Idle', run='Walk', attack='Attack'),
                       scale=1.8, hp=125, speed=2.0, fps=11, tint=(0.5, 0.7, 1.0)),   # stage 9 elite (deep-blue drake)
    'Mob_IceGolem': dict(role='normal', layout='seq', cell=128, folder='big boss/10golem ice',
                       anims=dict(idle='Idle', run='Walking', attack='Slashing', hurt='Hurt', death='Dying'),
                       scale=1.1, hp=140, speed=1.5, fps=14),   # stage 10 helper (small copy of the stage 9 boss)
    'Mob_VineWeep': dict(role='normal', layout='strip', folder='big boss/5santel/vineWEEP Plant', own_copy=True,
                       anims=dict(idle='Idle.png', run='Walk.png', attack='Attack_1.png'),
                       scale=1.5, hp=70, speed=1.3, fps=9),   # stage 1's boss as a helper of the stage 2 boss
    'Boss_Minotaur': dict(role='boss', layout='seq', cell=128, folder='big boss/2minotor stage',
                       anims=dict(idle='Idle', run='Walking', attack='Slashing', hurt='Hurt', death='Dying'),
                       scale=1.9, hp=400, speed=1.15, fps=14,
                       weak=['Lightning'], resist=['Earth']),   # a storm scatters the herd-lord; stone can't stop horns
    'Boss_DarkOracle': dict(role='boss', layout='seq', cell=128, folder='big boss/4dark oracle stage 4',
                       anims=dict(idle='Idle', run='Walking', attack='Throwing', hurt='Hurt', death='Dying'),
                       scale=1.4, hp=500, speed=1.2, fps=14,
                       weak=['Blood'], resist=['Death']),   # hurt the mangkukulam and her curse breaks; she brews death itself
    'Elite_LavaGolem': dict(role='elite', layout='seq', cell=128, folder='mini BOsses/golem3 lava',
                       anims=dict(idle='Idle', run='Walking', attack='Slashing', hurt='Hurt', death='Dying'),
                       scale=1.35, hp=90, speed=1.6, fps=14),
    'Elite_Onre': dict(role='elite', layout='strip', folder='mini BOsses/ghost mini boss/Onre', own_copy=True,
                       anims=dict(idle='Idle.png', run='Flight.png', attack='Attack_1.png'),
                       scale=1.8, hp=100, speed=1.8, fps=10),
    'Elite_Yurei': dict(role='elite', layout='strip', folder='mini BOsses/ghost mini boss/Yurei', own_copy=True,
                       anims=dict(idle='Idle.png', run='Walk.png', attack='Attack_1.png'),
                       scale=1.8, hp=110, speed=1.8, fps=10),
    'Boss_GraveReaper': dict(role='boss', layout='seq', cell=128, folder='big boss/7reaper',
                       anims=dict(idle='Idle', run='Walking', attack='Slashing', hurt='Hurt', death='Dying'),
                       scale=2.0, hp=700, speed=1.35, fps=14,
                       weak=['Wind'], resist=['Lightning']),   # the wind tears his shroud; storms are his weather
    'Boss_CryptReaper': dict(role='boss', layout='seq', cell=128, folder='big boss/8reaper',
                       anims=dict(idle='Idle', run='Walking', attack='Slashing', hurt='Hurt', death='Dying'),
                       scale=2.0, hp=750, speed=1.4, fps=14,
                       weak=['Ice'], resist=['Fire']),   # cold makes old bones brittle; he was burnt once and fire can't touch him now
    'Boss_IceGolem': dict(role='boss', layout='seq', cell=128, folder='big boss/10golem ice',
                       anims=dict(idle='Idle', run='Walking', attack='Slashing', hurt='Hurt', death='Dying'),
                       scale=2.1, hp=850, speed=1.15, fps=14,
                       weak=['Spirit'], resist=['Wind']),   # break the spirit that moves it; it was born in the blizzard
}


# ---------------------------------------------------------------- monster skills (Enemies/MonsterSkills)
# Only monsters whose pack has real skill art get skills here (2026-12-13, user). Each skill:
#   anim  = the monster's cast pose (a sheet / frame prefix / seq folder like its other anims; may be one it
#           already uses, e.g. 'Attack')
#   fx    = ('strip', 'File.png') | ('frames', 'Prefix') | ('image', 'Vector Parts/Sword.png'): projectile /
#           cloud / impact frames from the same pack folder, sliced with a centre pivot
#   effect = else a SkillEffects list by name (rockSpikes, iceRing, spiritRise, poisonBurst2, fireWall ...)
#   kind / element as names; the other keys are MonsterSkill fields (cooldown, range, windup, damage, count,
#   spread, radius, speed, status, fxScale, fxSpin, color, fps).
CONTROLS = ['None', 'Knock', 'Stun', 'Airborne', 'Freeze', 'Possess']
COUNTERS = ['None', 'Break', 'Cover', 'Close', 'Far']
SLASH = ('image', 'Vector Parts/SlashFX.png')
KINDS = ['Shot', 'Breath', 'Charge', 'Leap', 'Nova', 'Cloud', 'Rain', 'Gaze', 'Lash', 'Ambush', 'Doom', 'Sanctuary', 'Field', 'Drain', 'Quake', 'Hook', 'Summon', 'Rally', 'Guard']
ELEMENTS = ['None', 'Fire', 'Ice', 'Lightning', 'Poison', 'Water', 'Wind', 'Earth', 'Light', 'Dark', 'Death', 'Blood', 'Spirit']
SWORD = ('image', 'Vector Parts/Sword.png')
ICE = (0.65, 0.88, 1.0)


def breath(element, color, damage, rng=4.5):
    return dict(name='Hininga', kind='Breath', anim='Attack', fx=('frames', 'Fire_Attack'), fxScale=1.0, color=color,
                cooldown=7, range=rng, windup=0.7, damage=damage, spread=40, speed=7, element=element, status=2)


def spit(element, color):
    return dict(name='Buga', kind='Shot', anim='Attack', fx=('frames', 'Fire_Attack'), fxScale=0.8, color=color,
                cooldown=6, range=7, windup=0.5, damage=10, speed=6, element=element, status=1.5)


def leap(name, anim, effect, damage, radius, element='Earth', cooldown=8, scale=1.2, color=(1, 1, 1)):
    return dict(name=name, kind='Leap', anim=anim, effect=effect, fxScale=scale, color=color, cooldown=cooldown,
                range=7, windup=0.9, damage=damage, radius=radius, element=element, status=1.5)


def scream(element, color, damage=12):
    return dict(name='Sigaw', kind='Nova', anim='Scream.png', effect='spiritRise', fxScale=2.0, color=color,
                cooldown=9, range=3.5, windup=0.8, damage=damage, radius=2.6, element=element, status=2)


SKILLS = {
    # Stage 1
    'Boss_VineWeep': [
        dict(name='Ulap ng Lason', kind='Cloud', anim='Poison.png', fx=('strip', 'Cloud_posion.png'), fxScale=1.6,
             color=(0.65, 1.0, 0.45), cooldown=7, range=7, windup=0.8, damage=15, radius=1.4, element='Poison', status=4),
        dict(name='Hagupit ng Baging', kind='Lash', anim='Attack_3.png', effect='poisonBurst', fxScale=0.6,
             color=(0.6, 1.0, 0.5), cooldown=5, range=4, windup=0.6, damage=18, radius=0.5, element='Poison', status=2),
        dict(name='Tagong Ugat', kind='Ambush', anim='Attack_Disquise.png', effect='rockSpikes', fxScale=1.2,
             cooldown=11, range=9, windup=0.8, damage=20, radius=1.3, element='Earth', status=1),
    ],
    'Mob_VineWeep': [
        dict(name='Ulap ng Lason', kind='Cloud', anim='Poison.png', fx=('strip', 'Cloud_posion.png'), fxScale=1.2,
             color=(0.65, 1.0, 0.45), cooldown=10, range=6, windup=0.9, damage=8, radius=1.1, element='Poison', status=3),
    ],
    # Stage 2-3
    'Boss_Minotaur': [
        dict(name='Sugod ng Toro', kind='Charge', anim='Run Slashing', cooldown=6, range=8, windup=0.8, speed=11,
             damage=25, radius=0.8, element='Earth', status=1),
        leap('Yanig', 'Jump Start', 'rockSpikes', 22, 1.6, scale=1.3),
        dict(name='Hagis ng Palakol', kind='Shot', anim='Throwing', fx=SWORD, fxScale=0.9, fxSpin=True, count=3,
             spread=30, cooldown=7, range=9, windup=0.5, speed=8, damage=15),
    ],
    'Mob_Minotaur': [
        dict(name='Sugod', kind='Charge', anim='Run Slashing', cooldown=9, range=6, windup=0.9, speed=9, damage=15,
             radius=0.7, element='Earth', status=1),
    ],
    'Boss_Medusa': [
        dict(name='Titig ng Bato', kind='Gaze', anim='Attack', fx=('frames', 'Stone'), fxScale=1.0,
             color=(0.85, 0.85, 0.7), cooldown=9, range=9, windup=1.2, damage=10, status=1.2, element='Earth'),
        dict(name='Ulan ng Bato', kind='Rain', anim='Attack', fx=('frames', 'Stone'), fxScale=0.9,
             color=(0.85, 0.8, 0.7), count=4, radius=1.0, cooldown=8, range=8, windup=1.0, damage=16, element='Earth', status=1),
    ],
    'Mob_Medusa': [
        dict(name='Titig', kind='Gaze', anim='Attack', fx=('frames', 'Stone'), fxScale=0.8, color=(0.85, 0.85, 0.7),
             cooldown=14, range=7, windup=1.2, damage=6, status=0.6, element='Earth'),
    ],
    # Stage 4-6
    'Boss_DarkOracle': [
        dict(name='Punyal ng Mangkukulam', kind='Shot', anim='Throwing', fx=SWORD, fxScale=0.8, fxSpin=True,
             color=(0.8, 0.6, 1.0), count=5, spread=50, cooldown=6, range=9, windup=0.5, speed=7, damage=14, element='Dark', status=1.5),
        dict(name='Sumpang Ulan', kind='Rain', anim='Slashing in The Air', effect='spiritRise', fxScale=1.2,
             color=(0.7, 0.4, 1.0), count=5, radius=1.0, cooldown=8, range=8, windup=1.0, damage=18, element='Dark', status=2),
        dict(name='Ulap ng Sumpa', kind='Cloud', anim='Kicking', effect='poisonBurst2', fxScale=1.4,
             color=(0.6, 0.3, 0.9), radius=1.5, cooldown=10, range=8, windup=0.9, damage=12, element='Dark', status=4),
    ],
    'Elite_EarthGolem': [
        leap('Lindol', 'Jump Start', 'rockSpikes', 20, 1.5),
        dict(name='Hagis ng Bato', kind='Shot', anim='Throwing', fx=SWORD, fxScale=0.9, fxSpin=True, cooldown=6,
             range=8, windup=0.5, speed=8, damage=14, element='Earth', status=1),
    ],
    'Elite_LavaGolem': [
        leap('Bagsak ng Lava', 'Jump Start', 'fireWall', 20, 1.5, element='Fire'),
        dict(name='Sugod', kind='Charge', anim='Run Slashing', cooldown=7, range=6, windup=0.8, speed=9, damage=16,
             radius=0.7, element='Fire', status=1.5),
    ],
    'Mob_LavaGolem': [leap('Bagsak', 'Jump Start', 'fireWall', 12, 1.2, element='Fire', cooldown=10, scale=1.0)],
    'Boss_Santelmo': [
        dict(name='Bolang Apoy', kind='Shot', anim='Attack.png', fx=('strip', 'Shot.png'), fxScale=0.8, count=5,
             spread=60, speed=6, cooldown=5, range=9, windup=0.6, damage=14, element='Fire', status=2),
        dict(name='Ulan ng Alipato', kind='Rain', anim='Attack.png', fx=('strip', 'Explosion.png'), fxScale=0.9,
             count=5, radius=1.1, cooldown=8, range=8, windup=1.0, damage=18, element='Fire', status=2),
        dict(name='Ikot ng Apoy', kind='Nova', anim='Idle_2.png', fx=('strip', 'Flame.png'), fxScale=1.8, radius=2.4,
             cooldown=9, range=3.5, windup=0.9, damage=22, element='Fire', status=2.5),
    ],
    'Elite_DrakeLord': [breath('Fire', (1, 1, 1), 16)],
    'Boss_RedDragon': [
        breath('Fire', (1, 1, 1), 22, rng=6),
        dict(name='Ulan ng Apoy', kind='Rain', anim='Attack', fx=('frames', 'Fire_Attack'), fxScale=1.6, count=6,
             radius=1.1, cooldown=8, range=9, windup=1.0, damage=18, element='Fire', status=2),
    ],
    'Mob_SmallDragon': [spit('Fire', (1, 1, 1))],
    # Stage 7-8
    'Elite_Onre': [scream('Spirit', (0.75, 0.6, 1.0))],
    'Elite_Yurei': [
        scream('Death', (0.7, 0.85, 1.0)),
        dict(name='Luha ng Yurei', kind='Shot', anim='Attack_2.png', fx=('strip', 'Charge_2.png'), fxScale=2.0,
             count=6, spread=360, speed=5, cooldown=7, range=7, windup=0.6, damage=10, element='Ice', status=1.5),
    ],
    'Boss_GraveReaper': [
        dict(name='Sugod ng Kamatayan', kind='Charge', anim='Run Slashing', cooldown=6, range=8, windup=0.8, speed=11,
             damage=25, radius=0.8, element='Death', status=1.5),
        dict(name='Lipad ng Karit', kind='Shot', anim='Throwing', fx=SWORD, fxScale=0.9, fxSpin=True, count=3,
             spread=40, cooldown=7, range=9, windup=0.5, speed=8, damage=16, element='Death', status=1),
        leap('Bagsak ng Karit', 'Slashing in The Air', 'spiritRise', 22, 1.6, element='Death', color=(0.6, 0.6, 0.7)),
    ],
    'Boss_CryptReaper': [
        dict(name='Bilog ng Karit', kind='Shot', anim='Throwing', fx=SWORD, fxScale=0.8, fxSpin=True, count=8,
             spread=360, cooldown=7, range=9, windup=0.6, speed=6, damage=14, element='Poison', status=1.5),
        dict(name='Dausdos', kind='Charge', anim='Sliding', cooldown=6, range=7, windup=0.7, speed=12, damage=22,
             radius=0.8, element='Poison', status=2),
        dict(name='Ulan ng Lason', kind='Rain', anim='Slashing in The Air', effect='poisonBurst2', fxScale=1.1,
             color=(0.5, 1.0, 0.4), count=5, radius=1.0, cooldown=8, range=8, windup=1.0, damage=16, element='Poison', status=2),
    ],
    'Mob_Skeleton': [leap('Talon', 'Jump.png', 'dust2', 12, 1.1, cooldown=9, scale=1.0)],
    'Mob_ArmoredSkeleton': [leap('Talon', 'Jump.png', 'dust2', 14, 1.1, cooldown=9, scale=1.0)],
    'Elite_BloodKnight': [
        leap('Talon ng Kabalyero', 'Jump.png', 'dust2', 18, 1.4, element='Blood'),
        dict(name='Hiwang Dugo', kind='Lash', anim='Special_attack.png', effect='ultimateSlash', fxScale=0.7,
             color=(1.0, 0.3, 0.3), cooldown=6, range=3.5, windup=0.6, damage=18, radius=0.6, element='Blood', status=0),
    ],
    # Stage 9-10
    'Elite_BlueDrake': [breath('Ice', (0.5, 0.7, 1.0), 16)],
    'Elite_FrostDrake': [breath('Ice', ICE, 18)],
    'Mob_IceWhelp': [spit('Ice', ICE)],
    'Boss_IceGolem': [
        leap('Basag na Yelo', 'Jump Start', 'iceRing', 26, 1.8, element='Ice', scale=1.4),
        dict(name='Hagis ng Yelo', kind='Shot', anim='Throwing', fx=SWORD, fxScale=0.9, fxSpin=True, color=ICE, count=3,
             spread=30, cooldown=7, range=9, windup=0.5, speed=8, damage=16, element='Ice', status=2),
        dict(name='Dausdos', kind='Charge', anim='Sliding', cooldown=7, range=7, windup=0.8, speed=10, damage=20,
             radius=0.9, element='Ice', status=2),
    ],
    'Mob_IceGolem': [leap('Bagsak', 'Jump Start', 'iceRing', 14, 1.2, element='Ice', cooldown=10, scale=1.0)],
    'Boss_IceJinn': [
        dict(name='Mahikang Bilog', kind='Shot', anim='Attack', fx=('frames', 'Magic_Attack'), fxScale=0.5, count=5,
             spread=50, speed=5.5, cooldown=6, range=9, windup=0.6, damage=16, element='Ice', status=2),
        dict(name='Yelong Ulan', kind='Rain', anim='Attack', effect='iceRing', fxScale=1.2, color=ICE, count=6,
             radius=1.1, cooldown=8, range=9, windup=1.0, damage=18, element='Ice', status=2),
        dict(name='Bagyong Yelo', kind='Nova', anim='Attack', effect='iceRing', fxScale=2.2, color=ICE, radius=2.6,
             cooldown=9, range=3.5, windup=0.9, damage=20, element='Ice', status=2),
    ],
}


BOSS_SKILLS = {
    # Stage 1 - Vine Weep: poison + roots
    'Boss_VineWeep': [
        dict(name='Ulap ng Lason', kind='Cloud', anim='Poison.png', fx=('strip', 'Cloud_posion.png'), fxScale=1.6,
             color=(0.65, 1.0, 0.45), extra='poisonBurst2,poisonBurst', cooldown=7, range=7, windup=0.8, damage=15,
             radius=1.4, element='Poison', status=4, repeat=1, stacks=3),
        dict(name='Hagupit ng Baging', kind='Lash', anim='Attack_3.png', effect='poisonSlash', fxScale=0.7,
             color=(0.6, 1.0, 0.5), extra='poisonBurst', cooldown=5, range=4.5, windup=0.6, damage=18, radius=0.55,
             element='Poison', status=2, stacks=3, control='Knock', power=2.2, shake=0.2),
        dict(name='Tagong Ugat', kind='Ambush', anim='Attack_Disquise.png', effect='rockSpikes', fxScale=1.3,
             extra='earthBurst,dust2,poisonBurst', cooldown=10, range=9, windup=0.8, damage=20, radius=1.4,
             element='Earth', status=1, control='Airborne', power=0.9, shake=0.35, flash=(0.4, 0.8, 0.3, 0.25)),
    ],
    # Stage 2 - Minotaur: charges, slams, axes
    'Boss_Minotaur': [
        dict(name='Sugod ng Toro', kind='Charge', anim='Run Slashing', extra='earthBurst,dust2', cooldown=7, range=8,
             windup=0.8, speed=12, damage=24, radius=0.9, element='Earth', status=1, control='Knock', power=3,
             repeat=2, trail=True, shake=0.25),
        dict(name='Yanig ng Lupa', kind='Leap', anim='Jump Start', effect='rockSpikes', fxScale=1.4,
             extra='earthBurst,rockSpikes,dust2', cooldown=8, range=7, windup=0.9, damage=22, radius=1.8,
             element='Earth', status=1.5, control='Airborne', power=0.9, shake=0.45, flash=(0.6, 0.45, 0.25, 0.3)),
        dict(name='Hagis ng Palakol', kind='Shot', anim='Throwing', fx=SWORD, fxScale=0.9, fxSpin=True, count=3,
             spread=30, cooldown=6, range=9, windup=0.5, speed=8, damage=15, repeat=1),
        dict(name='Hiwa ng Halimaw', kind='Lash', anim='Slashing in The Air', fx=SLASH, fxScale=1.1,
             extra='windSlash', cooldown=7, range=4, windup=0.6, damage=20, radius=0.8, control='Stun', power=0.8,
             shake=0.3),
    ],
    # Stage 3 - Medusa: stone gaze, rocks, snake venom
    'Boss_Medusa': [
        dict(name='Titig ng Bato', kind='Gaze', anim='Attack', fx=('frames', 'Stone'), fxScale=1.0,
             color=(0.85, 0.85, 0.7), extra='spiritRise,dust2', cooldown=9, range=9, windup=1.2, damage=10,
             status=1.4, element='Earth', flash=(0.75, 0.75, 0.65, 0.35)),
        dict(name='Ulan ng Bato', kind='Rain', anim='Attack', fx=('frames', 'Stone'), fxScale=0.9, color=(0.85, 0.8, 0.7),
             extra='rockSpikes,dust2', count=5, radius=1.0, cooldown=8, range=8, windup=1.0, damage=16,
             element='Earth', status=1, control='Stun', power=0.5, shake=0.3),
        dict(name='Kamandag', kind='Shot', anim='Attack', effect='poisonBurst', fxScale=0.6, color=(0.6, 1.0, 0.4),
             count=7, spread=70, cooldown=7, range=9, windup=0.6, speed=6, damage=12, element='Poison', status=3),
    ],
    # Stage 4 - Mangkukulam: curses
    'Boss_DarkOracle': [
        dict(name='Punyal ng Mangkukulam', kind='Shot', anim='Throwing', fx=SWORD, fxScale=0.8, fxSpin=True,
             color=(0.8, 0.6, 1.0), count=5, spread=50, cooldown=6, range=9, windup=0.5, speed=7, damage=14,
             element='Dark', status=1.5, repeat=1),
        dict(name='Sumpang Ulan', kind='Rain', anim='Slashing in The Air', effect='spiritRise', fxScale=1.2,
             color=(0.7, 0.4, 1.0), extra='poisonBurst2,thunderThin', count=6, radius=1.0, cooldown=8, range=8,
             windup=1.0, damage=18, element='Dark', status=2, shake=0.25, flash=(0.4, 0.1, 0.5, 0.25)),
        dict(name='Ulap ng Sumpa', kind='Cloud', anim='Kicking', effect='poisonBurst2', fxScale=1.4,
             color=(0.6, 0.3, 0.9), extra='spiritRise', radius=1.5, cooldown=10, range=8, windup=0.9, damage=12,
             element='Dark', status=4),
        dict(name='Sigaw ng Sumpa', kind='Nova', anim='Kicking', effect='spiritRise', fxScale=2.2,
             color=(0.7, 0.4, 1.0), extra='ultimateSlash,poisonBurst2', radius=2.6, cooldown=9, range=3.5,
             windup=0.8, damage=16, element='Dark', status=2, control='Knock', power=2.6, shake=0.3),
    ],
    # Stage 5 - Santelmo: fire spirit
    'Boss_Santelmo': [
        dict(name='Bolang Apoy', kind='Shot', anim='Attack.png', fx=('strip', 'Shot.png'), fxScale=0.8, count=5,
             spread=60, speed=6, cooldown=5, range=9, windup=0.6, damage=14, element='Fire', status=2, repeat=1),
        dict(name='Ulan ng Alipato', kind='Rain', anim='Attack.png', fx=('strip', 'Explosion.png'), fxScale=0.9,
             extra='fireBurst2,pixelBoom', count=6, radius=1.1, cooldown=8, range=8, windup=1.0, damage=18,
             element='Fire', status=2, shake=0.3),
        dict(name='Ikot ng Apoy', kind='Nova', anim='Idle_2.png', fx=('strip', 'Flame.png'), fxScale=1.8,
             extra='fireWall,flames2,pixelBoomBig', radius=2.5, cooldown=9, range=3.5, windup=0.9, damage=22,
             element='Fire', status=2.5, control='Knock', power=3, shake=0.4, flash=(1.0, 0.5, 0.1, 0.35)),
        dict(name='Sabog ng Kaluluwa', kind='Leap', anim='Attack.png', fx=('strip', 'Explosion.png'), fxScale=1.4,
             extra='pixelBoomBig,fireBurst,flames3', radius=1.8, cooldown=10, range=8, windup=0.9, damage=24,
             element='Fire', status=2, control='Airborne', power=0.9, shake=0.5, flash=(1.0, 0.6, 0.2, 0.4)),
    ],
    # Stage 6 - Red Dragon
    'Boss_RedDragon': [
        dict(name='Hininga ng Dragon', kind='Breath', anim='Attack', fx=('frames', 'Fire_Attack'), fxScale=1.1,
             extra='flames1', cooldown=7, range=6, windup=0.7, damage=22, spread=45, speed=7, element='Fire', status=2.5),
        dict(name='Ulan ng Apoy', kind='Rain', anim='Attack', fx=('frames', 'Fire_Attack'), fxScale=1.6,
             extra='fireBurst,pixelBoomBig', count=7, radius=1.1, cooldown=8, range=9, windup=1.0, damage=18,
             element='Fire', status=2, control='Stun', power=0.4, shake=0.35, flash=(1.0, 0.4, 0.1, 0.3)),
        dict(name='Sugod ng Dragon', kind='Charge', anim='Attack', extra='fireWall,dust2', cooldown=8, range=8,
             windup=0.9, speed=11, damage=24, radius=1.3, element='Fire', status=2, control='Knock', power=3.2,
             trail=True, shake=0.35),
        dict(name='Pagaspas ng Pakpak', kind='Nova', anim='Attack', effect='windSlash', fxScale=2.2,
             extra='dust2,windSlash', radius=3.0, cooldown=9, range=3.5, windup=0.8, damage=14, element='Wind',
             control='Knock', power=3.5, shake=0.3),
    ],
    # Stage 7 - Grave Reaper
    'Boss_GraveReaper': [
        dict(name='Sugod ng Kamatayan', kind='Charge', anim='Run Slashing', extra='spiritRise', color=(0.75, 0.75, 0.9),
             cooldown=7, range=8, windup=0.8, speed=12, damage=24, radius=0.9, element='Death', status=1.5,
             control='Knock', power=2.8, repeat=1, trail=True, shake=0.25),
        dict(name='Lipad ng Karit', kind='Shot', anim='Throwing', fx=SWORD, fxScale=0.9, fxSpin=True, count=3,
             spread=40, cooldown=6, range=9, windup=0.5, speed=8, damage=16, element='Death', status=1, repeat=1),
        dict(name='Bagsak ng Karit', kind='Leap', anim='Slashing in The Air', effect='spiritRise', fxScale=1.4,
             color=(0.6, 0.6, 0.75), extra='ultimateSlash,dust2', cooldown=8, range=7, windup=0.9, damage=22,
             radius=1.7, element='Death', status=1.5, control='Airborne', power=0.9, shake=0.4),
        dict(name='Taga ng Kamatayan', kind='Lash', anim='Slashing', fx=SLASH, fxScale=1.2, color=(0.8, 0.8, 1.0),
             extra='ultimateSlash', cooldown=7, range=4.5, windup=0.6, damage=22, radius=0.8, element='Death',
             control='Stun', power=0.8, shake=0.3, flash=(0.6, 0.6, 0.8, 0.25)),
    ],
    # Stage 8 - Crypt Reaper
    'Boss_CryptReaper': [
        dict(name='Bilog ng Karit', kind='Shot', anim='Throwing', fx=SWORD, fxScale=0.8, fxSpin=True, count=8,
             spread=360, cooldown=7, range=9, windup=0.6, speed=6, damage=14, element='Poison', status=1.5, repeat=1),
        dict(name='Dausdos', kind='Charge', anim='Sliding', extra='poisonBurst,dust2', color=(0.6, 1.0, 0.5),
             cooldown=6, range=7, windup=0.7, speed=13, damage=22, radius=0.9, element='Poison', status=2,
             control='Knock', power=2.6, trail=True, repeat=1),
        dict(name='Ulan ng Lason', kind='Rain', anim='Slashing in The Air', effect='poisonBurst2', fxScale=1.1,
             color=(0.5, 1.0, 0.4), extra='poisonBurst,spiritRise', count=6, radius=1.0, cooldown=8, range=8,
             windup=1.0, damage=16, element='Poison', status=2, shake=0.25),
        dict(name='Hininga ng Libingan', kind='Cloud', anim='Kicking', effect='poisonBurst2', fxScale=1.5,
             color=(0.5, 0.9, 0.4), extra='spiritRise', radius=1.6, cooldown=10, range=8, windup=0.9, damage=12,
             element='Poison', status=4),
    ],
    # Stage 9 - Ice Golem
    'Boss_IceGolem': [
        dict(name='Basag na Yelo', kind='Leap', anim='Jump Start', effect='iceRing', fxScale=1.4,
             extra='iceBurst,splash,dust2', cooldown=8, range=7, windup=0.9, damage=26, radius=1.9, element='Ice',
             status=2, control='Airborne', power=1.0, shake=0.45, flash=(0.6, 0.85, 1.0, 0.35)),
        dict(name='Hagis ng Yelo', kind='Shot', anim='Throwing', fx=SWORD, fxScale=0.9, fxSpin=True, color=ICE, count=3,
             spread=30, cooldown=6, range=9, windup=0.5, speed=8, damage=16, element='Ice', status=2, repeat=1),
        dict(name='Dausdos sa Yelo', kind='Charge', anim='Sliding', extra='iceBurst,splash', color=ICE, cooldown=7,
             range=8, windup=0.8, speed=11, damage=20, radius=1.0, element='Ice', status=2, control='Knock',
             power=3, trail=True),
        dict(name='Hininga ng Taglamig', kind='Nova', anim='Kicking', effect='iceRing', fxScale=2.4, color=ICE,
             extra='iceBurst,splash', radius=2.7, cooldown=10, range=3.5, windup=0.9, damage=16, element='Ice',
             status=2.5, control='Stun', power=1.2, shake=0.3, flash=(0.7, 0.9, 1.0, 0.35)),
    ],
    # Stage 10 - Ice Jinn
    'Boss_IceJinn': [
        dict(name='Mahikang Bilog', kind='Shot', anim='Attack', fx=('frames', 'Magic_Attack'), fxScale=0.5, count=5,
             spread=50, speed=5.5, cooldown=6, range=9, windup=0.6, damage=16, element='Ice', status=2, repeat=1),
        dict(name='Yelong Ulan', kind='Rain', anim='Attack', effect='iceRing', fxScale=1.2, color=ICE,
             extra='iceBurst,splash', count=7, radius=1.1, cooldown=8, range=9, windup=1.0, damage=18,
             element='Ice', status=2, shake=0.3),
        dict(name='Bagyong Yelo', kind='Nova', anim='Attack', effect='iceRing', fxScale=2.2, color=ICE,
             extra='windSlash,iceBurst', radius=2.7, cooldown=9, range=3.5, windup=0.9, damage=20, element='Ice',
             status=2, control='Knock', power=3.2, shake=0.35, flash=(0.7, 0.9, 1.0, 0.3)),
        dict(name='Sinag ng Yelo', kind='Lash', anim='Attack', effect='iceBurst', fxScale=0.9, color=ICE,
             extra='lightningSlash', cooldown=8, range=7, windup=0.9, damage=20, radius=0.6, element='Ice',
             status=2, control='Stun', power=1.0, shake=0.25),
    ],
    # Stage 11 - Dracula (no skill art in his pack: built from the effects packs, red tint)
    'Boss_Dracula': [
        dict(name='Dugong Bala', kind='Shot', anim='Vampires2_Attack_without_shadow.png', effect='pixelBoom',
             fxScale=0.7, color=(1.0, 0.25, 0.3), count=6, spread=70, cooldown=6, range=9, windup=0.6, speed=7,
             damage=15, element='Blood', status=1, repeat=1),
        dict(name='Anino ng Gabi', kind='Ambush', anim='Vampires2_Attack_without_shadow.png', effect='ultimateSlash',
             fxScale=1.3, color=(1.0, 0.3, 0.35), extra='fireBurst2,spiritRise', cooldown=9, range=9, windup=0.7,
             damage=22, radius=1.5, element='Blood', control='Airborne', power=0.9, shake=0.4, flash=(0.7, 0.0, 0.1, 0.35)),
        dict(name='Ulap ng Dugo', kind='Cloud', anim='Vampires2_Attack_without_shadow.png', effect='poisonBurst2',
             fxScale=1.5, color=(0.9, 0.15, 0.25), extra='spiritRise', radius=1.6, cooldown=10, range=8, windup=0.9,
             damage=14, element='Blood', status=4),
        dict(name='Sugod ng Konde', kind='Charge', anim='Vampires2_Attack_without_shadow.png', extra='ultimateSlash',
             color=(1.0, 0.3, 0.35), cooldown=7, range=8, windup=0.7, speed=14, damage=22, radius=1.0,
             element='Blood', control='Knock', power=3, repeat=2, trail=True, shake=0.25),
    ],
    # Stage 12 - Demon (final boss; effects packs, hellfire)
    'Boss_Demon': [
        dict(name='Ulan ng Impiyerno', kind='Rain', anim='Attack', effect='fireBurst', fxScale=1.3,
             extra='pixelBoomBig,flames3', count=8, radius=1.2, cooldown=8, range=9, windup=1.0, damage=20,
             element='Fire', status=2, control='Stun', power=0.4, shake=0.4, flash=(0.9, 0.2, 0.05, 0.3)),
        dict(name='Pagsabog ng Demonyo', kind='Nova', anim='Attack', effect='fireWall', fxScale=2.4,
             extra='pixelBoomBig,fireBurst2,flames2', radius=3.0, cooldown=9, range=3.8, windup=1.0, damage=26,
             element='Fire', status=2.5, control='Knock', power=3.5, shake=0.55, flash=(1.0, 0.3, 0.05, 0.45)),
        dict(name='Bilog ng Apoy', kind='Shot', anim='Attack', effect='flames2', fxScale=0.9, count=12, spread=360,
             cooldown=7, range=10, windup=0.7, speed=6, damage=15, element='Fire', status=2, repeat=2),
        dict(name='Bagsak ng Demonyo', kind='Leap', anim='Attack', effect='pixelBoomBig', fxScale=1.6,
             extra='fireBurst,rockSpikes,dust2', radius=2.0, cooldown=9, range=8, windup=0.9, damage=26,
             element='Fire', status=2, control='Airborne', power=1.0, shake=0.5),
        dict(name='Hiwa ng Demonyo', kind='Lash', anim='Attack', effect='ultimateSlash', fxScale=0.9,
             color=(1.0, 0.4, 0.3), extra='fireSlash', cooldown=7, range=5, windup=0.6, damage=22, radius=0.8,
             element='Fire', control='Stun', power=0.8, shake=0.3),
    ],
}
SKILLS.update(BOSS_SKILLS)

# ---- Elites + normal monsters, stages 1-4 (2026-12-13, user's yes). The Elite of each stage teaches its boss's
# trick in a small way (`signature`: short glowing channel, name shouted). Normal monsters: one simple skill.
# Packs without skill art use SkillEffects / a pack rock. eliteOnly = skipped when the prefab spawns as a mob.
ROCK = ('image', os.path.join(ROOT, 'Assets/sprite1/Terrain/Decorations/Rocks/Rock1.png'))
GREEN = (0.6, 1.0, 0.45)
SKILLS.update({
    # Stage 1 Forest Edge (boss: Duwende, poison)
    'Mob_Slime1': [
        dict(name='Talbog', kind='Leap', anim='Slime1_Attack_without_shadow.png', effect='splash', fxScale=0.8,
             color=(0.7, 1.0, 0.6), cooldown=8, range=5, windup=0.8, damage=8, radius=1.0, element='None', status=0),
        dict(name='Malagkit', kind='Cloud', onDeath=True, effect='poisonBurst2', fxScale=0.7, color=(0.55, 0.9, 0.4),
             radius=1.0, damage=3, element='Earth', status=4),
    ],
    'Mob_Plant1': [
        dict(name='Binhing Lason', kind='Shot', anim='Plant1_Attack_without_shadow.png', effect='poisonBurst', fxScale=0.35,
             color=GREEN, cooldown=7, range=6, windup=0.6, speed=5, damage=7, element='Poison', status=3, stacks=3),
    ],
    'Mob_Plant3': [
        dict(name='Dura ng Lason', kind='Shot', anim='Plant3_Attack_without_shadow.png', effect='poisonBurst2', fxScale=0.35,
             color=(0.75, 1.0, 0.35), count=3, spread=30, cooldown=8, range=6, windup=0.6, speed=5, damage=6,
             element='Poison', status=3, stacks=3),
    ],
    'Elite_Orc1': [   # Nuno sa Punso (stage 1 Elite) - also the goblin mob of stages 2-3
        dict(name='Saksak', kind='Charge', anim='orc1_run_attack_front_without_shadow.png', cooldown=7, range=4,
             windup=0.6, speed=10, damage=8, radius=0.6, element='None', status=0),
        dict(name='Sabog ng Lupa', kind='Shot', eliteOnly=True, anim='orc1_attack_without_shadow.png', effect='dust2',
             fxScale=0.6, color=(0.75, 0.6, 0.4), count=3, spread=40, cooldown=7, range=7, windup=0.6, speed=6,
             damage=10, element='Earth', status=2),
        dict(name='Tabi-tabi Po', kind='Doom', eliteOnly=True, signature=True, cureSprout=True,
             anim='orc1_attack_without_shadow.png', effect='spiritRise', fxScale=1.2, color=GREEN, extra='poisonBurst',
             count=3, cooldown=18, range=9, windup=0.6, damage=12, element='Poison', status=999, shake=0.25),
    ],
    # Stage 2 Enchanted Forest (boss: Kapre, charge + slam)
    'Mob_Plant2': [
        dict(name='Ugat na Bitag', kind='Rain', anim='Plant2_Attack_without_shadow.png', effect='rockSpikes', fxScale=0.8,
             color=(0.7, 0.9, 0.5), count=1, radius=0.9, cooldown=9, range=6, windup=1.0, damage=6, element='Earth',
             status=0, control='Stun', power=0.8),
    ],
    'Elite_Orc2': [   # Orc Captain (stage 2 Elite) - also a helper in stage 3's Elite room
        dict(name='Dobleng Sugod', kind='Charge', anim='orc2_run_attack_without_shadow.png', repeat=1, cooldown=8,
             range=6, windup=0.8, speed=11, damage=14, radius=0.7, element='None', status=0, control='Knock', power=1.5),
        dict(name='Sigaw ng Digmaan', kind='Rally', eliteOnly=True, anim='orc2_attack_without_shadow.png',
             effect='fireBurst2', fxScale=1.4, color=(1.0, 0.6, 0.3), radius=6, power=1.4, status=5, cooldown=14,
             range=9, windup=0.7, damage=0),
        dict(name='Bagsak ng Kapitan', kind='Leap', eliteOnly=True, signature=True, anim='orc2_attack_without_shadow.png',
             effect='rockSpikes', extra='dust2', fxScale=1.2, cooldown=11, range=7, windup=0.9, damage=18, radius=1.6,
             element='Earth', status=0, control='Knock', power=2.5, shake=0.35),
    ],
    # Stage 3 Old Ruins (boss: Anak ni Zuma, stone gaze - hide behind statues)
    'Elite_LizardKing': [   # Lolong (Buwaya) - also 3 plain helpers in stage 4's Elite room
        dict(name='Hampas ng Buntot', kind='Nova', anim='Attack', effect='splash', extra='dust2', fxScale=1.2,
             color=(0.6, 0.85, 1.0), radius=2.2, cooldown=7, range=2.8, windup=0.7, damage=14, element='Water',
             status=1.5, control='Knock', power=2),
        dict(name='Ikot ng Kamatayan', kind='Ambush', eliteOnly=True, anim='Attack', effect='splash', extra='rockSpikes',
             fxScale=1.3, color=(0.6, 0.85, 1.0), radius=1.4, cooldown=11, range=9, windup=0.8, damage=16,
             element='Water', status=1.5),
        dict(name='Panga ng Buwaya', kind='Gaze', eliteOnly=True, signature=True, anim='Attack', effect='ultimateSlash',
             fxScale=0.8, color=(0.95, 0.85, 0.5), cooldown=12, range=8, windup=1.2, damage=18, element='Earth', status=0.8),
    ],
    # Stage 4 Cave Ruins (boss: Mangkukulam, break her chant)
    'Mob_CaveOrc1': [
        dict(name='Hagis ng Bato', kind='Shot', anim='orc1_attack_without_shadow.png', fx=ROCK, fxScale=0.45, fxSpin=True,
             cooldown=7, range=7, windup=0.6, speed=7, damage=8, element='Earth', status=1),
    ],
    'Mob_CaveOrc2': [
        dict(name='Bangga ng Kalasag', kind='Charge', anim='orc2_attack_without_shadow.png', cooldown=9, range=3.5,
             windup=0.7, speed=9, damage=9, radius=0.6, element='None', status=0, control='Stun', power=0.5),
    ],
})
# ---- Stages 5-8 (2026-12-13, user's yes)
SPIRIT = (0.75, 0.6, 1.0)
SKILLS.update({
    # Stage 5 Volcano Slopes (boss: Santelmo, burn aura - fight from range)
    'Mob_FireSlime': [
        dict(name='Gulong ng Apoy', kind='Charge', anim='Slime3_Attack_without_shadow.png', effect='flames1', fxScale=0.7,
             trail=True, cooldown=8, range=5, windup=0.7, speed=8, damage=8, radius=0.6, element='Fire', status=2),
    ],
    'Mob_EmberSlime': [   # fast; blows up when it dies (warns 0.8 s - step away)
        dict(name='Sabog ng Baga', kind='Nova', onDeath=True, effect='fireBurst2', extra='flames2', fxScale=1.0,
             color=(1.0, 0.6, 0.3), radius=1.4, windup=0.8, damage=12, element='Fire', status=2, shake=0.2),
    ],
})
SKILLS['Elite_LavaGolem'] = SKILLS['Elite_LavaGolem'] + [
    dict(name='Pagputok ng Bulkan', kind='Nova', signature=True, anim='Slashing in The Air', effect='fireWall',
         extra='flames2,dust2', fxScale=1.6, color=(1.0, 0.55, 0.25), radius=2.8, cooldown=12, range=3.5, windup=1.0,
         damage=18, element='Fire', status=2.5, shake=0.35),
]
# Stage 6 Lava Core (boss: Bakunawa flies - here the shadow is the DANGER, there it's the safe spot)
SKILLS['Elite_DrakeLord'] = SKILLS['Elite_DrakeLord'] + [
    dict(name='Sisid mula sa Langit', kind='Leap', eliteOnly=True, signature=True, flies=True, anim='Attack',
         effect='fireBurst2', extra='flames2,dust2', fxScale=1.4, color=(1.0, 0.5, 0.25), radius=1.9, cooldown=13,
         range=9, windup=1.6, damage=18, element='Fire', status=2, shake=0.4),
]
SKILLS.update({
    # Stage 7 Graveyard (boss: Taga-sundo - stay far away)
    'Mob_BoneRunner': [
        dict(name='Tatlong Saksak', kind='Charge', anim='Attack_2.png', repeat=2, cooldown=9, range=3, windup=0.6,
             speed=10, damage=6, radius=0.6, element='None', status=0),
    ],
    # Stage 8 Catacombs (boss: Kamatayan's hook - keep cover between you)
    'Mob_Ghoul': [
        dict(name='Kagat', kind='Charge', anim='Vampires1_Attack_without_shadow.png', cooldown=8, range=3.5,
             windup=0.6, speed=9, damage=8, radius=0.6, element='Blood', status=0, selfHeal=0.15),
    ],
})
SKILLS['Elite_Onre'] = SKILLS['Elite_Onre'] + [   # Multo: vanishes, comes back next to you
    dict(name='Pagmumulto', kind='Ambush', eliteOnly=True, signature=True, anim='Attack_3.png', effect='spiritRise',
         extra='dust2', fxScale=1.4, color=SPIRIT, radius=1.3, cooldown=12, range=9, windup=0.8, damage=16,
         element='Spirit', status=1.5),
]
SKILLS['Elite_Yurei'] = SKILLS['Elite_Yurei'] + [   # White Lady: pulls you in; cover catches it
    dict(name='Yakap ng Puting Babae', kind='Hook', eliteOnly=True, signature=True, anim='Attack_4.png',
         effect='spiritRise', extra='iceBurst', fxScale=1.3, color=(0.8, 0.9, 1.0), radius=1.8, cooldown=13, range=9,
         windup=0.6, damage=14, element='Ice', status=1.5),
]
# ---- Stages 9-12 (2026-12-13, user's yes)
CURSE = (0.7, 0.4, 1.0)
VIOLET = (0.85, 0.7, 1.0)
SKILLS.update({
    # Stage 9 Snow Field (boss: Bungisngis freezes you)
    'Mob_FrostSlime': [
        dict(name='Talbog ng Yelo', kind='Leap', anim='Slime2_Attack_without_shadow.png', effect='iceBurst', fxScale=0.8,
             color=ICE, cooldown=8, range=5, windup=0.8, damage=9, radius=1.0, element='Ice', status=1.5),
        dict(name='Yelong Lusak', kind='Cloud', onDeath=True, effect='iceRing', fxScale=0.6, color=ICE, radius=1.0,
             damage=3, element='Ice', status=4),
    ],
    'Mob_SnowSlime': [
        dict(name='Bolang Niyebe', kind='Charge', anim='Slime2_Attack_without_shadow.png', effect='iceBurst', fxScale=0.7,
             color=(0.95, 0.98, 1.0), cooldown=8, range=6, windup=0.7, speed=10, damage=8, radius=0.6, element='Ice',
             status=1, control='Knock', power=1.2),
    ],
    # Stage 10 Frozen Cave (boss: Albularyo - break his wish)
    'Mob_CrystalSlime': [
        dict(name='Basag na Kristal', kind='Shot', onDeath=True, effect='iceBurst', fxScale=0.35, color=VIOLET, count=3,
             range=5, speed=5, damage=7, element='Ice', status=1),
    ],
    # Stage 11 Aswang's Castle (boss: Aswang drains you)
    'Mob_Thrall': [
        dict(name='Sipsip', kind='Charge', anim='Vampires2_Attack_without_shadow.png', cooldown=8, range=3.5, windup=0.6,
             speed=9, damage=8, radius=0.6, element='Blood', status=0, selfHeal=0.12),
    ],
})
SKILLS['Elite_BlueDrake'] = SKILLS['Elite_BlueDrake'] + [
    dict(breath('Ice', (0.5, 0.7, 1.0), 10, rng=5), name='Hiningang Yelo', eliteOnly=True, signature=True,
         control='Freeze', power=1.0, cooldown=13, windup=0.8, spread=45),
]
SKILLS['Elite_FrostDrake'] = SKILLS['Elite_FrostDrake'] + [
    dict(name='Ulan ng Yelo', kind='Rain', signature=True, counter='Break', counterValue=0.08, anim='Attack', effect='iceRing',
         extra='iceBurst', fxScale=1.1, color=ICE, count=5, radius=1.1, cooldown=13, range=9, windup=1.0, damage=16,
         element='Ice', status=2, shake=0.3),
]
SKILLS['Mob_ArmoredSkeleton'] = SKILLS['Mob_ArmoredSkeleton'] + [
    dict(name='Kalasag ng Buto', kind='Guard', anim='Idle.png', color=(0.75, 0.8, 1.0), power=2.5, cooldown=9, range=5,
         windup=0.3, damage=0),
]
SKILLS['Elite_BloodKnight'] = SKILLS['Elite_BloodKnight'] + [   # Mandurugo: blood tether, run far to break it
    dict(name='Gapos ng Dugo', kind='Drain', eliteOnly=True, signature=True, anim='Special_attack.png', color=(1.0, 0.25, 0.3),
         power=3, damage=3, selfHeal=2, range=7, cooldown=14, windup=0.5, element='Blood', status=0),
]
# Stage 12 Curse Land: the same Minokawa / dragons / golems as stage 6, cursed (extra Dark skills from stage 12 only)
SKILLS['Elite_DrakeLord'] = SKILLS['Elite_DrakeLord'] + [
    dict(name='Munting Wakas', kind='Sanctuary', eliteOnly=True, signature=True, fromStage=12, anim='Attack',
         effect='fireBurst2', extra='spiritRise', fxScale=1.3, color=CURSE, radius=1.8, cooldown=16, range=99,
         windup=1.6, damage=16, element='Dark', status=2, shake=0.4, flash=(0.5, 0.2, 0.8, 0.3)),
]
SKILLS['Mob_SmallDragon'] = SKILLS['Mob_SmallDragon'] + [
    dict(spit('Dark', CURSE), name='Sumpang Buga', fromStage=12, count=3, spread=30, cooldown=8, damage=9),
]
SKILLS['Mob_LavaGolem'] = SKILLS['Mob_LavaGolem'] + [
    leap('Sumpang Bagsak', 'Jump Start', 'spiritRise', 12, 1.3, element='Dark', cooldown=11, scale=1.1, color=CURSE)
    | dict(fromStage=12),
]
SKILLS['Elite_EarthGolem'] = SKILLS['Elite_EarthGolem'] + [   # Tigbalang: cave-in, break it by hitting hard
    dict(name='Guho', kind='Rain', signature=True, counter='Break', counterValue=0.08, anim='Slashing', effect='rockSpikes',
         extra='earthBurst,dust2', fxScale=1.1, color=(0.85, 0.7, 0.5), count=5, radius=1.1, cooldown=14, range=9,
         windup=1.0, damage=16, element='Earth', status=1, shake=0.3),
]

# Boss ultimates: one per boss, used below 75% HP every `cooldown` s. Channel = windup (splash card at the top).
# Doom can't be dodged (only a shield / block saves you), Sanctuary = run into the gold circle, Field = room-wide rain.
def ult(**kw):
    base = dict(ultimate=True, cooldown=22, range=99, windup=1.8, shake=0.6, radius=1.8)
    base.update(kw)
    return base


BOSS_ULTIMATES = {
    'Boss_VineWeep': ult(name='Sumpa ng Duwende', kind='Doom', anim='Poison.png', fx=('strip', 'Cloud_posion.png'),
                         fxScale=1.6, color=(0.6, 1.0, 0.4), extra='poisonBurst2,poisonBurst,spiritRise', count=3,
                         damage=24, element='Poison', status=999, stacks=3, flash=(0.4, 0.9, 0.3, 0.4)),
    'Boss_Minotaur': ult(name='Galit ng Labirint', kind='Doom', anim='Jump Start', effect='rockSpikes', fxScale=1.6,
                         extra='earthBurst,rockSpikes,dust2', count=3, damage=24, element='Earth', control='Airborne',
                         power=1.0, flash=(0.6, 0.4, 0.2, 0.45)),
    'Boss_Medusa': ult(name='Matang Gorgona', kind='Doom', anim='Attack', fx=('frames', 'Stone'), fxScale=1.4,
                       color=(0.9, 0.9, 0.75), extra='spiritRise,rockSpikes', damage=14, element='Earth', status=0,
                       control='Stun', power=0.8, flash=(0.8, 0.8, 0.7, 0.5)),
    'Boss_DarkOracle': ult(name='Kulam', kind='Doom', anim='Slashing in The Air', effect='spiritRise', fxScale=1.8,
                           color=(0.7, 0.35, 1.0), extra='poisonBurst2,thunderStrike,ultimateSlash', count=3, damage=36,
                           element='Dark', status=3, flash=(0.4, 0.05, 0.5, 0.5)),
    'Boss_Santelmo': ult(name='Bagsak ng Araw', kind='Sanctuary', anim='Idle_2.png', fx=('strip', 'Explosion.png'),
                         fxScale=1.6, extra='pixelBoomBig,fireWall,fireBurst', damage=42, element='Fire', status=3,
                         flash=(1.0, 0.55, 0.1, 0.55)),
    'Boss_RedDragon': ult(name='Apoy ng Wakas', kind='Field', windup=3.2, flies=True, anim='Attack', fx=('frames', 'Fire_Attack'), fxScale=1.8,
                          extra='fireBurst,pixelBoomBig,flames3', count=16, radius=1.3, damage=30, element='Fire',
                          status=2.5, flash=(1.0, 0.35, 0.05, 0.45)),
    'Boss_GraveReaper': ult(name='Hatol ng Kamatayan', kind='Doom', anim='Slashing in The Air', fx=SLASH, fxScale=1.8,
                            color=(0.8, 0.8, 1.0), extra='ultimateSlash,spiritRise,thunderStrike', damage=30,
                            element='Death', status=0, control='Possess', power=2.5, flash=(0.5, 0.4, 0.8, 0.5)),
    'Boss_CryptReaper': ult(name='Kadena ng Libingan', kind='Hook', anim='Throwing', effect='poisonSlash', fxScale=1.4,
                            color=(0.6, 1.0, 0.5), extra='ultimateSlash,poisonBurst2,dust2', radius=2.2, damage=16,
                            element='Poison', status=2, windup=1.1, every=10, shake=0.4, flash=(0.3, 0.8, 0.2, 0.3)),
    'Boss_IceGolem': ult(name='Panahon ng Yelo', kind='Sanctuary', anim='Kicking', effect='iceRing', fxScale=2.0,
                         color=ICE, extra='iceBurst,splash', damage=14, element='Ice', status=0, control='Freeze',
                         power=2.0, flash=(0.7, 0.9, 1.0, 0.55)),
    'Boss_IceJinn': ult(name='Hiling ng Jinn', kind='Doom', anim='Attack', fx=('frames', 'Magic_Attack'), fxScale=1.0,
                        color=ICE, extra='iceBurst,thunderStrike,lightningSlash', count=3, damage=36, element='Ice',
                        status=3, control='Stun', power=1.0, flash=(0.7, 0.9, 1.0, 0.5)),
    'Boss_Dracula': ult(name='Pista ng Dugo', kind='Drain', anim='Vampires2_Attack_without_shadow.png',
                        color=(0.95, 0.1, 0.2), extra='poisonBurst2', damage=5, power=6, selfHeal=3,
                        onlyBelow=0.5, element='Blood', shake=0.2, flash=(0.6, 0.0, 0.1, 0.35)),
    'Boss_Demon': ult(name='Wakas ng Mundo', kind='Sanctuary', anim='Attack', effect='pixelBoomBig', fxScale=2.2,
                      extra='fireWall,fireBurst,flames3,pixelBoom', damage=40, element='Fire', status=3, repeat=2,
                      shrink=0.2, windup=2.2, shake=0.8, flash=(1.0, 0.25, 0.05, 0.6), radius=2.0),
}
# How each ultimate is beaten (the hint shows on its card after you die in that stage).
COUNTER_PLAN = {
    'Boss_VineWeep':    dict(hint='The curse never ends by itself - step on a glowing herb. A babaylan is immune.'),
    'Boss_Minotaur':    dict(counter='Break', counterValue=0.08, hint='Hit him hard while he roars to break it.'),
    'Boss_Medusa':      dict(counter='Cover', hint='Hide behind a rock or statue before her eyes open.'),
    'Boss_DarkOracle':  dict(counter='Break', counterValue=0.1, hint='Hurt her during the chant to break the curse.'),
    'Boss_Santelmo':    dict(hint='Only the gold circle is safe from the falling sun.'),
    'Boss_RedDragon':   dict(counter='Close', counterValue=2.6, hint='When she flies up, stand in her shadow - the fire never falls there.'),
    'Boss_GraveReaper': dict(counter='Far', counterValue=7, hint='Be more than 7 steps away or he takes your soul.'),
    'Boss_CryptReaper': dict(hint='Keep a tomb or pillar between you - the chain cannot pass it.'),
    'Boss_IceGolem':    dict(hint='Stand in the gold circle or you freeze solid for 2 seconds.'),
    'Boss_IceJinn':     dict(counter='Break', counterValue=0.1, hint='Strike the Jinn mid-wish to break it.'),
    'Boss_Dracula':     dict(hint='Drink potions and keep hitting him - outdamage the drain.'),
    'Boss_Demon':       dict(hint='Three blasts - the gold circle moves and shrinks each time. Keep potions ready.'),
}
# Stage 7 + 8 reapers call ghosts (small, weak; die with the reaper).
SUMMONS = {
    'Boss_GraveReaper': dict(name='Tawag sa Onre', kind='Summon', anim='Slashing in The Air', summon='Elite_Onre',
                             color=(0.75, 0.6, 1.0), count=2, maxAlive=3, cooldown=16, range=99, windup=0.8),
    'Boss_CryptReaper': dict(name='Tawag sa Yurei', kind='Summon', anim='Slashing in The Air', summon='Elite_Yurei',
                             color=(0.7, 0.9, 1.0), count=2, maxAlive=4, cooldown=14, range=99, windup=0.8),
}
for _boss, _c in COUNTER_PLAN.items():
    BOSS_ULTIMATES[_boss].update(_c)
for _boss, _u in BOSS_ULTIMATES.items():
    SKILLS[_boss] = SKILLS[_boss] + [_u]
for _boss, _u in SUMMONS.items():
    SKILLS[_boss] = SKILLS[_boss] + [_u]


def ensure_dir(d):
    os.makedirs(d, exist_ok=True)
    if not os.path.exists(d + '.meta'):
        open(d + '.meta', 'w').write(f'fileFormatVersion: 2\nguid: {uid("folder:" + d[len(ROOT):])}\n'
                                     'folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n'
                                     '  userData: \n  assetBundleName: \n  assetBundleVariant: \n')


def make_fx(name, src, i, spec):
    """A skill's projectile / impact frames -> its own strip (centre pivot) under <src>/_strips/<name>/."""
    kind, what = spec
    ensure_dir(os.path.join(src, '_strips'))
    out = os.path.join(src, '_strips', name)
    ensure_dir(out)
    smooth = kind == 'image'
    if kind == 'strip':
        strip = Image.open(os.path.join(src, what)).convert('RGBA')
    else:
        if kind == 'frames':
            k, frames = 1, []
            while os.path.exists(os.path.join(src, f'{what}{k}.png')):
                frames.append(Image.open(os.path.join(src, f'{what}{k}.png')).convert('RGBA'))
                k += 1
            assert frames, f'no {what}N.png in {src}'
        else:
            frames = [Image.open(os.path.join(src, what)).convert('RGBA')]
        box = None
        for im in frames:
            b = im.getbbox()
            if b:
                box = b if box is None else (min(box[0], b[0]), min(box[1], b[1]), max(box[2], b[2]), max(box[3], b[3]))
        side = max(box[2] - box[0], box[3] - box[1])
        cx, cy = (box[0] + box[2]) // 2, (box[1] + box[3]) // 2
        cell = 64 if smooth else side
        strip = Image.new('RGBA', (cell * len(frames), cell), (0, 0, 0, 0))
        for k, im in enumerate(frames):
            tile = Image.new('RGBA', (side, side), (0, 0, 0, 0))
            tile.paste(im, (side // 2 - cx, side // 2 - cy))
            if smooth:
                tile = tile.resize((cell, cell), Image.LANCZOS)
            strip.paste(tile, (k * cell, 0))
    png = os.path.join(out, f'fx{i}_' + os.path.basename(what).replace(' ', '_').replace('.png', '') + '.png')
    strip.save(png)
    im, rects, _, _ = frames_of(png, 'strip', 0)
    guid, ids = write_meta(png, [f'{name}_fx{i}_{k}' for k in range(len(rects))], rects, im.size[1], (0.5, 0.5))
    if smooth:
        m = open(png + '.meta').read()
        open(png + '.meta', 'w').write(re.sub(r'filterMode: \d', 'filterMode: 1', m))
    return [f'    - {{fileID: {k}, guid: {guid}, type: 3}}' for k in ids]


def summon_ref(prefab_name):
    # a helper prefab made by this importer (root GameObject id 4466046655860850945 = cloned from Spawn_Item)
    if not prefab_name:
        return '{fileID: 0}'
    meta = os.path.join(PREFABS, prefab_name + '.prefab.meta')
    guid = [l.split()[1] for l in open(meta) if l.startswith('guid:')][0]
    return '{fileID: 4466046655860850945, guid: ' + guid + ', type: 3}'


# A burning (etc.) aura around the monster: hurts you every tick while you're within `radius` (Santelmo).
AURAS = {
    'Boss_Santelmo': dict(radius=2.6, damage=4, element='Fire', color=(1.0, 0.5, 0.15)),
    'Elite_LavaGolem': dict(radius=2.0, damage=3, element='Fire', color=(1.0, 0.45, 0.15)),   # Mameleu: heat
}


def aura_yaml(name):
    a = AURAS.get(name, {})
    c = a.get('color', (1, 0.5, 0.15))
    return (f"  auraRadius: {a.get('radius', 0)}\n  auraDamage: {a.get('damage', 0)}\n"
            f"  auraElement: {ELEMENTS.index(a.get('element', 'None'))}\n"
            f"  auraColor: {{r: {c[0]}, g: {c[1]}, b: {c[2]}, a: 1}}\n")


def skills_yaml(skills, cast_refs, fx_refs):
    out = '  skills:\n'
    for i, sk in enumerate(skills):
        c = sk.get('color', (1, 1, 1))
        fl = sk.get('flash', (0, 0, 0, 0))
        lst = lambda refs: ('\n' + '\n'.join(refs)) if refs else ' []'
        out += (f"  - name: {sk['name']}\n    kind: {KINDS.index(sk['kind'])}\n"
                f"    frames:{lst([r.replace('  - ', '    - ', 1) for r in cast_refs[i]])}\n"
                f"    fx:{lst(fx_refs[i])}\n    effect: {sk.get('effect', '')}\n"
                f"    fxScale: {sk.get('fxScale', 1)}\n    fxSpin: {1 if sk.get('fxSpin') else 0}\n"
                f"    color: {{r: {c[0]}, g: {c[1]}, b: {c[2]}, a: 1}}\n    fps: {sk.get('fps', 12)}\n"
                f"    cooldown: {sk.get('cooldown', 7)}\n    range: {sk.get('range', 6)}\n    windup: {sk.get('windup', 0.7)}\n"
                f"    damage: {sk.get('damage', 15)}\n    count: {sk.get('count', 1)}\n    spread: {sk.get('spread', 30)}\n"
                f"    radius: {sk.get('radius', 1.5)}\n    speed: {sk.get('speed', 7)}\n"
                f"    element: {ELEMENTS.index(sk.get('element', 'None'))}\n    status: {sk.get('status', 1.5)}\n"
                f"    control: {CONTROLS.index(sk.get('control', 'None'))}\n    power: {sk.get('power', 2)}\n"
                f"    extra: {sk.get('extra', '')}\n    shake: {sk.get('shake', 0.15)}\n"
                f"    flash: {{r: {fl[0]}, g: {fl[1]}, b: {fl[2]}, a: {fl[3]}}}\n"
                f"    repeat: {sk.get('repeat', 0)}\n    trail: {1 if sk.get('trail') else 0}\n"
                f"    ultimate: {1 if sk.get('ultimate') else 0}\n    selfHeal: {sk.get('selfHeal', 0)}\n"
                f"    every: {sk.get('every', 0)}\n    summon: {summon_ref(sk.get('summon'))}\n"
                f"    maxAlive: {sk.get('maxAlive', 4)}\n"
                f"    shrink: {sk.get('shrink', 0)}\n    flies: {1 if sk.get('flies') else 0}\n"
                f"    stacks: {sk.get('stacks', 1)}\n"
                f"    onlyBelow: {sk.get('onlyBelow', 1)}\n"
                f"    counter: {COUNTERS.index(sk.get('counter', 'None'))}\n    counterValue: {sk.get('counterValue', 0.08)}\n"
                f"    hint: \"{sk.get('hint', '')}\"\n"
                f"    eliteOnly: {1 if sk.get('eliteOnly') else 0}\n    signature: {1 if sk.get('signature') else 0}\n"
                f"    onDeath: {1 if sk.get('onDeath') else 0}\n    cureSprout: {1 if sk.get('cureSprout') else 0}\n"
                f"    fromStage: {sk.get('fromStage', 0)}\n")
    return out + '  firstDelay: 2.5\n  gap: 2\n'


def uid(text, n=32):
    return hashlib.md5(text.encode()).hexdigest()[:n]


def internal_id(text):
    return int(hashlib.md5(text.encode()).hexdigest()[:15], 16) + 1000


def frames_of(path, layout, cell):
    im = Image.open(path).convert('RGBA')
    w, h = im.size
    if layout == 'grid':
        cw = ch = cell
        row = 3 if h >= cell * 4 else 0
        n = w // cw
        rects = [(i * cw, row * ch, cw, ch) for i in range(n)]
    else:
        cw = ch = h
        rects = [(i * cw, 0, cw, ch) for i in range(w // cw)]
    # drop fully empty frames at the end
    keep = [r for r in rects if im.crop((r[0], r[1], r[0] + r[2], r[1] + r[3])).getbbox()]
    return im, keep, cw, ch


def union_bbox(im, rects):
    box = None
    for x, y, w, h in rects:
        b = im.crop((x, y, x + w, y + h)).getbbox()
        if not b:
            continue
        box = b if box is None else (min(box[0], b[0]), min(box[1], b[1]), max(box[2], b[2]), max(box[3], b[3]))
    return box


def write_meta(png, names, rects, sheet_h, pivot):
    meta_path = png + '.meta'
    template = open(META_TEMPLATE).read()
    guid = None
    if os.path.exists(meta_path):
        m = re.search(r'^guid: (\w+)', open(meta_path).read(), re.M)
        guid = m.group(1) if m else None
    guid = guid or uid('guid:' + png)
    meta = re.sub(r'^guid: \w+', 'guid: ' + guid, template, flags=re.M)
    ids = [internal_id(n) for n in names]
    table = ''.join(f'  - first:\n      213: {i}\n    second: {n}\n' for n, i in zip(names, ids))
    meta = re.sub(r'  internalIDToNameTable:\n(?:  - first:\n      213: -?\d+\n    second: .*\n)*',
                  '  internalIDToNameTable:\n' + table, meta)
    sprites = ''
    for n, i, (x, y, w, h) in zip(names, ids, rects):
        sprites += f'''    - serializedVersion: 2
      name: {n}
      rect:
        serializedVersion: 2
        x: {x}
        y: {sheet_h - y - h}
        width: {w}
        height: {h}
      alignment: 9
      pivot: {{x: {pivot[0]:.4f}, y: {pivot[1]:.4f}}}
      border: {{x: 0, y: 0, z: 0, w: 0}}
      customData:
      outline: []
      physicsShape: []
      tessellationDetail: -1
      bones: []
      spriteID: {uid('s' + n)}
      internalID: {i}
      vertices: []
      indices:
      edges: []
      weights: []
'''
    meta = re.sub(r'(  spriteSheet:\n    serializedVersion: 2\n    sprites:\n)(?:    - serializedVersion: 2\n(?:      .*\n|        .*\n)*?      weights: \[\]\n)*',
                  lambda m: m.group(1) + sprites, meta)
    nft = ''.join(f'      {n}: {i}\n' for n, i in zip(names, ids))
    meta = re.sub(r'    nameFileIdTable:\n(?:      .*: -?\d+\n)*', '    nameFileIdTable:\n' + nft, meta)
    meta = meta.replace('maxTextureSize: 2048', 'maxTextureSize: 4096')
    open(meta_path, 'w').write(meta)
    return guid, ids


def block(text, header_id):
    """Start/end of the YAML document '--- !u!N &header_id'."""
    m = re.search(r'^--- !u!\d+ &' + re.escape(str(header_id)) + r'\b.*$', text, re.M)
    start = m.start()
    nxt = re.search(r'^--- ', text[m.end():], re.M)
    end = m.end() + nxt.start() if nxt else len(text)
    return start, end


def doc_with(text, needle):
    i = text.index(needle)
    start = text.rfind('\n--- ', 0, i) + 1
    nxt = text.find('\n--- ', i)
    return start, (nxt + 1 if nxt >= 0 else len(text))


def sub_in(text, start, end, pattern, repl):
    part = text[start:end]
    new, n = re.subn(pattern, repl, part, count=1, flags=re.M)
    assert n == 1, pattern
    return text[:start] + new + text[end:]


def join_frames(name, folder, anims):
    """One PNG per frame -> one strip per animation (its own copy per monster, since a sliced PNG's
    sprite names belong to one prefab)."""
    out = os.path.join(folder, '_strips', name)
    os.makedirs(out, exist_ok=True)
    for d in (os.path.join(folder, '_strips'), out):
        if not os.path.exists(d + '.meta'):
            open(d + '.meta', 'w').write(f'fileFormatVersion: 2\nguid: {uid("folder:" + d[len(ROOT):])}\n'
                                         'folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n'
                                         '  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
    files = {}
    for anim, prefix in anims.items():
        i, frames = 1, []
        while os.path.exists(os.path.join(folder, f'{prefix}{i}.png')):
            frames.append(Image.open(os.path.join(folder, f'{prefix}{i}.png')).convert('RGBA'))
            i += 1
        assert frames, f'no {prefix}N.png frames in {folder}'
        cw, ch = frames[0].size
        strip = Image.new('RGBA', (cw * len(frames), ch), (0, 0, 0, 0))
        for k, f in enumerate(frames):
            strip.paste(f, (k * cw, 0))
        strip.save(os.path.join(out, prefix + '.png'))
        files[anim] = prefix + '.png'
    return out, files


def join_seq(name, folder, anims, cell):
    """CraftPix 'PNG Sequences/<Anim>/*.png' -> one square strip per anim, frames shrunk to `cell` px.
    All anims share one crop box, so the pivot (and the feet) stay put between animations."""
    out = os.path.join(folder, '_strips', name)
    os.makedirs(out, exist_ok=True)
    for d in (os.path.join(folder, '_strips'), out):
        if not os.path.exists(d + '.meta'):
            open(d + '.meta', 'w').write(f'fileFormatVersion: 2\nguid: {uid("folder:" + d[len(ROOT):])}\n'
                                         'folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n'
                                         '  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
    seqs = {}
    box = None
    for anim, sub in anims.items():
        d = os.path.join(folder, 'PNG Sequences', sub)
        files = sorted(f for f in os.listdir(d) if f.lower().endswith('.png'))
        assert files, f'no frames in {d}'
        seqs[anim] = [Image.open(os.path.join(d, f)).convert('RGBA') for f in files]
        for im in seqs[anim]:
            b = im.getbbox()
            if b:
                box = b if box is None else (min(box[0], b[0]), min(box[1], b[1]), max(box[2], b[2]), max(box[3], b[3]))
    side = max(box[2] - box[0], box[3] - box[1])
    # Square box around the body, feet kept on the bottom edge.
    cx = (box[0] + box[2]) / 2
    sq = (int(cx - side / 2), box[3] - side, int(cx - side / 2) + side, box[3])
    result = {}
    for anim, frames in seqs.items():
        strip = Image.new('RGBA', (cell * len(frames), cell), (0, 0, 0, 0))
        for k, im in enumerate(frames):
            tile = Image.new('RGBA', (side, side), (0, 0, 0, 0))
            tile.paste(im.crop((max(0, sq[0]), max(0, sq[1]), min(im.width, sq[2]), min(im.height, sq[3]))),
                       (max(0, -sq[0]), max(0, -sq[1])))
            strip.paste(tile.resize((cell, cell), Image.LANCZOS), (k * cell, 0))
        fname = anims[anim].replace(' ', '_') + '.png'
        strip.save(os.path.join(out, fname))
        result[anim] = fname
    return out, result


def guess_extra(folder, layout, anims):
    """Find the Hurt / Death sheets next to the idle one (Idle -> Hurt, Idle -> Death or Dead), any case."""
    out = {}
    idle = anims['idle']
    for anim, words in (('hurt', ['Hurt']), ('death', ['Death', 'Dead'])):
        if anim in anims:
            continue
        for word in words:
            for src, dst in (('Idle', word), ('idle', word.lower())):
                if src not in idle:
                    continue
                cand = idle.replace(src, dst)
                ok = os.path.exists(os.path.join(folder, cand + '1.png')) if layout == 'frames' \
                    else os.path.exists(os.path.join(folder, cand))
                if ok:
                    out[anim] = cand
                    break
            if anim in out:
                break
    return out


def build(name, cfg):
    folder = os.path.join(MON, cfg['folder'])
    source = folder
    # Skill cast poses ride along with the other anims (same slicing / pivot); reuse one it already has.
    skills = SKILLS.get(name, [])
    anims = dict(cfg['anims'])
    skill_keys = []
    for i, sk in enumerate(skills):
        key = next((k for k, v in anims.items() if v == sk.get('anim')), None) if sk.get('anim') else None
        if sk.get('anim') and key is None:
            key = f'skill{i}'
            anims[key] = sk['anim']
        skill_keys.append(key)
    cfg = dict(cfg, anims=anims)
    layout, cell = cfg['layout'], cfg.get('cell', 64)
    smooth = layout == 'seq'
    if layout == 'seq':
        folder, files = join_seq(name, folder, cfg['anims'], cell)
        cfg = dict(cfg, anims=files)
        layout = 'strip'
    else:
        cfg = dict(cfg, anims=dict(cfg['anims'], **guess_extra(folder, layout, cfg['anims'])))
    if layout == 'frames':
        folder, files = join_frames(name, folder, cfg['anims'])
        cfg = dict(cfg, anims=files)
        layout = 'strip'
    elif cfg.get('own_copy'):
        # The sheets are already sliced for another monster: work on a private copy (sprite names in a
        # sliced PNG's meta belong to one prefab - re-slicing the shared file would break the other one).
        out = os.path.join(folder, '_copies', name)
        os.makedirs(out, exist_ok=True)
        for d in (os.path.join(folder, '_copies'), out):
            if not os.path.exists(d + '.meta'):
                open(d + '.meta', 'w').write(f'fileFormatVersion: 2\nguid: {uid("folder:" + d[len(ROOT):])}\n'
                                             'folderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n'
                                             '  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
        for file in cfg['anims'].values():
            Image.open(os.path.join(folder, file)).save(os.path.join(out, file))
        folder = out

    idle_im, idle_rects, cw, ch = frames_of(os.path.join(folder, cfg['anims']['idle']), layout, cell)
    box = union_bbox(idle_im, idle_rects)
    # union_bbox works on crops, so 'box' is already relative to the cell (don't subtract the
    # cell's position in the sheet: that put the pivot 3 cells off for row-3 grid sheets and drew
    # every monster ~7 units below its body - the "invisible monster" bug).
    cx = (box[0] + box[2]) / 2
    cy = (box[1] + box[3]) / 2
    pivot = (cx / cw, 1 - cy / ch)
    body_w = (box[2] - box[0]) * cfg['scale'] / PPU
    body_h = (box[3] - box[1]) * cfg['scale'] / PPU

    frame_refs = {}
    for anim, file in cfg['anims'].items():
        png = os.path.join(folder, file)
        im, rects, _, _ = frames_of(png, layout, cell)
        names = [f'{name}_{anim}_{i}' for i in range(len(rects))]
        guid, ids = write_meta(png, names, rects, im.size[1], pivot)
        if smooth:   # vector art: smooth (bilinear) instead of pixel-sharp
            m = open(png + '.meta').read()
            open(png + '.meta', 'w').write(re.sub(r'filterMode: \d', 'filterMode: 1', m))
        frame_refs[anim] = [f'  - {{fileID: {i}, guid: {guid}, type: 3}}' for i in ids]

    template = 'Boss.prefab' if cfg['role'] == 'boss' else 'Spawn_Item.prefab'
    text = open(os.path.join(PREFABS, template)).read()
    root_name = 'Boss' if cfg['role'] == 'boss' else 'Spawn_Item'
    text = text.replace(f'  m_Name: {root_name}\n', f'  m_Name: {name}\n', 1)

    # Root scale (for collider / HP bar maths)
    s, e = doc_with(text, 'm_Father: {fileID: 0}')
    sx, sy = map(float, re.search(r'm_LocalScale: \{x: ([\d.]+), y: ([\d.]+)', text[s:e]).groups())
    text = sub_in(text, s, e, r'm_LocalPosition: \{[^}]*\}', 'm_LocalPosition: {x: 0, y: 0, z: 0}')

    # EnemySpriteAnimator frames + size
    s, e = doc_with(text, 'Assembly-CSharp::EnemySpriteAnimator')
    part = text[s:e]
    part, n = re.subn(r'  idleFrames:\n(?:  - .*\n)*  runFrames:\n(?:  - .*\n)*  attackFrames:\n(?:  - .*\n)*',
                  '  idleFrames:\n' + '\n'.join(frame_refs['idle']) + '\n  runFrames:\n' + '\n'.join(frame_refs['run']) +
                  '\n  attackFrames:\n' + '\n'.join(frame_refs['attack']) + '\n', part)
    assert n == 1, 'frame lists not found'
    # Hurt / death frames (EnemySpriteAnimator.hurtFrames / deathFrames), right after the attack list.
    part = re.sub(r'  hurtFrames:\n(?:  - .*\n)*|  hurtFrames: \[\]\n|  deathFrames:\n(?:  - .*\n)*|  deathFrames: \[\]\n', '', part)
    extra = ''
    for anim in ('hurt', 'death'):
        refs = frame_refs.get(anim)
        extra += f'  {anim}Frames:' + ('\n' + '\n'.join(refs) + '\n' if refs else ' []\n')
    k = part.index('  framesPerSecond:')
    part = part[:k] + extra + part[k:]
    part = re.sub(r'framesPerSecond: [\d.]+', f"framesPerSecond: {cfg['fps']}", part)
    part = re.sub(r'visualScale: [\d.]+', f"visualScale: {cfg['scale']}", part)
    text = text[:s] + part + text[e:]

    # Sprite child: first frame + tint
    first = frame_refs['idle'][0].strip()[2:]
    s, e = doc_with(text, 'm_Name: Sprite\n')
    comps = re.findall(r'- component: \{fileID: (-?\d+)\}', text[s:e])
    renderer = next(c for c in comps if re.search(r'^--- !u!212 &' + c + r'\b', text, re.M))
    s, e = block(text, renderer)
    text = sub_in(text, s, e, r'm_Sprite: \{[^}]*\}', 'm_Sprite: ' + first)
    tint = cfg.get('tint', (1, 1, 1))
    text = sub_in(text, s, e, r'm_Color: \{[^}]*\}', f'm_Color: {{r: {tint[0]}, g: {tint[1]}, b: {tint[2]}, a: 1}}')

    # Stats
    s, e = doc_with(text, 'Assembly-CSharp::EnemyHealth')
    text = sub_in(text, s, e, r'maxHealth: \d+', f"maxHealth: {cfg['hp']}")
    s, e = doc_with(text, 'Assembly-CSharp::EnemyChase')
    text = sub_in(text, s, e, r'speed: [\d.]+', f"speed: {cfg['speed']}")

    # Collider fits the body (it's on the scaled root)
    s, e = doc_with(text, 'BoxCollider2D:')
    text = sub_in(text, s, e, r'^  m_Size: \{[^}]*\}', f'  m_Size: {{x: {body_w * 0.8 / sx:.3f}, y: {body_h * 0.85 / sy:.3f}}}')

    # HP bar just above the head
    s, e = block(text, 750000002)
    text = sub_in(text, s, e, r'm_LocalPosition: \{[^}]*\}', f'm_LocalPosition: {{x: 0, y: {(body_h / 2 + 0.35) / sy:.3f}, z: 0}}')

    root_go = re.search(r'm_GameObject: \{fileID: (\d+)\}', text[text.index('m_Father: {fileID: 0}') - 600:]).group(1)

    # Monster skills (Enemies/MonsterSkills).
    if skills:
        cast = [frame_refs[k] if k else [] for k in skill_keys]
        fx = [make_fx(name, source, i, sk['fx']) if sk.get('fx') else [] for i, sk in enumerate(skills)]
        comp = ('--- !u!114 &500000098\nMonoBehaviour:\n  m_ObjectHideFlags: 0\n  m_CorrespondingSourceObject: {fileID: 0}\n'
                '  m_PrefabInstance: {fileID: 0}\n  m_PrefabAsset: {fileID: 0}\n  m_GameObject: {fileID: ' + root_go + '}\n'
                '  m_Enabled: 1\n  m_EditorHideFlags: 0\n  m_Script: {fileID: 11500000, guid: 7e1e3e47a1b94c0d9c5e2f00a1e1e002, type: 3}\n'
                '  m_Name: \n  m_EditorClassIdentifier: \n' + skills_yaml(skills, cast, fx) + aura_yaml(name))
        assert '&500000098' not in text
        s0 = text.index(f'--- !u!1 &{root_go}\n')
        k = text.index('  m_Component:\n', s0) + len('  m_Component:\n')
        text = text[:k] + '  - component: {fileID: 500000098}\n' + text[k:]
        text = text.rstrip('\n') + '\n' + comp

    # Boss twist (Enemies/EnemyElement): extra weak / resist elements on top of the stage's chart.
    if cfg.get('weak') or cfg.get('resist'):
        elements = ELEMENTS
        lst = lambda k: ''.join(f'  - {elements.index(e)}\n' for e in cfg.get(k, [])) or ' []\n'
        comp = ('--- !u!114 &500000099\nMonoBehaviour:\n  m_ObjectHideFlags: 0\n  m_CorrespondingSourceObject: {fileID: 0}\n'
                '  m_PrefabInstance: {fileID: 0}\n  m_PrefabAsset: {fileID: 0}\n  m_GameObject: {fileID: ' + root_go + '}\n'
                '  m_Enabled: 1\n  m_EditorHideFlags: 0\n  m_Script: {fileID: 11500000, guid: 7e1e3e47a1b94c0d9c5e2f00a1e1e001, type: 3}\n'
                '  m_Name: \n  m_EditorClassIdentifier: \n  extraWeak:' + ('\n' if cfg.get('weak') else '') + lst('weak').rstrip(' ') +
                '  extraResist:' + ('\n' if cfg.get('resist') else '') + lst('resist').rstrip(' '))
        assert '&500000099' not in text
        s0 = text.index(f'--- !u!1 &{root_go}\n')
        k = text.index('  m_Component:\n', s0) + len('  m_Component:\n')
        text = text[:k] + '  - component: {fileID: 500000099}\n' + text[k:]
        text = text.rstrip('\n') + '\n' + comp

    path = os.path.join(PREFABS, name + '.prefab')
    meta = path + '.meta'
    # Never overwrite a prefab this tool didn't make (its guid would differ).
    if os.path.exists(meta) and uid('prefab:' + name) not in open(meta).read():
        sys.exit(f'STOP: {name}.prefab already exists and was not made by this tool. Pick another name.')
    open(path, 'w').write(text)
    if not os.path.exists(meta):
        open(meta, 'w').write(open(os.path.join(PREFABS, 'Spawn_Item.prefab.meta')).read()
                              .replace('2355ed269aaf14e12ab60836656308b2', uid('prefab:' + name)))
    guid = re.search(r'^guid: (\w+)', open(meta).read(), re.M).group(1)
    print(f'{name:16s} {cfg["role"]:6s} body {body_w:.2f}x{body_h:.2f}u  frames ' +
          ' '.join(f'{a}:{len(r)}' for a, r in frame_refs.items()) + f'  guid {guid}')
    return guid


if __name__ == '__main__':
    wanted = sys.argv[1:] or list(MONSTERS)
    for n in wanted:
        build(n, MONSTERS[n])
