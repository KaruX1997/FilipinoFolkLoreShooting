using System.Collections.Generic;
using UnityEngine;

// The way out of a hand-made room whose exit is on the top wall (2026-12-13, user): stone stairs climb
// through a gap in the top wall into a small carpeted room above it (the "portal room"). Its 3 portal
// stones (Room/PortalPad) are where the next rooms' portals open; there are no other portal stones.
// RoomManager opens the gap in the top wall and builds the portal room's own walls (OpenTopWall).
//   topCenter = middle of the top wall's inner edge above the exit.
public static class PortalLanding
{
    public const float HalfWidth = 3.6f;      // portal room: 7.2 wide
    public const float Depth = 3.2f;          // ... and 3.2 deep, starting at the wall's outer edge
    public const float StairsHalfWidth = 1.3f;
    public const float StairsBelow = 0.5f;    // the stairs start this far inside the fight room
    public const float FaceHeight = 0f;

    // The ground in front of the stairs (cleared of props and traps).
    public static Rect Footprint(Vector2 topCenter) =>
        new Rect(topCenter.x - StairsHalfWidth - 0.6f, topCenter.y - 2f, (StairsHalfWidth + 0.6f) * 2f, 2f);

    public static Vector3[] Build(Vector2 topCenter, float wallThickness, int stage, StageArt art, Material glow, List<GameObject> objects)
    {
        float x = topCenter.x, inner = topCenter.y, floor = inner + wallThickness;   // portal room floor starts here
        Color stone = StageTheme.Stone(stage), shine = StageTheme.Glow(stage);

        // Stone stairs in the gap, from just inside the fight room up to the portal room.
        if (art != null && art.stairs != null)
        {
            GameObject stairs = StageTheme.Place("PortalStairs", art.stairs, new Vector3(x, inner - StairsBelow, 0f), StairsHalfWidth * 2f, stone, -1, objects);
            float height = StairsBelow + wallThickness + 0.3f;
            SpriteRenderer sr = stairs.GetComponent<SpriteRenderer>();
            if (sr.sprite.bounds.size.y > 0f)
                stairs.transform.localScale = new Vector3(stairs.transform.localScale.x, height / sr.sprite.bounds.size.y, 1f);
        }

        // The portal room's floor: stone with a gold-trimmed red carpet.
        GameObject slab = new GameObject("PortalRoomFloor");
        slab.transform.position = new Vector3(x, floor - 0.05f, 0f);
        SpriteRenderer floorRenderer = slab.AddComponent<SpriteRenderer>();
        floorRenderer.sprite = SlabSprite();
        floorRenderer.color = stone;
        floorRenderer.sortingOrder = -2;
        objects.Add(slab);

        // An arch on its back wall, crystals in its back corners.
        if (art != null && art.arch != null) StageTheme.Place("PortalRoomArch", art.arch, new Vector3(x, floor + Depth - 0.2f, 0f), 2.2f, stone * 0.9f, 1, objects);
        if (art != null && art.crystal != null)
            foreach (float side in new[] { -1f, 1f })
                StageTheme.Place("PortalRoomCrystal", art.crystal, new Vector3(x + side * (HalfWidth - 0.45f), floor + Depth - 0.5f, 0f), 0.75f, shine, 0, objects, glow);

        // Water / pits / lava at the foot of the stairs don't count.
        Rect footprint = Footprint(topCenter);
        for (float fx = footprint.xMin; fx <= footprint.xMax; fx += 0.45f)
            for (float fy = footprint.yMin; fy <= footprint.yMax; fy += 0.45f)
                RoomArea.AddFrozen(new Vector2(fx, fy), 0.6f);

        float row = floor + Depth * 0.5f;
        return new[]
        {
            new Vector3(x - 2.4f, row - 0.1f, 0f),
            new Vector3(x, row + 0.1f, 0f),
            new Vector3(x + 2.4f, row - 0.1f, 0f)
        };
    }

    // ---- the picture: stone blocks with a red carpet with gold trim under the 3 stones, and a strip
    //      from the stairs to it. Grey stone: tinted per stage.
    private static Sprite slab;
    private const int PPU = 32;

    private static Sprite SlabSprite()
    {
        if (slab != null) return slab;
        int w = Mathf.RoundToInt(HalfWidth * 2f * PPU), h = Mathf.RoundToInt((Depth + FaceHeight) * PPU);
        int face = Mathf.RoundToInt(FaceHeight * PPU);
        Color32[] px = new Color32[w * h];
        System.Random rng = new System.Random(12);
        float[,] tone = new float[64, 64];
        for (int i = 0; i < 64; i++) for (int j = 0; j < 64; j++) tone[i, j] = (float)rng.NextDouble();

        int carpetHalf = Mathf.RoundToInt(StairsHalfWidth * 0.75f * PPU);
        int runnerY0 = Mathf.RoundToInt(0.9f * PPU), runnerY1 = Mathf.RoundToInt((Depth - 0.6f) * PPU);
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            Color c;
            if (y < face)
            {
                // Front face: big dark blocks, darker toward the floor.
                int bx = (x + ((y / 8) % 2) * 12) / 24;
                bool mortar = x % 24 == ((y / 8) % 2) * 12 % 24 || y % 8 == 0;
                float v = 0.42f + 0.12f * (y / (float)face) + 0.06f * tone[bx % 64, (y / 8) % 64];
                c = mortar ? new Color(0.22f, 0.22f, 0.24f) : new Color(v, v, v * 1.04f);
            }
            else
            {
                int ly = y - face;
                int row = ly / 16;
                int bx = (x + (row % 2) * 10) / 20;
                bool mortar = ly % 16 == 0 || (x + (row % 2) * 10) % 20 == 0;
                float v = 0.66f + 0.12f * tone[bx % 64, row % 64] + 0.04f * tone[x % 64, ly % 64];
                c = mortar ? new Color(0.4f, 0.4f, 0.43f) : new Color(v, v, v * 1.03f);
                if (y >= h - 3 || y < 2) c = new Color(0.32f, 0.32f, 0.35f);   // edges

                // Carpet: a runner across the back, and a strip down the middle to the steps.
                bool runner = y >= runnerY0 && y < runnerY1 && x > 10 && x < w - 10;
                bool strip = Mathf.Abs(x - w / 2) < carpetHalf && y >= face && y < runnerY1;
                if (runner || strip)
                {
                    bool trim = runner && (y < runnerY0 + 3 || y >= runnerY1 - 3 || x < 14 || x >= w - 14)
                                || strip && !runner && Mathf.Abs(x - w / 2) >= carpetHalf - 3;
                    float n = 0.05f * tone[x % 64, y % 64];
                    c = trim ? new Color(0.95f, 0.75f, 0.3f) : new Color(0.62f + n, 0.1f, 0.12f);
                    if (!trim && (x + y) % 9 == 0) c = new Color(0.72f, 0.2f, 0.18f);   // woven fleck
                }
            }
            px[y * w + x] = c;
        }
        Texture2D tex = new Texture2D(w, h) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        tex.SetPixels32(px);
        tex.Apply();
        slab = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0f), PPU);
        return slab;
    }
}
