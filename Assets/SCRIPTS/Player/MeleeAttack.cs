using UnityEngine;

// Bagani's attack kit:
//  Space = free sword swing; HOLD it to keep swinging. Every 3rd swing in a row is a heavy hit
//          (bigger, x1.8 damage, knocks enemies back, "Attack 2" pose).
//  Q     = "Sugod" (charge): a dash slash - Bagani can't be hurt during the dash and cuts everything
//          he passes (a special sword's skill takes Q over, see WeaponSkill).
//  Passive "Tapang" (courage): every hit he takes adds a rage stack (+6% damage, max 5, 6 s).
public class MeleeAttack : MonoBehaviour
{
    [Header("Normal attack (Space) - free, instant, short range")]
    public float normalRange = 1.8f;   // was 2.6 (hit ~2.7u ahead - longer than his body)
    public int normalDamage = 15;   // balance pass 2026-12-13 (was 30: Bagani out-damaged the others x5)
    public float normalSwingAngle = 70f;
    public float normalSwingDuration = 0.15f;
    public float normalCooldown = 0.35f;

    // Attack-speed buffs lower this (0.85 = swings come 15% sooner).
    [HideInInspector] public float cooldownMultiplier = 1f;

    [Header("Special attack (Q) - costs energy, sends out a slash")]
    public PlayerEnergy energy;
    public BulletPool slashPool;
    public float specialEnergyCost = 20f;
    public float specialSwingAngle = 90f;
    public float specialSwingDuration = 0.2f;
    public float specialCooldown = 0.5f;
    public float slashOffset = 0.5f;

    private Vector2 aimDirection = Vector2.up;
    public Vector2 AimDirection => aimDirection;
    private PlayerWalkAnimator walkAnimator;
    private HeroSpriteAnimator heroSprite;   // the Warrior sprite (if Bagani uses it)
    public string specialAnimation = "Attack 2";
    private float normalCooldownTimer;
    private float specialCooldownTimer;

    [Header("Combo - every 3rd swing in a row is a heavy hit")]
    public float comboResetTime = 1.1f;
    public float heavyDamageMultiplier = 1.8f;
    public float heavyKnockback = 1.4f;
    private int comboCount;

    [Header("Swing look")]
    public Sprite swingArc;               // the silver crescent (FX/SwordArc.png, from the Reaper pack's SlashFX)
    private bool swingFlip;
    private float lastSwingTime = -10f;
    public int ComboStep => Time.time - lastSwingTime > comboResetTime ? 0 : comboCount % 3;

    [Header("Q - Sugod dash slash")]
    public float dashDistance = 4f;
    public float dashTime = 0.2f;
    public float dashDamage = 28f;   // was 45: Q now costs 10, so it's weaker
    public float dashWidth = 0.9f;
    private float dashLeft, dashDistanceNow = 4f, dashTimeNow = 0.2f;
    private Vector2 dashDirection;
    private readonly System.Collections.Generic.HashSet<EnemyHealth> dashHit = new System.Collections.Generic.HashSet<EnemyHealth>();
    public bool IsDashing => dashLeft > 0f;

    [Header("Hold Q - free dodge dash (no cost, no damage)")]
    public float holdTime = 0.25f;        // hold Q this long = dash instead of Sugod
    public float dodgeDistance = 2.8f;
    public float dodgeTime = 0.15f;
    public float dodgeCooldown = 1.2f;
    private float qDownAt = -1f, qTapUntil, dodgeReady;
    private bool qHeldDashed, dashCuts;
    public float DodgeLeft => Mathf.Max(0f, dodgeReady - Time.time);

    // A short Q tap that a special sword's skill (WeaponSkill) should use. Consumed once.
    public bool ConsumeQTap()
    {
        if (Time.time > qTapUntil) return false;
        qTapUntil = 0f;
        return true;
    }

