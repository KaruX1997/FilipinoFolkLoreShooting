using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// A Babaylan spirit (Anito): a copy of a monster she has beaten, made friendly. It glows spirit-blue, follows
// her, fights the nearest enemy (bites + the monster's own skills, weaker and slower), and enemies attack it.
// Made by AnitoAlly.Summon (SummonPetSkill). Strength = its rank x the stage it came from x her INT.
public class AnitoAlly : MonoBehaviour
{
    public static readonly Color SpiritTint = new Color(0.55f, 0.95f, 1f, 0.88f);

    public string kind;               // roster name (prefab name)
    public int maxHealth = 150;
    public int currentHealth;
    public int biteDamage = 10;
    public float damageScale = 1f;    // x every inherited skill's damage
    public float speed = 3.4f;

    private Transform owner;
    private EnemySpriteAnimator look;
    private HealthBarDisplay bar;
    private readonly List<MonsterSkill> skills = new List<MonsterSkill>();
    private readonly Dictionary<MonsterSkill, float> ready = new Dictionary<MonsterSkill, float>();
    private float nextSkill, biteTimer, hurtTimer, retarget, guardUntil;
    private EnemyHealth target;
    private bool busy;
    private float feet = -0.3f;
    private GameObject popup;

    public static AnitoAlly Current { get; private set; }

    // ---------------------------------------------------------------- summoning

    public static AnitoAlly Summon(GameObject prefab, string kind, Vector3 at, Transform owner, float skillPower)
    {
        // Build it under an inactive holder, so none of the monster's own scripts ever wake up.
        GameObject holder = new GameObject("AnitoHolder");
        holder.SetActive(false);
        GameObject go = Instantiate(prefab, at, Quaternion.identity, holder.transform);
        go.name = "Anito_" + kind;
        go.tag = "Untagged";

        MonsterSkills monsterSkills = go.GetComponent<MonsterSkills>();
        List<MonsterSkill> inherited = new List<MonsterSkill>();
        if (monsterSkills != null && monsterSkills.skills != null)
            foreach (MonsterSkill s in monsterSkills.skills)
                if (s != null && !s.onDeath && Usable(s.kind)) inherited.Add(s);
        MonsterSkill ult = UltimateOf(monsterSkills);

        HealthBarDisplay healthBar = go.GetComponentInChildren<HealthBarDisplay>(true);
        EnemyHealth oldHealth = go.GetComponent<EnemyHealth>();
        GameObject popup = oldHealth != null ? oldHealth.damagePopupPrefab : null;
        foreach (MonoBehaviour b in go.GetComponentsInChildren<MonoBehaviour>(true))
            if (!(b is EnemySpriteAnimator) && !(b is HealthBarDisplay) && !(b is SpriteFlipbook)) DestroyImmediate(b);
        Rigidbody2D body = go.GetComponent<Rigidbody2D>();
        if (body != null) { body.bodyType = RigidbodyType2D.Kinematic; body.linearVelocity = Vector2.zero; }

        // Bosses are huge: shrink them so a spirit stays a helper, not a wall.
        AnitoRoster.Rank rank = AnitoRoster.RankOf(kind);
        float size = rank == AnitoRoster.Rank.Boss ? 0.55f : rank == AnitoRoster.Rank.Elite ? 0.75f : 1f;
        go.transform.localScale *= size;

        AnitoAlly ally = go.AddComponent<AnitoAlly>();
        ally.kind = kind;
        ally.owner = owner;
        ally.bar = healthBar;
        ally.popup = popup;
        ally.skills.AddRange(inherited);
        ally.ultimate = ult;

        ally.damageScale = Stats(kind, skillPower, out ally.maxHealth, out ally.biteDamage);

        BoxCollider2D box = go.GetComponent<BoxCollider2D>();
        if (box != null) ally.feet = (box.offset.y - box.size.y / 2f) * go.transform.lossyScale.y;

        go.transform.SetParent(null, true);
        Destroy(holder);
        return ally;
    }

