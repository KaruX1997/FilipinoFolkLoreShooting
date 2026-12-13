using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// The pieces monster skills are made of (Enemies/MonsterSkills): floor warnings, hitting the player with a
// side effect, bursts, lingering clouds. Warnings are drawn by code (a soft disc and a bar) in the skill's colour.
public static class MonsterSkillFX
{
    private static Sprite disc, bar;

    // ---------------------------------------------------------------- warnings

    public static IEnumerator WarnCircle(Vector2 at, float radius, float seconds, Color color)
    {
        GameObject root = new GameObject("SkillWarning");
        root.transform.position = at;
        SpriteRenderer edge = Flat(root.transform, Disc(), Tint(color, 0.28f));
        edge.transform.localScale = Vector3.one * radius * 2f;
        SpriteRenderer fill = Flat(root.transform, Disc(), Tint(color, 0.42f));
        fill.sortingOrder = edge.sortingOrder + 1;
        RoomArea.Track(root);
        Object.Destroy(root, seconds + 0.05f);   // also goes if the monster dies mid-cast
        for (float t = 0f; t < seconds; t += Time.deltaTime)
        {
            if (fill == null) yield break;
            fill.transform.localScale = Vector3.one * radius * 2f * Mathf.Clamp01(t / Mathf.Max(0.05f, seconds));
            yield return null;
        }
        if (root != null) Object.Destroy(root);
    }

    public static IEnumerator WarnLine(Vector2 from, Vector2 dir, float length, float width, float seconds, Color color)
    {
        GameObject root = new GameObject("SkillWarning");
        root.transform.position = from;
        root.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        SpriteRenderer edge = Flat(root.transform, Bar(), Tint(color, 0.25f));
        edge.transform.localPosition = new Vector3(length / 2f, 0f, 0f);
        edge.transform.localScale = new Vector3(length, width, 1f);
        SpriteRenderer fill = Flat(root.transform, Bar(), Tint(color, 0.45f));
        fill.sortingOrder = edge.sortingOrder + 1;
        RoomArea.Track(root);
        Object.Destroy(root, seconds + 0.05f);
        for (float t = 0f; t < seconds; t += Time.deltaTime)
        {
            if (fill == null) yield break;
            float k = Mathf.Clamp01(t / Mathf.Max(0.05f, seconds));
            fill.transform.localPosition = new Vector3(length * k / 2f, 0f, 0f);
            fill.transform.localScale = new Vector3(length * k, width, 1f);
            yield return null;
        }
        if (root != null) Object.Destroy(root);
    }

    public static IEnumerator WarnCone(Vector2 from, Vector2 dir, float length, float spread, float seconds, Color color)
    {
        List<IEnumerator> lines = new List<IEnumerator>();
        for (int i = 0; i < 5; i++)
        {
            float a = -spread / 2f + spread * i / 4f;
            lines.Add(WarnLine(from, Quaternion.Euler(0f, 0f, a) * dir, length, 0.35f, seconds, color));
        }
        // Run the five bars side by side.
        bool running = true;
        while (running)
        {
            running = false;
            foreach (IEnumerator line in lines) running |= line.MoveNext();
            yield return null;
        }
    }

    // ---------------------------------------------------------------- hits

    // Damage (warded by gear of the same / opposite element, like hazards) + the element's side effect.
    public static void HitPlayer(Transform player, MonsterSkill s) => HitPlayer(player, s, (Vector2)player.position + Vector2.down);