    private void DodgeDash()
    {
        if (Time.time < dodgeReady) { HeroHUD.SkillBlocked(KeyCode.Q, "DASH IN " + DodgeLeft.ToString("0.0") + "s"); return; }
        PlayerAilments held = GetComponent<PlayerAilments>();
        if (held != null && (held.Has(Ailment.Stun) || held.Has(Ailment.Stone) || held.Has(Ailment.Freeze) || held.Has(Ailment.Possess)))
        { HeroHUD.SkillBlocked(KeyCode.Q, "CAN'T MOVE!"); return; }

        dodgeReady = Time.time + dodgeCooldown;
        GameAudio.Play(Sfx.SwordSwing, 0.55f, 1.6f);   // whoosh
        GameAudio.Play(Sfx.Footstep, 0.6f, 0.8f, 0f);
        Vector2 move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        dashDirection = move.sqrMagnitude > 0.01f ? move.normalized : aimDirection.normalized;
        dashDistanceNow = dodgeDistance;
        dashTimeNow = dodgeTime;
        dashLeft = dodgeTime;
        dashCuts = false;
        PlayerHealth health = GetComponent<PlayerHealth>();
        if (health != null) health.dodgeUntil = Time.time + dodgeTime + 0.08f;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.dust2, (Vector2)transform.position + Vector2.down * 0.45f, 0f, 0.9f, 22f);
    }

    [Header("Passive - Tapang (rage from hits taken)")]
    public int maxRage = 5;
    public float ragePerStack = 0.06f;
    public float rageSeconds = 6f;
    private int rage;
    private float rageUntil;
    public int Rage => Time.time < rageUntil ? rage : 0;
    public float RageMultiplier => 1f + Rage * ragePerStack;

    // Called by PlayerHealth after a hit lands.
    public void AddRage()
    {
        if (!enabled) return;
        if (Time.time >= rageUntil) rage = 0;
        rage = Mathf.Min(maxRage, rage + 1);
        rageUntil = Time.time + rageSeconds;
        PlayerHealth health = GetComponent<PlayerHealth>();
        if (health != null) DamagePopup.ShowAbove(health, rage >= maxRage ? "TAPANG MAX!" : "TAPANG x" + rage, new Color(1f, 0.45f, 0.2f, 1f));
        if (rage >= maxRage) GameAudio.Play(Sfx.FireSpell, 0.6f, 0.8f, 1f);
    }

    void Start()
    {
        walkAnimator = GetComponent<PlayerWalkAnimator>();
    }

    void OnEnable()
    {
        heroSprite = GetComponentInChildren<HeroSpriteAnimator>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;   // loading screen is up

        Vector2 movementInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        if (movementInput != Vector2.zero)
        {
            aimDirection = movementInput.normalized;
        }

        if (normalCooldownTimer > 0f)
        {
            normalCooldownTimer -= Time.deltaTime;
        }

        if (specialCooldownTimer > 0f)
        {
            specialCooldownTimer -= Time.deltaTime;
        }

        UpdateDash();
        UpdateRageGlow();
        if (IsDashing) return;

        // Hold Space to keep swinging.
        if (Input.GetKey(KeyCode.Space) && normalCooldownTimer <= 0f)
        {
            NormalSwing();
        }

        // A sword with a special (WeaponSkill) uses Q instead.
        // Q: a TAP (released within holdTime) = Sugod or the sword's own skill; HOLD = free dodge dash.
        if (Input.GetKeyDown(KeyCode.Q)) { qDownAt = Time.time; qHeldDashed = false; }
        if (Input.GetKey(KeyCode.Q) && !qHeldDashed && qDownAt > 0f && Time.time - qDownAt >= holdTime)
        {
            qHeldDashed = true;
            DodgeDash();
        }
        bool tap = Input.GetKeyUp(KeyCode.Q) && !qHeldDashed && qDownAt > 0f && Time.time - qDownAt < holdTime;
        if (Input.GetKeyUp(KeyCode.Q)) qDownAt = -1f;
        if (tap) qTapUntil = Time.time + 0.25f;   // WeaponSkill picks this up when a special sword owns Q

        if (tap && specialCooldownTimer <= 0f && !WeaponSkill.TakesQ(gameObject) && energy != null)
        {
            PlayerAilments held = GetComponent<PlayerAilments>();
            if (held != null && (held.Has(Ailment.Stun) || held.Has(Ailment.Stone) || held.Has(Ailment.Freeze) || held.Has(Ailment.Possess)))
                HeroHUD.SkillBlocked(KeyCode.Q, "CAN'T MOVE!");
            else if (energy.TrySpend(specialEnergyCost)) SpecialSlash();
            else HeroHUD.SkillBlocked(KeyCode.Q, HeroHUD.Need(specialEnergyCost * energy.costMultiplier));
        }
    }

    private void NormalSwing()
    {
        if (Time.time - lastSwingTime > comboResetTime) comboCount = 0;
        comboCount++;
        lastSwingTime = Time.time;
        bool heavy = comboCount % 3 == 0;
        GameAudio.Play(heavy ? Sfx.SwordClash : Sfx.SwordSwing, heavy ? 0.8f : 0.55f, heavy ? 0.85f : 1f, 0.05f);

        normalCooldownTimer = normalCooldown * cooldownMultiplier * PlayerStats.CooldownOf(this) * (heavy ? 1.4f : 1f);
        if (heroSprite != null)
        {
            if (heavy) heroSprite.PlayCustom(specialAnimation, 0.35f);
            else heroSprite.PlayAttack();
        }

        if (walkAnimator != null)
        {
            walkAnimator.TriggerAttack(heavy ? specialSwingAngle : normalSwingAngle, heavy ? specialSwingDuration : normalSwingDuration);
        }

        // A wide arc in front of Bagani: everything inside gets hit (the heavy hit reaches further).
        float reach = normalRange * (heavy ? 1.2f : 1f);
        Vector2 hitCenter = (Vector2)transform.position + aimDirection * (reach * 0.45f);
        Collider2D[] hits = Physics2D.OverlapCircleAll(hitCenter, reach * 0.6f);
        if (heavy) HeavyFX(hitCenter);
        SwingArc(reach, heavy);

        foreach (Collider2D hit in hits)
        {
            ThornBush thorn = hit.GetComponent<ThornBush>();
            if (thorn != null) { thorn.Hit(); continue; }

            SecretSpot secret = hit.GetComponent<SecretSpot>();
            if (secret != null) { secret.Hit(); continue; }

            // A fire / wind sword lights dry brush / cuts snare roots.
            IFieldTarget field = hit.GetComponent<IFieldTarget>();
            if (field != null) { field.HitBy(ElementChart.AttackElement(this)); continue; }

            if (!hit.CompareTag("Enemy")) continue;

            EnemyHealth enemyHealth = hit.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                bool crit = Random.value < PlayerStats.CritChanceOf(this);
                float amount = normalDamage * PlayerStats.AttackMultiplier(this) * (crit ? PlayerStats.CritDamage : 1f)
                             * RageMultiplier * (heavy ? heavyDamageMultiplier : 1f);
                GearPowers powers = GearPowers.Of(this);
                if (powers != null) amount = powers.Modify(enemyHealth, amount);
                enemyHealth.TakeDamage(Mathf.RoundToInt(amount), crit, ElementChart.AttackElement(this));
                if (powers != null) powers.OnHit(enemyHealth, crit, amount);
                if (heavy && enemyHealth != null && enemyHealth.currentHealth > 0 && !enemyHealth.IsBoss)
                    EnemyStatus.On(enemyHealth.gameObject).Knock(transform.position, heavyKnockback, false);
            }
        }
    }

    // Q: Sugod. Bagani dashes along his aim, can't be hurt on the way, and cuts every enemy he passes.
    private void SpecialSlash()
    {
        specialCooldownTimer = specialCooldown;
        HeroHUD.SkillUsed(KeyCode.Q);
        GameAudio.Play(Sfx.SwordSwing, 0.9f, 0.75f);
        GameAudio.Play(Sfx.SwordClash, 0.5f, 0.7f);
        GameAudio.Play(Sfx.Footstep, 0.7f, 0.7f, 0f);
        if (heroSprite != null) heroSprite.PlayCustom(specialAnimation, dashTime + 0.2f);
        if (walkAnimator != null) walkAnimator.TriggerAttack(specialSwingAngle, specialSwingDuration);

        dashDirection = aimDirection.sqrMagnitude > 0.01f ? aimDirection.normalized : Vector2.right;
        dashDistanceNow = dashDistance;
        dashTimeNow = dashTime;
        dashCuts = true;
        dashLeft = dashTime;
        dashHit.Clear();
        PlayerHealth health = GetComponent<PlayerHealth>();
        if (health != null) health.dodgeUntil = Time.time + dashTime + 0.1f;

        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.dust2, (Vector2)transform.position + Vector2.down * 0.45f, 0f, 1.1f, 20f);
        CameraFollow.Shake(0.08f, 0.12f);
    }

    private void UpdateDash()
    {
        if (dashLeft <= 0f) return;
        float dt = Mathf.Min(dashLeft, Time.deltaTime);
        dashLeft -= dt;

        float step = dashDistanceNow / Mathf.Max(0.01f, dashTimeNow) * dt;
        Vector2 here = transform.position;
        Vector2 next = RoomArea.Clamp(here + dashDirection * step);
        if (RoomArea.Blocked(next + Vector2.down * 0.45f, 0.25f)) dashLeft = 0f;   // stops at props / walls
        else transform.position = new Vector3(next.x, next.y, transform.position.z);

        // Afterimage trail.
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null && Random.value < 0.6f)
        {
            float angle = Mathf.Atan2(dashDirection.y, dashDirection.x) * Mathf.Rad2Deg;
            Sprite[] trail = fx.windSlash != null && fx.windSlash.Length > 0 ? fx.windSlash : fx.sparkle;
            EffectPlayer.Play(trail, transform.position, angle, 0.7f, 30f, color: new Color(1f, 0.9f, 0.6f, 0.8f));
        }

        // Cut everything in the dash's path (once each) - Sugod only; the free dodge doesn't hit.
        if (dashCuts)
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, dashWidth))
        {
            IFieldTarget field = hit.GetComponent<IFieldTarget>();
            if (field != null) { field.HitBy(ElementChart.AttackElement(this)); continue; }
            if (!hit.CompareTag("Enemy")) continue;
            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            if (enemy == null || enemy.currentHealth <= 0 || !dashHit.Add(enemy)) continue;

            bool crit = Random.value < PlayerStats.CritChanceOf(this);
            float amount = dashDamage * PlayerStats.AttackMultiplier(this) * PlayerStats.SkillPower(this)
                         * RageMultiplier * (crit ? PlayerStats.CritDamage : 1f);
            GearPowers powers = GearPowers.Of(this);
            if (powers != null) amount = powers.Modify(enemy, amount);
            enemy.TakeDamage(Mathf.RoundToInt(amount), crit, ElementChart.AttackElement(this));
            if (powers != null) powers.OnHit(enemy, crit, amount);
            if (fx != null) EffectPlayer.Play(fx.pixelBoom, enemy.transform.position, Random.Range(0f, 360f), 0.8f, 24f);
        }

        if (dashLeft <= 0f && fx != null)
            EffectPlayer.Play(fx.dust, (Vector2)transform.position + Vector2.down * 0.45f, 0f, 1f, 20f);
    }

    // A silver crescent that sweeps across the swing and fades (left-right swings alternate).
    private void SwingArc(float reach, bool heavy)
    {
        if (swingArc == null) return;
        swingFlip = !swingFlip;
        GameObject go = new GameObject("SwordArc");
        go.transform.position = transform.position + (Vector3)(aimDirection * reach * 0.5f) + Vector3.up * 0.15f;
        SpriteRenderer r = go.AddComponent<SpriteRenderer>();
        r.sprite = swingArc;
        r.sortingOrder = 9;
        r.color = heavy ? new Color(1f, 0.92f, 0.65f, 0.95f) : new Color(0.92f, 0.97f, 1f, 0.85f);
        if (RoomManager.glowMaterialShared != null) r.sharedMaterial = RoomManager.glowMaterialShared;
        float size = reach / 1.65f * (heavy ? 1.35f : 1.05f);
        go.transform.localScale = new Vector3(size, swingFlip ? -size : size, 1f);
        float aim = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        go.AddComponent<SwordArcSweep>().Begin(r, aim, swingFlip ? -1f : 1f, heavy ? 0.2f : 0.14f, heavy ? 120f : 90f);
    }

    private void HeavyFX(Vector2 at)
    {
        CameraFollow.Shake(0.1f, 0.12f);
        SkillEffects fx = WeaponSkill.Effects;
        if (fx == null) return;
        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;
        EffectPlayer.Play(fx.ultimateSlash, at, angle, 1.1f, 28f, color: new Color(1f, 0.95f, 0.75f, 1f));
        EffectPlayer.Play(fx.dust2, at + Vector2.down * 0.3f, 0f, 1f, 20f);
    }

    // Rage glow: small orange sparks while Tapang is up (more stacks = more sparks).
    private void UpdateRageGlow()
    {
        int r = Rage;
        if (r <= 0 || WeaponSkill.Effects == null || Random.value > r * 0.04f) return;
        EffectPlayer.Play(WeaponSkill.Effects.sparkle, (Vector2)transform.position + Random.insideUnitCircle * 0.5f, 0f, 0.4f, 12f,
                          color: new Color(1f, 0.45f, 0.15f, 1f));
    }
}

// Turns the crescent through the swing (from one side of the aim to the other) and fades it out.
public class SwordArcSweep : MonoBehaviour
{
    private SpriteRenderer look;
    private float aim, side, time, arc, t;
    private Color start;

    public void Begin(SpriteRenderer r, float aimAngle, float direction, float seconds, float arcDegrees)
    {
        look = r; aim = aimAngle; side = direction; time = seconds; arc = arcDegrees; start = r.color;
        Apply(0f);
    }

    void Update()
    {
        t += Time.deltaTime;
        float k = Mathf.Clamp01(t / time);
        Apply(k);
        if (t >= time + 0.08f) Destroy(gameObject);
    }

    private void Apply(float k)
    {
        float angle = aim + side * Mathf.Lerp(arc / 2f, -arc / 2f, 1f - (1f - k) * (1f - k));
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
        if (look != null) look.color = new Color(start.r, start.g, start.b, start.a * (k < 0.6f ? 1f : 1f - (k - 0.6f) / 0.5f));
    }
}