    // A spirit's numbers: HP and bite by rank, x1.15 per stage (the later of its own stage and the current one,
    // so the starter plant keeps up), x her INT skill power. Returns the multiplier for its inherited skills.
    public static float Stats(string kind, float skillPower, out int hp, out int bite)
    {
        AnitoRoster.Rank rank = AnitoRoster.RankOf(kind);
        int stage = Mathf.Max(AnitoRoster.StageOf(kind), ElementChart.CurrentStage);
        float stageScale = 1f + 0.15f * (stage - 1);
        float rankHp = rank == AnitoRoster.Rank.Boss ? 320f : rank == AnitoRoster.Rank.Elite ? 230f : 150f;
        float rankBite = rank == AnitoRoster.Rank.Boss ? 18f : rank == AnitoRoster.Rank.Elite ? 14f : 10f;
        hp = Mathf.RoundToInt(rankHp * stageScale * skillPower);
        bite = Mathf.RoundToInt(rankBite * stageScale * skillPower);
        return 1.0f * stageScale * skillPower;   // monster skill numbers are tuned vs. the hero's HP
    }

    // ---------------------------------------------------------------- ultimate (E again)

    // The move a spirit uses when she presses E again: the boss's ultimate, else the Elite's signature move,
    // else its hardest-hitting skill (cast big). Null = it has no skills (it does a spirit burst instead).
    public static MonsterSkill UltimateOf(MonsterSkills from)
    {
        if (from == null || from.skills == null) return null;
        foreach (MonsterSkill s in from.skills) if (s != null && s.ultimate) return s;
        foreach (MonsterSkill s in from.skills) if (s != null && s.signature && !s.onDeath) return s;
        MonsterSkill best = null;
        foreach (MonsterSkill s in from.skills) if (s != null && !s.onDeath && Usable(s.kind) && (best == null || s.damage > best.damage)) best = s;
        return best;
    }

    public static MonsterSkill UltimateOf(string kind)
    {
        GameObject prefab = AnitoRoster.Find(kind);
        return UltimateOf(prefab != null ? prefab.GetComponent<MonsterSkills>() : null);
    }

    public static int UltimateCost(string kind)
    {
        switch (AnitoRoster.RankOf(kind)) { case AnitoRoster.Rank.Boss: return 15; case AnitoRoster.Rank.Elite: return 12; default: return 10; }
    }

    public const float UltimateCooldown = 10f;
    public MonsterSkill ultimate;
    private float ultReady;
    public float UltimateLeft => Mathf.Max(0f, ultReady - Time.time);
    public bool UltimateReady => !busy && Time.time >= ultReady;
    public string UltimateName => ultimate != null ? ultimate.name : "Sigaw ng Diwata";

    public void CastUltimate()
    {
        ultReady = Time.time + UltimateCooldown;
        StopAllCoroutines();   // cuts a skill it was in the middle of
        busy = false;
        castBoost = 1f;
        if (look != null) look.Hop(0f);
        StartCoroutine(Ultimate());
    }

