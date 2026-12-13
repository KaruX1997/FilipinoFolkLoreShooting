using System.Collections.Generic;
using UnityEngine;

// Stage 11 (Dracula's Castle) room pieces.

// A stained-glass floor mark: the coloured light of a window above. A LIGHT hit shatters the glass and a
// sunbeam pours down on that spot for 12 s - it burns and pushes away every monster (vampires!) that comes close.
public class StainedGlass : MonoBehaviour, IFieldTarget
{
    private bool shattered;
    private float topY;
    private SpriteRenderer sr;

    public static StainedGlass Create(Vector3 at, float beamTopY, List<GameObject> objects)
    {
        GameObject go = new GameObject("StainedGlass");
        go.transform.position = at;
        StainedGlass glass = go.AddComponent<StainedGlass>();
        glass.topY = beamTopY;
        glass.sr = go.AddComponent<SpriteRenderer>();
        glass.sr.sprite = Diamond();
        glass.sr.sortingOrder = -1;
        if (LightShaft.GlowMaterial != null) glass.sr.material = LightShaft.GlowMaterial;
        go.transform.localScale = new Vector3(1.2f, 0.8f, 1f);
        CircleCollider2D circle = go.AddComponent<CircleCollider2D>();
        circle.isTrigger = true;
        circle.radius = 0.6f;
        objects?.Add(go);
        return glass;
    }

    void Update()
    {
        if (shattered || sr == null) return;
        float t = Time.time * 1.5f;
        sr.color = Color.HSVToRGB(Mathf.Repeat(t * 0.1f, 1f), 0.5f, 1f) * new Color(1f, 1f, 1f, 0.55f + Mathf.Sin(t) * 0.15f);
    }

    public void HitBy(Element element)
    {
        if (shattered || element != Element.Light) return;
        shattered = true;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null)
        {
            EffectPlayer.Play(fx.iceBurst, transform.position + Vector3.up * 2f, 0f, 1f, 18f, color: new Color(1f, 0.9f, 0.6f, 1f));
            EffectPlayer.Play(fx.sparkle, transform.position, 0f, 1.4f, 10f, color: new Color(1f, 0.95f, 0.7f, 1f));
        }
        LightShaft shaft = LightShaft.Create(transform.position, topY, null);
        if (shaft != null) { RoomArea.Track(shaft.gameObject); Destroy(shaft.gameObject, 12f); }
        sr.enabled = false;
    }

    private static Sprite diamond;
    private static Sprite Diamond()
    {
        if (diamond != null) return diamond;
        const int n = 24;
        Texture2D tex = new Texture2D(n, n) { filterMode = FilterMode.Point };
        Color32[] px = new Color32[n * n];
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float d = Mathf.Abs(x + 0.5f - n / 2f) + Mathf.Abs(y + 0.5f - n / 2f);
            bool lead = d > n / 2f - 2f || (x == n / 2) || (y == n / 2);
            px[y * n + x] = d > n / 2f ? new Color32(0, 0, 0, 0) : lead ? new Color32(60, 50, 60, 255) : new Color32(255, 255, 255, 255);
        }
        tex.SetPixels32(px);
        tex.Apply();
        diamond = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return diamond;
    }
}

// A pool of blood on the castle floor: monsters (vampires) standing in it heal 3% every 0.5 s.
// WATER washes it away.
public class BloodPool : MonoBehaviour, IFieldTarget
{
    private Vector2 half;
    private float tick, wash = -1f;
    private SpriteRenderer sr;

    public static BloodPool Create(Vector3 center, Vector2 size, List<GameObject> objects)
    {
        GameObject go = new GameObject("BloodPool");
        go.transform.position = center;
        BloodPool pool = go.AddComponent<BloodPool>();
        pool.half = size * 0.5f;
        pool.sr = go.AddComponent<SpriteRenderer>();
        pool.sr.sprite = Blob(size);
        pool.sr.sortingOrder = -3;
        BoxCollider2D box = go.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = size * 0.9f;
        objects?.Add(go);
        return pool;
    }

    private bool Inside(Vector2 p)
    {
        Vector2 d = p - (Vector2)transform.position;
        return (d.x * d.x) / (half.x * half.x) + (d.y * d.y) / (half.y * half.y) <= 1f;
    }

    void Update()
    {
        if (wash >= 0f)
        {
            wash -= Time.deltaTime;
            sr.color = new Color(1f, 1f, 1f, Mathf.Clamp01(wash / 1f));
            if (wash <= 0f) Destroy(gameObject);
            return;
        }
        tick -= Time.deltaTime;
        if (tick > 0f) return;
        tick = 0.5f;
        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (!Inside(enemy.transform.position)) continue;
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            if (health == null || health.currentHealth <= 0 || health.currentHealth >= health.maxHealth) continue;
            health.Heal(Mathf.Max(1, Mathf.RoundToInt(health.maxHealth * 0.03f)));
        }
    }

    public void HitBy(Element element)
    {
        if (element != Element.Water || wash >= 0f) return;
        wash = 1f;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.splash, transform.position, 0f, half.x, 16f);
    }

    private static Sprite Blob(Vector2 size)
    {
        int w = Mathf.Max(8, Mathf.RoundToInt(size.x * 16f)), h = Mathf.Max(8, Mathf.RoundToInt(size.y * 16f));
        Texture2D tex = new Texture2D(w, h) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        Color32[] px = new Color32[w * h];
        float seed = Random.value * 10f;
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            float dx = (x + 0.5f) / w * 2f - 1f, dy = (y + 0.5f) / h * 2f - 1f;
            float ang = Mathf.Atan2(dy, dx);
            float edge = 0.88f + Mathf.Sin(ang * 5f + seed) * 0.08f;
            float r = Mathf.Sqrt(dx * dx + dy * dy);
            Color c = new Color(0, 0, 0, 0);
            if (r <= edge) c = r > edge - 0.12f ? new Color(0.45f, 0.02f, 0.05f, 1f)
                            : ((x * 5 + y * 11) % 41 == 0) ? new Color(0.95f, 0.25f, 0.25f, 1f)
                            : new Color(0.66f, 0.04f, 0.08f, 1f);
            px[y * w + x] = c;
        }
        tex.SetPixels32(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
    }
}
