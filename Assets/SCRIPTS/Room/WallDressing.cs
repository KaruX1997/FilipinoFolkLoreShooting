using System.Collections.Generic;
using UnityEngine;

// The look of a room's walls (2026-12-13 redesign). The wall colliders stay as they are (1u thick boxes);
// their flat tiles are hidden and replaced by code-drawn walls in the stage's style:
//   back (top) wall = a SEMI-HIGH face (FaceHeight) rising above the room: textured blocks with a dark-to-light
//   gradient, a coloured cap, a trim line and flickering sconces, plus a soft shadow on the floor below it;
//   side + front walls = the wall tops (cap strips) with an edge highlight and a little inner shadow.
// Styles per theme (StageTheme.Of): Forest = log palisade with moss, Crypt = grey bricks, Volcano = basalt with
// lava cracks, Ice = ice blocks with snow, Arcane = violet bricks with a gold trim. Everything stays BEHIND
// the hero and monsters (sorting orders below 0), so the walls never hide anyone.
public static class WallDressing
{
    public const float FaceHeight = 2.3f;   // semi-high: the wall is 1u of collider + 1.3u of face above it

    private static readonly Dictionary<StageTheme.Kind, Sprite> textures = new Dictionary<StageTheme.Kind, Sprite>();
    private static Sprite solid, radial;
    private static Sprite face;   // optional pack panel for the back wall face (sprite camps)

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() { textures.Clear(); solid = null; radial = null; FaceTint = Color.white; }

    // Tint for the camp's back-wall panel (set by RoomManager.BuildSpriteCamp, white for every other room).
    public static Color FaceTint = Color.white;

    // hole = the portal room above a top-wall exit (Room/PortalLanding): the back wall stays low (1u) under it.
    public static void Dress(List<Transform> pieces, Vector3 roomCenter, Vector2 roomSize, int stage, Material glow, List<GameObject> objects, Rect? hole = null,
                             Sprite faceSprite = null, StageTheme.Kind? style = null)
    {
        if (pieces == null || pieces.Count == 0) return;
        StageTheme.Kind kind = style ?? StageTheme.Of(stage);
        face = faceSprite;
        Color themeGlow = StageTheme.Glow(stage);
        bool second = stage % 2 == 0;   // the 2nd stage of each theme pair is a bit darker

        foreach (Transform piece in pieces)
        {
            if (piece == null || !piece.gameObject.activeInHierarchy) continue;
            SpriteRenderer old = piece.GetComponent<SpriteRenderer>();
            if (old == null || !old.enabled) continue;   // camps / shrine hide their walls: leave them
            Vector2 size = old.drawMode != SpriteDrawMode.Simple ? old.size : (Vector2)piece.localScale;
            if (size.x <= 0.01f || size.y <= 0.01f) continue;
            foreach (SpriteRenderer sr in piece.GetComponentsInChildren<SpriteRenderer>()) sr.enabled = false;

            Vector3 c = piece.position;
            bool horizontal = size.x >= size.y;
            if (horizontal && c.y > roomCenter.y)
            {
                float inner = c.y - size.y / 2f, x0 = c.x - size.x / 2f, x1 = c.x + size.x / 2f;
                bool under = hole.HasValue && hole.Value.yMin > inner - 0.01f && hole.Value.yMin < inner + FaceHeight
                             && hole.Value.xMin < x1 && hole.Value.xMax > x0;
                if (!under) { BackWall(x0, x1, inner, FaceHeight, kind, themeGlow, second, glow, objects); continue; }
                float h0 = Mathf.Max(x0, hole.Value.xMin), h1 = Mathf.Min(x1, hole.Value.xMax);
                if (h0 > x0) BackWall(x0, h0, inner, FaceHeight, kind, themeGlow, second, glow, objects);
                BackWall(h0, h1, inner, hole.Value.yMin - inner, kind, themeGlow, second, glow, objects);
                if (x1 > h1) BackWall(h1, x1, inner, FaceHeight, kind, themeGlow, second, glow, objects);
            }
            else if (horizontal) FrontWall(c, size, kind, second, objects);
            else SideWall(c, size, kind, second, roomCenter, objects);
        }

        // A soft light in the stage's colour over the middle of the room (gentle gradient look).
        GameObject light = Quad("RoomGlow", Radial, roomCenter, new Vector2(roomSize.x * 1.1f, roomSize.y * 1.1f),
                                new Color(themeGlow.r, themeGlow.g, themeGlow.b, 0.07f), -1, objects);
        if (glow != null) light.GetComponent<SpriteRenderer>().sharedMaterial = glow;
    }

    // ------------------------------------------------------------------ pieces

