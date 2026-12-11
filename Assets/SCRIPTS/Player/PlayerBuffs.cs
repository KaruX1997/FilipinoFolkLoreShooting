using UnityEngine;

public class PlayerBuffs : MonoBehaviour
{
    public PlayerController controller;
    public PlayerHealth health;
    public PlayerShooter shooter;
    public PlayerEnergy energy;

    public float speedBoost = 1f;
    public int healthBoost = 1;
    public int damageBoost = 1;
    public float energyRegenBoost = 5f;

    // Each attack-speed buff multiplies the time between attacks by this (0.85 = 15% faster),
    // down to minCooldownMultiplier so attacks never become unlimited again.
    public float attackSpeedStep = 0.85f;
    public float minCooldownMultiplier = 0.4f;

    // 0 = speed, 1 = max HP, 2 = damage, 3 = energy regen, 4 = attack speed.
    public static readonly string[] BuffNames = { "+Speed", "+Max HP", "+Damage", "+Energy Regen", "+Attack Speed" };

    public void ApplyRandomBuff()
    {
        // No max-HP buff from boxes: healing comes from the boss kill and the shrine.
        int[] boxBuffs = { 0, 2, 3, 4 };
        ApplyBuff(boxBuffs[Random.Range(0, boxBuffs.Length)]);
    }

    public void ApplyBuff(int choice)
    {
        switch (choice)
        {
            case 0:
                if (controller != null)
                {
                    controller.speed += speedBoost;
                }
                break;
            case 1:
                if (health != null)
                {
                    health.maxHealth += healthBoost;
                    health.currentHealth += healthBoost;
                }
                break;
            case 2:
                if (shooter != null)
                {
                    shooter.damageBonus += damageBoost;
                }
                break;
            case 3:
                if (energy != null)
                {
                    energy.energyRegenRate += energyRegenBoost;
                }
                break;
            case 4:
                if (shooter != null)
                {
                    shooter.cooldownMultiplier = Mathf.Max(minCooldownMultiplier, shooter.cooldownMultiplier * attackSpeedStep);
                }
                MeleeAttack melee = GetComponent<MeleeAttack>();
                if (melee != null)
                {
                    melee.cooldownMultiplier = Mathf.Max(minCooldownMultiplier, melee.cooldownMultiplier * attackSpeedStep);
                }
                break;
        }
    }
}
