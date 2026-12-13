using UnityEngine;
// The 4 potion sizes. Mini/Greater/Large are on sale from stage 1; Massive only from stage 9
// (user, 2026-12-14) and it is very expensive: HP 200, Spirit 100, Speed 100, Lunas 300 gold.
// Tier numbers: 0 Mini, 1 Greater, 2 Large, 3 Massive (fills the whole bar).
public static class PotionTiers
{
    public const int Count = 4;

    public static readonly string[] Names = { "Mini", "Greater", "Large", "Massive" };
    public static readonly int[] UnlockStage = { 1, 1, 1, 9 };

    // How much HP or energy/mana it gives back, in PERCENT of the bar's max (so potions grow with the
    // hero: BUHAY / DIWA blessing cards raise the max). 100 = fills the bar.
    public static readonly int[] Restore = { 20, 35, 55, 100 };
    public static readonly int[] LunasRestore = { 12, 25, 40, 100 };   // Lunas gives this much of BOTH

    // Balance (2026-12-13): bigger sizes cost MORE per % than small ones (Mini 0.30 gold per %, Massive 0.40),
    // so a full heal is a pricey emergency item, not the default. A stage pays about 150-200 gold.
    public static readonly int[] Price = { 6, 12, 21, 200 };          // HP
    public static readonly int[] SpiritPrice = { 6, 12, 21, 100 };    // energy / mana
    public static readonly int[] LunasPrice = { 9, 18, 30, 300 };     // both

    // Seconds before you can drink from the same slot again (no chugging 3 full heals through an ultimate).
    public const float DrinkCooldown = 3f;

    // Speed potion: walk this many times faster, for this many seconds.
    public static readonly float[] SpeedMultiplier = { 1.3f, 1.4f, 1.5f, 1.6f };
    public static readonly float[] SpeedSeconds = { 5f, 7f, 9f, 12f };
    public static readonly int[] SpeedPrice = { 8, 12, 16, 100 };

    // Stat potions (STR / INT / DEX): permanent for the run. Small, Medium, Large.
    // Every stat potion you buy makes the next one StatPriceStep gold dearer.
    public static readonly string[] StatNames = { "Small", "Medium", "Large" };
    public static readonly int[] StatPoints = { 1, 2, 3 };
    public static readonly int[] StatPrice = { 15, 28, 40 };
    public const int StatPriceStep = 4;

    public static bool IsUnlocked(int tier, int stage) => stage >= UnlockStage[tier];

    // How much to give, given the bar's max (percent of it; 100 = the whole bar).
    public static int Amount(int[] table, int tier, int max) => table[tier] >= 100 ? max : Mathf.Max(1, Mathf.CeilToInt(max * table[tier] / 100f));

    public static string Label(int[] table, int tier) => table[tier] >= 100 ? "FULL" : "+" + table[tier] + "%";
}
