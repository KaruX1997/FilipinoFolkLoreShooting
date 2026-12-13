using System.Collections.Generic;
using UnityEngine;

// Camp-style colour finish for fight, Elite and Boss rooms (user 2026-12-14: "make map look gradient like
// camp"). Nothing is rebuilt - a few soft, code-drawn gradient layers go over the finished room:
//   - a glow in the stage's theme colour falling from the back wall (like light through the gate)
//   - a soft dark vignette along the side and front walls, so the middle of the room reads brighter
//   - a faint pool of light in the middle of the floor
// Elite rooms lean orange, Boss rooms blood-red. The glow and light pool lie ON the floor (order -4); only the
// thin dark edge vignettes sit on top (order 30). (Fix 2026-12-14: everything at order 30 looked like fog.)
public static class RoomGrade
{
    public const bool Blotches = false;
    public static void Apply(Rect inside, int stage, RoomType type, Material unlit, List<GameObject> roomObjects)
    {
        Color theme = StageTheme.Glow(stage);
        if (type == RoomType.Elite) theme = Color.Lerp(theme, new Color(1f, 0.55f, 0.15f, 1f), 0.45f);
        if (type == RoomType.Boss) theme = Color.Lerp(theme, new Color(0.9f, 0.1f, 0.12f, 1f), 0.55f);
        Color shade = new Color(0.03f, 0.02f, 0.05f, 1f);

        // Light falling from the back wall: top 55% of the room.
        float h = inside.height * 0.55f;
        Layer("Grade_Top", UIKit.Gradient(UIKit.Alpha(theme, 0.2f), UIKit.Alpha(theme, 0f), false, 1f),
              new Vector2(inside.center.x, inside.yMax - h / 2f), new Vector2(inside.width, h), -4, unlit, roomObjects);

        // Side vignettes (2.6u) and a front one (2u).
        float side = Mathf.Min(2.6f, inside.width * 0.12f);
        Layer("Grade_Left", UIKit.Gradient(UIKit.Alpha(shade, 0.26f), UIKit.Alpha(shade, 0f), true, 1f),
              new Vector2(inside.xMin + side / 2f, inside.center.y), new Vector2(side, inside.height), 30, unlit, roomObjects);
        Layer("Grade_Right", UIKit.Gradient(UIKit.Alpha(shade, 0f), UIKit.Alpha(shade, 0.26f), true, 1f),
              new Vector2(inside.xMax - side / 2f, inside.center.y), new Vector2(side, inside.height), 30, unlit, roomObjects);
        float front = Mathf.Min(2f, inside.height * 0.15f);
        Layer("Grade_Front", UIKit.Gradient(UIKit.Alpha(shade, 0f), UIKit.Alpha(shade, 0.22f), false, 1f),
              new Vector2(inside.center.x, inside.yMin + front / 2f), new Vector2(inside.width, front), 30, unlit, roomObjects);

        // A faint pool of light in the middle of the floor.
        if (HeroAura.GlowSprite != null)
        {
            GameObject pool = new GameObject("Grade_Pool");
            SpriteRenderer sr = pool.AddComponent<SpriteRenderer>();
            sr.sprite = HeroAura.GlowSprite;
            sr.color = UIKit.Alpha(Color.Lerp(theme, Color.white, 0.5f), type == RoomType.Boss ? 0.16f : 0.11f);
            sr.sortingOrder = -4;   // on the floor, never over monsters (no milky haze)
            if (unlit != null) sr.sharedMaterial = unlit;
            pool.transform.position = new Vector3(inside.center.x, inside.center.y, 0f);
            pool.transform.localScale = new Vector3(inside.width * 0.7f, inside.height * 0.75f, 1f);
            roomObjects.Add(pool);
        }
    }

