using System;
using System.Collections;
using UnityEngine;

// The sprites for weapon specials (wired on RoomManager, from sprite2/skills&Effects).
[Serializable]
public class SkillEffects
{
    [Header("Sword slashes (magic-slash-effects-asset-pack)")]
    public Sprite[] fireSlash;
    public Sprite[] waterSlash;
    public Sprite[] lightningSlash;
    public Sprite[] poisonSlash;
    public Sprite[] windSlash;
    public Sprite[] ultimateSlash;

    [Header("Arrow bursts (explosion-sprite-pack)")]
    public Sprite[] fireBurst;
    public Sprite[] iceBurst;
    public Sprite[] poisonBurst;
    public Sprite[] shockBurst;
    public Sprite[] earthBurst;

    [Header("Extra splash (explosion pack 2/4/6/7/10 + Particle FX)")]
    public Sprite[] thunderStrike;   // Explosion_7/1: a bolt coming down from the sky
    public Sprite[] thunderBolt;     // Explosion_7/3: thick flickering bolt
    public Sprite[] thunderThin;     // Explosion_7/2: thin side bolts
    public Sprite[] thunderImpact;   // Explosion_7/4: sparks on the ground
    public Sprite[] iceRing;         // Explosion_6
    public Sprite[] fireBurst2;      // Explosion_2
    public Sprite[] poisonBurst2;    // Explosion_10
    public Sprite[] fireWall;        // Explosion_4/1: flames
    public Sprite[] rockSpikes;      // Explosion_4/2: rocks bursting up
    public Sprite[] pixelBoom;       // Particle FX Explosion_01
    public Sprite[] pixelBoomBig;    // Particle FX Explosion_02
    public Sprite[] splash;          // Particle FX Water Splash
    public Sprite[] dust;            // Particle FX Dust_01
    public Sprite[] dust2;           // Particle FX Dust_02
    public Sprite[] flames1;         // Particle FX Fire_01
    public Sprite[] flames2;         // Particle FX Fire_02
    public Sprite[] flames3;         // Particle FX Fire_03
    public Sprite[] sparkle;         // Hazards/Sparkle (one frame)
    public Sprite[] spiritRise;      // Purple Monk Heal_Effect: a glowing ring rising (Spirit, Death)
    public Sprite[] moreIcons;       // swordsman skills: 48 painted skill icons (new Q skills)

    [Header("Icons: Fire, Water, Lightning, Poison, Wind, Ultimate")]
    public Sprite[] slashIcons;
}

// Q with a special sword or bow equipped: the weapon's own skill instead of the hero's
// default Q (Power Slash / Power Shot). Every special is about as strong; what differs is
// the side effect (burn, poison, freeze, stun, knock-back, knock-up).
// Added to the Player at run start by RoomManager.
public class WeaponSkill : MonoBehaviour
{
    public const float SwordCost = 10f, BowCost = 10f;   // cheap to spam (2026-12-13), damage x SkillDamage
    public const float LightningBowCost = 15f;
    public const float SkillDamage = 0.7f;   // the strongest area damage: costs more
    public const float Cooldown = 1.5f;
    private const int SwordDamage = 30, ArrowDamage = 15;   // before STR/INT/gear

    public SkillEffects effects;

    // The same sprites for everyone else (shields, staffs, auras): set when the run starts.
    public static SkillEffects Effects;

    private PlayerGear gear;
    private PlayerEnergy energy;
    private PlayerShooter shooter;
    private MeleeAttack melee;
    private float cooldownLeft;

    public float CooldownLeft => Mathf.Max(0f, cooldownLeft);

    public WeaponSpecial Special
    {
        get
        {
            if (gear == null || !gear.equipped.TryGetValue(GearSlot.Weapon, out GearItem weapon)) return WeaponSpecial.None;
            return weapon.special;
        }
    }

    public float Cost => Special == WeaponSpecial.LightningArrow ? LightningBowCost : IsSword(Special) ? SwordCost : BowCost;

    // True when Q belongs to the weapon (MeleeAttack / PintadosSkill then ignore Q).
    public static bool TakesQ(GameObject player)
    {
        WeaponSkill skill = player.GetComponent<WeaponSkill>();
        return skill != null && skill.Special != WeaponSpecial.None;
    }