    private IEnumerator Ultimate()
    {
        busy = true;
        if (look != null) look.allyMoving = false;
        MonsterSkill s = ultimate;
        float mult = s != null && s.ultimate ? 0.9f : 1.6f;   // softer: the ultimate is cheap now   // a borrowed normal skill is cast twice as hard

        // Channel: a pulsing spirit glow and wisps rising, the name shouted.
        DamagePopup.ShowAt(popup, transform.position + Vector3.up * 1.2f, UltimateName.ToUpper() + "!", new Color(0.55f, 1f, 1f, 1f));
        SkillEffects fx0 = WeaponSkill.Effects;
        if (look != null && s != null) look.PlaySkill(s.frames, 1.1f, s.fps);
        for (float t = 0f; t < 0.8f; t += 0.16f)
        {
            if (fx0 != null) EffectPlayer.Play(fx0.spiritRise, (Vector2)transform.position + Random.insideUnitCircle * 0.6f, 0f, 1f, 18f, color: new Color(0.5f, 1f, 1f, 1f));
            yield return new WaitForSeconds(0.16f);
        }
        CameraFollow.Shake(0.18f, 0.25f);
        ScreenFlash.Flash(new Color(0.5f, 1f, 1f, 0.2f), 0.25f);

        Vector2 me = transform.position;
        if (s == null)
        {
            // No skills of its own: a spirit burst around it.
            if (fx0 != null) EffectPlayer.Play(fx0.iceRing, me, 0f, 2.2f, 22f, color: new Color(0.5f, 1f, 1f, 1f));
            foreach (EnemyHealth e in EnemiesIn(me, 3.5f)) { e.TakeDamage(Mathf.RoundToInt(biteDamage * 3f), false, Element.Spirit); EnemyStatus.On(e.gameObject).Stun(0.8f); }
            busy = false;
            yield break;
        }

        Sprite[] fx = MonsterSkillFX.Frames(s);
        int dmg = Mathf.Max(1, Mathf.RoundToInt(s.damage * damageScale * mult));
        switch (s.kind)
        {
            case SkillKind.Doom:      // strikes every enemy near it, can't miss
                foreach (EnemyHealth e in EnemiesIn(me, 8f)) { MonsterSkillFX.Splash(e.transform.position, s, fx, false); Hit(e, s, dmg); yield return new WaitForSeconds(0.08f); }
                break;
            case SkillKind.Sanctuary: // the whole room is hit
            case SkillKind.Field:
                foreach (EnemyHealth e in EnemiesIn(RoomArea.Inside.center, Mathf.Max(RoomArea.Inside.width, RoomArea.Inside.height)))
                {
                    MonsterSkillFX.Splash(e.transform.position, s, fx, false);
                    Hit(e, s, dmg);
                    yield return new WaitForSeconds(0.06f);
                }
                break;
            case SkillKind.Quake:     // three growing rings
                for (int i = 0; i < 3; i++)
                {
                    Area(me, 2.5f + i * 1.2f, s, fx, dmg / 2);
                    yield return new WaitForSeconds(0.35f);
                }
                break;
            case SkillKind.Drain:     // a tether that steals life for 3 s (heals the spirit and a little of her)
                if (target != null)
                {
                    PlayerHealth hero = owner != null ? owner.GetComponent<PlayerHealth>() : null;
                    LineRenderer line = MonsterSkillFX.Tether(transform, target.transform, new Color(0.5f, 1f, 1f, 1f));
                    for (int i = 0; i < 6 && target != null && target.currentHealth > 0; i++)
                    {
                        Hit(target, s, Mathf.Max(1, dmg / 4), false);
                        Heal(Mathf.Max(1, dmg / 4));
                        if (hero != null) hero.Heal(Mathf.Max(1, dmg / 12));
                        yield return new WaitForSeconds(0.5f);
                    }
                    if (line != null) Destroy(line.gameObject);
                }
                break;
            case SkillKind.Hook:      // pulls the enemies around in, then a sweep
                foreach (EnemyHealth e in EnemiesIn(me, 6f))
                {
                    Vector2 away = (Vector2)e.transform.position - me;
                    EnemyStatus.On(e.gameObject).Knock((Vector2)e.transform.position + away.normalized, Mathf.Max(0f, away.magnitude - 1f), false);
                }
                yield return new WaitForSeconds(0.3f);
                Area(me, Mathf.Max(2.2f, s.radius), s, fx, dmg);
                break;
            case SkillKind.Summon:    // calls its kin: a ring of spirit wisps
                for (int i = 0; i < 6; i++) SpiritWisp.Send(me + Random.insideUnitCircle, dmg / 3f, new Color(0.5f, 1f, 1f, 1f));
                break;
            default:                  // an Elite's signature / the plant's best skill, cast big
                busy = false;
                yield return Cast(s, mult);
                yield break;
        }
        busy = false;
    }

    public static bool UsableSkill(MonsterSkill s) => s != null && !s.onDeath && Usable(s.kind);

    // What a spirit can do of its master's moves (ultimates, summons and war-cries stay with the monster).
    private static bool Usable(SkillKind k) =>
        k != SkillKind.Summon && k != SkillKind.Rally && k != SkillKind.Sanctuary && k != SkillKind.Doom && k != SkillKind.Field;

