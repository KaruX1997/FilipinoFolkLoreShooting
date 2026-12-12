// The 4 potion sizes. Bigger ones unlock in later stages (they're all shown in the shop,
// locked ones can't be bought yet). Lower sizes stay cheap and on sale for the whole run.
// Tier numbers: 0 Mini, 1 Greater, 2 Large, 3 Full.
public static class PotionTiers
{
    public const int Count = 4;

    public static readonly string[] Names = { "Mini", "Greater", "Large", "Full" };
    public static readonly int[] UnlockStage = { 1, 3, 6, 9 };

    // How much HP or energy/mana it gives back. 0 = fills the bar.
    public static readonly int[] Restore = { 25, 45, 70, 0 };
    public static readonly int[] LunasRestore = { 15, 30, 50, 0 };   // Lunas gives this much of BOTH

    public static readonly int[] Price = { 8, 12, 16, 22 };
    public static readonly int[] LunasPrice = { 14, 20, 26, 34 };

    // Speed potion: walk this many times faster, for this many seconds.
    public static readonly float[] SpeedMultiplier = { 1.3f, 1.4f, 1.5f, 1.6f };
    public static readonly float[] SpeedSeconds = { 5f, 7f, 9f, 12f };
    public static readonly int[] SpeedPrice = { 10, 14, 18, 24 };

    // Stat potions (STR / INT / DEX): permanent for the run. Small, Medium, Large.
    // Every stat potion you buy makes the next one StatPriceStep gold dearer.
    public static readonly string[] StatNames = { "Small", "Medium", "Large" };
    public static readonly int[] StatPoints = { 1, 2, 3 };
    public static readonly int[] StatPrice = { 10, 18, 26 };
    public const int StatPriceStep = 2;

    public static bool IsUnlocked(int tier, int stage) => stage >= UnlockStage[tier];

    // How much to give, given the bar's max ("Full" = the whole bar).
    public static int Amount(int[] table, int tier, int max) => table[tier] == 0 ? max : table[tier];

    public static string Label(int[] table, int tier) => table[tier] == 0 ? "FULL" : "+" + table[tier];
}
