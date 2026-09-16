using UnityEngine;

public class LootBox : MonoBehaviour
{
    public int cost = 8;
    public BulletPool[] weaponRewards;
    public float weaponChance = 0.3f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerCurrency currency = other.GetComponent<PlayerCurrency>();
        PlayerBuffs buffs = other.GetComponent<PlayerBuffs>();
        PlayerShooter shooter = other.GetComponent<PlayerShooter>();

        if (currency == null || buffs == null) return;
        if (!currency.SpendRelics(cost)) return;

        BulletPool weaponReward = shooter != null ? FindUnownedWeapon(shooter) : null;

        if (weaponReward != null && Random.value < weaponChance)
        {
            shooter.AddWeapon(weaponReward);
        }
        else
        {
            buffs.ApplyRandomBuff();
        }

        Destroy(gameObject);
    }

    private BulletPool FindUnownedWeapon(PlayerShooter shooter)
    {
        if (weaponRewards == null) return null;

        foreach (BulletPool reward in weaponRewards)
        {
            if (reward != null && !shooter.HasWeapon(reward))
            {
                return reward;
            }
        }

        return null;
    }
}
