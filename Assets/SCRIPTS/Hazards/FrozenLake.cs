using System.Collections.Generic;
using UnityEngine;

// Stage 9 (Snow Field): the lakes are freezing cold. Wading in hurts the hero a little every moment
// (an ICE ward on shield/belt/amulet halves it; the blue-flame brazier's warmth stops it for a while).
public class ColdWater : MonoBehaviour
{
    public static float WarmUntil;      // set by the brazier (BuffIdol)
    public int damage = 6;   // was 4
    public float interval = 0.7f;
    private float timer;

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = interval;
        if (Time.time < WarmUntil) return;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;
        Vector2 feet = (Vector2)player.transform.position + Vector2.down * 0.45f;
        if (!RoomArea.InWater(feet)) return;
        PlayerHealth health = player.GetComponent<PlayerHealth>();
        if (health != null) health.TakeDamage(HazardPower.Scale(damage), Element.Ice);
    }
}

// A frozen ice sheet (Stage 9): solid ground, but slippery - the hero keeps sliding (momentum).
// FIRE melts a hole in it: open freezing water for a while (slow + cold), then it freezes over again.
public class IceSheet : MonoBehaviour
{
    private static readonly List<IceSheet> sheets = new List<IceSheet>();
    private static readonly List<Vector3> holes = new List<Vector3>();   // x, y, radius
    private Vector2 center, half;

    public static void Clear() { sheets.Clear(); holes.Clear(); }

    public static IceSheet Create(Vector3 center, Vector2 size, List<GameObject> objects)
    {
        GameObject go = new GameObject("IceSheet");
        go.transform.position = center;
        IceSheet sheet = go.AddComponent<IceSheet>();
        sheet.center = center;
        sheet.half = size * 0.5f;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Oval(size);
        sr.sortingOrder = -4;
        sheets.Add(sheet);
        objects?.Add(go);
        return sheet;
    }

    void OnDestroy() { sheets.Remove(this); }

    public static bool Inside(Vector2 p)
    {
        foreach (IceSheet s in sheets)
        {
            if (s == null) continue;
            Vector2 d = p - s.center;
            if ((d.x * d.x) / (s.half.x * s.half.x) + (d.y * d.y) / (s.half.y * s.half.y) <= 1f) return true;
        }
        return false;
    }

    public static bool HoleAt(Vector2 p)
    {
        foreach (Vector3 h in holes) if (Vector2.Distance(p, h) < h.z) return true;
        return false;
    }

    public static bool SlipperyAt(Vector2 feet) => Inside(feet) && !HoleAt(feet);

    // FIRE on the sheet: melt a hole (does nothing off the ice or where there's a hole already).
    public static void Melt(Vector2 point, float radius)
    {
        if (!Inside(point) || HoleAt(point)) return;
        GameObject go = new GameObject("IceHole");
        go.transform.position = point;
        go.AddComponent<IceHole>().Open(point, radius);
        RoomArea.Track(go);
    }

    internal static void AddHole(Vector3 h) => holes.Add(h);
    internal static void RemoveHole(Vector3 h) => holes.Remove(h);

    // Pale blue ice with a few white cracks and a soft rim.
    private static Sprite Oval(Vector2 size)
    {
        int w = Mathf.Max(8, Mathf.RoundToInt(size.x * 16f)), h = Mathf.Max(8, Mathf.RoundToInt(size.y * 16f));
        Texture2D tex = new Texture2D(w, h) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        Color32[] px = new Color32[w * h];
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            float dx = (x + 0.5f) / w * 2f - 1f, dy = (y + 0.5f) / h * 2f - 1f;
            float r = dx * dx + dy * dy;
            Color c = new Color(0, 0, 0, 0);
            if (r <= 1f)
            {
                c = r > 0.86f ? new Color(0.78f, 0.88f, 0.97f, 0.9f) : new Color(0.62f, 0.8f, 0.95f, 0.85f);
                if (((x * 7 + y * 13) % 97) == 0 || ((x + y * 3) % 61 == 0 && r < 0.7f)) c = new Color(0.95f, 0.98f, 1f, 0.95f);
            }
            px[y * w + x] = c;
        }
        tex.SetPixels32(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
    }
}

// A hole melted into an ice sheet: dark freezing water for 8 s (RoomArea counts it as water: slow + cold).
public class IceHole : MonoBehaviour
{
    private float left = 8f;
    private Vector3 hole;
    private SpriteRenderer sr;

