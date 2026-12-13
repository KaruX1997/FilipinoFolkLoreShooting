using System.Collections;
using UnityEngine;

// Runs the passive powers of the worn belt and amulet (GearCatalog: Bakas ng Apoy, Kislap, ...)
// and the "Bisa" set bonus (3+ worn items with the same element = elemental bursts on hits).
// Added to the Player at run start by RoomManager. Attack scripts call Modify/OnHit,
// EnemyHealth calls OnKill, PlayerHealth calls BeforeHurt/AfterHurt.
public class GearPowers : MonoBehaviour
{
    private PlayerGear gear;
    private PlayerHealth health;
    private PlayerEnergy energy;
    private PlayerController walker;

    private Vector3 lastPosition;
    private float trail, chillTimer, stormTimer = 6f, stillTime, healCarry, leafTimer;
    private float speedBoostLeft, dustTimer, spikesCooldown, moonCooldown, moonShieldLeft, lifeCooldown, setCooldown;
    private float spentCarry;
    private int hitCount;
    private float shadowReady, spiritGuide = 4f, bloodCooldown, blessingTimer;
    private bool blessed;

    public static GearPowers Of(Component user) => user != null ? user.GetComponent<GearPowers>() : null;

    private bool Has(GearPower power) => gear != null && gear.HasPower(power);
    private float Power => PlayerStats.SkillPower(this);
    private int Tick => Mathf.Max(1, Mathf.RoundToInt(4f * Power));