    // `from` = where the blow came from (knock-back pushes away from it).
    public static void HitPlayer(Transform player, MonsterSkill s, Vector2 from)
    {
        if (player == null) return;
        PlayerHealth health = player.GetComponent<PlayerHealth>();
        if (health == null) return;
        int before = health.currentHealth;
        if (s.element != Element.None) health.TakeDamage(s.damage, s.element);
        else health.TakeDamage(s.damage);
        // Shielded, blocked or still blinking: no side effect either - except an ultimate, which lands its effect
        // (curse poison, freeze, possession...) through the blink; only a raised shield stops it.
        bool landed = health.currentHealth < before;
        PlayerShield shield = player.GetComponent<PlayerShield>();
        bool shielded = shield != null && shield.enabled && shield.IsShielded
                        || Time.time < health.dodgeUntil;   // Bagani's Sugod dash also slips past it
        if (!landed && !((s.ultimate || s.signature) && !shielded)) return;
        PlayerAilments ailments = PlayerAilments.On(player.gameObject);
        ailments.Apply(s.kind == SkillKind.Gaze ? Ailment.Stone : AilmentOf(s.element), s.status, Mathf.Max(1, s.damage / 6), s.stacks);
        switch (s.control)
        {
            case SkillControl.Knock: ailments.Knock((Vector2)player.position - from, s.power); break;
            case SkillControl.Stun: ailments.Apply(Ailment.Stun, s.power, 0); break;
            case SkillControl.Airborne: ailments.Launch(s.power); break;
            case SkillControl.Freeze: ailments.Apply(Ailment.Freeze, s.power, 0); break;
            case SkillControl.Possess: ailments.Possess(from, s.power); break;
        }
    }

    public static Ailment AilmentOf(Element element)
    {
        switch (element)
        {
            case Element.Fire: return Ailment.Burn;
            case Element.Ice: case Element.Water: return Ailment.Chill;
            case Element.Poison: return Ailment.Poison;
            case Element.Lightning: return Ailment.Stun;
            case Element.Dark: case Element.Death: case Element.Spirit: return Ailment.Fear;
            case Element.Earth: return Ailment.Slow;
            default: return Ailment.None;
        }
    }

