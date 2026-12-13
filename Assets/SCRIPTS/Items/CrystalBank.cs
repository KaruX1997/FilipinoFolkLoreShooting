using UnityEngine;

// Crystals (Kristal): the forge currency. Monsters drop them (normal 15% for 1, Elites 3, bosses 6). Kept in
// PlayerPrefs, but reset with the forge at every NEW run (GearForge.ResetRun); a stage retry restores the camp's count.
// Spend them at the Shrine's ENHANCE: slot levels (Player/GearForge), making / merging Hiyas gems.
// (Until 2026-12-13 they bought permanent STR / INT / DEX; RefundPermaStats turns those points back into crystals once.)
public static class CrystalBank
{
    public const string CountKey = "crystals";

    public static int Count => PlayerPrefs.GetInt(CountKey, 0);

    public static void Add(int amount)
    {
        if (amount <= 0) return;
        PlayerPrefs.SetInt(CountKey, Count + amount);
        PlayerPrefs.Save();
    }

    public static bool Spend(int amount)
    {
        if (amount < 0 || Count < amount) return false;
        PlayerPrefs.SetInt(CountKey, Count - amount);
        PlayerPrefs.Save();
        return true;
    }

    // ---- permanent stat points
    public static int Perma(PlayerStats.Stat stat) => PlayerPrefs.GetInt("perma_" + stat, 0);

    public static void AddPerma(PlayerStats.Stat stat, int points)
    {
        PlayerPrefs.SetInt("perma_" + stat, Perma(stat) + points);
        PlayerPrefs.Save();
    }

    // Each point of a stat costs a little more than the last one.
    public static int PermaPrice(PlayerStats.Stat stat) => 4 + 2 * Perma(stat);

    // Old saves: permanent stat points bought with crystals are refunded (same prices) and set to 0. Runs once.
    public static void RefundPermaStats()
    {
        if (PlayerPrefs.GetInt("perma_refunded", 0) == 1) return;
        int refund = 0;
        foreach (PlayerStats.Stat stat in new[] { PlayerStats.Stat.STR, PlayerStats.Stat.INT, PlayerStats.Stat.DEX })
        {
            int n = Perma(stat);
            refund += 4 * n + n * (n - 1);
            PlayerPrefs.SetInt("perma_" + stat, 0);
        }
        PlayerPrefs.SetInt("perma_refunded", 1);
        PlayerPrefs.Save();
        Add(refund);
        if (refund > 0) Debug.Log("[CrystalBank] refunded " + refund + " crystals for old permanent stats");
    }

    // ---- old per-item enhance (kept so old code compiles; slot enhance lives in Player/GearForge)
    public const int MaxEnhance = 10;
    public static int EnhancePrice(int level) => GearForge.LevelPrice(level);

    // ---- a cut violet crystal, drawn here (pickup + UI icon)
    public static Sprite Mineral;   // set by RoomManager (mineral sprite); the drawn crystal is the fallback
    private static Sprite icon;
    public static Sprite Icon
    {
        get
        {
            if (Mineral != null) return Mineral;
            if (icon != null) return icon;
            const int w = 14, h = 20;
            Color32[] px = new Color32[w * h];
            Color32 dark = new Color32(70, 30, 120, 255), mid = new Color32(150, 90, 230, 255), light = new Color32(205, 170, 255, 255),
                    shine = new Color32(255, 255, 255, 255), edge = new Color32(35, 15, 60, 255);
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                // A diamond: wide in the middle (y 12), points at top and bottom.
                float half = y >= 12 ? (h - 1 - y) * 0.85f : y * 0.55f;
                float dx = Mathf.Abs(x - (w - 1) / 2f);
                if (dx > half) continue;
                Color32 c = dx > half - 1f ? edge : x < w / 2 ? (y > 12 ? light : mid) : (y > 12 ? mid : dark);
                if (x == w / 2 - 2 && y > 13 && y < 17) c = shine;
                px[y * w + x] = c;
            }
            Texture2D tex = new Texture2D(w, h) { filterMode = FilterMode.Point };
            tex.SetPixels32(px);
            tex.Apply();
            icon = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 32f);
            return icon;
        }
    }
}
