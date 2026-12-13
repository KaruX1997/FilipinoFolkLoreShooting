using UnityEngine;

// Developer mode (user 2026-12-14). Off for players. Toggle it with K on the hero select screen
// (saved in PlayerPrefs "dev_mode", a DEV MODE chip shows on that screen while it is on).
// What it opens: the SHRINE and MAX ALL buttons on the Stage Gate and every debug key of StageDebugKeys
// (8 overlay, 9 kill all, 0 treasure portal, 7 shrine portal).
// The Stage Gate's stage jumps stay open for everyone.
public static class DevMode
{
    private const string Key = "dev_mode";

    public static bool On => PlayerPrefs.GetInt(Key, 0) == 1;

    public static void Toggle()
    {
        PlayerPrefs.SetInt(Key, On ? 0 : 1);
        PlayerPrefs.Save();
    }
}
