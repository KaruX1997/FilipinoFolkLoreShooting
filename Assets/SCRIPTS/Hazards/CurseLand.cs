using UnityEngine;

// Stage 12 (Curse Land, the final stage) - the room pieces of a land rotting from a demon's wound.

// Ichor pools: painted crimson "water" (slow) that eats at the hero while wading. Monsters here live in it.
public class IchorPool : MonoBehaviour
{
    public float tick = 0.6f;
    public int heroDamage = 6;
    [HideInInspector] public WaterArt art;
    private float timer;

    void Update()
    {
        if (art == null) return;
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = tick;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null || !art.Slows(player.transform.position) || RoomArea.FrozenAt(player.transform.position)) return;
        PlayerHealth health = player.GetComponent<PlayerHealth>();
        if (health != null) health.TakeDamage(HazardPower.Scale(heroDamage), Element.Dark);
    }
}

// A pustule pod: one hit (or walking into it) pops it into a poison cloud that hurts everyone inside -
// monsters more than you. Pop it next to them.
public class PustulePod : MonoBehaviour, IFieldTarget
{
    private bool popped;
    private Bounds look;

    public static void Setup(GameObject holder, Bounds visible)
    {
        holder.AddComponent<PustulePod>().look = visible;
        BoxCollider2D box = holder.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = (Vector2)holder.transform.InverseTransformPoint(visible.center);
        box.size = new Vector2(Mathf.Max(0.8f, visible.size.x), Mathf.Max(0.8f, visible.size.y));
    }

    public void HitBy(Element element) => Pop();

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) Pop();
    }

    private void Pop()
    {
        if (popped) return;
        popped = true;
        GameObject cloud = new GameObject("PoisonCloud");
        cloud.transform.position = look.center;
        cloud.AddComponent<PoisonCloud>();
        RoomArea.Track(cloud);
        foreach (Collider2D col in GetComponents<Collider2D>()) col.enabled = false;
        foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>()) if (sr != null) sr.enabled = false;
        RoomArea.RemoveObstacleNear(new Vector2(look.center.x, look.min.y), look.size.x);
    }
}

// The green cloud from a popped pod: 4 s; monsters inside take 10 Poison, the hero 4, every 0.5 s.
public class PoisonCloud : MonoBehaviour
{
    public float radius = 2.2f;
    private float left = 4f, tick;

    void Start()
    {
        SkillEffects fx = WeaponSkill.Effects;
        if (fx == null) return;
        EffectPlayer.Play(fx.poisonBurst, transform.position, 0f, radius * 0.8f, 14f);
        EffectPlayer.Play(fx.poisonBurst2, transform.position, 0f, radius, 10f, color: new Color(0.7f, 1f, 0.4f, 0.85f));
    }

    void Update()
    {
        left -= Time.deltaTime;
        if (left <= 0f) { Destroy(gameObject); return; }
        tick -= Time.deltaTime;
        if (tick > 0f) return;
        tick = 0.5f;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.dust, transform.position + (Vector3)(Random.insideUnitCircle * radius * 0.6f), 0f, 0.9f, 10f, color: new Color(0.55f, 0.9f, 0.3f, 0.75f));
        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (Vector2.Distance(enemy.transform.position, transform.position) > radius) continue;
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            if (health != null && health.currentHealth > 0) health.TakeDamage(10, false, Element.Poison);
        }
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && Vector2.Distance(player.transform.position, transform.position) <= radius)
        {
            PlayerHealth hero = player.GetComponent<PlayerHealth>();
            if (hero != null) hero.TakeDamage(HazardPower.Scale(4), Element.Poison);
        }
    }
}

// Spore fog: a drifting purple cloud. Inside it the hero coughs (3 Poison every 0.8 s) and walks slower.
// A WIND hit (slash, arrow, burst) blows it away.
public class SporeFog : MonoBehaviour, IFieldTarget
{
    public float radius = 1.8f;
    private float tick, fade = -1f;
    private SpriteRenderer[] parts;
    private bool slowing;

    public static SporeFog Create(Vector3 at, System.Collections.Generic.List<GameObject> objects)
    {
        GameObject go = new GameObject("SporeFog");
        go.transform.position = at;
        SporeFog fog = go.AddComponent<SporeFog>();
        CircleCollider2D circle = go.AddComponent<CircleCollider2D>();
        circle.isTrigger = true;
        circle.radius = fog.radius;
        Sprite puff = Puff();
        fog.parts = new SpriteRenderer[5];
        for (int i = 0; i < fog.parts.Length; i++)
        {
            GameObject p = new GameObject("Puff");
            p.transform.SetParent(go.transform, false);
            p.transform.localPosition = (Vector3)(Random.insideUnitCircle * fog.radius * 0.55f);
            float s = Random.Range(1.6f, 2.4f);
            p.transform.localScale = new Vector3(s, s * 0.7f, 1f);
            SpriteRenderer sr = p.AddComponent<SpriteRenderer>();
            sr.sprite = puff;
            sr.color = new Color(0.62f, 0.38f, 0.7f, 0.42f);
            sr.sortingOrder = 4;
            fog.parts[i] = sr;
        }
        objects?.Add(go);
        return fog;
    }