    void Awake()
    {
        if (effects != null) Effects = effects;
        gear = GetComponent<PlayerGear>();
        energy = GetComponent<PlayerEnergy>();
        shooter = GetComponent<PlayerShooter>();
        melee = GetComponent<MeleeAttack>();
    }

    void Update()
    {
        cooldownLeft -= Time.deltaTime;
        if (Time.timeScale == 0f) return;

        if (effects != null) Effects = effects;
        WeaponSpecial special = Special;
        // Bagani: Q is tap-or-hold (hold = dodge dash), so his sword skill fires on a short tap.
        bool pressed = melee != null && melee.enabled ? melee.ConsumeQTap() : Input.GetKeyDown(KeyCode.Q);
        if (special == WeaponSpecial.None || !pressed || cooldownLeft > 0f) return;
        if (energy == null) return;
        if (!energy.TrySpend(Cost)) { HeroHUD.SkillBlocked(KeyCode.Q, HeroHUD.Need(Cost * energy.costMultiplier)); return; }

        cooldownLeft = Cooldown;
        HeroHUD.SkillUsed(KeyCode.Q, SpecialName(special));
        if (IsSword(special)) GameAudio.Play(Sfx.SwordSwing, 0.9f, 0.85f, 0f);
        else GameAudio.Play(Sfx.BowDraw, 0.7f, 1f, 0f);
        GameAudio.PlayElement(SpecialElement(special), 0.85f);
        HeroSpriteAnimator hero = GetComponentInChildren<HeroSpriteAnimator>();

        if (IsSword(special))
        {
            if (hero != null) hero.PlayAttack();
            StartCoroutine(Slash(special, Aim()));
        }
        else
        {
            if (hero != null) hero.PlayAttack();
            FireArrow(special, Aim());
        }
    }

    // ---------------------------------------------------------------- swords

    private IEnumerator Slash(WeaponSpecial special, Vector2 aim)
    {
        bool ultimate = special == WeaponSpecial.UltimateSlash;
        bool wind = special == WeaponSpecial.WindSlash;
        float angle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg;
        Vector2 center = ultimate ? (Vector2)transform.position : (Vector2)transform.position + aim * 1.3f;
        float radius = ultimate ? 2.6f : 1.8f;

        int hits = wind ? 2 : 1;
        for (int i = 0; i < hits; i++)
        {
            EffectPlayer.Play(SlashFrames(special), center, angle, ultimate ? 1.7f : 1.1f, 30f, flipY: i == 1,
                              color: IsNewElement(special) ? SlashTint(special) : (Color?)null);
            if (IsNewElement(special)) ElementFX.BurstVisual(SpecialElement(special), center, radius * 0.7f, this);
            FieldReactions.Area(SpecialElement(special), center, radius);

            float damage = SwordDamage * Power() * (ultimate ? 1f : wind ? 0.7f : special == WeaponSpecial.WaterSlash ? 1.1f : 1f);
            foreach (Collider2D hit in Physics2D.OverlapCircleAll(center, radius))
            {
                if (!hit.CompareTag("Enemy")) continue;
                if (!Damage(hit, damage)) continue;
                EnemyStatus status = EnemyStatus.On(hit.gameObject);

                switch (special)
                {
                    case WeaponSpecial.FireSlash: status.Burn(Tick(6), 3f); break;
                    case WeaponSpecial.WaterSlash: status.Knock(transform.position, 1.8f, false); break;
                    case WeaponSpecial.LightningSlash: status.Stun(1.2f); break;
                    case WeaponSpecial.PoisonSlash: status.Poison(Tick(5), 4f, 0.55f); break;
                    case WeaponSpecial.WindSlash: if (i == 1) status.Knock(transform.position, 0.8f, true); break;
                    case WeaponSpecial.UltimateSlash: status.Burn(Tick(6), 3f); break;
                    default:
                        ChartEffect(special, status, transform.position);
                        ElementFX.Touch(SpecialElement(special), hit.GetComponent<EnemyHealth>(), damage, this);
                        break;
                }
            }
            if (i + 1 < hits) yield return new WaitForSeconds(0.2f);
        }
    }

    // ---------------------------------------------------------------- bows