    public static void Burst(Vector2 at, MonsterSkill s, Sprite[] fx)
    {
        Splash(at, s, fx, true);
        Puff(WeaponSkill.Effects?.dust2, at, s.radius);
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && Vector2.Distance(player.transform.position, at) <= s.radius + 0.2f) HitPlayer(player.transform, s, at);
    }

    // The look of an impact: the skill's own frames, every `extra` layer, shake and flash.
    public static void Splash(Vector2 at, MonsterSkill s, Sprite[] fx, bool big)
    {
        if (fx != null) EffectPlayer.Play(fx, at, 0f, s.fxScale, s.fps, color: s.color);
        Layers(at, s, Random.Range(0f, 360f));
        if (!big) return;
        if (s.shake > 0f) CameraFollow.Shake(s.shake, 0.2f + s.shake * 0.4f);
        if (s.flash.a > 0f) ScreenFlash.Flash(s.flash, 0.25f);
    }

    // Each `extra` SkillEffects list, a little offset and at its own size, so impacts are layered, never one sprite.
    public static void Layers(Vector2 at, MonsterSkill s, float angle)
    {
        SkillEffects effects = WeaponSkill.Effects;
        if (effects == null || string.IsNullOrEmpty(s.extra)) return;
        int i = 0;
        foreach (string raw in s.extra.Split(','))
        {
            System.Reflection.FieldInfo field = typeof(SkillEffects).GetField(raw.Trim());
            Sprite[] frames = field != null ? field.GetValue(effects) as Sprite[] : null;
            if (frames == null || frames.Length == 0) continue;
            Vector2 offset = i == 0 ? Vector2.zero : Random.insideUnitCircle * s.radius * 0.35f;
            float scale = Mathf.Max(0.6f, s.radius) * (i == 0 ? 1.1f : Random.Range(0.6f, 0.9f));
            EffectPlayer.Play(frames, at + offset, raw.Contains("Slash") ? angle : 0f, scale, 16f,
                              color: s.color == Color.white ? (Color?)null : s.color);
            i++;
        }
    }

    public static void Cloud(Vector2 at, MonsterSkill s, Sprite[] fx)
    {
        GameObject go = new GameObject("SkillCloud");
        go.transform.position = at;
        SkillCloud cloud = go.AddComponent<SkillCloud>();
        cloud.skill = s;
        cloud.frames = fx;
        RoomArea.Track(go);
    }

    public static void Puff(Sprite[] frames, Vector2 at, float scale)
    {
        if (frames != null && frames.Length > 0) EffectPlayer.Play(frames, at, 0f, scale, 14f, color: new Color(0.85f, 0.8f, 0.7f, 0.8f));
    }

    // Rocks and pillars (Cover) block a stare.
    public static bool InSight(Vector2 from, Vector2 to)
    {
        foreach (RaycastHit2D hit in Physics2D.LinecastAll(from, to))
            if (hit.collider != null && hit.collider.GetComponent<Cover>() != null) return false;
        return true;
    }

    // A pulsing blood-red line from the caster to the player (Drain); follows both, the caller destroys it.
    public static LineRenderer Tether(Transform from, Transform to, Color color)
    {
        GameObject obj = new GameObject("DrainTether");
        RoomArea.Track(obj);
        LineRenderer line = obj.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = color;
        line.endColor = new Color(color.r, color.g, color.b, 0.5f);
        line.widthMultiplier = 0.18f;
        line.sortingOrder = 30;
        obj.AddComponent<TetherFollow>().Set(from, to, line);
        return line;
    }

    public static Vector2 RandomInRoom()
    {
        Rect r = RoomArea.Inside;
        if (r.width > 1000f) return Vector2.zero;
        return new Vector2(Random.Range(r.xMin + 1f, r.xMax - 1f), Random.Range(r.yMin + 1f, r.yMax - 1f));
    }

    // A dry, open spot `min`-`max` away from `from` (the Sanctuary's safe circle), inside the walls.
    public static Vector2 SafeSpotNear(Vector2 from, float min, float max)
    {
        for (int i = 0; i < 40; i++)
        {
            Vector2 p = RoomArea.Clamp(from + Random.insideUnitCircle.normalized * Random.Range(min, max));
            if (Vector2.Distance(p, from) < min * 0.7f) continue;
            if (RoomArea.DeadlyAt(p) != RoomArea.Floor.Safe || RoomArea.Blocked(p, 0.6f)) continue;
            return p;
        }
        // nothing 3-6u away (lava / pits all around): widen the search before giving up
        for (int i = 0; i < 80; i++)
        {
            Vector2 p = RoomArea.Clamp(from + Random.insideUnitCircle * (max + 4f));
            if (RoomArea.DeadlyAt(p) == RoomArea.Floor.Safe && !RoomArea.Blocked(p, 0.6f)) return p;
        }
        return RoomArea.SafeSpot(from);
    }

    public static float DistanceToLine(Vector2 p, Vector2 from, Vector2 dir, float length)
    {
        float t = Mathf.Clamp(Vector2.Dot(p - from, dir), 0f, length);
        return Vector2.Distance(p, from + dir * t);
    }

    // The skill's own frames, else a SkillEffects list by name ("rockSpikes", "iceRing"...).
    public static Sprite[] Frames(MonsterSkill s)
    {
        if (s.fx != null && s.fx.Length > 0) return s.fx;
        SkillEffects effects = WeaponSkill.Effects;
        if (effects == null || string.IsNullOrEmpty(s.effect)) return null;
        System.Reflection.FieldInfo field = typeof(SkillEffects).GetField(s.effect);
        return field != null ? field.GetValue(effects) as Sprite[] : null;
    }

    // ---------------------------------------------------------------- drawing

    public static SpriteRenderer Flat(Transform parent, Sprite sprite, Color color)
    {
        GameObject go = new GameObject("Shape");
        go.transform.SetParent(parent, false);
        SpriteRenderer r = go.AddComponent<SpriteRenderer>();
        r.sprite = sprite;
        r.color = color;
        r.sortingOrder = -1;   // on the floor, under the characters
        RoomManager rooms = Object.FindAnyObjectByType<RoomManager>();
        if (rooms != null && rooms.glowMaterial != null) r.sharedMaterial = rooms.glowMaterial;
        return r;
    }

    public static Color Tint(Color c, float alpha)
    {
        Color warm = c == Color.white ? new Color(1f, 0.25f, 0.2f, 1f) : c;
        return new Color(warm.r, warm.g, warm.b, alpha);
    }

    public static Sprite Disc()
    {
        if (disc != null) return disc;
        const int n = 64;
        Texture2D tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f)) / (n / 2f);
            float a = d > 1f ? 0f : d > 0.88f ? 1f : 0.45f + 0.35f * d;   // bright rim, softer middle
            tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
        }
        tex.Apply();
        disc = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return disc;
    }

    public static Sprite Bar()
    {
        if (bar != null) return bar;
        Texture2D tex = new Texture2D(4, 4, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
        for (int y = 0; y < 4; y++) for (int x = 0; x < 4; x++) tex.SetPixel(x, y, Color.white);
        tex.Apply();
        bar = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4);
        return bar;
    }
}

