using UnityEngine;

// Bagani's E: raise the shield for shieldDuration - no damage gets through.
// PERFECT BLOCK: a hit (or an enemy shot) caught in the first perfectWindow seconds stuns every enemy
// close by, sends the shots back at enemies and refunds some energy. Raise it just before the hit lands.
public class PlayerShield : MonoBehaviour
{
    public PlayerEnergy energy;
    public float shieldEnergyCost = 5f;    // cheap to spam (2026-12-13) ...
    public float shieldDuration = 1.5f;
    public float shieldCooldown = 2.5f;   // ... but it needs this long after it drops
    private float readyAt;
    public float CooldownLeft => Mathf.Max(0f, readyAt - Time.time);

    // A visible shield object (shown/hidden), instead of tinting the character's own sprite.
    public GameObject shieldVisual;

    // Raising the shield shoves nearby enemies away.
    public float pushRadius = 2.5f;
    public float pushDistance = 1.5f;

    [Header("Perfect block")]
    public float perfectWindow = 0.35f;
    public float perfectStun = 1.5f;
    public float perfectRadius = 3f;
    public float perfectRefund = 5f;
    public float reflectDamage = 30f;
    private float raisedAt = -10f;
    private bool perfectDone;

    public bool IsShielded { get; private set; }
    public bool InPerfectWindow => IsShielded && Time.time - raisedAt <= perfectWindow;

    public float TimeLeft => IsShielded ? shieldTimer : 0f;

    private float shieldTimer;
    private PlayerWalkAnimator walkAnimator;

    void Start()
    {
        walkAnimator = GetComponent<PlayerWalkAnimator>();

        if (shieldVisual != null)
        {
            shieldVisual.SetActive(false);
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;   // loading screen is up

        if (InPerfectWindow) CatchShots();

        if (IsShielded)
        {
            shieldTimer -= Time.deltaTime;

            if (shieldTimer <= 0f)
            {
                DeactivateShield();
            }
        }

        if (Input.GetKeyDown(KeyCode.E) && !IsShielded && energy != null)
        {
            if (Time.time < readyAt) HeroHUD.SkillBlocked(KeyCode.E, "SHIELD IN " + CooldownLeft.ToString("0.0") + "s");
            else if (energy.TrySpend(shieldEnergyCost)) ActivateShield();
            else HeroHUD.SkillBlocked(KeyCode.E, HeroHUD.Need(shieldEnergyCost * energy.costMultiplier));
        }
    }

    private void ActivateShield()
    {
        IsShielded = true;
        shieldTimer = shieldDuration;
        readyAt = Time.time + shieldDuration + shieldCooldown;
        raisedAt = Time.time;
        perfectDone = false;
        HeroHUD.SkillUsed(KeyCode.E);
        GameAudio.Play(Sfx.ShieldBlock, 0.6f, 1.2f);
        PushEnemiesAway();

        // Kalasag element: fire / ice / lightning / poison / earth burst around the hero.
        PlayerGear gear = GetComponent<PlayerGear>();
        if (gear != null) ElementFX.ShieldNova(this, gear.ElementOf(GearSlot.Shield));
        energy.SetRegenPaused(true);

        if (shieldVisual != null)
        {
            shieldVisual.SetActive(true);
        }

        if (walkAnimator != null)
        {
            walkAnimator.SetShieldLifted(true);
        }

        // Warrior sprite: hold the "Guard" pose while the shield is up.
        HeroSpriteAnimator heroSprite = GetComponentInChildren<HeroSpriteAnimator>();
        if (heroSprite != null) heroSprite.PlaySkill();
    }

    private void PushEnemiesAway()
    {
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, pushRadius))
        {
            if (!hit.CompareTag("Enemy")) continue;

            Vector3 away = hit.transform.position - transform.position;
            away.z = 0f;
            if (away.sqrMagnitude < 0.001f) away = Vector3.right;
            hit.transform.position += away.normalized * pushDistance;
        }
    }

    private void DeactivateShield()
    {
        IsShielded = false;
        energy.SetRegenPaused(false);

        if (shieldVisual != null)
        {
            shieldVisual.SetActive(false);
        }

        if (walkAnimator != null)
        {
            walkAnimator.SetShieldLifted(false);
        }
    }

    // Called by PlayerHealth whenever the raised shield eats a hit.
    public void Absorbed()
    {
        if (InPerfectWindow) PerfectBlock();
    }

    // Enemy shots flying into the shield during the window are caught and sent back as golden sparks.
    private void CatchShots()
    {
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, 1.3f))
        {
            bool shot = hit.GetComponent<EnemyBullet>() != null || hit.GetComponent<MonsterProjectile>() != null;
            if (!shot) continue;
            Vector3 at = hit.transform.position;
            Destroy(hit.gameObject);
            SpiritWisp.Send(at, reflectDamage * PlayerStats.AttackMultiplier(this), new Color(1f, 0.85f, 0.35f, 1f));
            PerfectBlock();
        }
    }

    private void PerfectBlock()
    {
        if (perfectDone) return;   // once per raise
        GameAudio.Play(Sfx.SwordClash, 1f, 1.2f);
        GameAudio.Play(Sfx.Sparkle, 0.8f);
        perfectDone = true;

        PlayerHealth health = GetComponent<PlayerHealth>();
        if (health != null) DamagePopup.ShowAbove(health, "PERFECT BLOCK!", new Color(1f, 0.9f, 0.35f, 1f));
        if (energy != null) energy.GainEnergy(perfectRefund);
        CameraFollow.Shake(0.15f, 0.2f);
        ScreenFlash.Flash(new Color(1f, 0.9f, 0.5f, 0.25f), 0.2f);

        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null)
        {
            EffectPlayer.Play(fx.iceRing, transform.position, 0f, 1.6f, 24f, color: new Color(1f, 0.85f, 0.4f, 1f));
            EffectPlayer.Play(fx.thunderImpact, transform.position, 0f, 1.2f, 24f, color: new Color(1f, 0.95f, 0.6f, 1f));
        }

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, perfectRadius))
        {
            if (!hit.CompareTag("Enemy")) continue;
            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            if (enemy == null || enemy.currentHealth <= 0) continue;
            EnemyStatus.On(enemy.gameObject).Stun(perfectStun);   // bosses get it shorter (EnemyStatus)
        }
    }
}
