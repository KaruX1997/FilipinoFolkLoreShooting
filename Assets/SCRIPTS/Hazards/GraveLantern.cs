using System.Collections.Generic;
using UnityEngine;

// A grave lantern (Stage 7): starts out dark. Walk up to it, or hit it with LIGHT / FIRE / LIGHTNING, and it
// lights up - ghosts hiding in the fog (GhostFog) can be seen inside its glow. A LIGHT hit makes the glow bigger.
public class GraveLantern : MonoBehaviour, IFieldTarget
{
    public static readonly List<GraveLantern> Lit = new List<GraveLantern>();

    public float radius;
    private bool lit;
    private Bounds look;
    private SpriteRenderer[] renderers;
    private SpriteRenderer glow;

    public static void Setup(GameObject holder, Bounds visible)
    {
        GraveLantern lantern = holder.AddComponent<GraveLantern>();
        lantern.look = visible;
        BoxCollider2D box = holder.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = (Vector2)holder.transform.InverseTransformPoint(new Vector3(visible.center.x, visible.min.y + 0.4f, 0f));
        box.size = new Vector2(Mathf.Max(1f, visible.size.x), 1.2f);
    }

    public Vector2 Center => new Vector2(look.center.x, look.min.y + 0.3f);

    void Start()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(0.55f, 0.55f, 0.65f, 1f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) Light(4f);
    }

    public void HitBy(Element element)
    {
        if (element == Element.Light) Light(6f);
        else if (element == Element.Fire || element == Element.Lightning) Light(4f);
    }

    private void Light(float r)
    {
        if (lit && r <= radius) return;
        radius = r;
        if (!lit)
        {
            lit = true;
            Lit.Add(this);
            foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = Color.white;
            SkillEffects fx = WeaponSkill.Effects;
            if (fx != null) EffectPlayer.Play(fx.flames1, new Vector3(look.center.x, look.center.y + look.extents.y * 0.2f, 0f), 0f, 0.5f, 14f);
            glow = new GameObject("LanternGlow").AddComponent<SpriteRenderer>();
            glow.transform.SetParent(transform, true);
            glow.transform.position = Center;
            glow.sprite = Soft();
            glow.sortingOrder = -1;
            if (LightShaft.GlowMaterial != null) glow.sharedMaterial = LightShaft.GlowMaterial;
        }
        glow.transform.localScale = new Vector3(radius * 2f, radius * 1.4f, 1f) * 0.9f;
    }

    void Update()
    {
        if (glow != null) glow.color = new Color(1f, 0.85f, 0.45f, 0.18f + 0.04f * Mathf.Sin(Time.time * 3f));
    }

    void OnDestroy() { Lit.Remove(this); }

    public static bool Reveals(Vector2 point)
    {
        foreach (GraveLantern l in Lit)
            if (l != null && Vector2.Distance(l.Center, point) < l.radius) return true;
        return false;
    }

    private static Sprite soft;
    private static Sprite Soft()
    {
        if (soft != null) return soft;
        const int n = 32;
        Texture2D t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Point;
        float c = (n - 1) / 2f;
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float r = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / (n / 2f);
            t.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Round(Mathf.Clamp01(1f - r) * 4f) / 4f));
        }
        t.Apply();
        soft = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return soft;
    }
}

// Graveyard fog (Stage 7): a monster with this is almost invisible unless it's close to the hero or inside a
// lit grave lantern's glow. Added by RoomManager to every monster of a RoomBlueprint.fog room.
public class GhostFog : MonoBehaviour
{
    public float seeDistance = 3.5f;
    // How see-through a monster is when far from you and the lanterns (2026-12-13, user: monsters must stay
    // visible - only a ghostly shimmer now, it used to be 0.15 = almost invisible).
    public float farAlpha = 0.7f;
    private float alpha = 1f;
    private SpriteRenderer[] renderers;
    private Transform player;

    void Start()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void LateUpdate()
    {
        Vector2 at = transform.position;
        bool seen = (player != null && Vector2.Distance(player.position, at) < seeDistance) || GraveLantern.Reveals(at);
        alpha = Mathf.MoveTowards(alpha, seen ? 1f : farAlpha + Mathf.Sin(Time.time * 3f + at.x) * 0.08f, Time.deltaTime * 2.5f);
        foreach (SpriteRenderer sr in renderers)
        {
            if (sr == null) continue;
            Color c = sr.color;
            c.a = alpha;
            sr.color = c;
        }
    }
}
