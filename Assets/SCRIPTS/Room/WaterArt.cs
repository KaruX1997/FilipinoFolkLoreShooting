using System.Collections.Generic;
using UnityEngine;

// Paints free-shaped ground for hand-made rooms (Room/RoomBlueprints): ponds, winding brooks, lakes with
// islands and dirt clearings, as pixel art made at runtime (16 px per unit, like the pack's tiles).
//
//   WaterArt canvas = new WaterArt(roomRect);
//   canvas.Ellipse(center, size); canvas.River(points, width); canvas.Hole(center, size);
//   canvas.Carve(bridgeRect);          // still drawn as water, but walked on at full speed
//   canvas.PaintWater(objects, tint);  // makes the sprite + tells RoomArea where the water is
public class WaterArt
{
    public const int PixelsPerUnit = 16;

    private readonly Rect area;            // world rect the canvas covers
    private readonly int width, height;
    private readonly bool[] shape;         // what is drawn
    private readonly bool[] walk;          // what slows you down (shape minus bridges / stepping stones)

    public WaterArt(Rect worldArea)
    {
        area = worldArea;
        width = Mathf.Max(1, Mathf.CeilToInt(area.width * PixelsPerUnit));
        height = Mathf.Max(1, Mathf.CeilToInt(area.height * PixelsPerUnit));
        shape = new bool[width * height];
        walk = new bool[width * height];
    }

    public bool IsEmpty { get { foreach (bool b in shape) if (b) return false; return true; } }

    // A wobbly oval (ponds, lakes, the boss clearing).
    public void Ellipse(Vector2 center, Vector2 size, float wobble = 0.07f)
    {
        float rx = size.x / 2f, ry = size.y / 2f;
        float phase1 = Random.value * 6.28f, phase2 = Random.value * 6.28f;
        ForEachPixel((x, y, p) =>
        {
            Vector2 d = p - center;
            float angle = Mathf.Atan2(d.y / ry, d.x / rx);
            float edge = 1f + wobble * Mathf.Sin(angle * 3f + phase1) + wobble * 0.6f * Mathf.Sin(angle * 7f + phase2);
            if ((d.x * d.x) / (rx * rx) + (d.y * d.y) / (ry * ry) < edge * edge) Set(x, y, true);
        });
    }

    // A brook along a line of points (world positions), 'width' wide, with gently wavy banks.
    public void River(IList<Vector2> points, float riverWidth)
    {
        float phase = Random.value * 6.28f;
        ForEachPixel((x, y, p) =>
        {
            float best = float.MaxValue;
            for (int i = 0; i < points.Count - 1; i++) best = Mathf.Min(best, DistanceToSegment(p, points[i], points[i + 1]));
            float half = riverWidth / 2f * (1f + 0.08f * Mathf.Sin(p.y * 1.7f + phase));
            if (best < half) Set(x, y, true);
        });
    }

    // Cuts dry land out again (the island in a lake).
    public void Hole(Vector2 center, Vector2 size)
    {
        float rx = size.x / 2f, ry = size.y / 2f;
        ForEachPixel((x, y, p) =>
        {
            Vector2 d = p - center;
            if ((d.x * d.x) / (rx * rx) + (d.y * d.y) / (ry * ry) < 1f) Set(x, y, false);
        });
    }

    // Bridges and stepping stones: still water underneath, but not slow to cross.
    public void Carve(Rect worldRect)
    {
        ForEachPixel((x, y, p) => { if (worldRect.Contains(p)) walk[y * width + x] = false; });
    }

    public bool Has(Vector2 world)
    {
        int x = Mathf.FloorToInt((world.x - area.xMin) * PixelsPerUnit);
        int y = Mathf.FloorToInt((world.y - area.yMin) * PixelsPerUnit);
        return x >= 0 && y >= 0 && x < width && y < height && shape[y * width + x];
    }

    // ---------------------------------------------------------------- painting

