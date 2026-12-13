#!/usr/bin/env python3
"""Decoration importer: turns environment PNGs into visual-only prop prefabs.

For every entry in SETS it sets the PNG's import settings (single sprite, point filter,
no compression, PPU 64, pivot bottom-centre) and writes Assets/Prefabs/Decorations/<name>.prefab
(cloned from Deco_Rock.prefab: GameObject + SpriteRenderer, sorting order -1, no collider).
Re-running is safe: guids/ids are derived from the names.

Run from the project folder:  python3 Tools/deco_import.py [set ...]
It prints each prefab's guid, for the stage's decorationPrefabs list in SampleScene.unity.
"""
import hashlib
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ENV = os.path.join(ROOT, 'Assets/sprite2/environment')
DECO = os.path.join(ROOT, 'Assets/Prefabs/Decorations')
META_TEMPLATE = os.path.join(ROOT, 'Assets/sprite1/random Sprites/UI/Portrait_Babaylan.png.meta')   # single-sprite meta
TREES = 'forest trees/PNG/Assets/'
BUSH = 'bushes/Assets/'
CRYS = 'Crystals/Assets/'
MIN = 'minerals/Transperent/'

RUINS = 'Ruins/Assets_texture_shadow/'
CAVE = 'Creepy Cave Objects/Objects_separately/'
CASTLE = 'CASTLE&DUNGEON/Dungeon&Castle2DMegaPropsPack_v1.0/Tiles/'