    void Start()
    {
        Current = this;
        currentHealth = maxHealth;
        look = GetComponentInChildren<EnemySpriteAnimator>();
        if (look != null) { look.allyMode = true; look.SetTint(SpiritTint); }
        if (bar != null) { bar.SetColor(new Color(0.35f, 0.95f, 0.9f, 1f)); bar.UpdateBar(currentHealth, maxHealth); }
        // (depth sorting comes from EnemySpriteAnimator's Feet group, like any monster)

        // A soft spirit glow under its feet.
        GameObject glow = new GameObject("SpiritGlow");
        glow.transform.SetParent(transform, false);
        glow.transform.localPosition = new Vector3(0f, feet / Mathf.Max(0.01f, transform.lossyScale.y), 0f);
        SpriteRenderer g = glow.AddComponent<SpriteRenderer>();
        g.sprite = HeroAura.GlowSprite;
        g.color = new Color(0.4f, 0.95f, 1f, 0.45f);
        g.sortingOrder = -1;
        if (RoomManager.glowMaterialShared != null) g.sharedMaterial = RoomManager.glowMaterialShared;
        glow.transform.localScale = Vector3.one * 1.6f / Mathf.Max(0.01f, transform.lossyScale.x);

        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.spiritRise, transform.position, 0f, 1.5f, 18f, color: new Color(0.5f, 1f, 1f, 1f));
        nextSkill = Time.time + 1.5f;
        foreach (MonsterSkill s in skills) ready[s] = Time.time + Random.Range(1f, 3f);
    }

    void OnDestroy()
    {
        if (Current == this) Current = null;
    }

    // ---------------------------------------------------------------- brain

    void Update()
    {
        if (owner == null) { Destroy(gameObject); return; }
        if (busy) return;

        retarget -= Time.deltaTime;
        if (retarget <= 0f) { retarget = 0.4f; target = Nearest(); }

        // Too far behind (a new room, a dash): pop back to her side.
        if (Vector2.Distance(transform.position, owner.position) > 14f) Recall();

        Vector2 here = transform.position;
        Vector2 goal;
        if (target != null)
        {
            goal = target.transform.position;
            if (Time.time >= nextSkill) TryCast();
        }
        else goal = (Vector2)owner.position + new Vector2(1.2f, 0.4f);

        float stopAt = target != null ? 0.8f : 1.1f;
        bool moving = Vector2.Distance(here, goal) > stopAt;
        if (look != null) look.allyMoving = moving;
        if (moving)
        {
            float pace = target == null && Vector2.Distance(here, goal) > 4f ? speed * 1.6f : speed;
            Vector2 next = Vector2.MoveTowards(here, goal, pace * RoomArea.SpeedAt(here) * Time.deltaTime);
            next = RoomArea.Clamp(RoomArea.Slide(here, next, feet));
            if (RoomArea.DeadlyAt(next) != RoomArea.Floor.Safe) next = here;   // spirits don't walk into lava either
            transform.position = new Vector3(next.x, next.y, transform.position.z);
        }

        BiteAndBeBitten();
    }

    private EnemyHealth Nearest()
    {
        EnemyHealth best = null;
        float bestDistance = 9f;
        foreach (GameObject e in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            EnemyHealth h = e.GetComponent<EnemyHealth>();
            if (h == null || h.currentHealth <= 0) continue;
            float d = Vector2.Distance(owner.position, e.transform.position);   // guards her: enemies near HER first
            if (d < bestDistance) { bestDistance = d; best = h; }
        }
        return best;
    }

    private void BiteAndBeBitten()
    {
        biteTimer -= Time.deltaTime;
        hurtTimer -= Time.deltaTime;
        if (biteTimer > 0f && hurtTimer > 0f) return;

        int incoming = 0;
        EnemyHealth victim = null;
        foreach (Collider2D c in Physics2D.OverlapCircleAll(transform.position, 0.75f))
        {
            if (!c.CompareTag("Enemy")) continue;
            EnemyHealth h = c.GetComponent<EnemyHealth>();
            if (h == null || h.currentHealth <= 0) continue;
            if (victim == null || h == target) victim = h;
            EnemyDamage d = c.GetComponent<EnemyDamage>();
            incoming += d != null ? d.damage : 5;
        }
        if (victim != null && biteTimer <= 0f)
        {
            GameAudio.Play(Sfx.Hit, 0.35f, 1.3f, 0.2f);   // the spirit bites
            biteTimer = 1.1f;
            if (look != null) look.PlayAttack(victim.transform.position.x - transform.position.x);
            victim.TakeDamage(biteDamage);
        }
        if (incoming > 0 && hurtTimer <= 0f)
        {
            hurtTimer = 1f;
            TakeDamage(incoming);
        }
    }

    public void TakeDamage(int amount)
    {
        if (Time.time < guardUntil) amount = Mathf.Max(1, amount / 2);
        currentHealth -= amount;
        if (bar != null) bar.UpdateBar(currentHealth, maxHealth);
        if (look != null) look.PlayHurt();
        DamagePopup.ShowAt(popup, transform.position, "-" + amount, new Color(0.5f, 0.9f, 1f, 1f));
        if (currentHealth <= 0) Vanish();
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        if (bar != null) bar.UpdateBar(currentHealth, maxHealth);
    }

    public void Recall()
    {
        if (owner == null) return;
        Vector2 spot = RoomArea.SafeSpot(owner.position + new Vector3(1.1f, 0.3f, 0f));
        transform.position = new Vector3(spot.x, spot.y, transform.position.z);
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.spiritRise, transform.position, 0f, 1.2f, 18f, color: new Color(0.5f, 1f, 1f, 1f));
    }

    public void Vanish()
    {
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.spiritRise, transform.position, 0f, 1.6f, 16f, color: new Color(0.6f, 1f, 1f, 1f));
        Destroy(gameObject);
    }

    // ---------------------------------------------------------------- inherited skills

    private void TryCast()
    {
        float distance = Vector2.Distance(transform.position, target.transform.position);
        foreach (MonsterSkill s in skills)
        {
            if (Time.time < ready[s]) continue;
            float reach = s.kind == SkillKind.Nova || s.kind == SkillKind.Guard ? Mathf.Max(1.5f, s.radius) : Mathf.Min(s.range, 7f);
            if (distance > reach) continue;
            ready[s] = Time.time + Mathf.Max(3f, s.cooldown * 1.4f);   // slower than the real monster
            nextSkill = Time.time + 2.2f;
            StartCoroutine(Cast(s));
            return;
        }
    }

    private float castBoost = 1f;
    private int Damage(MonsterSkill s) => Mathf.Max(1, Mathf.RoundToInt(s.damage * damageScale * castBoost));

    private IEnumerator Cast(MonsterSkill s, float boost = 1f)
    {
        busy = true;
        castBoost = boost;
        if (look != null) look.allyMoving = false;
        if (s.element != Element.None) GameAudio.PlayElement(s.element, 0.45f); else GameAudio.Play(Sfx.MagicCast, 0.4f, 1.2f);
        Vector2 aim = target != null ? (Vector2)target.transform.position : (Vector2)transform.position + Vector2.right;
        float wind = Mathf.Clamp(s.windup * 0.6f, 0.25f, 0.7f);
        if (look != null) look.PlaySkill(s.frames, wind + 0.3f, s.fps, aim.x - transform.position.x);
        yield return new WaitForSeconds(wind);

        Sprite[] fx = MonsterSkillFX.Frames(s);
        Vector2 me = transform.position;
        Vector2 dir = (aim - me).sqrMagnitude > 0.01f ? (aim - me).normalized : Vector2.right;
        switch (s.kind)
        {
            case SkillKind.Shot:
                int count = Mathf.Clamp(s.count, 1, 8);
                float spread = Mathf.Min(s.spread, 120f);
                for (int i = 0; i < count; i++)
                {
                    float angle = count == 1 ? 0f : -spread / 2f + spread * i / (count - 1);
                    AnitoShot.Fire(me, Quaternion.Euler(0f, 0f, angle) * dir, s, fx, Damage(s), this);
                }
                break;
            case SkillKind.Breath:
            case SkillKind.Lash:
            case SkillKind.Gaze:
                float length = Mathf.Min(s.range, 6f);
                for (int i = 1; i <= 4; i++) MonsterSkillFX.Splash(me + dir * length * i / 4f, s, fx, false);
                foreach (EnemyHealth e in EnemiesIn(me, length + 0.5f))
                {
                    Vector2 to = (Vector2)e.transform.position - me;
                    bool inCone = s.kind == SkillKind.Breath ? Vector2.Angle(dir, to) < 35f : MonsterSkillFX.DistanceToLine(e.transform.position, me, dir, length) < 0.9f;
                    if (!inCone) continue;
                    if (s.kind == SkillKind.Gaze) { EnemyStatus.On(e.gameObject).Freeze(Mathf.Min(2f, s.status * 0.6f)); Hit(e, s, Damage(s) / 2); }
                    else Hit(e, s, Damage(s));
                }
                break;
            case SkillKind.Charge:
            case SkillKind.Hook:
                Vector2 end = RoomArea.Clamp(me + dir * Mathf.Min(s.range, 5f));
                HashSet<EnemyHealth> cut = new HashSet<EnemyHealth>();
                for (float t = 0f; t < 0.25f; t += Time.deltaTime)
                {
                    Vector2 p = Vector2.Lerp(me, end, t / 0.25f);
                    if (RoomArea.Blocked(p + new Vector2(0f, feet), 0.2f) || RoomArea.DeadlyAt(p) != RoomArea.Floor.Safe) break;
                    transform.position = new Vector3(p.x, p.y, transform.position.z);
                    foreach (EnemyHealth e in EnemiesIn(p, 0.9f)) if (cut.Add(e)) Hit(e, s, Damage(s));
                    yield return null;
                }
                break;
            case SkillKind.Leap:
            case SkillKind.Ambush:
            case SkillKind.Quake:
                Vector2 land = RoomArea.SafeSpot(aim);
                for (float t = 0f; t < 0.35f; t += Time.deltaTime)
                {
                    if (look != null) look.Hop(Mathf.Sin(t / 0.35f * Mathf.PI) * 1.2f);
                    Vector2 p = Vector2.Lerp(me, land, t / 0.35f);
                    transform.position = new Vector3(p.x, p.y, transform.position.z);
                    yield return null;
                }
                if (look != null) look.Hop(0f);
                Area(land, Mathf.Max(1.2f, s.radius), s, fx);
                break;
            case SkillKind.Nova:
                Area(me, Mathf.Max(1.5f, s.radius), s, fx);
                break;
            case SkillKind.Cloud:
                StartCoroutine(Cloud(aim, s, fx));
                break;
            case SkillKind.Rain:
                int strikes = Mathf.Clamp(s.count, 2, 6);
                for (int i = 0; i < strikes; i++)
                {
                    Vector2 p = aim + Random.insideUnitCircle * 1.6f;
                    Area(p, Mathf.Max(0.9f, s.radius * 0.8f), s, fx);
                    yield return new WaitForSeconds(0.15f);
                }
                break;
            case SkillKind.Drain:
                if (target != null) { Hit(target, s, Damage(s)); Heal(Damage(s)); }
                break;
            case SkillKind.Guard:
                guardUntil = Time.time + 2.5f;
                DamagePopup.ShowAt(popup, transform.position + Vector3.up, "GUARD", new Color(0.7f, 0.9f, 1f, 1f));
                break;
        }
        yield return new WaitForSeconds(0.2f);
        castBoost = 1f;
        busy = false;
    }

    private IEnumerator Cloud(Vector2 at, MonsterSkill s, Sprite[] fx)
    {
        float until = Time.time + Mathf.Clamp(s.status, 2f, 4f);
        int tick = Mathf.Max(1, Damage(s) / 3);
        while (Time.time < until && this != null)
        {
            if (fx != null) EffectPlayer.Play(fx, at + Random.insideUnitCircle * s.radius * 0.5f, 0f, s.fxScale * 0.8f, s.fps, color: s.color);
            foreach (EnemyHealth e in EnemiesIn(at, Mathf.Max(1.2f, s.radius))) Hit(e, s, tick, false);
            yield return new WaitForSeconds(0.5f);
        }
    }

    private void Area(Vector2 at, float radius, MonsterSkill s, Sprite[] fx, int damage = -1)
    {
        MonsterSkillFX.Splash(at, s, fx, false);
        MonsterSkillFX.Puff(WeaponSkill.Effects?.dust2, at, radius * 0.8f);
        foreach (EnemyHealth e in EnemiesIn(at, radius)) Hit(e, s, damage > 0 ? damage : Damage(s));
    }

    private void Hit(EnemyHealth e, MonsterSkill s, int damage, bool control = true)
    {
        if (e == null || e.currentHealth <= 0) return;
        e.TakeDamage(damage, false, s.element);
        if (s.element != Element.None) ElementFX.Touch(s.element, e, damage, null);
        if (!control || e.currentHealth <= 0) return;
        EnemyStatus status = EnemyStatus.On(e.gameObject);
        switch (s.control)
        {
            case SkillControl.Knock: status.Knock(transform.position, Mathf.Min(s.power, 2f), false); break;
            case SkillControl.Airborne: status.Knock(transform.position, 0.6f, true); break;
            case SkillControl.Stun: status.Stun(Mathf.Min(s.power, 1.2f)); break;
            case SkillControl.Freeze: status.Freeze(Mathf.Min(s.power, 1.2f)); break;
        }
    }

    private static List<EnemyHealth> EnemiesIn(Vector2 at, float radius)
    {
        List<EnemyHealth> list = new List<EnemyHealth>();
        foreach (Collider2D c in Physics2D.OverlapCircleAll(at, radius))
        {
            if (!c.CompareTag("Enemy")) continue;
            EnemyHealth h = c.GetComponent<EnemyHealth>();
            if (h != null && h.currentHealth > 0 && !list.Contains(h)) list.Add(h);
        }
        return list;
    }
}

