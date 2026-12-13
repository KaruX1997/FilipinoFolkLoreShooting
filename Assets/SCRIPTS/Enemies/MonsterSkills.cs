using System.Collections;
using UnityEngine;

// What a monster skill does. Every one warns first (red circle / line on the floor) so you can dodge.
// What a hit does to your body on top of the damage (Minotaur's charge knocks you back, slams launch you...).
public enum SkillControl { None, Knock, Stun, Airborne, Freeze, Possess }   // Possess = soul pulled out: dragged to the caster `power` s, then marked   // Freeze = stuck in ice for `power` s

public enum SkillKind
{
    Shot,     // `count` projectiles in a `spread`° fan at you (360 = a ring)
    Breath,   // a cone of short-range flames / frost for ~0.8 s
    Charge,   // a line warns, then it dashes along it up to `range`
    Leap,     // a circle warns where you stand, it jumps there and slams (`radius`)
    Nova,     // a ring around itself warns, then bursts (scream, explosion)
    Cloud,    // a circle warns where you stand, then a cloud lingers `status` s (tick damage + slow)
    Rain,     // `count` circles around you, then each is struck from above
    Gaze,     // stares at you: if you're in sight (not behind cover) after the warning -> petrified `status` s
    Lash,     // a line warns, then the whole line is hit at once (vine whip, long slash)
    Ambush,   // hides, moves under you, bursts up (`radius`)
    // Boss ultimates (`ultimate` = true): channel `windup` with a splash card, then:
    Doom,     // can't be dodged: strikes you wherever you are (`count` strikes for the look, one hit)
    Sanctuary,// the whole room is hit, except inside one safe circle (`radius`) - run into it
    Field,    // `count` strikes spread over the whole room (+ one on you)
    Drain,    // a blood tether: every 0.5 s for `power` s steals `damage` HP (unblockable) and heals the boss x`selfHeal`
    Quake,    // `count` ground slams in a row, each a bigger ring around the boss (`radius` + 1.2 per slam)
    Hook,     // a chain flies at you and yanks you to the boss, then a scythe sweep (`radius`) around it
    Summon,   // calls `count` small `summon` monsters around itself (max `maxAlive` alive at once)
    Rally,    // a war-cry: every monster within `radius` moves x`power` faster for `status` s (Orc Captain)
    Guard,    // raises its shield: takes half damage for `power` s (Armored Skeleton)
}

// A boss's summoned helper: dies when its master dies (so the room can clear).
public class Summoned : MonoBehaviour
{
    public EnemyHealth master;

    public static int AliveOf(EnemyHealth master)
    {
        int n = 0;
        foreach (Summoned s in FindObjectsByType<Summoned>()) if (s.master == master) n++;
        return n;
    }

    void Update()
    {
        if (master != null && master.currentHealth > 0) return;
        EnemyHealth me = GetComponent<EnemyHealth>();
        enabled = false;
        if (me != null) { me.hpFloor = 0; me.TakeDamage(999999); }
    }
}

// How an ultimate can be beaten (learned by dying to it - after a death the card shows `hint`).
public enum SkillCounter
{
    None,
    Break,     // hit the boss for `counterValue` of its max HP during the channel -> interrupted + stunned
    Cover,     // be behind a rock / pillar / statue (Cover) when it lands
    Close,     // be within `counterValue` u of the boss when it lands (it backfires on the boss)
    Far,       // be more than `counterValue` u away when it lands
}

// One monster skill (written into the prefab by Tools/monster_import.py from the monster's own sheets).
[System.Serializable]
public class MonsterSkill
{
    public string name;
    public SkillKind kind;
    public Sprite[] frames;        // the monster's cast pose (its own sheet; empty = attack frames)
    public Sprite[] fx;            // projectile / cloud / impact frames from its pack (empty = `effect`)
    public string effect;          // else a SkillEffects list by field name (e.g. "rockSpikes", "iceRing")
    public float fxScale = 1f;
    public bool fxSpin;            // projectiles spin (thrown weapons)
    public Color color = Color.white;
    public float fps = 12f;
    public float cooldown = 7f;
    public float range = 6f;
    public float windup = 0.7f;
    public int damage = 15;
    public int count = 1;
    public float spread = 30f;
    public float radius = 1.5f;
    public float speed = 7f;
    public Element element;
    public float status = 1.5f;    // seconds of the side effect (burn, chill, poison, petrify, fear)
    public SkillControl control;   // knock back / stun / launch into the air
    public float power = 2f;       // knock distance (u) or stun / airborne seconds
    public string extra;           // more SkillEffects layered on every impact, comma separated ("earthBurst,dust2")
    public float shake = 0.15f;    // camera shake on impact
    public Color flash = new Color(0f, 0f, 0f, 0f);   // screen flash on impact (alpha 0 = none)
    public int repeat;             // cast again this many times right after (re-aims each time)
    public bool trail;             // a Charge leaves its fx / extra along the path
    public bool ultimate;          // the boss's special: channel + splash card, used below 75% HP on its own timer
    public float selfHeal;         // part of its max HP the boss gets back when this hits (Dracula)
    public float every;            // ultimate: seconds between casts (0 = the normal 20 / 15)
    public GameObject summon;      // Summon: the helper prefab
    public int maxAlive = 4;
    public int stacks;             // poison: hits stack up to this many (Duwende 3), more damage + slow each
    public bool flies;             // the caster rises into the air during the channel; its shadow (`counterValue` u) is safe
    public float shrink;           // Sanctuary repeats: safe circle shrinks by this part each wave
    public float onlyBelow = 1f;   // ultimate: not used until the boss is below this part of its HP (Dracula 0.5)
    public SkillCounter counter;   // how to beat the ultimate
    public float counterValue = 0.08f;
    public string hint;            // shown on the ultimate's card once you've died in this stage
    // Elites + normal monsters (2026-12-13):
    public bool eliteOnly;         // only used when this monster spawned as the room's Elite (Elite_Orc1 is also a mob)
    public bool signature;         // the Elite's big move: a short glowing channel first (Break = hit it hard to stop it),
                                   // and like an ultimate its side effect lands through your hurt blink
    public bool onDeath;           // not cast: fires where it dies (slime puddle, exploding ember)
    public bool cureSprout;        // a curse: a healing sprout grows a few steps away (walk into it to cure)
    public int fromStage;          // only used from this stage on (Minokawa / dragons in the Curse Land, stage 12)
}