    private static void BackWall(float x0, float x1, float inner, float height, StageTheme.Kind kind, Color themeGlow, bool second, Material glow, List<GameObject> objects)
    {
        if (x1 - x0 < 0.05f || height < 0.05f) return;
        Vector2 size = new Vector2(x1 - x0, height);
        Vector3 c = new Vector3((x0 + x1) / 2f, inner, 0f);
        float FaceHeight = height;
        float top = inner + FaceHeight;
        Vector3 mid = new Vector3(c.x, (inner + top) / 2f, 0f);
        Color shade = second ? new Color(0.82f, 0.82f, 0.86f, 1f) : Color.white;

        Tiled("WallFace", face != null ? face : Texture(kind), mid, new Vector2(size.x, FaceHeight), face != null ? shade * FaceTint : shade, -4, objects);
        // Dark at the foot, lighter at the top = the face looks tall.
        Quad("WallShade", Gradient(new Color(1f, 1f, 1f, 0.16f), new Color(0f, 0f, 0f, 0.55f)), mid, new Vector2(size.x, FaceHeight), Color.white, -3, objects);
        // Cap along the top + a trim line just under it.
        Quad("WallCap", Solid, new Vector3(c.x, top - 0.15f, 0f), new Vector2(size.x, 0.3f), CapColor(kind, second), -2, objects);
        Quad("WallCapShine", Solid, new Vector3(c.x, top - 0.03f, 0f), new Vector2(size.x, 0.06f), new Color(1f, 1f, 1f, 0.35f), -2, objects);
        GameObject trim = Quad("WallTrim", Solid, new Vector3(c.x, top - 0.36f, 0f), new Vector2(size.x, 0.07f), TrimColor(kind, themeGlow), -2, objects);
        if (glow != null && kind != StageTheme.Kind.Forest) trim.GetComponent<SpriteRenderer>().sharedMaterial = glow;
        // Base line where wall meets floor + the wall's shadow on the floor.
        Quad("WallFoot", Solid, new Vector3(c.x, inner + 0.04f, 0f), new Vector2(size.x, 0.08f), new Color(0f, 0f, 0f, 0.6f), -2, objects);
        Quad("WallShadow", Gradient(new Color(0f, 0f, 0f, 0.45f), new Color(0f, 0f, 0f, 0f)), new Vector3(c.x, inner - 0.5f, 0f), new Vector2(size.x, 1f), Color.white, -1, objects);

        // Sconces every ~6u: a bracket + a flickering flame in the stage's glow colour.
        int count = FaceHeight >= 2f ? Mathf.FloorToInt(size.x / 6f) : 0;
        for (int i = 0; i < count; i++)
        {
            float x = c.x - size.x / 2f + (i + 0.5f) * size.x / count;
            Vector3 at = new Vector3(x, inner + 1.3f, 0f);
            Quad("SconceBracket", Solid, at + new Vector3(0f, -0.12f, 0f), new Vector2(0.22f, 0.3f), new Color(0.15f, 0.11f, 0.09f, 1f), -2, objects);
            GameObject halo = Quad("SconceGlow", Radial, at + new Vector3(0f, 0.12f, 0f), new Vector2(1.6f, 1.6f), new Color(themeGlow.r, themeGlow.g, themeGlow.b, 0.45f), -1, objects);
            GameObject flame = Quad("SconceFlame", Radial, at + new Vector3(0f, 0.12f, 0f), new Vector2(0.32f, 0.42f), Color.Lerp(themeGlow, Color.white, 0.45f), -1, objects);
            if (glow != null)
            {
                halo.GetComponent<SpriteRenderer>().sharedMaterial = glow;
                flame.GetComponent<SpriteRenderer>().sharedMaterial = glow;
            }
            halo.AddComponent<Flicker>();
            flame.AddComponent<Flicker>().amount = 0.18f;
        }
    }

    private static void FrontWall(Vector3 c, Vector2 size, StageTheme.Kind kind, bool second, List<GameObject> objects)
    {
        Color shade = second ? new Color(0.62f, 0.62f, 0.66f, 1f) : new Color(0.75f, 0.75f, 0.78f, 1f);
        Tiled("WallTop", Texture(kind), c, size, shade, -4, objects);
        float inner = c.y + size.y / 2f;
        Quad("WallCap", Solid, new Vector3(c.x, inner - 0.09f, 0f), new Vector2(size.x, 0.18f), CapColor(kind, second), -2, objects);
        Quad("WallCapShine", Solid, new Vector3(c.x, inner - 0.02f, 0f), new Vector2(size.x, 0.04f), new Color(1f, 1f, 1f, 0.35f), -2, objects);
    }