    // Floor detail (polish pass 2026-12-14): breaks up the repeated floor tile so rooms look painted, like
    // the stage maps on the loading card. Big soft blotches of shade and light (lit, so they follow the
    // stage light) + small pebbles / tufts in the theme's stone colour. All on dry floor, under water (-3)
    // and under everything that stands.
    public static void FloorDetail(Rect inside, int stage, List<GameObject> roomObjects)
    {
        if (HeroAura.GlowSprite == null) return;
        Color stone = StageTheme.Stone(stage);
        StageTheme.Kind kind = StageTheme.Of(stage);
        Color tuft = kind == StageTheme.Kind.Forest ? new Color(0.25f, 0.42f, 0.18f, 1f)
                   : kind == StageTheme.Kind.Ice ? new Color(0.85f, 0.92f, 1f, 1f)
                   : kind == StageTheme.Kind.Volcano ? new Color(0.35f, 0.16f, 0.1f, 1f)
                   : Color.Lerp(stone, Color.black, 0.35f);
        float area = inside.width * inside.height;

        // Blotches: OFF (soft = blurry; user wants clean). Set Blotches > 0 to bring them back.
        int blotches = Blotches ? Mathf.Clamp(Mathf.RoundToInt(area / 25f), 8, 30) : 0;
        for (int i = 0; i < blotches; i++)
        {
            Vector2 at = new Vector2(Random.Range(inside.xMin + 1f, inside.xMax - 1f), Random.Range(inside.yMin + 1f, inside.yMax - 1f));
            if (Wet(at)) continue;
            bool dark = true;   // light blotches read as fog patches - shade only
            GameObject go = new GameObject("Floor_Blotch");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = HeroAura.GlowSprite;
            sr.color = dark ? new Color(0f, 0f, 0f, Random.Range(0.1f, 0.18f)) : UIKit.Alpha(Color.Lerp(stone, Color.white, 0.5f), Random.Range(0.06f, 0.11f));
            sr.sortingOrder = -4;
            go.transform.position = at;
            float w = Random.Range(2.5f, 5.5f);
            go.transform.localScale = new Vector3(w, w * Random.Range(0.45f, 0.75f), 1f);
            go.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(-20f, 20f));
            roomObjects.Add(go);
        }

        // Pebbles and tufts: about one per 3 square units.
        int bits = Mathf.Clamp(Mathf.RoundToInt(area / 3f), 30, 160);
        for (int i = 0; i < bits; i++)
        {
            Vector2 at = new Vector2(Random.Range(inside.xMin + 0.5f, inside.xMax - 0.5f), Random.Range(inside.yMin + 0.5f, inside.yMax - 0.5f));
            if (Wet(at)) continue;
            bool isTuft = Random.value < 0.5f;
            GameObject go = new GameObject(isTuft ? "Floor_Tuft" : "Floor_Pebble");
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = isTuft ? Tuft : Pebble;
            Color c = isTuft ? tuft : Color.Lerp(stone, Random.value < 0.5f ? Color.black : Color.white, Random.Range(0.1f, 0.35f));
            c.a = Random.Range(0.55f, 0.85f);
            sr.color = c;
            sr.sortingOrder = -4;
            sr.flipX = Random.value < 0.5f;
            go.transform.position = at;
            float k = Random.Range(0.7f, 1.3f);
            go.transform.localScale = new Vector3(k, k, 1f);
            roomObjects.Add(go);
        }
    }

    private static bool Wet(Vector2 at)
    {
        try { return RoomArea.InWater(at) || RoomArea.DeadlyAt(at) != RoomArea.Floor.Safe || RoomArea.Blocked(at, 0.3f); }
        catch { return false; }
    }

    // Tiny pixel sprites drawn once (point filter, 32 px per unit).
    private static Sprite pebble, tuft;
    private static Sprite Pebble => pebble != null ? pebble : (pebble = Pixels(new[]
    {
        "..##..",
        ".####.",
        "######",
        ".####.",
    }));
    private static Sprite Tuft => tuft != null ? tuft : (tuft = Pixels(new[]
    {
        "#..#..#",
        "#.##.#.",
        ".####.#",
        "..###..",
    }));

    private static Sprite Pixels(string[] rows)
    {
        int h = rows.Length, w = rows[0].Length;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                tex.SetPixel(x, h - 1 - y, rows[y][x] == '#' ? Color.white : Color.clear);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0f), 32f);
    }

    private static void Layer(string name, Sprite sprite, Vector2 centre, Vector2 size, int order, Material unlit, List<GameObject> roomObjects)
    {
        GameObject go = new GameObject(name);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.drawMode = SpriteDrawMode.Sliced;
        sr.size = size;
        sr.sortingOrder = order;
        if (unlit != null) sr.sharedMaterial = unlit;
        go.transform.position = new Vector3(centre.x, centre.y, 0f);
        roomObjects.Add(go);
    }
}
