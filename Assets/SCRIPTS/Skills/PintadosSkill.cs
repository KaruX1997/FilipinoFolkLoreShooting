using UnityEngine;

public class PintadosSkill : MonoBehaviour
{
    public PlayerEnergy energy;
    public float skillEnergyCost = 30f;
    public float skillDuration = 4f;
    public float dualWieldOffset = 0.3f;

    public bool IsDualWielding { get; private set; }

    private float skillTimer;

    void Update()
    {
        if (IsDualWielding)
        {
            skillTimer -= Time.deltaTime;

            if (skillTimer <= 0f)
            {
                DeactivateSkill();
            }
        }

        if (Input.GetKeyDown(KeyCode.Q) && !IsDualWielding && energy != null && energy.TrySpend(skillEnergyCost))
        {
            ActivateSkill();
        }
    }

    private void ActivateSkill()
    {
        IsDualWielding = true;
        skillTimer = skillDuration;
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