    private static void SideWall(Vector3 c, Vector2 size, StageTheme.Kind kind, bool second, Vector3 roomCenter, List<GameObject> objects)
    {
        Color shade = second ? new Color(0.66f, 0.66f, 0.7f, 1f) : new Color(0.8f, 0.8f, 0.82f, 1f);
        Tiled("WallSide", Texture(kind), c, size, shade, -4, objects);
        float dir = c.x < roomCenter.x ? 1f : -1f;   // towards the room
        float innerX = c.x + dir * size.x / 2f;
        Quad("WallEdge", Solid, new Vector3(innerX - dir * 0.08f, c.y, 0f), new Vector2(0.16f, size.y), CapColor(kind, second), -2, objects);
        Quad("WallShade", GradientH(new Color(0f, 0f, 0f, dir > 0f ? 0f : 0.35f), new Color(0f, 0f, 0f, dir > 0f ? 0.35f : 0f)),
             c, size, Color.white, -3, objects);
        Quad("WallShadow", GradientH(new Color(0f, 0f, 0f, dir > 0f ? 0.3f : 0f), new Color(0f, 0f, 0f, dir > 0f ? 0f : 0.3f)),
             new Vector3(innerX + dir * 0.3f, c.y, 0f), new Vector2(0.6f, size.y), Color.white, -1, objects);
    }

    private static Color CapColor(StageTheme.Kind kind, bool second)
    {
        Color c;
        switch (kind)
        {
            case StageTheme.Kind.Forest: c = new Color(0.36f, 0.62f, 0.28f, 1f); break;    // moss
            case StageTheme.Kind.Crypt: c = new Color(0.66f, 0.68f, 0.66f, 1f); break;
            case StageTheme.Kind.Volcano: c = new Color(0.3f, 0.22f, 0.2f, 1f); break;
            case StageTheme.Kind.Ice: c = new Color(0.94f, 0.97f, 1f, 1f); break;          // snow
            default: c = new Color(0.5f, 0.38f, 0.6f, 1f); break;
        }
        return second ? Color.Lerp(c, Color.black, 0.15f) : c;
    }

    private static Color TrimColor(StageTheme.Kind kind, Color themeGlow)
    {
        switch (kind)
        {
            case StageTheme.Kind.Forest: return new Color(0.25f, 0.42f, 0.2f, 1f);
            case StageTheme.Kind.Arcane: return new Color(0.95f, 0.78f, 0.36f, 1f);   // gold
            default: return new Color(themeGlow.r, themeGlow.g, themeGlow.b, 0.8f);
        }
    }

    // ------------------------------------------------------------------ objects