SETS = {
    # Sprite camps (stages 1-4, built by Room/SpriteCamp from these + existing props)
    # Sprite camps, stages 5-12 (Room/SpriteCamp)
    'camp_props2': [
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_gate_crypt_iron_01.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_tree_dead_small_01.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_stand_wreath_dried_01.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_bier_funeral_cloth_01.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_mound_dirt_shovel_01.png',
        CASTLE + 'ThroneHall/dncastle_throne_hall_tapestry_wall_blank_01.png',
        CASTLE + 'ThroneHall/dncastle_throne_hall_throne_queen_velvet_01.png',
        CASTLE + 'ThroneHall/dncastle_throne_hall_dais_steps_carpet_01.png',
        CASTLE + 'FeastLiving/dncastle_feast_living_fireplace_marble_ornate_01.png',
        CASTLE + 'FeastLiving/dncastle_feast_living_candelabrum_wall_crest_01.png',
        CASTLE + 'TrapsMechanisms/dncastle_traps_mechanisms_portcullis_iron_gate_01.png',
        CASTLE + 'TrapsMechanisms/dncastle_traps_mechanisms_circle_teleport_glow_01.png',
        CASTLE + 'Architecture/dncastle_architecture_arch_doorway_stone_01.png',
        CASTLE + 'Architecture/dncastle_architecture_gate_double_iron_01.png',
        CASTLE + 'Architecture/dncastle_architecture_floor_marble_checker_01.png',
    ],
    'camp_props': [
        CASTLE + 'Architecture/dncastle_architecture_floor_cave_dirt_01.png',
        CASTLE + 'Architecture/dncastle_architecture_floor_cracked_stone_01.png',
        CASTLE + 'Architecture/dncastle_architecture_floor_stone_dungeon_rough_01.png',
        CASTLE + 'Architecture/dncastle_architecture_wall_castle_ashlar_01.png',
        CASTLE + 'Architecture/dncastle_architecture_wall_cave_rock_01.png',
        CASTLE + 'Architecture/dncastle_architecture_wall_dungeon_stone_01.png',
        CASTLE + 'Architecture/dncastle_architecture_stair_straight_stone_01.png',
        CASTLE + 'FeastLiving/dncastle_feast_living_bed_four_poster_curtains_01.png',
        CASTLE + 'FeastLiving/dncastle_feast_living_rug_fur_round_01.png',
        CASTLE + 'FeastLiving/dncastle_feast_living_curtain_window_drape_01.png',
        CASTLE + 'FeastLiving/dncastle_feast_living_chest_drawers_ornate_01.png',
        CASTLE + 'FeastLiving/dncastle_feast_living_banquet_table_cloth_set_01.png',
        CASTLE + 'FeastLiving/dncastle_feast_living_cushion_pile_velvet_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_crystal_floating_glow_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_crystal_cluster_mana_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_circle_enchanting_glow_floor_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_globe_celestial_stand_01.png',
        CASTLE + 'VaultCave/dncastle_vault_cave_minecart_wooden_ore_01.png',
        CASTLE + 'VaultCave/dncastle_vault_cave_pile_gems_mixed_01.png',
        CASTLE + 'DungeonCells/dncastle_dungeon_cells_table_guard_keys_01.png',
        CASTLE + 'DungeonCells/dncastle_dungeon_cells_bunk_straw_wooden_01.png',
        CASTLE + 'DungeonCells/dncastle_dungeon_cells_bucket_wooden_cell_01.png',
        CASTLE + 'ThroneHall/dncastle_throne_hall_rug_royal_runner_01.png',
    ],
    # Stage 1: Forest Edge - ordinary green forest
    'forest_edge': [
        TREES + 'Willow1.png', TREES + 'Willow2.png', TREES + 'Curved_tree1.png', TREES + 'Curved_tree2.png',
        TREES + 'Mega_tree1.png', TREES + 'Swirling tree1.png', TREES + 'Chanterelles1.png',
        BUSH + 'Bush_simple1_1.png', BUSH + 'Bush_simple2_1.png', BUSH + 'Bush_blue_flowers1.png',
        BUSH + 'Bush_orange_flowers1.png', BUSH + 'Bush_pink_flowers1.png', BUSH + 'Bush_red_flowers1.png',
        BUSH + 'Fern1_1.png', BUSH + 'Fern2_1.png',
    ],
    # Stage 2: Enchanted Forest - glowing trees, tree idols, Ents, giant mushrooms
    'enchanted_forest': [
        TREES + 'Luminous_tree1.png', TREES + 'Luminous_tree2.png', TREES + 'Light_balls_tree1.png',
        TREES + 'Light_balls_tree2.png', TREES + 'Blue-green_balls_tree1.png', TREES + 'Living gazebo1.png',
        TREES + 'Living gazebo2.png', TREES + 'Swirling tree2.png', TREES + 'White_tree1.png',
        TREES + 'Ent_man.png', TREES + 'Ent_woman.png', TREES + 'Tree_idol_deer.png', TREES + 'Tree_idol_dragon.png',
        TREES + 'Tree_idol_human.png', TREES + 'Tree_idol_wolf.png', TREES + 'White-red_mushroom1.png',
        TREES + 'Beige_green_mushroom1.png',
    ],
    # Stage 1 extras: more bushes + earthy minerals (moss, pebbles, gold nuggets) + a few green crystals
    'forest_edge_2': [
        BUSH + 'Bush_simple1_2.png', BUSH + 'Bush_simple1_3.png', BUSH + 'Bush_simple2_2.png', BUSH + 'Bush_simple2_3.png',
        BUSH + 'Fern1_2.png', BUSH + 'Fern2_2.png', BUSH + 'Bush_red_flowers2.png', BUSH + 'Bush_orange_flowers2.png',
        TREES + 'Willow3.png', TREES + 'Curved_tree3.png', TREES + 'Mega_tree2.png', TREES + 'Chanterelles2.png',
        CRYS + 'Green_crystal2.png', CRYS + 'Green_crystal3.png', CRYS + 'Yellow-green_crystal3.png',
        MIN + 'Icon4.png', MIN + 'Icon6.png', MIN + 'Icon10.png', MIN + 'Icon19.png', MIN + 'Icon22.png',
        MIN + 'Icon36.png', MIN + 'Icon47.png', MIN + 'Icon48.png',
    ],
    # Hand-made Stage 12 rooms (Dracula's Castle)
    'castle_rooms': [
        CASTLE + 'ThroneHall/dncastle_throne_hall_throne_king_gilded_01.png',
        CASTLE + 'ThroneHall/dncastle_throne_hall_statue_knight_plinth_01.png',
        CASTLE + 'ThroneHall/dncastle_throne_hall_window_stained_glass_arch_01.png',
        CASTLE + 'ThroneHall/dncastle_throne_hall_halberd_rack_royal_guard_01.png',
        CASTLE + 'ThroneHall/dncastle_throne_hall_side_table_goblet_ewer_01.png',
        CASTLE + 'ThroneHall/dncastle_throne_hall_portrait_frame_ornate_blank_01.png',
        CASTLE + 'ThroneHall/dncastle_throne_hall_shield_display_crossed_swords_01.png',
        CASTLE + 'ThroneHall/dncastle_throne_hall_banner_stand_pair_01.png',
        CASTLE + 'ThroneHall/dncastle_throne_hall_candle_stand_wrought_tall_01.png',
        CASTLE + 'ThroneHall/dncastle_throne_hall_pedestal_crown_cushion_01.png',
        CASTLE + 'ThroneHall/dncastle_throne_hall_kneeling_cushion_velvet_01.png',
        CASTLE + 'FeastLiving/dncastle_feast_living_harp_gilded_standing_01.png',
        CASTLE + 'FeastLiving/dncastle_feast_living_wardrobe_carved_double_01.png',
        CASTLE + 'FeastLiving/dncastle_feast_living_dressing_table_mirror_01.png',
        CASTLE + 'FeastLiving/dncastle_feast_living_chair_highback_carved_01.png',
        CASTLE + 'FeastLiving/dncastle_feast_living_footstool_padded_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_shelf_ingredient_jars_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_cauldron_bubbling_green_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_lectern_spellbook_open_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_rune_table_carved_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_hourglass_large_ornate_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_book_pile_leather_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_mortar_pestle_large_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_candle_stack_melted_books_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_alembic_distiller_glass_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_cabinet_scroll_pigeonholes_01.png',
    ],
    # Hand-made Stage 11 rooms (Curse Land)
    'curse_rooms': [
        'Curse land/Objects_separetely/Rock1_shadow1_1.png',
        'Curse land/Objects_separetely/Rock2_shadow2_1.png',
        'Curse land/Objects_separetely/Pustules_shadow1_1.png',
        'Curse land/Objects_separetely/Pustules_shadow1_2.png',
        'Curse land/Objects_separetely/Meat_flower_shadow1_1.png',
        'Curse land/Objects_separetely/Jaws_plant_shadow1_1.png',
        'Curse land/Objects_separetely/Tentacle_plant_shadow1_1.png',
        'Curse land/Objects_separetely/Many_eyes_plant_shadow1_1.png',
        'Curse land/Objects_separetely/Eye_plant_shadow1_1.png',
        'Curse land/Objects_separetely/Tubular_plant_shadow1_1.png',
        'Curse land/Objects_separetely/Fetus_shadow1_1.png',
        'Curse land/Objects_separetely/Rock_eyes_shadow1_1.png',
        'Curse land/Objects_separetely/Ruins_shadow1_3.png',
        'Curse land/Objects_separetely/Spike_plant_shadow1_1.png',
        'Curse land/Objects_separetely/Bones_shadow1_1.png',
    ],
    # Hand-made Stage 10 rooms (Frozen Cave)
    'frozen_cave_rooms': [
        CAVE + '256/white_crystal_light_shadow1.png',
        CAVE + '64/Blue-green_crystal_light_shadow2.png',
        CAVE + '64/crystal_blue-green_vertical3.png',
        'undead packs tilesets/PNG/Objects_separately/Bones_shadow1_5.png',
    ],
    # Hand-made Stage 9 rooms (Snow Field)
    'snow_rooms': [
        RUINS + 'Snow_ruins1.png',
        RUINS + 'Snow_ruins2.png',
        RUINS + 'Snow_ruins3.png',
        RUINS + 'Snow_ruins4.png',
        RUINS + 'Snow_ruins5.png',
        BUSH + 'Snow_bush1.png',
        BUSH + 'Snow_bush2.png',
        BUSH + 'Snow_bush3.png',
        'forest trees/PNG/Assets/White_tree1.png',
        'forest trees/PNG/Assets/White_tree2.png',
        CRYS + 'White_crystal1.png',
        CRYS + 'White_crystal4.png',
        CRYS + 'Blue_crystal3.png',
        CRYS + 'Blue_crystal4.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_brazier_arcane_blue_flame_01.png',
    ],
    # Hand-made Stage 8 rooms (Catacombs)
    'catacomb_rooms': [
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_coffin_wooden_closed_01.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_niche_bones_arranged_01.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_pile_bones_arranged_01.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_cluster_candles_dripping_01.png',
        CASTLE + 'DungeonCells/dncastle_dungeon_cells_iron_maiden_standing_01.png',
        CASTLE + 'DungeonCells/dncastle_dungeon_cells_gibbet_cage_standing_01.png',
        CASTLE + 'DungeonCells/dncastle_dungeon_cells_skeleton_sprawled_floor_01.png',
        CASTLE + 'DungeonCells/dncastle_dungeon_cells_sconce_iron_dripping_candle_01.png',
        'undead packs tilesets/PNG/Objects_separately/Lich_shadow1.png',
    ],
    # Hand-made Stage 7 rooms (Graveyard)
    'graveyard_rooms': [
        'undead packs tilesets/PNG/Objects_separately/Dead_tree_shadow1_1.png',
        'undead packs tilesets/PNG/Objects_separately/Tree_shadow1_1.png',
        'undead packs tilesets/PNG/Objects_separately/Ruin_shadow1_1.png',
        'undead packs tilesets/PNG/Objects_separately/Ruin_shadow1_3.png',
        'undead packs tilesets/PNG/Objects_separately/Dead_arm_shadow1_1.png',
        'undead packs tilesets/PNG/Objects_separately/Dead_arm_shadow2_1.png',
        'undead packs tilesets/PNG/Objects_separately/Thorn_plant_shadow1_1.png',
        'undead packs tilesets/PNG/Objects_separately/Thorn_plant_shadow1_3.png',
        'undead packs tilesets/PNG/Objects_separately/Plant_shadow1_1.png',
        'undead packs tilesets/PNG/Objects_separately/Pile_sculls_shadow2.png',
        'undead packs tilesets/PNG/Objects_separately/Grave_shadow1_1.png',
        'undead packs tilesets/PNG/Objects_separately/Grave_shadow1_4.png',
        'undead packs tilesets/PNG/Objects_separately/Grave_shadow1_8.png',
        'undead packs tilesets/PNG/Objects_separately/Grave_shadow1_9.png',
        'undead packs tilesets/PNG/Objects_separately/Rock_shadow1_1.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_sarcophagus_stone_carved_01.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_obelisk_small_weathered_01.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_gravestone_cross_stone_01.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_gravestone_rounded_moss_01.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_lantern_grave_hanging_01.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_grave_freshly_dug_01.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_door_mausoleum_stone_01.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_altar_tomb_candles_01.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_statue_mourning_angel_01.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_urn_funeral_group_01.png',
    ],
    # Hand-made Stage 6 rooms (Lava Core): summoning circles, dragon bones, demon gates
    'core_rooms': [
        CAVE + '128/magic_circle_light_shadow.png', CAVE + '128/magic_circle2_light_shadow.png',
        CAVE + '128/Dinosaur_skeleton_part2_light_shadow.png', CAVE + '128/Building2_light_shadow.png',
        CAVE + '128/Dark_totem_dark_shadow3.png',
    ],
    # Hand-made Stage 5 rooms (Volcano Slopes): fire alcoves (vents), demon totems (fire totems), volcanic rocks,
    # red crystals, red spiky plants, skull piles, demon skull, drake skeleton, treasure nest
    'lava_rooms': [
        CAVE + '128/Gates_light_shadow1.png', CAVE + '128/Dark_totem_dark_shadow2.png', CAVE + '128/Demon_scull_light_shadow.png',
        CAVE + '128/Dinosaur_skeleton_part1_light_shadow.png',
        'Curse land/Objects_separetely/Rock1_shadow1_1.png', 'Curse land/Objects_separetely/Rock1_shadow1_2.png',
        'Curse land/Objects_separetely/Rock1_shadow1_3.png',
        'undead packs tilesets/PNG/Objects_separately/Pile_sculls_shadow1.png',
        'Crystals/Assets/Red_crystal1.png', 'Crystals/Assets/Red_crystal2.png',
        'Crystals/Assets/Dark_red_ crystal1.png', 'Crystals/Assets/Dark_red_ crystal2.png',
        CASTLE + 'VaultCave/dncastle_vault_cave_nest_treasure_gold_01.png',
    ],
    # Hand-made Stage 4 rooms (Cave Ruins): cave mushrooms, coral trees, old-one statues, rock pillars, crystals,
    # stalagmites, spider eggs / cocoons, ore vein, mimic chest, alchemist stall props, braziers, bonfire
    'cave_rooms': [
        CAVE + '128/mushroom2_light_shadow1.png', CAVE + '128/mushroom3_light_shadow1.png', CAVE + '128/mushroom3_light_shadow2.png',
        CAVE + '64/mushroom1_light_shadow1.png', CAVE + '64/mushroom4_light_shadow1.png',
        CAVE + '64/caveman_statue_light_shadow1.png', CAVE + '64/caveman_statue_light_shadow2.png', CAVE + '64/Bonefire_light_shadow.png',
        CAVE + '64/Blue-green_crystal_light_shadow1.png', CAVE + '64/crystal_blue-green_vertical1.png',
        CAVE + '128/Beige_rpck_light_shadow1.png', CAVE + '64/Beige_rpck_light_shadow2.png', CAVE + '128/cocoon_web.png',
        'Crystals/Assets/Black_crystal1.png', 'Crystals/Assets/Blue_crystal1.png', RUINS + 'Brown_ruins2.png',
        CASTLE + 'VaultCave/dncastle_vault_cave_stalagmite_group_01.png', CASTLE + 'VaultCave/dncastle_vault_cave_sacs_egg_spider_01.png',
        CASTLE + 'VaultCave/dncastle_vault_cave_vein_crystal_wall_01.png', CASTLE + 'VaultCave/dncastle_vault_cave_chest_mimic_teeth_01.png',
        CASTLE + 'VaultCave/dncastle_vault_cave_mushrooms_glowing_cluster_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_alembic_distiller_glass_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_telescope_brass_standing_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_orrery_brass_planets_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_hourglass_large_ornate_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_book_pile_leather_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_rune_table_carved_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_mortar_pestle_large_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_candle_stack_melted_books_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_staff_rack_wooden_01.png',
        CASTLE + 'WizardAlchemy/dncastle_wizard_alchemy_brazier_arcane_blue_flame_01.png',
    ],
    # Hand-made Stage 3 rooms (Old Ruins): towers, sand walls / arch, overgrown ruins, rubble, boulder,
    # vine statues, sunken pillar tops, and castle-pack column / statues / gargoyle shrine / pressure plate
    'ruins_rooms': [
        RUINS + 'Water_ruins1.png', RUINS + 'Water_ruins2.png', RUINS + 'Water_ruins4.png',
        RUINS + 'Sand_ruins2.png', RUINS + 'Sand_ruins3.png', RUINS + 'Sand_ruins4.png', RUINS + 'Sand_ruins5.png',
        RUINS + 'Yellow_ruins1.png', RUINS + 'Yellow_ruins2.png',
        RUINS + 'Brown-gray_ruins1.png', RUINS + 'Brown-gray_ruins4.png', RUINS + 'Brown-gray_ruins5.png',
        RUINS + 'Blue-gray_ruins1.png', RUINS + 'Blue-gray_ruins4.png',
        CASTLE + 'ThroneHall/dncastle_throne_hall_column_stone_carved_01.png',
        CASTLE + 'ThroneHall/dncastle_throne_hall_statue_knight_plinth_01.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_statue_mourning_angel_01.png',
        CASTLE + 'CryptGraveyard/dncastle_crypt_graveyard_plinth_gargoyle_statue_01.png',
        CASTLE + 'TrapsMechanisms/dncastle_traps_mechanisms_plate_pressure_stone_01.png',
    ],
    # Hand-made Stage 2 rooms: relic pedestal, blue-grey ruin arch / statue
    'enchanted_rooms': [
        'CASTLE&DUNGEON/Dungeon&Castle2DMegaPropsPack_v1.0/Tiles/WizardAlchemy/dncastle_wizard_alchemy_pedestal_crystal_ball_01.png',
        'Ruins/Assets_texture_shadow/Blue-gray_ruins2.png', 'Ruins/Assets_texture_shadow/Blue-gray_ruins3.png',
    ],
    # Hand-made Stage 1 rooms (Room/RoomBlueprints): dry brush, ruin pillars, snare roots, loot chest
    'forest_rooms': [
        BUSH + 'Autumn_bush1.png', BUSH + 'Autumn_bush2.png', BUSH + 'Burned_tree1.png',
        'Ruins/Assets_texture_shadow/Brown_ruins3.png', 'Ruins/Assets_texture_shadow/Brown_ruins4.png',
        'CASTLE&DUNGEON/Dungeon&Castle2DMegaPropsPack_v1.0/Tiles/VaultCave/dncastle_vault_cave_chest_overflowing_gold_01.png',
    ],
    # Stage 2 extras: magic crystals (pink, violet, blue, white), flowered bushes, glowing minerals
    'enchanted_forest_2': [
        CRYS + 'Pink_crystal1.png', CRYS + 'Pink_crystal2.png', CRYS + 'Pink_crystal3.png',
        CRYS + 'Violet_crystal1.png', CRYS + 'Violet_crystal2.png', CRYS + 'Violet_crystal3.png',
        CRYS + 'Blue_crystal1.png', CRYS + 'Blue_crystal2.png', CRYS + 'White_crystal2.png', CRYS + 'White_crystal3.png',
        BUSH + 'Bush_blue_flowers2.png', BUSH + 'Bush_blue_flowers3.png', BUSH + 'Bush_pink_flowers2.png',
        BUSH + 'Bush_pink_flowers3.png', BUSH + 'Fern1_3.png',
        TREES + 'Luminous_tree3.png', TREES + 'Luminous_tree4.png', TREES + 'Light_balls_tree3.png',
        TREES + 'White_tree2.png', TREES + 'White-red_mushroom2.png', TREES + 'Beige_green_mushroom2.png',
        MIN + 'Icon13.png', MIN + 'Icon16.png', MIN + 'Icon30.png', MIN + 'Icon37.png', MIN + 'Icon39.png',
        MIN + 'Icon42.png', MIN + 'Icon45.png', MIN + 'Icon46.png',
    ],
}