    void Start()
    {
        gear = GetComponent<PlayerGear>();
        health = GetComponent<PlayerHealth>();
        energy = GetComponent<PlayerEnergy>();
        walker = GetComponent<PlayerController>();
        lastPosition = transform.position;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        float dt = Time.deltaTime;
        float moved = Vector2.Distance(transform.position, lastPosition);
        lastPosition = transform.position;
        if (moved > 3f) moved = 0f;   // a portal teleport, not a step

        spikesCooldown -= dt; moonCooldown -= dt; moonShieldLeft -= dt; lifeCooldown -= dt; setCooldown -= dt;
        SkillEffects fx = WeaponSkill.Effects;

        shadowReady -= dt; bloodCooldown -= dt;

        // Gabay ng Anito: a guardian spirit every 4 s.
        if (Has(GearPower.GabayNgAnito))
        {
            spiritGuide -= dt;
            if (spiritGuide <= 0f)
            {
                if (Nearest(8f) != null)
                {
                    spiritGuide = 4f;
                    SpiritWisp.Send(transform.position + Vector3.up * 0.6f, 15f * Power, GearItem.ElementColor(Element.Spirit));
                }
                else spiritGuide = 0.5f;
            }
        }

        // Basbas ng Diwata: a blessing that blocks one hit, every 12 s.
        if (Has(GearPower.BasbasNgDiwata) && !blessed)
        {
            blessingTimer -= dt;
            if (blessingTimer <= 0f)
            {
                blessed = true;
                EffectPlayer.Play(fx?.spiritRise, transform.position + new Vector3(0f, -0.4f, 0f), 0f, 0.9f, 18f, color: GearItem.ElementColor(Element.Spirit));
            }
        }
        else if (!Has(GearPower.BasbasNgDiwata)) blessed = false;

        // Gaan ng Balahibo: cheaper skills.
        if (energy != null)
            energy.costMultiplier = (Has(GearPower.GaanNgBalahibo) ? 0.8f : 1f)
                                  * (gear != null ? (1f - gear.Gems.skillCostCut) * GearForge.SkillCost(gear.heroNumber) : 1f);

        // Bakas ng Apoy: a trail of fire.
        if (Has(GearPower.BakasNgApoy))
        {
            trail += moved;
            if (trail >= 1.1f) { trail = 0f; StartCoroutine(FireTrail(transform.position + new Vector3(0f, -0.4f, 0f))); }
        }

        // Lamig na Hakbang: chill enemies close by.
        if (Has(GearPower.LamigNaHakbang))
        {
            chillTimer -= dt;
            if (chillTimer <= 0f)
            {
                chillTimer = 0.5f;
                foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, 1.6f))
                {
                    if (!hit.CompareTag("Enemy")) continue;
                    EnemyStatus.On(hit.gameObject).Chill(1f, 0.6f);
                    EffectPlayer.Play(fx?.sparkle, hit.transform.position, Random.Range(0f, 90f), 0.35f, 5f, color: GearItem.ElementColor(Element.Ice));
                }
            }
        }

        // Mata ng Bagyo: thunder on the nearest enemy every 6 s.
        if (Has(GearPower.MataNgBagyo))
        {
            stormTimer -= dt;
            if (stormTimer <= 0f)
            {
                EnemyHealth target = Nearest(7f);
                if (target != null)
                {
                    stormTimer = 6f;
                    ElementFX.SkyBolt(target.transform.position, 0.9f, Random.Range(0, 4));
                    Hurt(target, 25f * Power);
                }
                else stormTimer = 0.5f;
            }
        }

        // Ugat ng Lupa: stand still to heal.
        if (Has(GearPower.UgatNgLupa) && health != null)
        {
            stillTime = moved < 0.001f ? stillTime + dt : 0f;
            if (stillTime >= 1f && health.currentHealth < health.maxHealth)
            {
                healCarry += health.maxHealth * 0.03f * dt;
                if (healCarry >= 1f) { health.Heal(Mathf.FloorToInt(healCarry)); healCarry -= Mathf.Floor(healCarry); }
                leafTimer -= dt;
                if (leafTimer <= 0f)
                {
                    leafTimer = 0.35f;
                    EffectPlayer.Play(fx?.dust2, transform.position + (Vector3)(Random.insideUnitCircle * 0.5f), 0f, 0.5f, 14f,
                                      color: new Color(0.5f, 1f, 0.5f, 1f));
                }
            }
        }

        // Bilis ng Hangin: speed burst after a kill.
        speedBoostLeft -= dt;
        if (walker != null) walker.powerSpeedMultiplier = speedBoostLeft > 0f ? 1.3f : 1f;
        if (speedBoostLeft > 0f && moved > 0f)
        {
            dustTimer -= dt;
            if (dustTimer <= 0f)
            {
                dustTimer = 0.1f;
                EffectPlayer.Play(fx?.dust, transform.position + new Vector3(0f, -0.45f, 0f), 0f, 0.6f, 18f, color: GearItem.ElementColor(Element.Wind));
            }
        }

        // Puso ng Bulkan: a fire blast for every 60 energy spent.
        if (energy != null)
        {
            float spent = energy.TakeSpent();
            if (Has(GearPower.PusoNgBulkan))
            {
                spentCarry += spent;
                if (spentCarry >= 60f)
                {
                    spentCarry -= 60f;
                    ElementFX.ShieldNova(this, Element.Fire);
                }
            }
        }
    }

    private IEnumerator FireTrail(Vector3 spot)
    {
        SkillEffects fx = WeaponSkill.Effects;
        for (int i = 0; i < 4; i++)
        {
            if (i % 2 == 0) EffectPlayer.Play(ElementFX.Pick(fx?.flames1, fx?.flames2, fx?.flames3), spot + new Vector3(0f, 0.25f, 0f), 0f, 0.7f, 16f);
            foreach (Collider2D hit in Physics2D.OverlapCircleAll(spot, 0.7f))
            {
                if (hit.CompareTag("Enemy")) EnemyStatus.On(hit.gameObject).Burn(Tick, 2f);
            }
            yield return new WaitForSeconds(0.5f);
        }
    }

    // ---------------------------------------------------------------- called by attacks

    // More damage before the hit lands (Ngipin ng Sawa vs poisoned enemies).
    public float Modify(EnemyHealth target, float amount)
    {
        if (target == null) return amount;
        // Light Hiyas: more damage to Elites and Bosses.
        if (gear != null && gear.Gems.bossDamagePct > 0f && (target.IsBoss || target.isElite)) amount *= 1f + gear.Gems.bossDamagePct / 100f;
        if (Has(GearPower.PusongAswang) && health != null && health.currentHealth < health.maxHealth * 0.5f) amount *= 1.25f;
        if (!Has(GearPower.NgipinNgSawa)) return amount;
        EnemyStatus status = target.GetComponent<EnemyStatus>();
        return status != null && status.IsPoisoned ? amount * 1.25f : amount;
    }

    // After one of your attacks hit an enemy.
    public void OnHit(EnemyHealth target, bool crit, float amount = 0f)
    {
        if (target == null) return;
        Vector3 spot = target.transform.position;
        SkillEffects fx = WeaponSkill.Effects;
        GemHit(target, amount);

        if (Has(GearPower.Kislap) && ++hitCount % 6 == 0)
        {
            ElementFX.SkyBolt(spot, 0.8f, hitCount / 6);
            Hurt(target, 20f * Power);
        }

        if (crit && Has(GearPower.LasonSaDugo) && target.currentHealth > 0)
        {
            EnemyStatus.On(target.gameObject).Poison(Tick, 3f, 1f);
            EffectPlayer.Play(fx?.poisonBurst, spot, 0f, 0.6f, 20f);
        }

        if (crit && Has(GearPower.Sinag)) ElementFX.Burst(Element.Light, spot, 12f * Power, 1.5f, this);

        // Anino ng Gabi: a shadow strike every 5 s.
        if (Has(GearPower.AninoNgGabi) && shadowReady <= 0f && target.currentHealth > 0)
        {
            shadowReady = 5f;
            ElementFX.BurstVisual(Element.Dark, spot, 1.2f, this);
            EnemyStatus.On(target.gameObject).Curse(3f);
            Hurt(target, 30f * Power);
        }

        // Uhaw ng Aswang: drink 1 HP per hit (max 5 a second).
        if (Has(GearPower.UhawNgAswang) && bloodCooldown <= 0f && health != null && health.currentHealth < health.maxHealth)
        {
            bloodCooldown = 0.2f;
            health.Heal(1);
            EffectPlayer.Play(fx?.splash, spot, 0f, 0.4f, 22f, color: GearItem.ElementColor(Element.Blood));
        }

        // Hininga ng Kamatayan: reap the weak.
        if (Has(GearPower.HiningaNgKamatayan) && target.currentHealth > 0 && !target.IsBoss && target.currentHealth < target.maxHealth * 0.12f)
        {
            EffectPlayer.Play(fx?.spiritRise, spot, 0f, 1.1f, 18f, color: GearItem.ElementColor(Element.Death));
            target.TakeDamage(target.currentHealth, true);
        }

        // Bisa: 3+ items of one element.
        if (gear != null && gear.SetElement != Element.None && setCooldown <= 0f)
        {
            gear.elementCount.TryGetValue(gear.SetElement, out int pieces);
            if (Random.value < (pieces >= 4 ? 0.35f : 0.25f))
            {
                setCooldown = 0.4f;
                ElementFX.Burst(gear.SetElement, spot, 15f * Power, 1.6f, this);
            }
        }
    }

    // Hiyas gems (Player/GearForge): infusion (part of the hit again in the gem's element) + each gem's on-hit buff.
    private float gemHealCooldown;
    private void GemHit(EnemyHealth target, float amount)
    {
        if (gear == null || target.currentHealth <= 0) return;
        GearForge.Totals g = gear.Gems;
        if (amount > 0f)
            foreach (System.Collections.Generic.KeyValuePair<Element, float> p in g.infusion)
            {
                int extra = Mathf.RoundToInt(amount * p.Value);
                if (extra >= 1 && target.currentHealth > 0) target.TakeDamage(extra, false, p.Key);
            }
        if (target.currentHealth <= 0) return;
        EnemyStatus status = null;
        if (g.burnChance > 0f && Random.value < g.burnChance) (status = EnemyStatus.On(target.gameObject)).Burn(Tick, 2.5f);
        if (g.chillChance > 0f && Random.value < g.chillChance) (status ?? (status = EnemyStatus.On(target.gameObject))).Chill(2f, 0.6f);
        if (g.poisonChance > 0f && Random.value < g.poisonChance) (status ?? (status = EnemyStatus.On(target.gameObject))).Poison(Tick, 3f, 0.85f);
        if (g.curseChance > 0f && Random.value < g.curseChance) (status ?? (status = EnemyStatus.On(target.gameObject))).Curse(3f);
        if (g.lifestealChance > 0f && gemHealCooldown <= Time.time && Random.value < g.lifestealChance && health != null && health.currentHealth < health.maxHealth)
        {
            gemHealCooldown = Time.time + 0.15f;
            health.Heal(1);
        }
        if (g.executePct > 0f && !target.IsBoss && target.currentHealth > 0 && target.currentHealth < target.maxHealth * g.executePct)
        {
            EffectPlayer.Play(WeaponSkill.Effects?.spiritRise, target.transform.position, 0f, 1f, 18f, color: GearItem.ElementColor(Element.Death));
            target.TakeDamage(target.currentHealth, true, Element.Death);
        }
    }

    public void OnKill(Vector3 spot, GameObject victim = null)
    {
        SkillEffects fx = WeaponSkill.Effects;
        if (Has(GearPower.ButoNgNinuno) && Random.value < 0.3f)
            SpiritWisp.Send(spot, 20f * Power, GearItem.ElementColor(Element.Death));
        if (Has(GearPower.MataNgDilim) && victim != null)
        {
            EnemyStatus status = victim.GetComponent<EnemyStatus>();
            if (status != null && status.IsCursed)
            {
                ElementFX.Burst(Element.Dark, spot, 15f * Power, 2f, this);
                foreach (Collider2D hit in Physics2D.OverlapCircleAll(spot, 2f))
                    if (hit.CompareTag("Enemy") && hit.gameObject != victim) EnemyStatus.On(hit.gameObject).Curse(3f);
            }
        }
        if (Has(GearPower.BilisNgHangin)) speedBoostLeft = 2f;
        if (Has(GearPower.Agos) && health != null)
        {
            health.Heal(3);
            EffectPlayer.Play(fx?.splash, transform.position, 0f, 0.8f, 20f, color: GearItem.ElementColor(Element.Water));
        }
        if (Has(GearPower.HiningaNgDagat) && energy != null)
        {
            energy.GainEnergy(5f);
            EffectPlayer.Play(fx?.splash, spot, 0f, 0.8f, 20f, color: new Color(0.5f, 0.9f, 1f, 1f));
        }
    }

    // ---------------------------------------------------------------- called by PlayerHealth

    public int BeforeHurt(int damage)
    {
        if (blessed && Has(GearPower.BasbasNgDiwata))
        {
            blessed = false;
            blessingTimer = 12f;
            ElementFX.BurstVisual(Element.Spirit, transform.position, 1.4f, this);
            if (health != null) DamagePopup.ShowAbove(health, "BASBAS!", GearItem.ElementColor(Element.Spirit));
            return 0;
        }
        if (moonShieldLeft > 0f) damage = Mathf.Max(1, damage / 2);

        if (Has(GearPower.BatongBalat) && spikesCooldown <= 0f)
        {
            spikesCooldown = 2f;
            ElementFX.Burst(Element.Earth, transform.position, 15f * Power, 2.2f, this);
        }

        if (health != null && damage >= health.currentHealth && Has(GearPower.PangalawangBuhay) && lifeCooldown <= 0f)
        {
            lifeCooldown = 60f;
            damage = Mathf.Max(0, health.currentHealth - 1);
            ElementFX.Burst(Element.Light, transform.position, 30f * Power, 2.5f, this);
            ScreenFlash.Flash(new Color(1f, 0.9f, 0.5f, 0.5f), 0.4f);
            DamagePopup.ShowAbove(health, "PANGALAWANG BUHAY!", GearItem.ElementColor(Element.Light));
        }
        return damage;
    }

    public void AfterHurt()
    {
        if (health == null || !Has(GearPower.LuhaNgBuwan) || moonCooldown > 0f) return;
        if (health.currentHealth > health.maxHealth * 0.3f || health.currentHealth <= 0) return;
        moonCooldown = 30f;
        moonShieldLeft = 3f;
        ElementFX.ShieldNova(this, Element.Ice);
        DamagePopup.ShowAbove(health, "LUHA NG BUWAN!", GearItem.ElementColor(Element.Ice));
    }

    // ---------------------------------------------------------------- helpers

    private void Hurt(EnemyHealth target, float amount)
    {
        if (target != null && target.currentHealth > 0) target.TakeDamage(Mathf.Max(1, Mathf.RoundToInt(amount)));
    }

    private EnemyHealth Nearest(float range)
    {
        EnemyHealth best = null;
        float bestDistance = range;
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, range))
        {
            if (!hit.CompareTag("Enemy")) continue;
            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            if (enemy == null || enemy.currentHealth <= 0) continue;
            float distance = Vector2.Distance(transform.position, hit.transform.position);
            if (distance < bestDistance) { bestDistance = distance; best = enemy; }
        }
        return best;
    }
}
