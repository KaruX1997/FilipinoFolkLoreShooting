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
ORC = 'big boss/Orcs 1 2 3/PNG'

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
    'Boss_VineWeep': dict(role='boss', layout='strip', folder='big boss/santelmo stage 3/vineWEEP Plant',
                          anims=dict(idle='Idle.png', run='Walk.png', attack='Attack_1.png'),
                          scale=2.6, hp=300, speed=1.0, fps=9),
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
                       scale=4.0, hp=400, speed=1.0, fps=9, tint=(0.78, 0.6, 0.45)),
}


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


def build(name, cfg):
    folder = os.path.join(MON, cfg['folder'])
    layout, cell = cfg['layout'], cfg.get('cell', 64)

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