def uid(text, n=32):
    return hashlib.md5(text.encode()).hexdigest()[:n]


def big_id(text):
    return int(hashlib.md5(text.encode()).hexdigest()[:15], 16) + 1000


def prefab_name(png):
    base = os.path.splitext(os.path.basename(png))[0]
    if png.startswith('minerals/'):
        base = base.replace('Icon', 'Mineral')   # minerals/Transperent/Icon4.png -> Deco_Mineral4
    return 'Deco_' + re.sub(r'[^A-Za-z0-9]+', '', base.title())


def import_png(rel):
    png = os.path.join(ENV, rel)
    meta_path = png + '.meta'
    m = re.search(r'^guid: (\w+)', open(meta_path).read(), re.M) if os.path.exists(meta_path) else None
    guid = m.group(1) if m else uid('guid:' + rel)
    meta = open(META_TEMPLATE).read()
    meta = re.sub(r'^guid: \w+', 'guid: ' + guid, meta, flags=re.M)
    meta = re.sub(r'spritePixelsToUnits: \d+', 'spritePixelsToUnits: 64', meta)
    meta = re.sub(r'  alignment: \d+', '  alignment: 7', meta)          # bottom centre
    meta = re.sub(r'spritePivot: \{[^}]*\}', 'spritePivot: {x: 0.5, y: 0}', meta)
    meta = meta.replace('filterMode: 1', 'filterMode: 0')
    open(meta_path, 'w').write(meta)
    return guid


