using UnityEngine;

public class PintadosSkill : MonoBehaviour
{
    public PlayerEnergy energy;
    public float skillEnergyCost = 30f;
    public float skillDuration = 4f;
    // While active, each arrow does this many times its damage (to one enemy).
    public int damageMultiplier = 2;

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

        if (Input.GetKeyDown(KeyCode.Q) && !IsDualWielding && !WeaponSkill.TakesQ(gameObject) && energy != null && energy.TrySpend(skillEnergyCost))
        {
            ActivateSkill();
        }
    }

    private void ActivateSkill()
    {
        IsDualWielding = true;
        skillTimer = skillDuration;
        HeroHUD.SkillUsed(KeyCode.Q);
        energy.SetRegenPaused(true);

        HeroSpriteAnimator hero = GetComponentInChildren<HeroSpriteAnimator>();
        if (hero != null) hero.PlaySkill();
    }

    private void DeactivateSkill()
    {
        IsDualWielding = false;
        energy.SetRegenPaused(false);
    }
}
