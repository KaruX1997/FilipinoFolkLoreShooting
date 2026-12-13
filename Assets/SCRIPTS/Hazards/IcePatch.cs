using UnityEngine;

// ICE on water (Stage 3 canals): freezes a round patch into a walkway for a few seconds.
// RoomArea treats frozen water as dry ground, so you (and monsters) walk at full speed on it.
public class IcePatch : MonoBehaviour
{
    public const float Seconds = 6f;
    // Lava room (Stage 5): WATER and ICE cool the lava into a dark crust instead of ice. Set by BlueprintBuilder.
    public static bool LavaMode;
    // In lava, EARTH also works: it raises a stone pillar platform (lasts longer).
    public static bool NoFreeze;   // bottomless pits (Stage 8): nothing to freeze
    public static bool Cools(Element element) => !NoFreeze &&
        (element == Element.Ice || (LavaMode && (element == Element.Water || element == Element.Earth)));
    private float left = Seconds;
    private SpriteRenderer sr;
    private Vector2 center;
    private float radius;

    public static void Freeze(Vector2 point, float radius) => Freeze(point, radius, Element.Ice);

    public static void Freeze(Vector2 point, float radius, Element element)
    {
        bool stone = LavaMode && element == Element.Earth;
        if (!RoomArea.InWater(point) && !RoomArea.NearWater(point, radius * 0.7f)) return;
        if (RoomArea.FrozenAt(point)) return;   // already ice here

        GameObject go = new GameObject("IcePatch");
        go.transform.position = point;
        IcePatch ice = go.AddComponent<IcePatch>();
        ice.center = point;
        ice.radius = radius;
        ice.sr = go.AddComponent<SpriteRenderer>();
        ice.sr.sprite = stone ? Stone() : LavaMode ? Crust() : Disc();
        if (stone) ice.left = 10f;
        ice.sr.sortingOrder = -2;
        go.transform.localScale = new Vector3(radius * 2f, radius * 1.6f, 1f);
        RoomArea.AddFrozen(point, radius);
        RoomArea.Track(go);

        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null && stone)
        {
            EffectPlayer.Play(fx.rockSpikes, point + new Vector2(0f, 0.2f), 0f, radius * 0.9f, 18f);
            EffectPlayer.Play(fx.dust, point, 0f, radius, 14f, color: new Color(0.7f, 0.6f, 0.5f, 1f));
        }
        else if (fx != null && LavaMode)
        {
            EffectPlayer.Play(fx.splash, point, 0f, radius * 0.8f, 18f);
            EffectPlayer.Play(fx.dust2, point + new Vector2(0f, 0.3f), 0f, radius, 12f, color: new Color(0.8f, 0.8f, 0.8f, 0.9f));
        }
        else if (fx != null) EffectPlayer.Play(fx.iceRing, point, 0f, radius * 0.7f, 22f);
    }

    void Update()
    {
        left -= Time.deltaTime;
        if (sr != null) sr.color = new Color(1f, 1f, 1f, Mathf.Clamp01(left / 1.5f) * 0.95f);
        if (left <= 0f)
        {
            RoomArea.RemoveFrozen(center, radius);
            Destroy(gameObject);
        }
    }

    private static Sprite disc;
    private static Sprite Disc()
    {
        if (disc != null) return disc;
        const int n = 32;
        Texture2D t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Point;
        float c = (n - 1) / 2f;
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float r = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / (n / 2f);
            Color col = new Color(0, 0, 0, 0);
            if (r < 0.86f) col = Color.Lerp(new Color(0.85f, 0.97f, 1f, 1f), new Color(0.6f, 0.85f, 0.97f, 1f), Mathf.PerlinNoise(x * 0.3f, y * 0.3f));
            else if (r < 1f) col = new Color(0.95f, 1f, 1f, 1f);
            if (r < 0.86f && (x + y * 3) % 11 == 0) col = Color.white;   // glints
            t.SetPixel(x, y, col);
        }
        t.Apply();
        disc = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return disc;
    }

    // Raised stone pillar top (EARTH in lava): grey-brown flagstones with a light rim.
    private static Sprite stoneTop;
    private static Sprite Stone()
    {
        if (stoneTop != null) return stoneTop;
        const int n = 32;
        Texture2D t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Point;
        float c = (n - 1) / 2f;
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float r = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / (n / 2f);
            Color col = new Color(0, 0, 0, 0);
            if (r < 0.88f)
            {
                bool seam = x % 8 == 0 || (y + (x / 8) * 4) % 8 == 0;
                float noise = Mathf.PerlinNoise(x * 0.3f + 7f, y * 0.3f);
                col = seam ? new Color(0.25f, 0.2f, 0.17f, 1f)
                           : Color.Lerp(new Color(0.45f, 0.38f, 0.32f, 1f), new Color(0.6f, 0.52f, 0.44f, 1f), noise);
            }
            else if (r < 1f) col = new Color(0.72f, 0.64f, 0.55f, 1f);
            t.SetPixel(x, y, col);
        }
        t.Apply();
        stoneTop = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return stoneTop;
    }

    // Cooled lava: dark cracked rock with faint glowing seams.
    private static Sprite crust;
    private static Sprite Crust()
    {
        if (crust != null) return crust;
        const int n = 32;
        Texture2D t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Point;
        float c = (n - 1) / 2f;
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float r = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / (n / 2f);
            Color col = new Color(0, 0, 0, 0);
            if (r < 0.9f)
            {
                float noise = Mathf.PerlinNoise(x * 0.25f, y * 0.25f);
                col = Color.Lerp(new Color(0.16f, 0.13f, 0.12f, 1f), new Color(0.32f, 0.27f, 0.25f, 1f), noise);
                if (Mathf.Abs(noise - 0.5f) < 0.03f) col = new Color(0.95f, 0.4f, 0.12f, 1f);   // glowing cracks
            }
            else if (r < 1f) col = new Color(0.45f, 0.2f, 0.1f, 1f);
            t.SetPixel(x, y, col);
        }
        t.Apply();
        crust = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return crust;
    }
}
