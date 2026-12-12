using UnityEngine;

// The hero's three stats. Points come from stat potions (shop) and from gear (PlayerGear).
// They last until the run ends.
//   STR (strength)     : more damage on normal attacks (sword, arrows)
//   INT (intelligence) : more max energy/mana + stronger skills and summons
//                        (Babaylan is a mage: her fire bolt uses INT instead of STR)
//   DEX (dexterity)    : faster attacks
// Gear also adds % damage, % attack speed and critical chance (see PlayerGear).
// Added to the Player at run start by RoomManager (starts at 0).
public class PlayerStats : MonoBehaviour
{
    public enum Stat { STR, INT, DEX }

    public const float DamagePerStr = 0.05f;        // +5% attack damage per point
    public const float SkillPerInt = 0.05f;         // +5% skill/summon/magic power per point
    public const int EnergyPerInt = 5;              // +5 max energy/mana per point
    public const float AttackSpeedPerDex = 0.03f;   // +3% attack speed per point
    public const float CritDamage = 2f;             // a critical hit does double damage

    // Points from potions.
    public int strength;
    public int intelligence;
    public int dexterity;

    // Points from gear (set by PlayerGear).
    private int gearStr, gearInt, gearDex;
    private int intAppliedToEnergy;   // how many INT points are already in maxEnergy

    private PlayerGear gear;

    public int TotalStr => strength + gearStr;
    public int TotalInt => intelligence + gearInt;
    public int TotalDex => dexterity + gearDex;

    private float GearDamage => Gear != null ? Gear.DamagePct / 100f : 0f;
    private PlayerGear Gear => gear != null ? gear : (gear = GetComponent<PlayerGear>());

    // Normal attacks (sword swing, arrows).
    public float DamageMultiplier => 1f + TotalStr * DamagePerStr + GearDamage;

    // Skills, summons and magic attacks.
    public float SkillMultiplier => 1f + TotalInt * SkillPerInt + GearDamage;

    // Multiply attack cooldowns by this (smaller = faster).
    public float CooldownMultiplier =>
        1f / (1f + TotalDex * AttackSpeedPerDex + (Gear != null ? Gear.AttackSpeedPct / 100f : 0f));

    public float CritChance => Gear != null ? Gear.CritPct / 100f : 0f;

    public int Get(Stat stat) => stat == Stat.STR ? TotalStr : stat == Stat.INT ? TotalInt : TotalDex;

    public void Add(Stat stat, int points)
    {
        if (stat == Stat.STR) strength += points;
        else if (stat == Stat.INT) intelligence += points;
        else dexterity += points;
        UpdateEnergy();
    }

    public void SetGearPoints(int str, int intel, int dex)
    {
        gearStr = str;
        gearInt = intel;
        gearDex = dex;
        UpdateEnergy();
    }

    // Keeps max energy/mana in step with INT (works for gear being put on and taken off).
    private void UpdateEnergy()
    {
        int change = TotalInt - intAppliedToEnergy;
        if (change == 0) return;
        intAppliedToEnergy = TotalInt;

        PlayerEnergy energy = GetComponent<PlayerEnergy>();
        if (energy == null) return;
        energy.maxEnergy += change * EnergyPerInt;
        energy.currentEnergy = Mathf.Clamp(energy.currentEnergy + Mathf.Max(0, change * EnergyPerInt), 0f, energy.maxEnergy);
    }

    // ---- helpers for attack scripts (1x if the player has no stats yet)

    public static PlayerStats Of(Component user) => user != null ? user.GetComponent<PlayerStats>() : null;

    // magic = Babaylan's fire bolt: uses INT instead of STR.
    public static float AttackMultiplier(Component user, bool magic = false)
    {
        PlayerStats stats = Of(user);
        if (stats == null) return 1f;
        return magic ? stats.SkillMultiplier : stats.DamageMultiplier;
    }

    public static float SkillPower(Component user)
    {
        PlayerStats stats = Of(user);
        return stats != null ? stats.SkillMultiplier : 1f;
    }

    public static float CooldownOf(Component user)
    {
        PlayerStats stats = Of(user);
        return stats != null ? stats.CooldownMultiplier : 1f;
    }

    public static float CritChanceOf(Component user)
    {
        PlayerStats stats = Of(user);
        return stats != null ? stats.CritChance : 0f;
    }
}