    private void FireArrow(WeaponSpecial special, Vector2 aim)
    {
        Sprite arrowSprite = null;
        CharacterSelectManager select = FindAnyObjectByType<CharacterSelectManager>();
        BulletPool bow = select != null && select.pintadosWeapon != null ? select.pintadosWeapon
                       : shooter != null && shooter.weapons != null && shooter.weapons.Length > 0 ? shooter.weapons[0] : null;
        if (bow != null && bow.bulletPrefab != null)
        {
            SpriteRenderer look = bow.bulletPrefab.GetComponentInChildren<SpriteRenderer>();
            if (look != null) arrowSprite = look.sprite;
        }

        GameObject arrow = new GameObject("SpecialArrow_" + special);
        arrow.transform.SetPositionAndRotation(transform.position + (Vector3)(aim * 0.6f),
            Quaternion.Euler(0f, 0f, Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg));
        arrow.transform.localScale = Vector3.one * 1.5f;

        SpriteRenderer sr = arrow.AddComponent<SpriteRenderer>();
        sr.sprite = arrowSprite;
        sr.color = SpecialColor(special);
        sr.sortingOrder = 5;

        CircleCollider2D trigger = arrow.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = 0.25f;
        Rigidbody2D body = arrow.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;

        SpecialArrow flight = arrow.AddComponent<SpecialArrow>();
        flight.owner = this;
        flight.special = special;
        flight.direction = aim;
    }

