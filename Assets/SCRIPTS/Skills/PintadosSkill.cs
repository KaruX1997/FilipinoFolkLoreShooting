using UnityEngine;

public class PintadosSkill : MonoBehaviour
{
    public PlayerEnergy energy;
    public float skillEnergyCost = 30f;
    public float skillDuration = 4f;
    // Twin Shot (default Q while the bow has no special): for skillDuration every shot is 2 arrows side by side
    // (PlayerShooter), each doing this many times its damage.
    public int damageMultiplier = 1;
    public int volleyArrows = 3;      // fired at once when Twin Shot starts
    public float volleySpread = 40f;  // degrees across the fan

    public bool IsDualWielding { get; private set; }

    public float TimeLeft => IsDualWielding ? skillTimer : 0f;

    private float skillTimer;

    void Update()
    {
        if (Time.timeScale == 0f) return;   // loading screen is up

        if (IsDualWielding)
        {
            skillTimer -= Time.deltaTime;

            if (skillTimer <= 0f)
            {
                DeactivateSkill();
            }
        }

        if (Input.GetKeyDown(KeyCode.Q) && !WeaponSkill.TakesQ(gameObject) && energy != null)
        {
            if (IsDualWielding) HeroHUD.SkillBlocked(KeyCode.Q, "TWIN SHOT ON - SHOOT!");
            else if (energy.TrySpend(skillEnergyCost)) ActivateSkill();
            else HeroHUD.SkillBlocked(KeyCode.Q, HeroHUD.Need(skillEnergyCost));
        }
    }

    private void ActivateSkill()
    {
        IsDualWielding = true;
        skillTimer = skillDuration;
        HeroHUD.SkillUsed(KeyCode.Q);
        GameAudio.Play(Sfx.MagicCast, 0.5f, 1.2f);
        energy.SetRegenPaused(true);

        HeroSpriteAnimator hero = GetComponentInChildren<HeroSpriteAnimator>();
        if (hero != null) hero.PlaySkill();

        // Opens with a fan of 5 arrows at once, so the press always shows something.
        PlayerShooter shooter = GetComponent<PlayerShooter>();
        if (shooter != null) shooter.Volley(volleyArrows, volleySpread);
    }

    private void DeactivateSkill()
    {
        IsDualWielding = false;
        energy.SetRegenPaused(false);
    }
}
