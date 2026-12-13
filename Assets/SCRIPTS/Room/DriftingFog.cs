using System.Collections.Generic;
using UnityEngine;

// Slow banks of fog drifting across a room (DungeonConfig.fogBanks / fogColor). The creepy mood of the dark
// stages without the darkness: thin, see-through layers that roll over everything and wrap around at the
// room's edge, each breathing a little thicker and thinner. Monsters under it stay visible.
public class DriftingFog : MonoBehaviour
{
    private class Bank
    {
        public SpriteRenderer sr;
        public float speed, phase, baseAlpha, bob;
        public Vector3 start;
    }

    private readonly List<Bank> banks = new List<Bank>();
    private Rect area;

    public static DriftingFog Create(Rect area, int count, Color color)
    {
        DriftingFog fog = new GameObject("DriftingFog").AddComponent<DriftingFog>();
        fog.area = area;
        Sprite[] puffs = { Puff(1), Puff(2), Puff(3) };
        for (int i = 0; i < count; i++)
        {
            GameObject go = new GameObject("FogBank");
            go.transform.SetParent(fog.transform, false);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = puffs[i % puffs.Length];
            sr.sortingOrder = 40;   // over everything standing; see-through, so it never hides a monster
            float w = Random.Range(7f, 12f);
            go.transform.localScale = new Vector3(w / 4f * (Random.value < 0.5f ? -1f : 1f), w / 4f * Random.Range(0.45f, 0.65f), 1f);
            // Spread the banks over the room's height (a little more along the bottom and top edges).
            float y = Mathf.Lerp(area.yMin + 0.5f, area.yMax - 0.5f, (i + Random.Range(0.1f, 0.9f)) / count);
            go.transform.position = new Vector3(Random.Range(area.xMin, area.xMax), y, 0f);
            Bank b = new Bank
            {
                sr = sr,
                speed = Random.Range(0.25f, 0.6f) * (Random.value < 0.25f ? -1f : 1f),
                phase = Random.value * 10f,
                baseAlpha = color.a * Random.Range(0.75f, 1.15f),
                bob = Random.Range(0.1f, 0.3f),
                start = go.transform.position
            };
            sr.color = new Color(color.r, color.g, color.b, b.baseAlpha);
            fog.banks.Add(b);
        }
        return fog;
    }

    void Update()
    {
        float pad = 6f;
        foreach (Bank b in banks)
        {
            Transform t = b.sr.transform;
            Vector3 p = t.position;
            p.x += b.speed * Time.deltaTime;
            if (p.x > area.xMax + pad) p.x = area.xMin - pad;
            if (p.x < area.xMin - pad) p.x = area.xMax + pad;
            p.y = b.start.y + Mathf.Sin(Time.time * 0.3f + b.phase) * b.bob;
            t.position = p;
            Color c = b.sr.color;
            c.a = b.baseAlpha * (0.75f + 0.25f * Mathf.Sin(Time.time * 0.5f + b.phase));
            b.sr.color = c;
        }
    }

    // A soft, lumpy cloud: a few overlapping round blobs with a feathered edge (white, tinted by the colour).
    private static readonly Dictionary<int, Sprite> cache = new Dictionary<int, Sprite>();
    private static Sprite Puff(int seed)
    {
        if (cache.TryGetValue(seed, out Sprite s) && s != null) return s;
        const int w = 128, h = 64;
        Random.State keep = Random.state;
        Random.InitState(seed * 917);
        Vector3[] blobs = new Vector3[7];
        for (int i = 0; i < blobs.Length; i++)
            blobs[i] = new Vector3(Random.Range(0.22f, 0.78f) * w, Random.Range(0.38f, 0.62f) * h, Random.Range(0.16f, 0.3f) * w);
        Random.state = keep;

        Texture2D tex = new Texture2D(w, h) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
        Color[] px = new Color[w * h];
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            float a = 0f;
            foreach (Vector3 b in blobs)
            {
                float dx = (x - b.x) / b.z, dy = (y - b.y) / (b.z * 0.6f);
                float d = dx * dx + dy * dy;
                if (d < 1f) a = Mathf.Max(a, (1f - d) * (1f - d));
            }
            // Fade out at the texture edge so no hard border shows.
            float edge = Mathf.Min(Mathf.Min(x, w - 1 - x) / 14f, Mathf.Min(y, h - 1 - y) / 10f);
            a *= Mathf.Clamp01(edge);
            a *= 0.85f + 0.15f * Mathf.PerlinNoise(x * 0.08f + seed * 3f, y * 0.12f);
            px[y * w + x] = new Color(1f, 1f, 1f, a);
        }
        tex.SetPixels(px);
        tex.Apply();
        s = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 32f);   // 4 x 2 units at scale 1
        cache[seed] = s;
        return s;
    }
}