// Monster skills: picks a ready skill when you're in range and not too often, freezes the monster while it
// casts, plays its cast frames, warns, then hits. Bosses cast 30% faster below half HP.
// Stunned / frozen monsters (EnemyStatus) can't cast.
public class MonsterSkills : MonoBehaviour
{
    public MonsterSkill[] skills;
    public float firstDelay = 2.5f;   // after it notices you
    public float gap = 2f;            // at least this long between two skills
    // Aura (Santelmo): standing within auraRadius hurts every 0.5 s (your invincibility blink still spaces it).
    public float auraRadius;
    public int auraDamage;
    public Element auraElement;
    public Color auraColor = new Color(1f, 0.5f, 0.15f, 1f);
    private SpriteRenderer auraRing;
    private float auraTick;

    private EnemyChase chase;
    private EnemyHealth health;
    private EnemySpriteAnimator look;
    private Transform player;
    private float[] ready;
    private float nextAny;
    private bool started;

    public bool Casting { get; private set; }

    void Start()
    {
        chase = GetComponent<EnemyChase>();
        health = GetComponent<EnemyHealth>();
        look = GetComponentInChildren<EnemySpriteAnimator>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        player = p != null ? p.transform : null;
        ready = new float[skills != null ? skills.Length : 0];
        for (int i = 0; i < ready.Length; i++) ready[i] = skills[i].ultimate ? 0f : Random.Range(0f, skills[i].cooldown * 0.5f);
    }

    void Update()
    {
        UpdateAura();
        if (Casting || player == null || skills == null || skills.Length == 0) return;
        if (chase != null && !chase.IsAware) return;
        if (!started)
        {
            started = true;
            nextAny = Time.time + firstDelay;
            nextUltimate = Time.time + FirstUltimate;
            if (UltimateIndex() >= 0 && health != null) health.hpFloor = Mathf.CeilToInt(health.maxHealth * Gates[0]);
            return;
        }
        WatchGates();
        // A boss waiting at its HP floor casts even through a stun (it can't be held off forever).
        bool forced = gatePending && Time.time - gateSince > 4f;
        if (Time.time < nextAny || (Stopped() && !forced)) return;

        float distance = Vector2.Distance(transform.position, player.position);
        // The ultimate comes first: on its timer, or at once when the boss hits its 50% / 10% floor.
        int u = UltimateIndex();
        bool low = u >= 0 && health != null && health.currentHealth <= health.maxHealth * skills[u].onlyBelow;
        if (u >= 0 && (gatePending || (low && Time.time >= nextUltimate)))
        {
            nextAny = Time.time + gap + 1f;
            StartCoroutine(CastUltimate(skills[u]));
            return;
        }
        int pick = -1, seen = 0;
        for (int i = 0; i < skills.Length; i++)
        {
            if (skills[i].ultimate || skills[i].onDeath || Time.time < ready[i] || distance > skills[i].range) continue;
            if (skills[i].eliteOnly && (health == null || !health.isElite)) continue;
            if (skills[i].fromStage > 0 && ElementChart.CurrentStage < skills[i].fromStage) continue;
            if (skills[i].kind == SkillKind.Summon && (skills[i].summon == null || Summoned.AliveOf(health) >= skills[i].maxAlive)) continue;
            seen++;
            if (Random.Range(0, seen) == 0) pick = i;   // a fair random pick among the ready ones
        }
        if (pick < 0) return;

        float rate = Enraged ? 0.7f : 1f;
        ready[pick] = Time.time + skills[pick].cooldown * rate;
        nextAny = Time.time + gap * rate;
        StartCoroutine(CastAll(skills[pick]));
    }

    private IEnumerator CastAll(MonsterSkill s)
    {
        for (int i = 0; i <= Mathf.Max(0, s.repeat); i++)
        {
            if (player == null || this == null || interrupted) yield break;
            yield return Cast(s, i > 0);
        }
    }

    // Ultimate timing (2026-12-13, user): first one 12 s after the boss notices you, then every 20 s (15 s below
    // half HP) - and always once at 50% and once at 10% HP: the boss can't lose HP past those points until it has
    // cast it (EnemyHealth.hpFloor), so bursting it down never skips the ultimate.
    public const float FirstUltimate = 12f, UltimateEvery = 20f, UltimateEveryEnraged = 15f;
    private static readonly float[] Gates = { 0.5f, 0.1f };
    private float nextUltimate, gateSince;
    private int gateIndex;
    private bool gatePending;

    // Debug key 9: a boss above 10% HP drops straight to 10% and casts its last ultimate. False = already
    // there (or no ultimate), so the key kills it.
    public bool DebugToLastGate()
    {
        if (UltimateIndex() < 0 || health == null) return false;
        int tenth = Mathf.CeilToInt(health.maxHealth * Gates[Gates.Length - 1]);
        if (health.currentHealth <= tenth) return false;
        started = true;
        gateIndex = Gates.Length - 1;
        gatePending = false;
        health.currentHealth = tenth;
        health.hpFloor = tenth;
        if (health.healthBar != null) health.healthBar.UpdateBar(health.currentHealth, health.maxHealth);
        return true;
    }

    private void UpdateAura()
    {
        if (auraRadius <= 0f || auraDamage <= 0) return;
        if (auraRing == null)
        {
            GameObject ring = new GameObject("Aura");
            ring.transform.SetParent(transform, false);
            auraRing = ring.AddComponent<SpriteRenderer>();
            auraRing.sprite = MonsterSkillFX.Disc();
            auraRing.sortingOrder = -1;
            RoomManager rm = FindAnyObjectByType<RoomManager>();
            if (rm != null && rm.glowMaterial != null) auraRing.material = rm.glowMaterial;
        }
        // keep the ring auraRadius wide in world units whatever the monster's scale
        Vector3 ls = transform.lossyScale;
        float size = auraRadius * 2f / Mathf.Max(0.01f, auraRing.sprite.bounds.size.x);
        auraRing.transform.localScale = new Vector3(size / Mathf.Max(0.01f, ls.x), size / Mathf.Max(0.01f, ls.y), 1f);
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 5f);
        auraRing.color = new Color(auraColor.r, auraColor.g, auraColor.b, 0.12f + 0.1f * pulse);