    // Called by the flying arrow when it hits an enemy (or a wall: enemy = null).
    public void ArrowHit(WeaponSpecial special, Vector3 point, Collider2D enemy)
    {
        float damage = ArrowDamage * Power() * 1.4f;
        FieldReactions.Area(SpecialElement(special), point, 1.6f);

        if (special == WeaponSpecial.LightningArrow)
        {
            // Goes through: thunder from the sky on every enemy it touches, then it jumps
            // to nearby enemies (chain lightning).
            if (enemy == null) return;
            StartCoroutine(ThunderChain(enemy, damage));
            return;
        }

        float radius = special == WeaponSpecial.PoisonArrow ? 1.8f : 1.6f;

        if (IsNewElement(special))
        {
            // Light / Dark / Death / Blood / Spirit arrows: element blast + its side effect.
            Element element = SpecialElement(special);
            ElementFX.BurstVisual(element, point, radius, this);
            if (element == Element.Light) ScreenFlash.Flash(new Color(1f, 0.95f, 0.6f, 0.25f), 0.2f);
            if (element == Element.Dark) ScreenFlash.Flash(new Color(0.2f, 0f, 0.35f, 0.3f), 0.25f);
            CameraFollow.Shake(0.15f, 0.2f);
            foreach (Collider2D hit in Physics2D.OverlapCircleAll(point, radius))
            {
                if (!hit.CompareTag("Enemy")) continue;
                float amount = hit == enemy ? damage : damage * 0.6f;
                if (Damage(hit, amount)) ChartEffect(special, EnemyStatus.On(hit.gameObject), point);
                ElementFX.Touch(element, hit.GetComponent<EnemyHealth>(), amount, this);
            }
            // Spirit arrows always release two chasing spirits.
            if (element == Element.Spirit)
                for (int i = 0; i < 2; i++) SpiritWisp.Send(point, damage * 0.4f, GearItem.ElementColor(Element.Spirit));
            return;
        }

        Splash(special, point, radius);

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(point, radius))
        {
            if (!hit.CompareTag("Enemy")) continue;
            if (!Damage(hit, hit == enemy ? damage : damage * 0.6f)) continue;
            EnemyStatus status = EnemyStatus.On(hit.gameObject);

            switch (special)
            {
                case WeaponSpecial.FireArrow:
                    status.Burn(Tick(5), 3f);
                    EffectPlayer.Play(effects?.fireWall, hit.transform.position + new Vector3(0f, 0.6f, 0f), 0f, 0.35f, 14f);
                    break;
                case WeaponSpecial.FrostArrow: status.Freeze(1.6f); break;
                case WeaponSpecial.PoisonArrow: status.Poison(Tick(4), 4f, 0.5f); break;
                case WeaponSpecial.EarthArrow: status.Knock(point, 1.2f, true); break;
            }
        }
    }

    // The lightning arrow reached its end (wall or max range): one last big thunder there.
    public void ThunderFinale(Vector3 point)
    {
        float damage = ArrowDamage * Power();
        Thunder(point, 1.3f, true);
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(point, 1.5f))
        {
            if (hit.CompareTag("Enemy")) Damage(hit, damage);
        }
    }

    // Layered, colourful bursts for each arrow kind.
    private void Splash(WeaponSpecial special, Vector3 point, float radius)
    {
        float size = radius * 0.75f;
        switch (special)
        {
            case WeaponSpecial.FireArrow:
                EffectPlayer.Play(effects?.fireBurst, point, 0f, size);
                EffectPlayer.Play(effects?.pixelBoomBig, point, 0f, 1.4f, 18f);
                StartCoroutine(Later(0.1f, () => EffectPlayer.Play(effects?.fireBurst2, point, 0f, size * 0.9f, 20f)));
                for (int i = 0; i < 6; i++)
                {
                    Vector3 spot = point + (Vector3)(UnityEngine.Random.insideUnitCircle.normalized * radius * 0.8f);
                    StartCoroutine(Later(0.05f * i, () => EffectPlayer.Play(effects?.pixelBoom, spot, 0f, 0.8f, 20f)));
                }
                EffectPlayer.Play(effects?.fireWall, point + new Vector3(0f, 0.5f, 0f), 0f, 0.55f, 12f);
                CameraFollow.Shake(0.18f, 0.25f);
                break;

            case WeaponSpecial.FrostArrow:
                EffectPlayer.Play(effects?.iceBurst, point, 0f, size);
                EffectPlayer.Play(effects?.iceRing, point, 0f, size * 1.2f, 20f);
                EffectPlayer.Play(effects?.splash, point, 0f, 1.6f, 18f, color: new Color(0.7f, 0.95f, 1f, 1f));
                ScreenFlash.Flash(new Color(0.6f, 0.9f, 1f, 0.25f), 0.25f);
                break;

            case WeaponSpecial.PoisonArrow:
                EffectPlayer.Play(effects?.poisonBurst, point, 0f, size);
                StartCoroutine(Later(0.15f, () => EffectPlayer.Play(effects?.poisonBurst2, point, 0f, size * 1.1f, 16f)));
                break;

            default:   // Earth
                EffectPlayer.Play(effects?.earthBurst, point, 0f, size);
                EffectPlayer.Play(effects?.dust, point, 0f, 2.2f, 16f);
                for (int i = 0; i < 5; i++)
                {
                    float angle = i * 72f * Mathf.Deg2Rad;
                    Vector3 spot = point + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius * 0.7f;
                    StartCoroutine(Later(0.06f * i, () => EffectPlayer.Play(effects?.rockSpikes, spot + new Vector3(0f, 0.5f, 0f), 0f, 0.35f, 16f)));
                }
                CameraFollow.Shake(0.22f, 0.3f);
                break;
        }
    }

    // Thunder on the first enemy, then it jumps to up to 3 enemies nearby, one after another.
    private IEnumerator ThunderChain(Collider2D first, float damage)
    {
        System.Collections.Generic.List<Collider2D> struck = new System.Collections.Generic.List<Collider2D> { first };
        Collider2D current = first;

        for (int jump = 0; jump < 4 && current != null; jump++)
        {
            Vector3 spot = current.transform.position;
            Thunder(spot, jump == 0 ? 1.1f : 0.9f, jump == 0);
            Damage(current, jump == 0 ? damage : damage * 0.6f);   // pure damage: no stun

            // The next closest enemy not hit yet.
            Collider2D next = null;
            float best = 3.5f;
            foreach (Collider2D hit in Physics2D.OverlapCircleAll(spot, 3.5f))
            {
                if (!hit.CompareTag("Enemy") || struck.Contains(hit)) continue;
                float distance = Vector2.Distance(spot, hit.transform.position);
                if (distance < best) { best = distance; next = hit; }
            }
            if (next == null) break;
            struck.Add(next);

            // A thin arc of lightning between the two, then the next strike.
            Vector3 middle = (spot + next.transform.position) / 2f;
            Vector3 gap = next.transform.position - spot;
            float angle = Mathf.Atan2(gap.y, gap.x) * Mathf.Rad2Deg - 90f;
            EffectPlayer.Play(effects?.thunderThin, middle, angle, gap.magnitude / 3.3f, 20f, color: ThunderColor(jump + 1));

            current = next;
            yield return new WaitForSeconds(0.12f);
        }
    }

    // One bolt from the sky: the strike, a thick flickering bolt, sparks, a shock ring, a flash.
    private void Thunder(Vector3 ground, float size, bool big)
    {
        Color color = ThunderColor(UnityEngine.Random.Range(0, 4));
        float boltHeight = 3.3f * size * 2f;   // the bolt sprite is 3.3 units tall at size 1
        Vector3 sky = ground + new Vector3(0f, boltHeight / 2f - 0.3f, 0f);

        EffectPlayer.Play(effects?.thunderStrike, sky, 0f, size * 2f, 22f);
        StartCoroutine(Later(0.08f, () => EffectPlayer.Play(effects?.thunderBolt, sky, 0f, size * 2f, 18f, color: color)));
        StartCoroutine(Later(0.12f, () =>
        {
            EffectPlayer.Play(effects?.thunderImpact, ground, 0f, size * 1.6f, 16f);
            EffectPlayer.Play(effects?.shockBurst, ground, 0f, size * 0.9f, 26f);
            if (big) EffectPlayer.Play(effects?.iceRing, ground, 0f, size * 1.1f, 24f, color: color);
        }));

        ScreenFlash.Flash(new Color(color.r, color.g, color.b, big ? 0.35f : 0.18f), 0.15f);
        CameraFollow.Shake(big ? 0.25f : 0.12f, 0.2f);
    }

    // White, electric blue, violet, gold: every strike a little different.
    private static Color ThunderColor(int i)
    {
        Color[] colors =
        {
            Color.white, new Color(0.55f, 0.9f, 1f, 1f), new Color(0.85f, 0.6f, 1f, 1f), new Color(1f, 0.95f, 0.5f, 1f)
        };
        return colors[Mathf.Abs(i) % colors.Length];
    }

    private static IEnumerator Later(float seconds, Action action)
    {
        yield return new WaitForSeconds(seconds);
        action();
    }

    // ---------------------------------------------------------------- helpers

    // Deals damage (with crits); false if the enemy is already dead.
    private bool Damage(Collider2D enemy, float amount)
    {
        EnemyHealth health = enemy.GetComponent<EnemyHealth>();
        if (health == null || health.currentHealth <= 0) return false;
        bool crit = UnityEngine.Random.value < PlayerStats.CritChanceOf(this);
        PlayerGear worn = GetComponent<PlayerGear>();
        amount *= SkillDamage;
        if (worn != null) amount *= GearForge.SkillBoost(worn.heroNumber);   // weapon slot +5 / +10
        GearPowers powers = GearPowers.Of(this);
        if (powers != null) amount = powers.Modify(health, amount);
        health.TakeDamage(Mathf.RoundToInt(amount * (crit ? PlayerStats.CritDamage : 1f)), crit, ElementChart.AttackElement(this));
        if (powers != null) powers.OnHit(health, crit, amount);
        return health != null && health.currentHealth > 0;
    }

    private float Power() => PlayerStats.AttackMultiplier(this) * PlayerStats.SkillPower(this);
    private int Tick(int baseDamage) => Mathf.Max(1, Mathf.RoundToInt(baseDamage * Power()));

    private Vector2 Aim()
    {
        Vector2 aim = melee != null && melee.enabled ? melee.AimDirection : shooter != null ? shooter.AimDirection : Vector2.right;
        return aim == Vector2.zero ? Vector2.right : aim.normalized;
    }

    private Sprite[] SlashFrames(WeaponSpecial special)
    {
        if (effects == null) return null;
        switch (special)
        {
            case WeaponSpecial.FireSlash: return effects.fireSlash;
            case WeaponSpecial.WaterSlash: return effects.waterSlash;
            case WeaponSpecial.LightningSlash: return effects.lightningSlash;
            case WeaponSpecial.PoisonSlash: return effects.poisonSlash;
            case WeaponSpecial.WindSlash: return effects.windSlash;
            case WeaponSpecial.DarkSlash: return effects.lightningSlash;
            case WeaponSpecial.DeathSlash: return effects.windSlash;
            case WeaponSpecial.BloodSlash: return effects.fireSlash;
            case WeaponSpecial.SpiritSlash: return effects.waterSlash;
            case WeaponSpecial.IceSlash: return effects.waterSlash;
            case WeaponSpecial.EarthSlash: return effects.fireSlash;
            default: return effects.ultimateSlash;
        }
    }

    public Sprite Icon(WeaponSpecial special)
    {
        if (effects == null) return null;
        switch (special)
        {
            case WeaponSpecial.FireSlash: return IconAt(0);
            case WeaponSpecial.WaterSlash: return IconAt(1);
            case WeaponSpecial.LightningSlash: return IconAt(2);
            case WeaponSpecial.PoisonSlash: return IconAt(3);
            case WeaponSpecial.WindSlash: return IconAt(4);
            case WeaponSpecial.UltimateSlash: return IconAt(5);
            case WeaponSpecial.FireArrow: return Middle(effects.fireBurst);
            case WeaponSpecial.FrostArrow: return Middle(effects.iceBurst);
            case WeaponSpecial.PoisonArrow: return Middle(effects.poisonBurst);
            case WeaponSpecial.LightningArrow: return Middle(effects.shockBurst);
            case WeaponSpecial.EarthArrow: return Middle(effects.earthBurst);
            case WeaponSpecial.DarkSlash: return More(37);
            case WeaponSpecial.DeathSlash: return More(42);
            case WeaponSpecial.BloodSlash: return More(11);
            case WeaponSpecial.SpiritSlash: return More(46);
            case WeaponSpecial.LightArrow: return More(2);
            case WeaponSpecial.DarkArrow: return More(44);
            case WeaponSpecial.DeathArrow: return More(35);
            case WeaponSpecial.BloodArrow: return More(43);
            case WeaponSpecial.SpiritArrow: return More(19);
            case WeaponSpecial.IceSlash: return More(25);
            case WeaponSpecial.EarthSlash: return More(30);
            case WeaponSpecial.WaterArrow: return More(14);
            case WeaponSpecial.WindArrow: return More(8);
            default: return null;
        }
    }

    // Side effects of the weapons added for the element chart (Ice/Earth slash, Water/Wind arrow).
    private static void ChartEffect(WeaponSpecial special, EnemyStatus status, Vector2 from)
    {
        if (status == null) return;
        switch (special)
        {
            case WeaponSpecial.IceSlash: status.Chill(2.5f, 0.5f); status.Freeze(0.6f); break;
            case WeaponSpecial.EarthSlash: status.Knock(from, 0.9f, true); break;
            case WeaponSpecial.WaterArrow: status.Knock(from, 1.6f, false); break;
            case WeaponSpecial.WindArrow: status.Knock(from, 1.1f, true); break;
        }
    }

    // Slash colours for the new elements (the frames are recoloured).
    private static Color SlashTint(WeaponSpecial special)
    {
        switch (special)
        {
            case WeaponSpecial.DarkSlash: return new Color(0.55f, 0.25f, 0.95f, 1f);
            case WeaponSpecial.DeathSlash: return new Color(0.75f, 0.9f, 0.7f, 1f);
            case WeaponSpecial.BloodSlash: return new Color(1f, 0.2f, 0.25f, 1f);
            case WeaponSpecial.SpiritSlash: return new Color(0.45f, 1f, 0.95f, 1f);
            case WeaponSpecial.IceSlash: return new Color(0.7f, 0.92f, 1f, 1f);
            case WeaponSpecial.EarthSlash: return new Color(0.75f, 0.55f, 0.3f, 1f);
            default: return Color.white;
        }
    }

    private Sprite More(int i) => effects.moreIcons != null && effects.moreIcons.Length > 0 ? effects.moreIcons[i % effects.moreIcons.Length] : null;

    private Sprite IconAt(int i) => effects.slashIcons != null && i < effects.slashIcons.Length ? effects.slashIcons[i] : null;
    private static Sprite Middle(Sprite[] frames) => frames != null && frames.Length > 0 ? frames[frames.Length / 2] : null;

    public static Element SpecialElement(WeaponSpecial special)
    {
        switch (special)
        {
            case WeaponSpecial.FireSlash: case WeaponSpecial.FireArrow: return Element.Fire;
            case WeaponSpecial.WaterSlash: return Element.Water;
            case WeaponSpecial.LightningSlash: case WeaponSpecial.LightningArrow: return Element.Lightning;
            case WeaponSpecial.PoisonSlash: case WeaponSpecial.PoisonArrow: return Element.Poison;
            case WeaponSpecial.WindSlash: return Element.Wind;
            case WeaponSpecial.UltimateSlash: return Element.Light;
            case WeaponSpecial.FrostArrow: return Element.Ice;
            case WeaponSpecial.EarthArrow: return Element.Earth;
            case WeaponSpecial.LightArrow: return Element.Light;
            case WeaponSpecial.DarkSlash: case WeaponSpecial.DarkArrow: return Element.Dark;
            case WeaponSpecial.DeathSlash: case WeaponSpecial.DeathArrow: return Element.Death;
            case WeaponSpecial.BloodSlash: case WeaponSpecial.BloodArrow: return Element.Blood;
            case WeaponSpecial.SpiritSlash: case WeaponSpecial.SpiritArrow: return Element.Spirit;
            case WeaponSpecial.IceSlash: return Element.Ice;
            case WeaponSpecial.EarthSlash: return Element.Earth;
            case WeaponSpecial.WaterArrow: return Element.Water;
            case WeaponSpecial.WindArrow: return Element.Wind;
            default: return Element.None;
        }
    }

    public static bool IsSword(WeaponSpecial special) =>
        special >= WeaponSpecial.FireSlash && special <= WeaponSpecial.UltimateSlash ||
        special >= WeaponSpecial.DarkSlash && special <= WeaponSpecial.SpiritSlash ||
        special == WeaponSpecial.IceSlash || special == WeaponSpecial.EarthSlash;

    // The newer elements (Dark, Death, Blood, Spirit, Light arrows) share one code path.
    public static bool IsNewElement(WeaponSpecial special) => special >= WeaponSpecial.DarkSlash;

    public static Color SpecialColor(WeaponSpecial special)
    {
        switch (special)
        {
            case WeaponSpecial.FireArrow: return new Color(1f, 0.55f, 0.2f, 1f);
            case WeaponSpecial.FrostArrow: return new Color(0.55f, 0.85f, 1f, 1f);
            case WeaponSpecial.PoisonArrow: return new Color(0.55f, 1f, 0.45f, 1f);
            case WeaponSpecial.LightningArrow: return new Color(1f, 1f, 0.5f, 1f);
            case WeaponSpecial.EarthArrow: return new Color(0.8f, 0.6f, 0.35f, 1f);
            default: return IsNewElement(special) ? GearItem.ElementColor(SpecialElement(special)) : Color.white;
        }
    }

    // Tagalog names (gear words are Tagalog), English in the description.
    public static string SpecialName(WeaponSpecial special)
    {
        switch (special)
        {
            case WeaponSpecial.FireSlash: return "Hiwang Apoy";
            case WeaponSpecial.WaterSlash: return "Hiwang Tubig";
            case WeaponSpecial.LightningSlash: return "Hiwang Kidlat";
            case WeaponSpecial.PoisonSlash: return "Hiwang Lason";
            case WeaponSpecial.WindSlash: return "Hiwang Hangin";
            case WeaponSpecial.UltimateSlash: return "Hiwang Liwanag";
            case WeaponSpecial.FireArrow: return "Palasong Apoy";
            case WeaponSpecial.FrostArrow: return "Palasong Yelo";
            case WeaponSpecial.PoisonArrow: return "Palasong Lason";
            case WeaponSpecial.LightningArrow: return "Palasong Kidlat";
            case WeaponSpecial.EarthArrow: return "Palasong Lupa";
            case WeaponSpecial.DarkSlash: return "Hiwang Dilim";
            case WeaponSpecial.DeathSlash: return "Hiwang Kamatayan";
            case WeaponSpecial.BloodSlash: return "Hiwang Dugo";
            case WeaponSpecial.SpiritSlash: return "Hiwang Diwa";
            case WeaponSpecial.LightArrow: return "Palasong Liwanag";
            case WeaponSpecial.DarkArrow: return "Palasong Dilim";
            case WeaponSpecial.DeathArrow: return "Palasong Kamatayan";
            case WeaponSpecial.BloodArrow: return "Palasong Dugo";
            case WeaponSpecial.SpiritArrow: return "Palasong Diwa";
            case WeaponSpecial.IceSlash: return "Hiwang Yelo";
            case WeaponSpecial.EarthSlash: return "Hiwang Lupa";
            case WeaponSpecial.WaterArrow: return "Palasong Tubig";
            case WeaponSpecial.WindArrow: return "Palasong Hangin";
            default: return "";
        }
    }

    public static string SpecialText(WeaponSpecial special)
    {
        switch (special)
        {
            case WeaponSpecial.FireSlash: return "Fire slash: sets enemies on fire (burn).";
            case WeaponSpecial.WaterSlash: return "Water slash: pushes enemies back.";
            case WeaponSpecial.LightningSlash: return "Lightning slash: stuns enemies.";
            case WeaponSpecial.PoisonSlash: return "Poison slash: poisons and slows.";
            case WeaponSpecial.WindSlash: return "Two wind slashes: knocks enemies up.";
            case WeaponSpecial.UltimateSlash: return "Golden slash all around you: burns.";
            case WeaponSpecial.FireArrow: return "Exploding arrow: area damage + burn.";
            case WeaponSpecial.FrostArrow: return "Ice arrow: freezes enemies around the hit.";
            case WeaponSpecial.PoisonArrow: return "Poison arrow: a cloud that poisons and slows.";
            case WeaponSpecial.LightningArrow: return "Lightning arrow (45 energy): thunder from the sky on every enemy it passes, jumps to nearby enemies. Pure damage.";
            case WeaponSpecial.EarthArrow: return "Earth arrow: knocks enemies up and back.";
            case WeaponSpecial.DarkSlash: return "Shadow slash: curses enemies (they take +25% damage).";
            case WeaponSpecial.DeathSlash: return "Grave slash: reaps normal enemies below 15% HP.";
            case WeaponSpecial.BloodSlash: return "Blood slash: every enemy hit heals you a little.";
            case WeaponSpecial.SpiritSlash: return "Spirit slash: can release spirits that chase enemies.";
            case WeaponSpecial.LightArrow: return "Holy arrow: a burst of golden light.";
            case WeaponSpecial.DarkArrow: return "Shadow arrow: a dark blast that curses (+25% damage taken).";
            case WeaponSpecial.DeathArrow: return "Grave arrow: reaps normal enemies below 15% HP.";
            case WeaponSpecial.BloodArrow: return "Blood arrow: a red blast that heals you.";
            case WeaponSpecial.SpiritArrow: return "Spirit arrow: blast + 2 spirits that chase enemies.";
            case WeaponSpecial.IceSlash: return "Ice slash: chills and briefly freezes enemies.";
            case WeaponSpecial.EarthSlash: return "Earth slash: a heavy blow that knocks enemies up.";
            case WeaponSpecial.WaterArrow: return "Water arrow: a wave that pushes enemies away.";
            case WeaponSpecial.WindArrow: return "Wind arrow: a gust that throws enemies up and back.";
            default: return "";
        }
    }
}

