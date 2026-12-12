using UnityEngine;

public class PlayerBuffs : MonoBehaviour
{
    public PlayerController controller;
    public PlayerHealth health;
    public PlayerShooter shooter;
    public PlayerEnergy energy;

    public float speedBoost = 0.4f;
    public float maxSpeed = 5.5f;   // speed buffs stop here (the Speed Potion can go past it)
    public int healthBoost = 15;
    public int damageBoost = 10;
    public float maxEnergyBoost = 20f;   // energy doesn't refill by itself, so the buff is a bigger bar

    // Each attack-speed buff multiplies the time between attacks by this (0.85 = 15% faster),
    // down to minCooldownMultiplier so attacks never become unlimited again.
    public float attackSpeedStep = 0.85f;
    public float minCooldownMultiplier = 0.4f;

    // 0 = speed, 1 = max HP, 2 = damage, 3 = max energy, 4 = attack speed.
    public static readonly string[] BuffNames = { "+Speed", "+Max HP", "+Damage", "+Max Energy", "+Attack Speed" };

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
                    controller.speed = Mathf.Max(controller.speed, Mathf.Min(maxSpeed, controller.speed + speedBoost));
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
                    energy.maxEnergy += maxEnergyBoost;
                    energy.GainEnergy(maxEnergyBoost);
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