// A spirit's projectile: flies straight, hits the first enemy (props with Cover stop it).
public class AnitoShot : MonoBehaviour
{
    private Vector2 direction;
    private float speed, life;
    private int damage;
    private MonsterSkill skill;
    private AnitoAlly from;

    public static void Fire(Vector2 at, Vector2 direction, MonsterSkill s, Sprite[] frames, int damage, AnitoAlly from)
    {
        GameObject go = new GameObject("AnitoShot");
        go.transform.position = at;
        go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        AnitoShot shot = go.AddComponent<AnitoShot>();
        shot.direction = direction.normalized;
        shot.speed = Mathf.Max(5f, s.speed);
        shot.life = Mathf.Min(s.range, 8f) / shot.speed + 0.2f;
        shot.damage = damage;
        shot.skill = s;
        shot.from = from;
        SpriteRenderer r = go.AddComponent<SpriteRenderer>();
        r.sortingOrder = 8;
        if (frames != null && frames.Length > 0)
        {
            r.sprite = frames[0];
            r.color = Color.Lerp(s.color, AnitoAlly.SpiritTint, 0.35f);
            go.transform.localScale = Vector3.one * Mathf.Clamp(s.fxScale, 0.4f, 1.2f);
            if (frames.Length > 1) { SpriteFlipbookRuntime.Loop(r, frames, s.fps); }
        }
        else
        {
            r.sprite = HeroAura.GlowSprite;
            r.color = AnitoAlly.SpiritTint;
            go.transform.localScale = Vector3.one * 0.5f;
        }
        if (RoomManager.glowMaterialShared != null) r.sharedMaterial = RoomManager.glowMaterialShared;
    }