// A projectile from a monster skill: loops its frames, flies straight, hurts the player, eaten by cover.
public class MonsterProjectile : MonoBehaviour
{
    private MonsterSkill skill;
    private Sprite[] frames;
    private Vector2 direction;
    private float travelled, maxRange, timer;
    private SpriteRenderer look;

    public static void Fire(Vector2 from, Vector2 direction, MonsterSkill s, Sprite[] frames, float range)
    {
        GameObject go = new GameObject("MonsterShot");
        go.transform.position = from;
        go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        go.transform.localScale = Vector3.one * Mathf.Max(0.2f, s.fxScale);
        MonsterProjectile p = go.AddComponent<MonsterProjectile>();
        p.skill = s;
        p.frames = frames;
        p.direction = direction.normalized;
        p.maxRange = range;
        p.look = go.AddComponent<SpriteRenderer>();
        p.look.sortingOrder = 6;
        p.look.color = s.color;
        p.look.sprite = frames != null && frames.Length > 0 ? frames[0] : MonsterSkillFX.Disc();
        if (frames == null || frames.Length == 0) go.transform.localScale = Vector3.one * 0.35f;
        RoomManager rooms = FindAnyObjectByType<RoomManager>();
        if (rooms != null && rooms.glowMaterial != null) p.look.sharedMaterial = rooms.glowMaterial;
        CircleCollider2D hit = go.AddComponent<CircleCollider2D>();
        hit.isTrigger = true;
        hit.radius = 0.25f / go.transform.localScale.x;
        Rigidbody2D body = go.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        RoomArea.Track(go);
    }

    void Update()
    {
        float step = skill.speed * Time.deltaTime;
        transform.position += (Vector3)(direction * step);
        travelled += step;
        if (skill.fxSpin) look.transform.Rotate(0f, 0f, 720f * Time.deltaTime);
        if (frames != null && frames.Length > 1)
        {
            timer += Time.deltaTime;
            look.sprite = frames[Mathf.FloorToInt(timer * skill.fps) % frames.Length];
        }
        if (travelled > maxRange || !RoomArea.Inside.Contains(transform.position)) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Cover>() != null) { Destroy(gameObject); return; }
        if (!other.CompareTag("Player")) return;
        MonsterSkillFX.HitPlayer(other.transform, skill);
        Destroy(gameObject);
    }
}

// A lingering cloud (poison, curse): ticks damage + the element's side effect while you stand in it.
public class TetherFollow : MonoBehaviour
{
    private Transform a, b;
    private LineRenderer line;

    public void Set(Transform from, Transform to, LineRenderer l) { a = from; b = to; line = l; }

    void LateUpdate()
    {
        if (a == null || b == null) { Destroy(gameObject); return; }
        line.SetPosition(0, a.position + Vector3.up * 0.8f);
        line.SetPosition(1, b.position);
        line.widthMultiplier = 0.14f + 0.08f * Mathf.Sin(Time.time * 20f);
    }
}

public class SkillCloud : MonoBehaviour
{
    public MonsterSkill skill;
    public Sprite[] frames;
    private float age, tick;
    private SpriteRenderer look;

