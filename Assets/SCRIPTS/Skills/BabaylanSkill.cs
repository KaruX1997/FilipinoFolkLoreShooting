using UnityEngine;

// Babaylan's healing special (Q): spends mana to restore some of her own HP.
public class BabaylanSkill : MonoBehaviour
{
    public PlayerEnergy mana;
    public PlayerHealth health;
    public float skillManaCost = 25f;
    public int healAmount = 2;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) && mana != null && health != null && mana.TrySpend(skillManaCost))
        {
            health.Heal(healAmount);

            HeroSpriteAnimator hero = GetComponentInChildren<HeroSpriteAnimator>();
            if (hero != null) hero.PlaySkill();
        }
    }
}