    void Update()
    {
        life -= Time.deltaTime;
        if (life <= 0f) { Destroy(gameObject); return; }
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
        if (skill.fxSpin) transform.Rotate(0f, 0f, 720f * Time.deltaTime);
        foreach (Collider2D c in Physics2D.OverlapCircleAll(transform.position, 0.35f))
        {
            if (c.GetComponent<Cover>() != null) { Destroy(gameObject); return; }
            if (!c.CompareTag("Enemy")) continue;
            EnemyHealth e = c.GetComponent<EnemyHealth>();
            if (e == null || e.currentHealth <= 0) continue;
            e.TakeDamage(damage, false, skill.element);
            if (skill.element != Element.None) ElementFX.Touch(skill.element, e, damage, null);
            MonsterSkillFX.Layers(transform.position, skill, 0f);
            Destroy(gameObject);
            return;
        }
    }
}

// Loops a few frames on a SpriteRenderer (projectiles made in code).
public class SpriteFlipbookRuntime : MonoBehaviour
{
    private SpriteRenderer target;
    private Sprite[] frames;
    private float fps, t;

    public static void Loop(SpriteRenderer r, Sprite[] frames, float fps)
    {
        SpriteFlipbookRuntime f = r.gameObject.AddComponent<SpriteFlipbookRuntime>();
        f.target = r; f.frames = frames; f.fps = Mathf.Max(4f, fps);
    }

    void Update()
    {
        t += Time.deltaTime;
        target.sprite = frames[(int)(t * fps) % frames.Length];
    }
}