    public GameObject PaintWater(List<GameObject> objects, Color tint, bool spring = false, bool poison = false, int order = -3, bool ichor = false)
    {
        if (IsEmpty) return null;
        Color outline = new Color(0.13f, 0.27f, 0.4f, 1f);
        Color rim = new Color(0.42f, 0.72f, 0.88f, 1f);
        Color deep = new Color(0.14f, 0.37f, 0.56f, 1f);
        Color shallow = new Color(0.2f, 0.47f, 0.66f, 1f);
        Color ripple = new Color(0.55f, 0.8f, 0.94f, 1f);
        Color bank = new Color(0.52f, 0.43f, 0.28f, 1f);
        if (spring)
        {
            // Glowing spirit spring: bright cyan with a pale rim.
            outline = new Color(0.1f, 0.55f, 0.7f, 1f);
            rim = new Color(0.6f, 0.97f, 1f, 1f);
            deep = new Color(0.12f, 0.78f, 0.92f, 1f);
            shallow = new Color(0.3f, 0.9f, 1f, 1f);
            ripple = new Color(0.85f, 1f, 1f, 1f);
            bank = new Color(0.18f, 0.35f, 0.38f, 1f);
        }
        if (poison)
        {
            // Bubbling green poison.
            outline = new Color(0.2f, 0.4f, 0.08f, 1f);
            rim = new Color(0.62f, 0.95f, 0.3f, 1f);
            deep = new Color(0.3f, 0.7f, 0.12f, 1f);
            shallow = new Color(0.42f, 0.82f, 0.2f, 1f);
            ripple = new Color(0.78f, 1f, 0.5f, 1f);
            bank = new Color(0.28f, 0.22f, 0.12f, 1f);
        }

        if (ichor)
        {
            // Crimson ichor (Stage 12 Curse Land).
            outline = new Color(0.35f, 0.05f, 0.15f, 1f);
            rim = new Color(0.95f, 0.35f, 0.55f, 1f);
            deep = new Color(0.55f, 0.06f, 0.25f, 1f);
            shallow = new Color(0.68f, 0.1f, 0.32f, 1f);
            ripple = new Color(0.98f, 0.35f, 0.6f, 1f);
            bank = new Color(0.4f, 0.16f, 0.22f, 1f);
        }

        Color32[] pixels = new Color32[width * height];
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            int i = y * width + x;
            if (!shape[i])
            {
                // A thin muddy bank right outside the water.
                if (EdgeDistance(x, y, false, 1) == 1) pixels[i] = (Color32)(bank * tint);
                continue;
            }
            int edge = EdgeDistance(x, y, true, 4);
            Color c;
            if (edge == 1) c = outline;
            else if (edge <= 3) c = rim;
            else
            {
                float noise = Mathf.PerlinNoise(x * 0.07f, y * 0.11f);
                c = Color.Lerp(deep, shallow, noise);
            }
            pixels[i] = (Color32)(c * tint);
        }

        // Little white ripple dashes on the open water.
        int ripples = width * height / 260;
        for (int r = 0; r < ripples; r++)
        {
            int x = Random.Range(0, width), y = Random.Range(0, height), length = Random.Range(3, 7);
            for (int k = 0; k < length; k++)
            {
                int px = x + k;
                if (px >= width || EdgeDistance(px, y, true, 5) < 5) break;
                pixels[y * width + px] = (Color32)(ripple * tint);
            }
        }

