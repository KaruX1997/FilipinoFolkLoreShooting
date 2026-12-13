using UnityEngine;

// Babaylan's Q, "Bulong ng Anito" (whisper of the spirits): spends mana to heal over a few seconds AND
// cleanse what monsters put on her (burn, chill, slow, fear, poison, MARKED FOR DEATH). Stuns / stone /
// freeze / possession are not cleansed. Usable at full HP when there is something to cleanse.
public class BabaylanSkill : MonoBehaviour
{
    public PlayerEnergy mana;
    public PlayerHealth health;
    public float skillManaCost = 10f;
    public float cooldown = 6f;   // from the cast (3 s of healing + 3 s)
    private float readyAt;
    public int healAmount = 25;          // total healed over healSeconds (x INT skill power)
    public float healSeconds = 3f;
    public int ticks = 6;

    private float healLeft, tickTimer;
    private int ticksLeft, perTick;

    public float TimeLeft => healLeft > 0f ? healLeft : 0f;

    private static readonly Ailment[] Cleansed = { Ailment.Burn, Ailment.Chill, Ailment.Slow, Ailment.Fear, Ailment.Poison };

    void Update()
    {
        if (Time.timeScale == 0f) return;   // loading screen is up
        Tick();

        if (!Input.GetKeyDown(KeyCode.Q) || mana == null || health == null) return;

        if (healLeft > 0f) { HeroHUD.SkillBlocked(KeyCode.Q, "ALREADY HEALING"); return; }
        if (Time.time < readyAt) { HeroHUD.SkillBlocked(KeyCode.Q, "HEAL IN " + Mathf.CeilToInt(readyAt - Time.time) + "s"); return; }
        bool dirty = HasSomethingToCleanse();
        if (health.currentHealth >= health.maxHealth && !dirty) { HeroHUD.SkillBlocked(KeyCode.Q, "HP IS FULL"); return; }
        if (!mana.TrySpend(skillManaCost)) { HeroHUD.SkillBlocked(KeyCode.Q, HeroHUD.Need(skillManaCost * mana.costMultiplier)); return; }

        Cast(dirty);
    }

    private void Cast(bool dirty)
    {
        readyAt = Time.time + cooldown;
        HeroHUD.SkillUsed(KeyCode.Q);
        GameAudio.Play(Sfx.Heal, 0.9f, 1f, 0f);
        GameAudio.Play(Sfx.Sparkle, 0.5f, 0.9f);
        HeroSpriteAnimator hero = GetComponentInChildren<HeroSpriteAnimator>();
        if (hero != null) hero.PlaySkill();

        int total = Mathf.RoundToInt(healAmount * PlayerStats.SkillPower(this));
        ticksLeft = Mathf.Max(1, ticks);
        perTick = Mathf.Max(1, Mathf.CeilToInt(total / (float)ticksLeft));
        healLeft = healSeconds;
        tickTimer = 0f;   // first tick at once

        if (dirty)
        {
            PlayerAilments ailments = GetComponent<PlayerAilments>();
            if (ailments != null)
            {
                foreach (Ailment a in Cleansed) ailments.Cure(a);
                ailments.ClearMark();
            }
            DamagePopup.ShowAbove(health, "CLEANSED!", new Color(0.6f, 1f, 0.85f, 1f));
            GameAudio.Play(Sfx.Sparkle, 0.7f, 1.4f, 0f);
        }

        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.spiritRise, transform.position, 0f, 1.6f, 18f, color: new Color(0.55f, 1f, 0.75f, 1f));
        ScreenFlash.Flash(new Color(0.5f, 1f, 0.7f, 0.18f), 0.25f);
    }

    private void Tick()
    {
        if (healLeft <= 0f) return;
        healLeft -= Time.deltaTime;
        tickTimer -= Time.deltaTime;
        if (tickTimer > 0f || ticksLeft <= 0) return;

        tickTimer = healSeconds / Mathf.Max(1, ticks);
        ticksLeft--;
        health.Heal(perTick);

        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null)
        {
            EffectPlayer.Play(fx.sparkle, (Vector2)transform.position + Random.insideUnitCircle * 0.5f, 0f, 0.6f, 14f, color: new Color(0.6f, 1f, 0.7f, 1f));
            EffectPlayer.Play(fx.spiritRise, (Vector2)transform.position + Random.insideUnitCircle * 0.35f, 0f, 0.7f, 18f, color: new Color(0.7f, 1f, 0.9f, 0.8f));
        }
    }

    private bool HasSomethingToCleanse()
    {
        PlayerAilments ailments = GetComponent<PlayerAilments>();
        if (ailments == null) return false;
        if (ailments.Marked) return true;
        foreach (Ailment a in Cleansed) if (ailments.Has(a)) return true;
        return false;
    }
}