def write_prefab(name, sprite_guid):
    template = open(os.path.join(DECO, 'Deco_Rock.prefab')).read()
    go, tr, sr = '6843979432309650329', '3864529034759477922', '1779351558469068829'
    text = template.replace(go, str(big_id(name + 'go'))).replace(tr, str(big_id(name + 'tr'))).replace(sr, str(big_id(name + 'sr')))
    text = text.replace('m_Name: Deco_Rock', 'm_Name: ' + name)
    text = re.sub(r'm_Sprite: \{[^}]*\}', f'm_Sprite: {{fileID: 21300000, guid: {sprite_guid}, type: 3}}', text)
    path = os.path.join(DECO, name + '.prefab')
    meta = path + '.meta'
    if os.path.exists(meta) and uid('prefab:' + name) not in open(meta).read():
        sys.exit(f'STOP: {name}.prefab already exists and was not made by this tool.')
    open(path, 'w').write(text)
    if not os.path.exists(meta):
        open(meta, 'w').write(open(os.path.join(DECO, 'Deco_Rock.prefab.meta')).read()
                              .replace(re.search(r'^guid: (\w+)', open(os.path.join(DECO, 'Deco_Rock.prefab.meta')).read(), re.M).group(1),
                                       uid('prefab:' + name)))
    return big_id(name + 'go'), uid('prefab:' + name)


if __name__ == '__main__':
    for set_name in sys.argv[1:] or list(SETS):
        print('#', set_name)
        for rel in SETS[set_name]:
            name = prefab_name(rel)
            go_id, guid = write_prefab(name, import_png(rel))
            print(f'    - {{fileID: {go_id}, guid: {guid}, type: 3}}   # {name}')