// The flying special arrow. Lightning arrows go through enemies; the others burst on the
// first enemy or wall they hit.
public class SpecialArrow : MonoBehaviour
{
    public WeaponSkill owner;
    public WeaponSpecial special;
    public Vector2 direction;

    private const float Speed = 13f, Range = 11f;
    private float travelled;
    private bool done;
    private readonly System.Collections.Generic.HashSet<Collider2D> alreadyHit = new System.Collections.Generic.HashSet<Collider2D>();

    void Update()
    {
        float step = Speed * Time.deltaTime;
        transform.position += (Vector3)(direction * step);
        travelled += step;
        if (travelled >= Range) Finish(null);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (done || owner == null) return;

        if (other.CompareTag("Enemy"))
        {
            if (!alreadyHit.Add(other)) return;
            owner.ArrowHit(special, transform.position, other);
            if (special != WeaponSpecial.LightningArrow) Finish(other, true);
            return;
        }

        // A wall (solid, not a trigger, not the player).
        if (!other.isTrigger && other.GetComponentInParent<PlayerHealth>() == null) Finish(null);
    }

    private void Finish(Collider2D enemy, bool alreadyBurst = false)
    {
        if (done) return;
        done = true;
        if (owner != null && special == WeaponSpecial.LightningArrow) owner.ThunderFinale(transform.position);
        else if (!alreadyBurst && owner != null) owner.ArrowHit(special, transform.position, enemy);
        Destroy(gameObject);
    }
}
