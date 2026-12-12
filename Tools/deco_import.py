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

SETS = {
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