    void Start()
    {
        look = gameObject.AddComponent<SpriteRenderer>();
        look.sortingOrder = 5;
        look.sprite = frames != null && frames.Length > 0 ? frames[0] : MonsterSkillFX.Disc();
        look.color = new Color(skill.color.r, skill.color.g, skill.color.b, 0.8f);
        transform.localScale = Vector3.one * (frames != null && frames.Length > 0 ? skill.fxScale : skill.radius * 2f);
    }

    void Update()
    {
        age += Time.deltaTime;
        float life = Mathf.Max(1f, skill.status);
        if (age >= life) { Destroy(gameObject); return; }
        if (frames != null && frames.Length > 1) look.sprite = frames[Mathf.FloorToInt(age * skill.fps) % frames.Length];
        float fade = Mathf.Clamp01((life - age) / 0.6f) * Mathf.Clamp01(age / 0.3f);
        look.color = new Color(look.color.r, look.color.g, look.color.b, 0.8f * fade);

        tick -= Time.deltaTime;
        if (tick > 0f) return;
        tick = 0.5f;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null || Vector2.Distance(player.transform.position, transform.position) > skill.radius) return;
        PlayerHealth health = player.GetComponent<PlayerHealth>();
        if (health != null) health.TakeDamage(Mathf.Max(1, skill.damage / 3), skill.element);
        PlayerAilments.On(player).Apply(MonsterSkillFX.AilmentOf(skill.element), 1f, Mathf.Max(1, skill.damage / 8));
    }
}

public enum Ailment { None, Burn, Chill, Poison, Stun, Fear, Slow, Stone, Freeze, Possess }

// Side effects monster skills put on the hero: Burn / Poison tick damage, Chill / Slow / Fear slow you,
// Stun / Stone stop you (Stone also greys you out). Only writes PlayerController.speedMultiplier while
// something is active, so swamps and the gaze lanes keep working.
public class PlayerAilments : MonoBehaviour
{
    private readonly float[] left = new float[System.Enum.GetValues(typeof(Ailment)).Length];   // one per Ailment (Freeze/Possess were past the end)
    private int tickDamage;
    private float tick;
    private bool controlling;
    private PlayerController controller;
    private PlayerHealth health;
    private SpriteRenderer[] looks;
    private Color[] oldColors;

