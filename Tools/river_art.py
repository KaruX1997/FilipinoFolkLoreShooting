#!/usr/bin/env python3
"""River art: builds the sprites RiverBuilder (Assets/SCRIPTS/Room/RiverBuilder.cs) uses.

Writes into Assets/sprite1/random Sprites/River/:
  Water_0..3.png   64x64 tileable water (pack's water colour), ripples shifted per frame = flowing.
                   Full Rect mesh + Repeat wrap, so a Tiled SpriteRenderer can stretch it.
  Bank.png         16x64 tileable river edge (mud + foam line), also Full Rect.
  Bridge_<Kind>.png  whole bridges joined from the separate pieces of
                   sprite2/environment/bridges/Bridges.png (the pack leaves gaps between parts).
Guids are derived from the file names, so re-running keeps every reference.
Run from the project folder:  python3 Tools/river_art.py
"""
import hashlib
import os
import random
import re

from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, 'Assets/sprite1/random Sprites/River')
BRIDGES = os.path.join(ROOT, 'Assets/sprite2/environment/bridges/Bridges.png')
META_TEMPLATE = os.path.join(ROOT, 'Assets/sprite1/random Sprites/UI/Portrait_Babaylan.png.meta')

WATER = (71, 171, 169)

# name: crop box in Bridges.png (left cap + middle + right cap, with gaps)
BRIDGE_CROPS = {
    'Wood': (272, 356, 417, 393),
    'Rope': (256, 619, 401, 657),
    'StoneBlue': (64, 210, 209, 277),
    'StoneOrange': (480, 0, 656, 78),
    'White': (64, 402, 209, 448),
}


def uid(text):
    return hashlib.md5(text.encode()).hexdigest()


def write_meta(png, ppu, full_rect, repeat, pivot=(0.5, 0.5)):
    meta = open(META_TEMPLATE).read()
    meta = re.sub(r'^guid: \w+', 'guid: ' + uid('river:' + os.path.basename(png)), meta, flags=re.M)
    meta = re.sub(r'spritePixelsToUnits: \d+', f'spritePixelsToUnits: {ppu}', meta)
    meta = re.sub(r'spriteMeshType: \d', f'spriteMeshType: {0 if full_rect else 1}', meta)
    meta = re.sub(r'spritePivot: \{[^}]*\}', f'spritePivot: {{x: {pivot[0]}, y: {pivot[1]}}}', meta)
    w = 0 if repeat else 1
    meta = re.sub(r'wrapU: \d', f'wrapU: {w}', meta)
    meta = re.sub(r'wrapV: \d', f'wrapV: {w}', meta)
    open(png + '.meta', 'w').write(meta)
    return uid('river:' + os.path.basename(png))


def water_frames():
    rng = random.Random(7)
    # Ripple marks: short light dashes at fixed spots (tileable), moved down 16 px per frame.
    marks = [(rng.randrange(64), rng.randrange(64), rng.choice((3, 4, 5, 6))) for _ in range(22)]
    sparkles = [(rng.randrange(64), rng.randrange(64)) for _ in range(6)]
    guids = []
    for f in range(4):
        im = Image.new('RGBA', (64, 64), WATER + (255,))
        px = im.load()
        # gentle darker bands for depth
        for y in range(64):
            shade = 1.0 - 0.05 * (((y + f * 16) // 8) % 2)
            for x in range(64):
                px[x, y] = tuple(int(c * shade) for c in WATER) + (255,)
        for x, y, length in marks:
            yy = (y + f * 16) % 64
            for i in range(length):
                px[(x + i) % 64, yy] = (150, 220, 215, 255)
            px[(x + length) % 64, (yy + 1) % 64] = (110, 200, 196, 255)
        for x, y in sparkles:
            yy = (y + f * 16) % 64
            px[x, yy] = (235, 255, 250, 255)
        path = os.path.join(OUT, f'Water_{f}.png')
        im.save(path)
        guids.append(write_meta(path, 64, True, True))
    return guids


def bank():
    im = Image.new('RGBA', (16, 64), (0, 0, 0, 0))
    px = im.load()
    for y in range(64):
        for x in range(16):
            if x < 6:
                px[x, y] = (92, 70, 48, 255) if (x + y) % 7 else (78, 58, 40, 255)      # mud
            elif x < 9:
                px[x, y] = (120, 96, 66, 255)                                          # wet edge
            elif x < 11:
                px[x, y] = (205, 240, 235, 230) if (y // 3) % 3 else (160, 225, 220, 200)  # foam line
            else:
                px[x, y] = WATER + (120,)                                              # fades into water
    path = os.path.join(OUT, 'Bank.png')
    im.save(path)
    return write_meta(path, 64, True, True)


def bridge(name, box):
    piece = Image.open(BRIDGES).convert('RGBA').crop(box)
    w, h = piece.size
    alpha = piece.split()[3].load()
    # Drop the empty gap columns between the caps and the middle.
    cols = [x for x in range(w) if any(alpha[x, y] > 0 for y in range(h))]
    joined = Image.new('RGBA', (len(cols), h), (0, 0, 0, 0))
    for i, x in enumerate(cols):
        joined.paste(piece.crop((x, 0, x + 1, h)), (i, 0))
    path = os.path.join(OUT, f'Bridge_{name}.png')
    joined.save(path)
    return write_meta(path, 32, False, False), joined.size


if __name__ == '__main__':
    os.makedirs(OUT, exist_ok=True)
    folder_meta = OUT + '.meta'
    if not os.path.exists(folder_meta):
        open(folder_meta, 'w').write(f'fileFormatVersion: 2\nguid: {uid("river-folder")}\nfolderAsset: yes\n'
                                     'DefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
    print('water', water_frames())
    print('bank', bank())
    for n, b in BRIDGE_CROPS.items():
        print('bridge', n, *bridge(n, b))