    public void Open(Vector2 point, float radius)
    {
        hole = new Vector3(point.x, point.y, radius);
        IceSheet.AddHole(hole);
        RoomArea.AddWaterCircle(point, radius);
        sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = Disc();
        sr.sortingOrder = -3;
        transform.localScale = new Vector3(radius * 2f, radius * 1.6f, 1f);
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null)
        {
            EffectPlayer.Play(fx.splash, point, 0f, radius, 16f);
            EffectPlayer.Play(fx.dust2, point + new Vector2(0f, 0.3f), 0f, radius, 12f, color: new Color(0.9f, 0.95f, 1f, 0.8f));
        }
    }

    void Update()
    {
        left -= Time.deltaTime;
        if (sr != null && left < 1.5f) sr.color = new Color(1f, 1f, 1f, Mathf.Clamp01(left / 1.5f));
        if (left <= 0f) Destroy(gameObject);
    }

    void OnDestroy()
    {
        IceSheet.RemoveHole(hole);
        RoomArea.RemoveWaterCircle(hole, hole.z);
    }

    private static Sprite disc;
    private static Sprite Disc()
    {
        if (disc != null) return disc;
        const int n = 24;
        Texture2D tex = new Texture2D(n, n) { filterMode = FilterMode.Point };
        Color32[] px = new Color32[n * n];
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f, r = dx * dx + dy * dy;
            px[y * n + x] = r > 1f ? new Color32(0, 0, 0, 0)
                          : r > 0.75f ? (Color32)new Color(0.85f, 0.93f, 1f, 1f)
                          : r > 0.6f ? (Color32)new Color(0.2f, 0.42f, 0.62f, 1f)
                          : (Color32)new Color(0.1f, 0.25f, 0.45f, 1f);
        }
        tex.SetPixels32(px);
        tex.Apply();
        disc = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return disc;
    }
}

// A frost crystal (Stage 9): cover. A LIGHTNING hit charges it and lightning arcs to every other frost crystal
// close by - monsters standing between them get shocked.
public class FrostCrystal : MonoBehaviour, IFieldTarget
{
    private static readonly List<FrostCrystal> all = new List<FrostCrystal>();
    public float reach = 9f;
    public int damage = 30;
    private float ready;
    private Bounds look;

    public static void Setup(GameObject holder, Bounds visible)
    {
        FrostCrystal c = holder.AddComponent<FrostCrystal>();
        c.look = visible;
        all.Add(c);
    }

    void OnDestroy() { all.Remove(this); }

    private Vector3 Heart => new Vector3(look.center.x, look.min.y + look.size.y * 0.45f, 0f);

    public void HitBy(Element element)
    {
        if (element != Element.Lightning || Time.time < ready) return;
        ready = Time.time + 1.2f;
        SkillEffects fx = WeaponSkill.Effects;
        foreach (FrostCrystal other in all.ToArray())
        {
            if (other == null || other == this) continue;
            float d = Vector2.Distance(Heart, other.Heart);
            if (d > reach) continue;
            other.ready = Time.time + 1.2f;
            Arc(Heart, other.Heart);
            if (fx != null) EffectPlayer.Play(fx.thunderImpact, other.Heart, 0f, 1.1f, 18f, color: new Color(0.7f, 0.9f, 1f, 1f));
            foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
            {
                if (DistanceToSegment(enemy.transform.position, Heart, other.Heart) > 0.9f) continue;
                EnemyHealth health = enemy.GetComponent<EnemyHealth>();
                if (health != null && health.currentHealth > 0) health.TakeDamage(damage, false, Element.Lightning);
            }
        }
        if (fx != null) EffectPlayer.Play(fx.shockBurst, Heart, 0f, 1.2f, 18f);
    }

    private static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(0.0001f, ab.sqrMagnitude));
        return Vector2.Distance(p, a + ab * t);
    }

    // A jagged flickering line between two crystals that fades out quickly.
    private static void Arc(Vector3 a, Vector3 b)
    {
        GameObject go = new GameObject("FrostArc");
        LineRenderer line = go.AddComponent<LineRenderer>();
        line.material = LightShaft.GlowMaterial != null ? LightShaft.GlowMaterial : new Material(Shader.Find("Sprites/Default"));
        line.widthMultiplier = 0.12f;
        line.sortingOrder = 20;
        const int points = 9;
        line.positionCount = points;
        Vector2 side = Vector2.Perpendicular(((Vector2)(b - a)).normalized);
        for (int i = 0; i < points; i++)
        {
            float t = i / (float)(points - 1);
            float jitter = (i == 0 || i == points - 1) ? 0f : Random.Range(-0.35f, 0.35f);
            line.SetPosition(i, Vector3.Lerp(a, b, t) + (Vector3)(side * jitter));
        }
        line.startColor = new Color(0.85f, 0.95f, 1f, 1f);
        line.endColor = new Color(0.5f, 0.75f, 1f, 1f);
        Destroy(go, 0.3f);
    }
}