    public static PlayerAilments On(GameObject player)
    {
        PlayerAilments a = player.GetComponent<PlayerAilments>();
        return a != null ? a : player.AddComponent<PlayerAilments>();
    }

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        health = GetComponent<PlayerHealth>();
    }

    // Knock-back: shoved `distance` along `push` over 0.2 s, stopped by walls and props.
    public void Knock(Vector2 push, float distance)
    {
        if (push.sqrMagnitude < 0.001f) push = Vector2.down;
        knockDir = push.normalized;
        knockLeft = Mathf.Max(0.05f, distance);
        if (health != null) DamagePopup.ShowAbove(health, "KNOCKED BACK", new Color(1f, 0.85f, 0.6f, 1f));
    }

    // Hook: dragged `distance` toward the puller (same slide as a knock-back, other popup).
    public void Pull(Vector2 toward, float distance)
    {
        if (toward.sqrMagnitude < 0.001f) return;
        knockDir = toward.normalized;
        knockLeft = Mathf.Max(0.05f, distance);
        if (health != null) DamagePopup.ShowAbove(health, "HOOKED!", new Color(0.8f, 0.85f, 1f, 1f));
    }

    // Airborne: launched up for `seconds` (can't move), lands with a thud.
    public void Launch(float seconds)
    {
        airTime = Mathf.Max(0.3f, seconds);
        airLeft = airTime;
        Apply(Ailment.Stun, airTime, 0);
        if (health != null) DamagePopup.ShowAbove(health, "AIRBORNE!", new Color(1f, 1f, 0.7f, 1f));
        if (body == null) body = GetComponentInChildren<HeroSpriteAnimator>(true) != null ? GetComponentInChildren<HeroSpriteAnimator>(true).transform : null;
        if (body != null) bodyBaseY = body.localPosition.y;
    }

    private Vector2 knockDir;
    private float knockLeft, airLeft, airTime, bodyBaseY;
    private Transform body;

    private void MoveBody()
    {
        if (knockLeft > 0f)
        {
            float step = Mathf.Min(knockLeft, 14f * Time.deltaTime);
            knockLeft -= step;
            Vector2 next = RoomArea.Clamp((Vector2)transform.position + knockDir * step);
            if (RoomArea.Blocked(next + Vector2.down * 0.45f, 0.25f)) knockLeft = 0f;
            else transform.position = new Vector3(next.x, next.y, transform.position.z);
        }
        if (airLeft > 0f)
        {
            airLeft -= Time.deltaTime;
            float t = 1f - Mathf.Max(0f, airLeft) / airTime;
            if (body != null)
            {
                Vector3 p = body.localPosition;
                body.localPosition = new Vector3(p.x, bodyBaseY + Mathf.Sin(t * Mathf.PI) * 1.6f / Mathf.Max(0.01f, transform.lossyScale.y), p.z);
            }
            if (airLeft <= 0f)
            {
                if (body != null) body.localPosition = new Vector3(body.localPosition.x, bodyBaseY, body.localPosition.z);
                CameraFollow.Shake(0.12f, 0.15f);
                MonsterSkillFX.Puff(WeaponSkill.Effects?.dust2, (Vector2)transform.position + Vector2.down * 0.45f, 1f);
            }
        }
    }

    private float hardImmuneUntil, lastImmunePopup, curseCheck;

    public bool Has(Ailment ailment) => left[(int)ailment] > 0f;

    // A healing herb (or anything else) ends an ailment at once.
    public void Cure(Ailment ailment)
    {
        left[(int)ailment] = 0f;
        if (ailment == Ailment.Poison) poisonStacks = 0;
    }

    // Possession (Grave Reaper): your soul is pulled out - you can't move, your body drifts toward the reaper,
    // spirit wisps leave you; when it ends you're MARKED FOR DEATH for `MarkSeconds` (+25% damage taken).
    public const float MarkDamage = 1.25f, MarkSeconds = 6f;
    private Vector2 possessor;
    private float markedUntil, wispTimer;
    private bool wasPossessed;
    public bool Marked => Time.time < markedUntil;
    public void ClearMark() => markedUntil = 0f;   // Babaylan's cleanse

    public void Possess(Vector2 by, float seconds)
    {
        if (Time.time < hardImmuneUntil || left[(int)Ailment.Possess] > 0f) return;
        possessor = by;
        Apply(Ailment.Possess, seconds, 0);
    }

    private void UpdatePossession()
    {
        bool now = left[(int)Ailment.Possess] > 0f;
        if (now)
        {
            Vector2 here = transform.position;
            Vector2 to = possessor - here;
            if (to.magnitude > 1.2f)
            {
                Vector2 next = RoomArea.Clamp(here + to.normalized * 1.6f * Time.deltaTime);
                if (!RoomArea.Blocked(next + Vector2.down * 0.45f, 0.25f)) transform.position = new Vector3(next.x, next.y, transform.position.z);
            }
            wispTimer -= Time.deltaTime;
            if (wispTimer <= 0f && WeaponSkill.Effects != null)
            {
                wispTimer = 0.15f;
                EffectPlayer.Play(WeaponSkill.Effects.spiritRise, here + Random.insideUnitCircle * 0.4f, 0f, 0.7f, 14f,
                                  color: new Color(0.75f, 0.55f, 1f, 1f));
            }
        }
        else if (wasPossessed)
        {
            markedUntil = Time.time + MarkSeconds;
            if (health != null) DamagePopup.ShowAbove(health, "MARKED FOR DEATH", new Color(0.85f, 0.4f, 1f, 1f));
        }
        wasPossessed = now;
        if (Marked && WeaponSkill.Effects != null && Random.value < 0.05f)
            EffectPlayer.Play(WeaponSkill.Effects.sparkle, (Vector2)transform.position + Vector2.up * 0.9f, 0f, 0.5f, 14f,
                              color: new Color(0.8f, 0.4f, 1f, 1f));
    }

    public int PoisonStacks => poisonStacks;
    private int poisonStacks;

    // maxStacks > 1 (Duwende): every poison hit adds a stack, up to maxStacks - each stack hurts more and slows more.
    public void Apply(Ailment ailment, float seconds, int damagePerTick, int maxStacks = 1)
    {
        if (ailment == Ailment.None || seconds <= 0f) return;
        // The Babaylan can't be poisoned (her blood is too pure - same rule as the poison swamps).
        if (ailment == Ailment.Poison)
        {
            BabaylanSkill babaylan = GetComponent<BabaylanSkill>();
            if (babaylan != null && babaylan.enabled)
            {
                if (health != null && Time.time - lastImmunePopup > 1.5f)
                {
                    lastImmunePopup = Time.time;
                    DamagePopup.ShowAbove(health, "IMMUNE", new Color(0.6f, 1f, 0.6f, 1f));
                }
                return;
            }
        }
        int i = (int)ailment;
        // Hard control (stun / stone) can't chain: after one wears off you get 1.5 s to move before the next
        // (several Medusas / helpers used to keep the hero locked).
        bool hard = ailment == Ailment.Stun || ailment == Ailment.Stone || ailment == Ailment.Freeze || ailment == Ailment.Possess;
        if (hard)
        {
            if (Time.time < hardImmuneUntil) return;
            if (left[i] > 0f) return;   // no stacking a running stun longer
        }
        bool fresh = left[i] <= 0f;
        left[i] = Mathf.Max(left[i], seconds);
        if (ailment == Ailment.Burn || ailment == Ailment.Poison) tickDamage = Mathf.Max(tickDamage, damagePerTick);
        if (ailment == Ailment.Poison)
        {
            int before = poisonStacks;
            poisonStacks = maxStacks > 1 ? Mathf.Min(maxStacks, (fresh ? 0 : Mathf.Max(1, poisonStacks)) + 1) : Mathf.Max(1, poisonStacks);
            if (poisonStacks > 1 && poisonStacks != before && health != null)
            {
                DamagePopup.ShowAbove(health, "POISON x" + poisonStacks, new Color(0.45f, 1f, 0.3f, 1f));
                fresh = false;
            }
        }
        if (fresh && health != null) DamagePopup.ShowAbove(health, Word(ailment), Colour(ailment));
        if ((ailment == Ailment.Stone || ailment == Ailment.Freeze || ailment == Ailment.Possess) && looks == null)
        {
            // Stone greys you, Freeze turns you ice-blue (+ an ice burst around you), Possess ghostly violet
            bool ice = ailment == Ailment.Freeze;
            Color tint = ice ? new Color(0.55f, 0.8f, 1f) : ailment == Ailment.Possess ? new Color(0.7f, 0.55f, 1f) : new Color(0.6f, 0.6f, 0.58f);
            looks = GetComponentsInChildren<SpriteRenderer>();
            oldColors = new Color[looks.Length];
            for (int k = 0; k < looks.Length; k++) { oldColors[k] = looks[k].color; looks[k].color = new Color(tint.r, tint.g, tint.b, oldColors[k].a); }
            ScreenFlash.Flash(ice ? new Color(0.6f, 0.85f, 1f, 0.35f) : new Color(0.7f, 0.7f, 0.6f, 0.3f), 0.3f);
            SkillEffects fx = WeaponSkill.Effects;
            if (ice && fx != null) EffectPlayer.Play(fx.iceBurst, transform.position, 0f, 1.1f, 14f);
        }
    }

    void Update()
    {
        MoveBody();
        UpdatePossession();
        float speed = 1f;
        bool any = false;
        for (int i = 1; i < left.Length; i++)
        {
            if (left[i] <= 0f) continue;
            left[i] -= Time.deltaTime;
            if (left[i] <= 0f && (i == (int)Ailment.Stun || i == (int)Ailment.Stone || i == (int)Ailment.Freeze || i == (int)Ailment.Possess)) hardImmuneUntil = Time.time + 1.5f;
            any = true;
            switch ((Ailment)i)
            {
                case Ailment.Chill: speed = Mathf.Min(speed, 0.6f); break;
                case Ailment.Poison: speed = Mathf.Min(speed, poisonStacks >= 3 ? 0.55f : poisonStacks == 2 ? 0.7f : 0.85f); break;
                case Ailment.Fear: speed = Mathf.Min(speed, 0.5f); break;
                case Ailment.Slow: speed = Mathf.Min(speed, 0.7f); break;
                case Ailment.Stun: case Ailment.Stone: case Ailment.Freeze: case Ailment.Possess: speed = 0f; break;
            }
        }

        if (left[(int)Ailment.Stone] <= 0f && left[(int)Ailment.Freeze] <= 0f && left[(int)Ailment.Possess] <= 0f && looks != null)
        {
            for (int k = 0; k < looks.Length; k++) if (looks[k] != null) looks[k].color = oldColors[k];
            looks = null;
        }

        // The curse poison ends with its caster: once no boss is alive (you won), you're cured.
        if (left[(int)Ailment.Poison] > 100f)
        {
            curseCheck -= Time.deltaTime;
            if (curseCheck <= 0f)
            {
                curseCheck = 1f;
                bool bossAlive = false;
                foreach (EnemyHealth e in FindObjectsByType<EnemyHealth>())
                    if (e.currentHealth > 0 && (e.IsBoss || e.isElite)) { bossAlive = true; break; }
                if (!bossAlive)
                {
                    left[(int)Ailment.Poison] = 0f;
                    poisonStacks = 0;
                    if (health != null) DamagePopup.ShowAbove(health, "CURSE LIFTED", new Color(0.6f, 1f, 0.6f, 1f));
                }
            }
        }

        if (left[(int)Ailment.Burn] > 0f || left[(int)Ailment.Poison] > 0f)
        {
            tick -= Time.deltaTime;
            if (tick <= 0f && health != null)
            {
                tick = 0.5f;
                // A curse poison (set for 100+ s, the Duwende's) eats through your blink: real damage every tick.
                // each poison stack past the first adds half the tick again (x3 stacks = double)
                int dmg = left[(int)Ailment.Poison] > 0f && poisonStacks > 1
                    ? Mathf.RoundToInt(tickDamage * (1f + 0.5f * (poisonStacks - 1))) : tickDamage;
                if (left[(int)Ailment.Poison] > 100f) health.Drain(dmg);
                else health.TakeDamage(dmg);
            }
        }
        else { tickDamage = 0; poisonStacks = 0; }

        if (controller == null) return;
        if (any) { controller.speedMultiplier = speed; controlling = true; }
        else if (controlling) { controller.speedMultiplier = 1f; controlling = false; }
    }

    private static string Word(Ailment a)
    {
        switch (a)
        {
            case Ailment.Burn: return "BURN";
            case Ailment.Chill: return "CHILLED";
            case Ailment.Poison: return "POISONED";
            case Ailment.Stun: return "STUN";
            case Ailment.Fear: return "FEAR";
            case Ailment.Slow: return "SLOWED";
            case Ailment.Freeze: return "FROZEN!";
            case Ailment.Possess: return "POSSESSED!";
            default: return "PETRIFIED!";
        }
    }

    private static Color Colour(Ailment a)
    {
        switch (a)
        {
            case Ailment.Burn: return new Color(1f, 0.5f, 0.2f, 1f);
            case Ailment.Chill: return new Color(0.6f, 0.85f, 1f, 1f);
            case Ailment.Poison: return new Color(0.55f, 0.95f, 0.35f, 1f);
            case Ailment.Stun: return new Color(1f, 0.95f, 0.4f, 1f);
            case Ailment.Fear: return new Color(0.75f, 0.55f, 1f, 1f);
            case Ailment.Slow: return new Color(0.8f, 0.7f, 0.5f, 1f);
            case Ailment.Freeze: return new Color(0.55f, 0.85f, 1f, 1f);
            case Ailment.Possess: return new Color(0.75f, 0.55f, 1f, 1f);
            default: return new Color(0.8f, 0.8f, 0.75f, 1f);
        }
    }
}