        GameObject water = MakeSprite("Water", pixels, order, objects);
        RoomArea.AddWater(this);
        return water;
    }

    // Lava (Stage 5): bright orange-yellow molten rock with a dark crust edge and hot streaks. Glows (LavaPool).
    public GameObject PaintLava(List<GameObject> objects, int order = -3)
    {
        if (IsEmpty) return null;
        Color crust = new Color(0.22f, 0.08f, 0.05f, 1f);
        Color rim = new Color(0.95f, 0.25f, 0.06f, 1f);
        Color deep = new Color(1f, 0.45f, 0.08f, 1f);
        Color hot = new Color(1f, 0.72f, 0.2f, 1f);
        Color streak = new Color(1f, 0.92f, 0.55f, 1f);
        Color32[] pixels = new Color32[width * height];
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            int i = y * width + x;
            if (!shape[i])
            {
                if (EdgeDistance(x, y, false, 1) == 1) pixels[i] = (Color32)new Color(0.12f, 0.05f, 0.04f, 1f);
                continue;
            }
            int edge = EdgeDistance(x, y, true, 4);
            Color c;
            if (edge == 1) c = crust;
            else if (edge <= 2) c = rim;
            else
            {
                float noise = Mathf.PerlinNoise(x * 0.08f + 11f, y * 0.12f);
                c = Color.Lerp(deep, hot, noise);
            }
            pixels[i] = (Color32)c;
        }
        int streaks = width * height / 220;
        for (int r = 0; r < streaks; r++)
        {
            int x = Random.Range(0, width), y = Random.Range(0, height), length = Random.Range(3, 8);
            for (int k = 0; k < length; k++)
            {
                int px = x + k;
                if (px >= width || EdgeDistance(px, y, true, 5) < 5) break;
                pixels[y * width + px] = (Color32)streak;
            }
        }
        GameObject lava = MakeSprite("Lava", pixels, order, objects);
        RoomArea.AddWater(this);
        return lava;
    }

    // Bottomless pit (Stage 8): black void with a few far-away specks and a broken stone rim.
    public GameObject PaintPit(List<GameObject> objects, int order = -3, bool ice = false)
    {
        if (IsEmpty) return null;
        Color32[] pixels = new Color32[width * height];
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            int i = y * width + x;
            if (!shape[i])
            {
                if (EdgeDistance(x, y, false, 1) == 1) pixels[i] = (Color32)new Color(0.2f, 0.19f, 0.18f, 1f);
                continue;
            }
            int edge = EdgeDistance(x, y, true, 4);
            Color c = edge == 1 ? (ice ? new Color(0.25f, 0.42f, 0.75f, 1f) : new Color(0.28f, 0.26f, 0.25f, 1f))
                    : edge == 2 ? (ice ? new Color(0.08f, 0.12f, 0.3f, 1f) : new Color(0.1f, 0.09f, 0.1f, 1f))
                    : (ice ? new Color(0.02f, 0.03f, 0.1f, 1f) : new Color(0.02f, 0.02f, 0.04f, 1f));
            if (edge > 3 && Random.value < 0.004f) c = new Color(0.55f, 0.6f, 0.75f, 1f);   // specks far below
            pixels[i] = (Color32)c;
        }
        GameObject pit = MakeSprite("Pit", pixels, order, objects);
        RoomArea.AddWater(this);
        return pit;
    }

    public GameObject PaintDirt(List<GameObject> objects, Color tint, int order = -4)
    {
        if (IsEmpty) return null;
        Color dark = new Color(0.47f, 0.34f, 0.22f, 1f);
        Color light = new Color(0.6f, 0.46f, 0.3f, 1f);
        Color32[] pixels = new Color32[width * height];
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            int i = y * width + x;
            if (!shape[i]) continue;
            int edge = EdgeDistance(x, y, true, 4);
            // Ragged, dithered edge so the dirt fades into the grass.
            if (edge <= 3 && Random.value < 0.55f - edge * 0.12f) continue;
            float checker = ((x / 4 + y / 4) % 2 == 0) ? 0.1f : 0f;
            float noise = Mathf.PerlinNoise(x * 0.12f + 30f, y * 0.12f) * 0.8f + checker + Random.value * 0.12f;
            Color c = Color.Lerp(dark, light, noise);
            c.a = 1f;
            pixels[i] = (Color32)(c * tint);
        }
        return MakeSprite("Dirt", pixels, order, objects);
    }

    // ---------------------------------------------------------------- RoomArea

    // Is this world point slow water (not on a bridge / stone)?
    public bool Slows(Vector2 world)
    {
        int x = Mathf.FloorToInt((world.x - area.xMin) * PixelsPerUnit);
        int y = Mathf.FloorToInt((world.y - area.yMin) * PixelsPerUnit);
        return x >= 0 && y >= 0 && x < width && y < height && walk[y * width + x];
    }

    // ---------------------------------------------------------------- helpers

    private void Set(int x, int y, bool value)
    {
        shape[y * width + x] = value;
        walk[y * width + x] = value;
    }

    private void ForEachPixel(System.Action<int, int, Vector2> action)
    {
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
            action(x, y, new Vector2(area.xMin + (x + 0.5f) / PixelsPerUnit, area.yMin + (y + 0.5f) / PixelsPerUnit));
    }

    // How many pixels to the nearest pixel of the other kind (1 = touching it), up to 'max'.
    private int EdgeDistance(int x, int y, bool inside, int max)
    {
        for (int d = 1; d <= max; d++)
        {
            for (int k = -d; k <= d; k++)
            {
                if (Differs(x + k, y - d, inside) || Differs(x + k, y + d, inside) ||
                    Differs(x - d, y + k, inside) || Differs(x + d, y + k, inside)) return d;
            }
        }
        return max + 1;
    }

    private bool Differs(int x, int y, bool inside)
    {
        bool value = x >= 0 && y >= 0 && x < width && y < height ? shape[y * width + x] : inside;
        return value != inside;
    }

    private GameObject MakeSprite(string name, Color32[] pixels, int order, List<GameObject> objects)
    {
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.SetPixels32(pixels);
        texture.Apply();
        GameObject go = new GameObject(name);
        go.transform.position = new Vector3(area.xMin, area.yMin, 0f);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Sprite.Create(texture, new Rect(0, 0, width, height), Vector2.zero, PixelsPerUnit);
        sr.sortingOrder = order;
        objects?.Add(go);
        return go;
    }

    private static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float t = ab.sqrMagnitude > 0f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
        return Vector2.Distance(p, a + ab * t);
    }
}
