using UnityEngine;

public class LootBox : MonoBehaviour
{
    public int cost = 8;
    public BulletPool[] weaponRewards;
    public float weaponChance = 0.3f;

    // Random = the old behaviour (30% weapon, else a random buff).
    // Anything else = this box always gives that reward (used by the Loot room).
    public enum Reward { Random, Weapon, Speed, MaxHealth, Damage, EnergyRegen, Relics, AttackSpeed }
    public Reward reward = Reward.Random;

    // How many times a fixed buff is applied (Treasure rewards give 2).
    public int amount = 1;

    // Relics (gold) given by a Relics reward, per amount.
    public int relicReward = 15;

    // Called right after the box is opened (RoomManager uses it for "pick one" choices).
    public System.Action onOpened;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerCurrency currency = other.GetComponent<PlayerCurrency>();
        PlayerBuffs buffs = other.GetComponent<PlayerBuffs>();
        PlayerShooter shooter = other.GetComponent<PlayerShooter>();

        if (currency == null || buffs == null) return;
        if (!currency.SpendRelics(cost)) return;

        BulletPool weaponReward = shooter != null ? FindUnownedWeapon(shooter) : null;

        if (reward == Reward.Random)
        {
            if (weaponReward != null && Random.value < weaponChance) shooter.AddWeapon(weaponReward);
            else buffs.ApplyRandomBuff();
        }
        else if (reward == Reward.Weapon)
        {
            if (weaponReward != null) shooter.AddWeapon(weaponReward);
            else buffs.ApplyBuff(2);   // already own every weapon: +damage instead
        }
        else if (reward == Reward.AttackSpeed)
        {
            for (int i = 0; i < Mathf.Max(1, amount); i++) buffs.ApplyBuff(4);
        }
        else if (reward == Reward.Relics)
        {
            currency.AddRelics(relicReward * Mathf.Max(1, amount));
        }
        else
        {
            for (int i = 0; i < Mathf.Max(1, amount); i++)
            {
                buffs.ApplyBuff((int)reward - 2);   // Speed=0, MaxHealth=1, Damage=2, EnergyRegen=3
            }
        }

        onOpened?.Invoke();
        Destroy(gameObject);
    }

    public BulletPool FindUnownedWeapon(PlayerShooter shooter)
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