    public void HitBy(Element element)
    {
        if (element != Element.Wind || fade >= 0f) return;
        fade = 0.8f;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.dust2, transform.position, 0f, radius, 14f, color: new Color(0.7f, 0.5f, 0.8f, 0.8f));
    }

    void Update()
    {
        float t = Time.time;
        for (int i = 0; i < parts.Length; i++)
            if (parts[i] != null) parts[i].transform.localPosition += new Vector3(Mathf.Sin(t * 0.7f + i) * 0.003f, Mathf.Cos(t * 0.5f + i) * 0.002f, 0f);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        PlayerController move = player != null ? player.GetComponent<PlayerController>() : null;
        bool inside = fade < 0f && player != null && Vector2.Distance(player.transform.position, transform.position) < radius;
        if (move != null && inside != slowing)
        {
            move.speedMultiplier *= inside ? 0.8f : 1.25f;
            slowing = inside;
        }

        if (fade >= 0f)
        {
            fade -= Time.deltaTime;
            foreach (SpriteRenderer sr in parts) if (sr != null) sr.color = new Color(0.62f, 0.38f, 0.7f, Mathf.Max(0f, fade) * 0.5f);
            if (fade <= 0f) Destroy(gameObject);
            return;
        }

        if (!inside) return;
        tick -= Time.deltaTime;
        if (tick > 0f) return;
        tick = 0.8f;
        PlayerHealth hero = player.GetComponent<PlayerHealth>();
        if (hero != null) hero.TakeDamage(HazardPower.Scale(3), Element.Poison);
    }

    void OnDestroy()
    {
        if (!slowing) return;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        PlayerController move = player != null ? player.GetComponent<PlayerController>() : null;
        if (move != null) move.speedMultiplier *= 1.25f;
    }

    private static Sprite puff;
    private static Sprite Puff()
    {
        if (puff != null) return puff;
        const int n = 32;
        Texture2D tex = new Texture2D(n, n) { filterMode = FilterMode.Bilinear };
        Color32[] px = new Color32[n * n];
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
            float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
            px[y * n + x] = new Color(1f, 1f, 1f, a * a);
        }
        tex.SetPixels32(px);
        tex.Apply();
        puff = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return puff;
    }
}

// The Womb (boss room): a cursed blessing. Touch it: lose 30% of your current HP, deal +50% damage for 40 s.
public class CursedWomb : MonoBehaviour
{
    private bool used;
    private Bounds look;

    public static void Setup(GameObject holder, Bounds visible)
    {
        holder.AddComponent<CursedWomb>().look = visible;
        BoxCollider2D box = holder.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = (Vector2)holder.transform.InverseTransformPoint(new Vector3(visible.center.x, visible.min.y + 0.5f, 0f));
        box.size = new Vector2(visible.size.x * 0.9f, 1.6f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used || !other.CompareTag("Player")) return;
        used = true;
        PlayerHealth health = other.GetComponent<PlayerHealth>();
        PlayerStats stats = other.GetComponent<PlayerStats>();
        if (health != null)
        {
            int cost = Mathf.Max(1, Mathf.RoundToInt(health.currentHealth * 0.3f));
            if (health.currentHealth - cost < 1) cost = health.currentHealth - 1;
            if (cost > 0) health.TakeDamage(cost);
            DamagePopup.ShowAbove(health, "CURSED POWER!", new Color(1f, 0.25f, 0.35f, 1f));
        }
        if (stats != null) { stats.tempMultiplier = 1.5f; stats.tempUntil = Time.time + 40f; }
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null)
        {
            EffectPlayer.Play(fx.spiritRise, other.transform.position, 0f, 1.2f, 16f, color: new Color(1f, 0.2f, 0.3f, 1f));
            EffectPlayer.Play(fx.poisonBurst2, look.center, 0f, 1.4f, 14f, color: new Color(0.9f, 0.1f, 0.2f, 0.9f));
        }
        CameraFollow.Shake(0.12f, 0.2f);
        foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>()) sr.color *= new Color(0.55f, 0.45f, 0.45f, 1f);
    }
}