        if (player == null || health == null || health.currentHealth <= 0) return;
        auraTick -= Time.deltaTime;
        if (auraTick > 0f) return;
        auraTick = 0.5f;
        if (Vector2.Distance(player.position, transform.position) > auraRadius) return;
        PlayerHealth ph = player.GetComponent<PlayerHealth>();
        if (ph != null) ph.TakeDamage(auraDamage, auraElement);
        if (WeaponSkill.Effects != null) EffectPlayer.Play(WeaponSkill.Effects.flames1, player.position, 0f, 0.6f, 16f, color: auraColor);
    }

    private int UltimateIndex()
    {
        if (skills == null) return -1;
        for (int i = 0; i < skills.Length; i++) if (skills[i].ultimate) return i;
        return -1;
    }

    private void WatchGates()
    {
        if (gatePending || health == null || health.hpFloor <= 0 || gateIndex >= Gates.Length) return;
        if (health.currentHealth > health.hpFloor) return;
        gatePending = true;
        gateSince = Time.time;
    }

    private IEnumerator CastUltimate(MonsterSkill s)
    {
        bool fromGate = gatePending;
        yield return CastAll(s);
        nextUltimate = Time.time + (s.every > 0f ? s.every * (Enraged ? 0.8f : 1f) : (Enraged ? UltimateEveryEnraged : UltimateEvery));
        if (fromGate)
        {
            gatePending = false;
            gateIndex++;
            if (health != null) health.hpFloor = gateIndex < Gates.Length ? Mathf.CeilToInt(health.maxHealth * Gates[gateIndex]) : 0;
        }
    }

    private bool Enraged => health != null && health.IsBoss && health.currentHealth < health.maxHealth / 2;
    private bool Stopped() => chase != null && chase.speedMultiplier <= 0f;

    // The sound of a monster skill going off (bosses and elites louder than normal monsters).
    private void SkillSound(MonsterSkill s)
    {
        float v = health != null && (health.IsBoss || health.isElite) ? 0.85f : 0.45f;
        switch (s.kind)
        {
            case SkillKind.Shot: case SkillKind.Breath: case SkillKind.Rain:
                if (s.element != Element.None) GameAudio.PlayElement(s.element, v); else GameAudio.Play(Sfx.MagicCast, v);
                break;
            case SkillKind.Charge: case SkillKind.Lash: GameAudio.Play(Sfx.SwordSwing, v, 0.7f); break;
            case SkillKind.Leap: case SkillKind.Nova: case SkillKind.Quake: case SkillKind.Field:
            case SkillKind.Doom: case SkillKind.Sanctuary:
                GameAudio.Play(Sfx.Explosion, v, 0.85f, 0.1f);
                if (s.element != Element.None) GameAudio.PlayElement(s.element, v * 0.6f);
                break;
            case SkillKind.Cloud: case SkillKind.Drain: GameAudio.Play(Sfx.Poison, v); break;
            case SkillKind.Gaze: GameAudio.Play(Sfx.Sparkle, v, 0.7f); break;
            case SkillKind.Hook: GameAudio.Play(Sfx.SwordClash, v, 0.8f); break;
            case SkillKind.Summon: GameAudio.Play(Sfx.Teleport, v, 0.8f); break;
            case SkillKind.Rally: case SkillKind.Ambush: GameAudio.Play(Sfx.MonsterGrowl, v); break;
            case SkillKind.Guard: GameAudio.Play(Sfx.ShieldBlock, v, 0.8f); break;
            default: GameAudio.Play(Sfx.MagicCast, v); break;
        }
    }

    private IEnumerator Cast(MonsterSkill s, bool again = false)
    {
        Casting = true;
        if (chase != null) chase.holdUntil = Time.time + 999f;

        Vector3 target = player.position;
        Vector2 dir = ((Vector2)(target - transform.position)).normalized;
        if (dir == Vector2.zero) dir = Vector2.right;
        float windup = again ? s.windup * 0.6f : s.windup;   // follow-up casts warn shorter
        float pose = Mathf.Max(windup + 0.25f, 0.5f);
        if (look != null) look.PlaySkill(s.frames, pose, s.fps, dir.x);
        interrupted = false;
        if (s.ultimate && !again) yield return Channel(s, windup);
        else if (s.signature && !again) yield return MiniChannel(s, 0.9f);
        if (interrupted)
        {
            if (chase != null) chase.holdUntil = 0f;
            Casting = false;
            yield break;
        }
        else if (!again && health != null && (health.IsBoss || health.isElite) && !string.IsNullOrEmpty(s.name))
            DamagePopup.ShowAt(health.damagePopupPrefab, transform.position + Vector3.up * 2.2f, s.name, new Color(1f, 0.55f, 0.35f, 1f));

        SkillSound(s);
        Sprite[] fx = MonsterSkillFX.Frames(s);
        switch (s.kind)
        {
            case SkillKind.Shot:
                yield return MonsterSkillFX.WarnLine(transform.position, dir, 2.2f, 0.35f, windup, s.color);
                dir = AimAgain(dir);
                for (int i = 0; i < Mathf.Max(1, s.count); i++)
                {
                    float a = s.count <= 1 ? 0f : s.spread >= 359f ? 360f * i / s.count : -s.spread / 2f + s.spread * i / (s.count - 1);
                    MonsterProjectile.Fire(transform.position, Rotate(dir, a), s, fx, s.range * 1.6f);
                }
                break;

            case SkillKind.Breath:
                yield return MonsterSkillFX.WarnCone(transform.position, dir, s.range, s.spread, windup, s.color);
                for (float t = 0f; t < 0.8f; t += 0.07f)
                {
                    float a = Random.Range(-s.spread / 2f, s.spread / 2f);
                    MonsterProjectile.Fire(transform.position + (Vector3)(dir * 0.4f), Rotate(dir, a), s, fx, s.range);
                    yield return new WaitForSeconds(0.07f);
                }
                break;

            case SkillKind.Charge:
            {
                Vector2 from = transform.position;
                Vector2 to = RoomArea.Clamp(from + dir * s.range);
                yield return MonsterSkillFX.WarnLine(from, dir, Vector2.Distance(from, to), s.radius * 2f, windup, s.color);
                bool hit = false;
                Vector2 lastTrail = from;
                float time = Vector2.Distance(from, to) / Mathf.Max(1f, s.speed);
                for (float t = 0f; t < time; t += Time.deltaTime)
                {
                    Vector2 here = transform.position;
                    Vector2 next = Vector2.MoveTowards(here, to, s.speed * Time.deltaTime);
                    if (RoomArea.Blocked(next, 0.25f)) break;   // ran into a tree / rock
                    transform.position = new Vector3(next.x, next.y, transform.position.z);
                    if (!hit && Vector2.Distance(next, player.position) < s.radius + 0.3f) { hit = true; MonsterSkillFX.HitPlayer(player, s, here); HealSelf(s); }
                    if (Random.value < 0.25f) MonsterSkillFX.Puff(WeaponSkill.Effects?.dust, here, 0.8f);
                    if (s.trail && Vector2.Distance(here, lastTrail) > 1.2f) { lastTrail = here; MonsterSkillFX.Splash(here, s, fx, false); }
                    yield return null;
                }
                MonsterSkillFX.Splash(transform.position, s, null, true);
                break;
            }

            case SkillKind.Leap when s.flies:
            {
                // Sky dive (Minokawa): rises out of reach, its shadow follows you, then it crashes down.
                EnemyDamage contact = GetComponent<EnemyDamage>();
                if (contact != null) contact.enabled = false;
                GameObject shadow = new GameObject("DiveShadow");
                RoomArea.Track(shadow);
                SpriteRenderer sh = shadow.AddComponent<SpriteRenderer>();
                sh.sprite = MonsterSkillFX.Disc();
                sh.sortingOrder = -1;
                float d = s.radius * 2f / Mathf.Max(0.01f, sh.sprite.bounds.size.x);
                shadow.transform.localScale = new Vector3(d, d * 0.6f, 1f);
                Vector2 land = player.position;
                float total = Mathf.Max(0.8f, windup);
                Destroy(shadow, total + 1f);   // even if the diver dies mid-air
                for (float t = 0f; t < total; t += Time.deltaTime)
                {
                    if (player == null) break;
                    if (t < total - 0.45f) land = RoomArea.Clamp(Vector2.Lerp(land, player.position, Time.deltaTime * 6f));   // locks on at the end
                    shadow.transform.position = land;
                    float up = Mathf.SmoothStep(0f, 1f, t / (total * 0.4f));
                    if (look != null) look.Hop(up * 3f);
                    bool locked = t >= total - 0.45f;
                    sh.color = locked ? new Color(0.9f, 0.15f, 0.1f, 0.55f) : new Color(0f, 0f, 0f, 0.45f * up);
                    yield return null;
                }
                transform.position = new Vector3(land.x, land.y, transform.position.z);
                for (float t = 0f; t < 0.2f; t += Time.deltaTime)
                {
                    if (look != null) look.Hop(3f * (1f - t / 0.2f));
                    yield return null;
                }
                if (look != null) look.Hop(0f);
                Destroy(shadow);
                if (contact != null) contact.enabled = true;
                MonsterSkillFX.Burst(land, s, fx);
                break;
            }

            case SkillKind.Leap:
            {
                Vector2 land = RoomArea.Clamp(target);
                yield return MonsterSkillFX.WarnCircle(land, s.radius, windup, s.color);
                Vector2 from = transform.position;
                for (float t = 0f; t < 0.4f; t += Time.deltaTime)
                {
                    Vector2 p = Vector2.Lerp(from, land, t / 0.4f);
                    transform.position = new Vector3(p.x, p.y, transform.position.z);
                    if (look != null) look.Hop(Mathf.Sin(t / 0.4f * Mathf.PI) * 1.4f);
                    yield return null;
                }
                if (look != null) look.Hop(0f);
                transform.position = new Vector3(land.x, land.y, transform.position.z);
                MonsterSkillFX.Burst(land, s, fx);
                break;
            }

            case SkillKind.Nova:
                yield return MonsterSkillFX.WarnCircle(transform.position, s.radius, windup, s.color);
                MonsterSkillFX.Burst(transform.position, s, fx);
                break;

            case SkillKind.Cloud:
            {
                Vector2 at = RoomArea.Clamp(target);
                yield return MonsterSkillFX.WarnCircle(at, s.radius, windup, s.color);
                MonsterSkillFX.Cloud(at, s, fx);
                break;
            }

            case SkillKind.Rain:
            {
                Vector2[] spots = new Vector2[Mathf.Max(1, s.count)];
                for (int i = 0; i < spots.Length; i++)
                    spots[i] = RoomArea.Clamp((Vector2)target + (i == 0 ? Vector2.zero : Random.insideUnitCircle * 2.6f));
                for (int i = 0; i < spots.Length; i++) StartCoroutine(MonsterSkillFX.WarnCircle(spots[i], s.radius, windup + i * 0.12f, s.color));
                yield return new WaitForSeconds(windup);
                for (int i = 0; i < spots.Length; i++)
                {
                    MonsterSkillFX.Burst(spots[i], s, fx);
                    yield return new WaitForSeconds(0.12f);
                }
                break;
            }

            case SkillKind.Gaze:
                yield return MonsterSkillFX.WarnCircle(transform.position, 0.9f, windup, s.color);
                if (Vector2.Distance(transform.position, player.position) <= s.range && MonsterSkillFX.InSight(transform.position, player.position))
                {
                    if (fx != null) EffectPlayer.Play(fx, player.position, 0f, s.fxScale, s.fps, color: s.color);
                    MonsterSkillFX.Layers(player.position, s, 0f);
                    MonsterSkillFX.HitPlayer(player, s, transform.position);
                }
                break;

            case SkillKind.Lash:
                yield return MonsterSkillFX.WarnLine(transform.position, dir, s.range, s.radius * 2f, windup, s.color);
                if (MonsterSkillFX.DistanceToLine(player.position, transform.position, dir, s.range) < s.radius + 0.25f)
                    MonsterSkillFX.HitPlayer(player, s, transform.position);
                for (float d = 0.8f; d < s.range; d += 1.1f)
                {
                    Vector2 at = transform.position + (Vector3)(dir * d);
                    float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                    if (fx != null) EffectPlayer.Play(fx, at, angle, s.fxScale, s.fps, color: s.color);
                    MonsterSkillFX.Layers(at, s, angle);
                }
                MonsterSkillFX.Splash(transform.position, s, null, true);
                break;

            case SkillKind.Doom:
            {
                for (int i = 0; i < Mathf.Max(1, s.count); i++)
                {
                    Vector2 at = player.position;
                    MonsterSkillFX.Splash(at, s, fx, true);
                    if (i == 0 && !Countered(s))
                    {
                        MonsterSkillFX.HitPlayer(player, s, transform.position);
                        HealSelf(s);
                        if (s.cureSprout && PlayerAilments.On(player.gameObject).Has(Ailment.Poison)) GrowCureSprout();
                    }
                    yield return new WaitForSeconds(0.18f);
                }
                break;
            }

            case SkillKind.Sanctuary:
                // (the first safe circle was drawn during the channel; a repeat moves it)
                // `shrink`: every repeat the gold circle is smaller and further away (Demon).
                if (!again) wave = 0;
                if (!again && !s.ultimate) yield return new WaitForSeconds(windup);   // Elite version: time to run in
                float safeR = s.radius * Mathf.Pow(1f - s.shrink, wave);
                if (again)
                {
                    safeSpot = MonsterSkillFX.SafeSpotNear(player.position, 3f + wave, 6f + wave);
                    StartCoroutine(MonsterSkillFX.WarnCircle(transform.position, 14f, windup, s.color));
                    yield return MonsterSkillFX.WarnCircle(safeSpot, safeR, windup, new Color(1f, 0.85f, 0.3f, 1f));
                }
                for (int i = 0; i < 12 + 6 * wave; i++) MonsterSkillFX.Splash(MonsterSkillFX.RandomInRoom(), s, fx, i == 0);
                if (s.flash.a > 0f) ScreenFlash.Flash(s.flash, 0.35f);
                if (Vector2.Distance(player.position, safeSpot) > safeR) { MonsterSkillFX.HitPlayer(player, s, transform.position); HealSelf(s); }
                else DamagePopup.ShowAbove(player.GetComponent<PlayerHealth>(), "SAFE!", new Color(1f, 0.9f, 0.4f, 1f));
                wave++;
                break;

            case SkillKind.Hook:
            {
                // the chain flies; Cover in the way (rock, pillar, statue, tomb) catches it
                Vector2 from = transform.position;
                LineRenderer chain = MonsterSkillFX.Tether(transform, player, new Color(0.75f, 0.8f, 0.9f, 1f));
                yield return new WaitForSeconds(0.25f);
                if (chain != null) Destroy(chain.gameObject);
                if (player == null || this == null) break;
                if (!MonsterSkillFX.InSight(from, player.position))
                {
                    DamagePopup.ShowAbove(player.GetComponent<PlayerHealth>(), "DODGED!", new Color(1f, 0.9f, 0.4f, 1f));
                    break;
                }
                PlayerAilments pa = PlayerAilments.On(player.gameObject);
                Vector2 toBoss = (Vector2)transform.position - (Vector2)player.position;
                pa.Pull(toBoss, Mathf.Max(0f, toBoss.magnitude - 1.1f));
                pa.Apply(Ailment.Stun, 0.7f, 0);
                if (WeaponSkill.Effects != null) EffectPlayer.Play(WeaponSkill.Effects.spiritRise, player.position, 0f, 1f, 16f, color: s.color);
                yield return new WaitForSeconds(0.35f);
                if (this == null) yield break;
                MonsterSkillFX.Burst(transform.position, s, fx);
                break;
            }

            case SkillKind.Summon:
            {
                RoomManager rm = FindAnyObjectByType<RoomManager>();
                int n = Mathf.Min(s.count, s.maxAlive - Summoned.AliveOf(health));
                SkillEffects sfx = WeaponSkill.Effects;
                for (int i = 0; i < n; i++)
                    if (sfx != null) EffectPlayer.Play(sfx.spiritRise, transform.position + (Vector3)(Random.insideUnitCircle.normalized * 2f), 0f, 1.2f, 14f, color: s.color);
                if (rm != null && n > 0) rm.SpawnSummons(s.summon, transform.position, n, health);
                break;
            }

            case SkillKind.Rally:
            {
                yield return MonsterSkillFX.WarnCircle(transform.position, s.radius, windup, s.color);
                MonsterSkillFX.Splash(transform.position, s, fx, true);
                foreach (EnemyChase ally in FindObjectsByType<EnemyChase>())
                {
                    if (Vector2.Distance(ally.transform.position, transform.position) > s.radius) continue;
                    ally.Rally(s.power, s.status);
                    if (WeaponSkill.Effects != null)
                        EffectPlayer.Play(WeaponSkill.Effects.spiritRise, ally.transform.position, 0f, 0.8f, 14f, color: s.color);
                    EnemyHealth eh = ally.GetComponent<EnemyHealth>();
                    if (eh != null && ally.gameObject != gameObject)
                        DamagePopup.ShowAt(eh.damagePopupPrefab, ally.transform.position + Vector3.up * 1.4f, "FASTER!", s.color);
                }
                break;
            }

            case SkillKind.Guard:
            {
                if (health != null) health.guardUntil = Time.time + s.power;
                if (health != null) DamagePopup.ShowAt(health.damagePopupPrefab, transform.position + Vector3.up * 1.6f, "GUARD", s.color);
                SpriteRenderer body = look != null ? look.GetComponent<SpriteRenderer>() : null;
                if (chase != null) chase.holdUntil = Time.time + s.power;
                for (float t = 0f; t < s.power; t += Time.deltaTime)
                {
                    if (body != null) body.color = Color.Lerp(look.NormalTint, s.color, 0.35f + 0.25f * Mathf.Sin(t * 10f));
                    if (WeaponSkill.Effects != null && Random.value < 0.05f)
                        EffectPlayer.Play(WeaponSkill.Effects.sparkle, transform.position + (Vector3)(Random.insideUnitCircle * 0.6f), 0f, 0.5f, 14f, color: s.color);
                    yield return null;
                }
                if (body != null) body.color = look.NormalTint;
                break;
            }

            case SkillKind.Drain:
            {
                PlayerHealth ph = player.GetComponent<PlayerHealth>();
                LineRenderer tether = MonsterSkillFX.Tether(transform, player, s.color);
                float until = Time.time + Mathf.Max(1f, s.power);
                if (chase != null) chase.holdUntil = until + 0.2f;
                while (Time.time < until && player != null && ph != null && ph.currentHealth > 0 && this != null && health.currentHealth > 0)
                {
                    if (!s.ultimate && Vector2.Distance(player.position, transform.position) > s.range)
                    {
                        DamagePopup.ShowAbove(ph, "BROKE FREE!", new Color(1f, 0.9f, 0.4f, 1f));
                        break;
                    }
                    ph.Drain(s.damage);
                    int heal = Mathf.RoundToInt(s.damage * Mathf.Max(0f, s.selfHeal));
                    if (heal > 0)
                    {
                        health.Heal(heal);
                        DamagePopup.ShowAt(health.damagePopupPrefab, transform.position + Vector3.up * 1.8f, "+" + heal, new Color(1f, 0.25f, 0.35f, 1f));
                    }
                    SkillEffects sfx = WeaponSkill.Effects;
                    if (sfx != null)
                    {
                        EffectPlayer.Play(sfx.spiritRise, player.position, 0f, 0.9f, 16f, color: s.color);
                        EffectPlayer.Play(sfx.fireBurst2, transform.position, 0f, 0.8f, 16f, color: s.color);
                    }
                    MonsterSkillFX.Layers(player.position, s, 0f);
                    yield return new WaitForSeconds(0.5f);
                }
                if (tether != null) Destroy(tether.gameObject);
                break;
            }

            case SkillKind.Quake:
            {
                int slams = Mathf.Max(1, s.count);
                for (int i = 0; i < slams; i++)
                {
                    float r = s.radius + 1.2f * i;
                    if (look != null && s.frames != null && s.frames.Length > 0) look.PlaySkill(s.frames, 0.5f, s.fps, player.position.x - transform.position.x);
                    yield return MonsterSkillFX.WarnCircle(transform.position, r, i == 0 ? 0.35f : 0.5f, s.color);
                    if (this == null) yield break;
                    // a ring of rubble bursting out of the ground
                    for (int k = 0; k < 10 + 3 * i; k++)
                    {
                        float a = k * Mathf.PI * 2f / (10 + 3 * i);
                        Vector2 at = (Vector2)transform.position + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r * 0.8f;
                        MonsterSkillFX.Splash(at, s, fx, false);
                    }
                    CameraFollow.Shake(s.shake * (1f + 0.3f * i), 0.35f);
                    if (s.flash.a > 0f) ScreenFlash.Flash(s.flash, 0.2f);
                    if (player != null && Vector2.Distance(player.position, transform.position) <= r)
                        MonsterSkillFX.HitPlayer(player, s, transform.position);
                }
                break;
            }

            case SkillKind.Field:
            {
                int n = Mathf.Max(6, s.count);
                Vector2[] spots = new Vector2[n];
                bool underIt = s.counter == SkillCounter.Close && Vector2.Distance(transform.position, player.position) < s.counterValue;
                for (int i = 0; i < n; i++)
                {
                    spots[i] = i == 0 && !underIt && s.counter != SkillCounter.Close ? (Vector2)player.position : MonsterSkillFX.RandomInRoom();
                    // Red Dragon: right under it stays safe
                    if (s.counter == SkillCounter.Close && Vector2.Distance(spots[i], transform.position) < s.counterValue + s.radius)
                        spots[i] = (Vector2)transform.position + ((spots[i] - (Vector2)transform.position).normalized + Random.insideUnitCircle * 0.3f).normalized * (s.counterValue + s.radius + Random.Range(0.5f, 4f));
                    spots[i] = RoomArea.Clamp(spots[i]);
                }
                for (int i = 0; i < n; i++) StartCoroutine(MonsterSkillFX.WarnCircle(spots[i], s.radius, 0.8f, s.color));
                yield return new WaitForSeconds(0.8f);
                for (int i = 0; i < n; i++)
                {
                    MonsterSkillFX.Burst(spots[i], s, fx);
                    yield return new WaitForSeconds(0.06f);
                }
                if (flyShadow != null)
                {
                    // The whole room burns: anyone outside her shadow is hit, even between the strikes.
                    if (Vector2.Distance(player.position, flyShadow.transform.position) < s.counterValue)
                        DamagePopup.ShowAbove(player.GetComponent<PlayerHealth>(), "SAFE!", new Color(1f, 0.9f, 0.4f, 1f));
                    else MonsterSkillFX.HitPlayer(player, s, transform.position);
                    for (float t = 0f; t < 0.4f; t += Time.deltaTime)
                    {
                        if (look != null) look.Hop(3f * (1f - t / 0.4f));
                        yield return null;
                    }
                    if (look != null) look.Hop(0f);
                    Destroy(flyShadow);
                    EnemyDamage contact = GetComponent<EnemyDamage>();
                    if (contact != null) contact.enabled = true;
                    CameraFollow.Shake(0.3f, 0.25f);
                }
                break;
            }

            case SkillKind.Ambush:
            {
                SetVisible(false);
                Vector2 at = RoomArea.Clamp((Vector2)player.position + Random.insideUnitCircle.normalized * 0.6f);
                yield return MonsterSkillFX.WarnCircle(at, s.radius, windup + 0.3f, s.color);
                transform.position = new Vector3(at.x, at.y, transform.position.z);
                SetVisible(true);
                if (look != null) look.PlaySkill(s.frames, 0.6f, s.fps, 0f);
                MonsterSkillFX.Burst(at, s, fx);
                break;
            }
        }

        yield return new WaitForSeconds(0.25f);
        if (chase != null) chase.holdUntil = 0f;
        Casting = false;
    }

    private Vector2 safeSpot;
    private GameObject flyShadow;
    private int wave;

    // The ultimate's wind-up: splash card at the top, the boss glows and pulses, a big ring grows around it.
    // Sanctuary also shows its one safe circle now (gold).
    private IEnumerator Channel(MonsterSkill s, float seconds)
    {
        string boss = MonsterLore.Of(name) != null ? MonsterLore.Of(name).name : name.Replace("(Clone)", "").Replace("Boss_", "");
        Sprite face = look != null && look.idleFrames != null && look.idleFrames.Length > 0 ? look.idleFrames[0] : null;
        Color glow = s.color == Color.white ? new Color(1f, 0.45f, 0.25f, 1f) : s.color;
        BossUltimateCard.Show(boss, s.name, face, look != null ? look.NormalTint : Color.white, glow, seconds,
                              StageRetry.Tries > 0 ? s.hint : null);
        int takenAtStart = health != null ? health.damageTaken : 0;
        if (s.flash.a > 0f) ScreenFlash.Flash(new Color(s.flash.r, s.flash.g, s.flash.b, s.flash.a * 0.5f), 0.3f);

        if (s.kind == SkillKind.Sanctuary)
        {
            safeSpot = MonsterSkillFX.SafeSpotNear(player.position, 3f, 6f);
            StartCoroutine(MonsterSkillFX.WarnCircle(safeSpot, s.radius, seconds, new Color(1f, 0.85f, 0.3f, 1f)));
            StartCoroutine(MonsterSkillFX.WarnCircle(transform.position, 14f, seconds, glow));   // the whole room glows
        }
        else StartCoroutine(MonsterSkillFX.WarnCircle(transform.position, 2.4f, seconds, glow));

        SkillEffects fx = WeaponSkill.Effects;
        SpriteRenderer body = look != null ? look.GetComponent<SpriteRenderer>() : null;
        // Flying casters (Red Dragon) rise during the channel and leave a dark shadow on the floor: the safe spot.
        if (s.flies)
        {
            // up in the air she can't touch you: no contact damage until she lands
            EnemyDamage contact = GetComponent<EnemyDamage>();
            if (contact != null) contact.enabled = false;
            flyShadow = new GameObject("FlyShadow");
            RoomArea.Track(flyShadow);
            flyShadow.transform.position = transform.position;
            SpriteRenderer sh = flyShadow.AddComponent<SpriteRenderer>();
            sh.sprite = MonsterSkillFX.Disc();
            sh.sortingOrder = -1;
            float d = s.counterValue * 2f / Mathf.Max(0.01f, sh.sprite.bounds.size.x);
            flyShadow.transform.localScale = new Vector3(d, d * 0.6f, 1f);
            sh.color = new Color(0f, 0f, 0f, 0f);
        }
        for (float t = 0f; t < seconds; t += Time.deltaTime)
        {
            if (flyShadow != null)
            {
                float up = Mathf.SmoothStep(0f, 1f, t / Mathf.Min(1f, seconds * 0.5f));
                if (look != null) look.Hop(up * 3f);
                flyShadow.GetComponent<SpriteRenderer>().color = new Color(0f, 0f, 0f, 0.5f * up);
            }
            if (s.counter == SkillCounter.Break && health != null && health.damageTaken - takenAtStart >= health.maxHealth * s.counterValue)
            {
                interrupted = true;
                if (body != null) body.color = look.NormalTint;
                BossUltimateCard.Broken();
                DamagePopup.ShowAt(health.damagePopupPrefab, transform.position + Vector3.up * 2.2f, "INTERRUPTED!", new Color(1f, 0.9f, 0.3f, 1f));
                EnemyStatus.On(gameObject).Stun(2.5f);
                CameraFollow.Shake(0.3f, 0.25f);
                if (fx != null) EffectPlayer.Play(fx.shockBurst, transform.position, 0f, 2f, 16f);
                yield break;
            }
            if (body != null) body.color = Color.Lerp(look.NormalTint, glow, 0.5f + 0.5f * Mathf.Sin(t * 18f));
            if (fx != null && Random.value < 0.12f)
                EffectPlayer.Play(fx.spiritRise, transform.position + (Vector3)(Random.insideUnitCircle * 1.2f), 0f, 1f, 14f, color: glow);
            yield return null;
        }
        if (body != null) body.color = look.NormalTint;
        CameraFollow.Shake(0.2f, 0.2f);
    }

    private bool interrupted;

    // An Elite's signature move: it glows and pulses for `seconds` (its name already shouted). With the Break
    // counter, dealing `counterValue` of its max HP in that time stops it (INTERRUPTED + a short stun).
    private IEnumerator MiniChannel(MonsterSkill s, float seconds)
    {
        Color glow = s.color == Color.white ? new Color(1f, 0.75f, 0.3f, 1f) : s.color;
        if (health != null)
            DamagePopup.ShowAt(health.damagePopupPrefab, transform.position + Vector3.up * 2.4f, s.name + "!", new Color(1f, 0.85f, 0.35f, 1f));
        if (s.kind == SkillKind.Sanctuary)
        {
            safeSpot = MonsterSkillFX.SafeSpotNear(player.position, 3f, 6f);
            StartCoroutine(MonsterSkillFX.WarnCircle(safeSpot, s.radius, seconds + s.windup, new Color(1f, 0.85f, 0.3f, 1f)));
            StartCoroutine(MonsterSkillFX.WarnCircle(transform.position, 14f, seconds + s.windup, glow));
        }
        else StartCoroutine(MonsterSkillFX.WarnCircle(transform.position, 1.8f, seconds, glow));
        int takenAtStart = health != null ? health.damageTaken : 0;
        SpriteRenderer body = look != null ? look.GetComponent<SpriteRenderer>() : null;
        SkillEffects fx = WeaponSkill.Effects;
        for (float t = 0f; t < seconds; t += Time.deltaTime)
        {
            if (s.counter == SkillCounter.Break && health != null && health.damageTaken - takenAtStart >= health.maxHealth * s.counterValue)
            {
                interrupted = true;
                if (body != null) body.color = look.NormalTint;
                DamagePopup.ShowAt(health.damagePopupPrefab, transform.position + Vector3.up * 2.2f, "INTERRUPTED!", new Color(1f, 0.9f, 0.3f, 1f));
                EnemyStatus.On(gameObject).Stun(1.5f);
                if (fx != null) EffectPlayer.Play(fx.shockBurst, transform.position, 0f, 1.4f, 16f);
                yield break;
            }
            if (body != null) body.color = Color.Lerp(look.NormalTint, glow, 0.5f + 0.5f * Mathf.Sin(t * 18f));
            if (fx != null && Random.value < 0.08f)
                EffectPlayer.Play(fx.sparkle, transform.position + (Vector3)(Random.insideUnitCircle * 1f), 0f, 0.6f, 14f, color: glow);
            yield return null;
        }
        if (body != null) body.color = look.NormalTint;
    }

    // `onDeath` skills fire where the monster falls (called by EnemyHealth.Die).
    public void OnDeath()
    {
        if (!enabled || skills == null) return;
        foreach (MonsterSkill s in skills)
        {
            if (!s.onDeath) continue;
            Sprite[] fx = MonsterSkillFX.Frames(s);
            Vector2 at = transform.position;
            switch (s.kind)
            {
                case SkillKind.Cloud: MonsterSkillFX.Cloud(at, s, fx); break;
                case SkillKind.Shot:
                    for (int i = 0; i < Mathf.Max(1, s.count); i++)
                        MonsterProjectile.Fire(at, Rotate(Vector2.right, 360f * i / Mathf.Max(1, s.count)), s, fx, s.range);
                    break;
                case SkillKind.Nova when s.windup > 0f:   // warns first, then blows (Ember Slime): step away
                    GameObject blast = new GameObject("DeathBlast");
                    blast.transform.position = at;
                    RoomArea.Track(blast);
                    DelayedBurst db = blast.AddComponent<DelayedBurst>();
                    db.skill = s;
                    db.fx = fx;
                    break;
                default: MonsterSkillFX.Burst(at, s, fx); break;
            }
        }
    }

    // The Nuno's curse: a small glowing healing bush grows 5-7 steps away (only one at a time per room).
    private void GrowCureSprout()
    {
        foreach (HealingHerb h in FindObjectsByType<HealingHerb>()) if (h.sprout) return;
        RoomManager rm = FindAnyObjectByType<RoomManager>();
        if (rm != null) rm.GrowCureSprout(MonsterSkillFX.SafeSpotNear(player.position, 5f, 7f));
    }

    // Did the player beat this ultimate the way it can be beaten? (Cover / Close / Far; Break is checked
    // during the channel.)
    private bool Countered(MonsterSkill s)
    {
        float d = Vector2.Distance(transform.position, player.position);
        bool beaten = s.counter == SkillCounter.Cover ? !MonsterSkillFX.InSight(transform.position, player.position)
                    : s.counter == SkillCounter.Close ? d < s.counterValue
                    : s.counter == SkillCounter.Far ? d > s.counterValue
                    : false;
        if (!beaten) return false;
        PlayerHealth ph = player.GetComponent<PlayerHealth>();
        DamagePopup.ShowAbove(ph, s.counter == SkillCounter.Cover ? "BLOCKED!" : "COUNTERED!", new Color(1f, 0.9f, 0.4f, 1f));
        if (s.counter == SkillCounter.Close && health != null)   // it backfires on the caster
            health.TakeDamage(Mathf.RoundToInt(health.maxHealth * 0.05f), true, Element.None);
        return true;
    }

    private void HealSelf(MonsterSkill s)
    {
        if (s.selfHeal <= 0f || health == null) return;
        health.Heal(Mathf.RoundToInt(health.maxHealth * s.selfHeal));
    }

    // Shots aim where you are when they leave, not where you were when the warning started.
    private Vector2 AimAgain(Vector2 fallback)
    {
        Vector2 d = player != null ? (Vector2)(player.position - transform.position) : fallback;
        return d.sqrMagnitude > 0.01f ? d.normalized : fallback;
    }

    // Hide only what was showing (the prefabs keep some old disabled renderers), then bring exactly those back.
    private readonly System.Collections.Generic.List<Renderer> hidden = new System.Collections.Generic.List<Renderer>();
    private void SetVisible(bool on)
    {
        if (!on)
        {
            hidden.Clear();
            foreach (SpriteRenderer r in GetComponentsInChildren<SpriteRenderer>())
                if (r.enabled) { r.enabled = false; hidden.Add(r); }
        }
        else
        {
            foreach (Renderer r in hidden) if (r != null) r.enabled = true;
            hidden.Clear();
        }
        foreach (Collider2D c in GetComponents<Collider2D>()) c.enabled = on;
    }

    void OnDisable()
    {
        if (flyShadow != null) { Destroy(flyShadow); EnemyDamage contact = GetComponent<EnemyDamage>(); if (contact != null) contact.enabled = true; }
        if (hidden.Count > 0) SetVisible(true);
        if (chase != null) chase.holdUntil = 0f;
        Casting = false;
    }

    private static Vector2 Rotate(Vector2 v, float degrees) => Quaternion.Euler(0f, 0f, degrees) * v;
}

// A monster's death blast that warns first (Ember Slime), on its own object since the monster is gone.
public class DelayedBurst : MonoBehaviour
{
    public MonsterSkill skill;
    public Sprite[] fx;

    IEnumerator Start()
    {
        yield return MonsterSkillFX.WarnCircle(transform.position, skill.radius, skill.windup, skill.color);
        MonsterSkillFX.Burst(transform.position, skill, fx);
        Destroy(gameObject);
    }
}
