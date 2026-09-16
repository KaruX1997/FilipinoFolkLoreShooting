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

    public void ApplyRandomBuff()
    {
        int choice = Random.Range(0, 4);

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
        }
    }
}
