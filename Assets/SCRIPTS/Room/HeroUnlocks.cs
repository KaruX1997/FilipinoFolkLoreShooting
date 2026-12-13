using System.Collections.Generic;
using UnityEngine;

// Hero unlocks (GDD "Progression System", user 2026-12-14): a new player can only pick Pintados.
// Reaching stage 5 (its camp) unlocks Bagani, reaching stage 8 unlocks Babaylan. The best stage ever
// reached is saved in PlayerPrefs ("best_stage"), so unlocks last between runs and game sessions.
// RoomManager.EnterPortal (the NEXT STAGE portal) calls Reach(); a Stage Gate jump does not count.
// Presentation helper: U on the hero select screen unlocks every hero, L resets to a brand-new
// player (only Pintados; also clears the best stage).
public static class HeroUnlocks
{
    public const int BaganiStage = 5;
    public const int BabaylanStage = 8;

    private const string BestKey = "best_stage";
    private const string AllKey = "unlock_all";

    public static int BestStage => PlayerPrefs.GetInt(BestKey, 1);
    public static bool AllUnlocked => PlayerPrefs.GetInt(AllKey, 0) == 1;

    // The stage you must reach to play this hero (1 Bagani, 2 Pintados, 3 Babaylan).
    public static int StageFor(int hero) => hero == 1 ? BaganiStage : hero == 3 ? BabaylanStage : 1;

    public static bool IsUnlocked(int hero) => AllUnlocked || BestStage >= StageFor(hero);

    public static string Name(int hero) => hero == 1 ? "Bagani" : hero == 3 ? "Babaylan" : "Pintados";

    // A stage's camp opened by playing there: saves the record and returns the heroes it just unlocked.
    public static List<int> Reach(int stage)
    {
        List<int> fresh = new List<int>();
        int before = BestStage;
        if (stage <= before) return fresh;
        PlayerPrefs.SetInt(BestKey, stage);
        PlayerPrefs.Save();
        for (int hero = 1; hero <= 3; hero++)
            if (!AllUnlocked && StageFor(hero) > before && StageFor(hero) <= stage) fresh.Add(hero);
        return fresh;
    }

    public static void SetAllUnlocked(bool on)
    {
        PlayerPrefs.SetInt(AllKey, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    // L key: back to a brand-new player - only Pintados, best stage 1 (gear discoveries and settings stay).
    public static void ResetToFresh()
    {
        PlayerPrefs.SetInt(AllKey, 0);
        PlayerPrefs.SetInt(BestKey, 1);
        PlayerPrefs.Save();
    }
}
