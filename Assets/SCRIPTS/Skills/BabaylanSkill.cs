using UnityEngine;

// Babaylan's healing special (Q): spends mana to restore some of her own HP.
public class BabaylanSkill : MonoBehaviour
{
    public PlayerEnergy mana;
    public PlayerHealth health;
    public float skillManaCost = 25f;
    public int healAmount = 25;

    void Update()
    {
        if (Time.timeScale == 0f) return;   // loading screen is up

        // At full HP the heal does nothing, so it doesn't spend mana.
        if (health != null && health.currentHealth >= health.maxHealth) return;

        if (Input.GetKeyDown(KeyCode.Q) && mana != null && health != null && mana.TrySpend(skillManaCost))
        {
            health.Heal(Mathf.RoundToInt(healAmount * PlayerStats.SkillPower(this)));
            HeroHUD.SkillUsed(KeyCode.Q);

            HeroSpriteAnimator hero = GetComponentInChildren<HeroSpriteAnimator>();
            if (hero != null) hero.PlaySkill();
        }
    }
}