    private static GameObject Quad(string name, Sprite sprite, Vector3 center, Vector2 size, Color color, int order, List<GameObject> objects)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = center;
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = order;
        Vector2 s = sprite.bounds.size;
        obj.transform.localScale = new Vector3(size.x / s.x, size.y / s.y, 1f);
        objects?.Add(obj);
        return obj;
    }

    private static GameObject Tiled(string name, Sprite sprite, Vector3 center, Vector2 size, Color color, int order, List<GameObject> objects)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = center;
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.tileMode = SpriteTileMode.Continuous;
        sr.size = size;
        sr.color = color;
        sr.sortingOrder = order;
        // A pack texture may have its pivot at the bottom: move it so the area is centred on 'center'.
        Vector2 pivot = new Vector2(sprite.pivot.x / sprite.rect.width, sprite.pivot.y / sprite.rect.height);
        obj.transform.position = center + new Vector3((pivot.x - 0.5f) * size.x, (pivot.y - 0.5f) * size.y, 0f);
        objects?.Add(obj);
        return obj;
    }

    // ------------------------------------------------------------------ textures (drawn once, cached)

    private static Sprite Solid => solid != null ? solid : solid = Make(4, 4, 4f, (x, y) => Color.white);

    private static Sprite Radial => radial != null ? radial : radial = Make(32, 32, 32f, (x, y) =>
    {
        float dx = (x + 0.5f) / 16f - 1f, dy = (y + 0.5f) / 16f - 1f;
        float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
        return new Color(1f, 1f, 1f, a * a);
    }, true);

    private static readonly Dictionary<string, Sprite> gradients = new Dictionary<string, Sprite>();
    private static Sprite Gradient(Color top, Color bottom) => Grad(top, bottom, false);
    private static Sprite GradientH(Color left, Color right) => Grad(left, right, true);
    private static Sprite Grad(Color a, Color b, bool horizontal)
    {
        string key = ColorUtility.ToHtmlStringRGBA(a) + ColorUtility.ToHtmlStringRGBA(b) + horizontal;
        if (gradients.TryGetValue(key, out Sprite s) && s != null) return s;
        s = Make(16, 16, 16f, (x, y) => horizontal ? Color.Lerp(a, b, x / 15f) : Color.Lerp(b, a, y / 15f), true);
        gradients[key] = s;
        return s;
    }

    private static Sprite Texture(StageTheme.Kind kind)
    {
        if (textures.TryGetValue(kind, out Sprite s) && s != null) return s;
        System.Random rng = new System.Random(17 + (int)kind);
        float[] shadeOf = new float[64];
        for (int i = 0; i < shadeOf.Length; i++) shadeOf[i] = (float)rng.NextDouble();

        switch (kind)
        {
            case StageTheme.Kind.Forest:   // vertical logs
                s = Make(32, 32, 32f, (x, y) =>
                {
                    int log = x / 8, lx = x % 8;
                    if (lx == 0) return new Color(0.16f, 0.1f, 0.06f, 1f);
                    float round = 1f - Mathf.Abs(lx - 4f) / 4.5f;
                    float grain = ((y + log * 5) % 7 == 0) ? 0.85f : 1f;
                    Color wood = Color.Lerp(new Color(0.34f, 0.22f, 0.13f, 1f), new Color(0.56f, 0.38f, 0.22f, 1f), round * 0.8f + shadeOf[log] * 0.2f);
                    return wood * grain + new Color(0, 0, 0, 1f - grain);
                });
                break;
            case StageTheme.Kind.Volcano:  // basalt blocks with glowing cracks
                s = Make(32, 32, 32f, (x, y) =>
                {
                    int row = y / 16, bx = (x + (row % 2) * 8) / 16;
                    bool mortar = y % 16 == 0 || (x + (row % 2) * 8) % 16 == 0;
                    if (mortar) return new Color(1f, 0.42f, 0.1f, 1f);   // lava between the blocks
                    float k = 0.18f + shadeOf[(row * 4 + bx) % 64] * 0.08f;
                    if ((x * 7 + y * 13) % 23 == 0) k += 0.06f;
                    return new Color(k * 1.1f, k * 0.9f, k * 0.85f, 1f);
                });
                break;
            case StageTheme.Kind.Ice:      // big ice blocks, white top-left edges
                s = Make(32, 32, 32f, (x, y) =>
                {
                    int row = y / 12 % 3, by = y % 12, bxRaw = x + (row % 2) * 8, bx = bxRaw % 16;
                    if (by == 0 || bx == 0) return new Color(0.42f, 0.58f, 0.75f, 1f);
                    if (by == 11 || bx == 1) return new Color(0.95f, 0.98f, 1f, 1f);
                    float k = shadeOf[(row * 4 + bxRaw / 16) % 64] * 0.12f;
                    return new Color(0.66f + k, 0.82f + k, 0.95f, 1f);
                });
                break;
            default:                       // bricks (Crypt grey, Arcane violet)
                bool arcane = kind == StageTheme.Kind.Arcane;
                Color baseCol = arcane ? new Color(0.36f, 0.27f, 0.46f, 1f) : new Color(0.44f, 0.45f, 0.46f, 1f);
                Color mortarCol = arcane ? new Color(0.16f, 0.1f, 0.2f, 1f) : new Color(0.2f, 0.2f, 0.22f, 1f);
                s = Make(32, 32, 32f, (x, y) =>
                {
                    int row = y / 8, bxRaw = x + (row % 2) * 8;
                    if (y % 8 == 0 || bxRaw % 16 == 0) return mortarCol;
                    float k = (shadeOf[(row * 3 + bxRaw / 16) % 64] - 0.5f) * 0.16f;
                    if (y % 8 == 7) k += 0.08f;   // lit top edge of each brick
                    return new Color(baseCol.r + k, baseCol.g + k, baseCol.b + k, 1f);
                });
                break;
        }
        textures[kind] = s;
        return s;
    }

    private static Sprite Make(int w, int h, float ppu, System.Func<int, int, Color> paint, bool smooth = false)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
        {
            filterMode = smooth ? FilterMode.Bilinear : FilterMode.Point,
            wrapMode = smooth ? TextureWrapMode.Clamp : TextureWrapMode.Repeat
        };
        Color[] px = new Color[w * h];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) px[y * w + x] = paint(x, y);
        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu, 0, SpriteMeshType.FullRect);
    }

    // Sconce flames breathe a little.
    public class Flicker : MonoBehaviour
    {
        public float amount = 0.1f;
        private Vector3 baseScale;
        private float seed;
        void Start() { baseScale = transform.localScale; seed = Random.value * 10f; }
        void Update()
        {
            float k = 1f + (Mathf.PerlinNoise(seed, Time.time * 3f) - 0.5f) * 2f * amount;
            transform.localScale = new Vector3(baseScale.x * k, baseScale.y * (k + 0.05f), 1f);
        }
    }
}
