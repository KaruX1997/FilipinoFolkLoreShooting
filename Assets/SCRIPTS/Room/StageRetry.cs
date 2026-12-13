using System.Collections.Generic;
using UnityEngine;

// Stage retry (Step 9): when you die you can play the current stage again instead of the whole run.
// RoomManager.StartStage calls Capture() when a stage's camp opens: hero, stage, gold, gear, potions,
// max HP / energy and walk speed are copied here. These are static fields, so they survive the scene
// reload. On the YOU DIED screen R = retry this stage (Pending = true, reload), N = new run (Clear, reload).
// CharacterSelectManager then picks the same hero by itself and RoomManager.BeginRun starts at that
// stage's camp and calls Restore().
public static class StageRetry
{
    public static bool HasSnapshot { get; private set; }
    public static bool Pending { get; set; }
    public static bool ToBoss { get; set; }   // RETRY BOSS: after the reload go straight to this stage's boss room
    public static int Hero { get; private set; }
    public static int Stage { get; private set; }
    public static int Tries { get; private set; }   // retries of this stage (shown on the loading card)

    // Elite bad-luck protection: Elite kills on a stage that gave no weapon of the boss's / stage's weak
    // element. Static, so it counts across retries. The 3rd kill always gives one.
    static readonly Dictionary<int, int> elitePity = new Dictionary<int, int>();
    public static int ElitePity(int stage) => elitePity.TryGetValue(stage, out int n) ? n : 0;
    public static void SetElitePity(int stage, int value) => elitePity[stage] = value;

    // Gear drops already handed out on a stage (the most in any one try). On a retry the first that many
    // gear drops are gold instead, so re-running a stage farms gold for potions, not the same loot again.
    static readonly Dictionary<int, int> gearGiven = new Dictionary<int, int>();
    public static int GearGiven(int stage) => gearGiven.TryGetValue(stage, out int n) ? n : 0;
    public static void SetGearGiven(int stage, int value) { if (value > GearGiven(stage)) gearGiven[stage] = value; }

    static int gold;
    static float speed, maxEnergy, blessingArmor;
    static int maxHealth;
    static readonly List<GearItem> equipped = new List<GearItem>();
    static readonly List<GearItem> bag = new List<GearItem>();
    static readonly List<int> foundIds = new List<int>();
    static readonly List<Sprite> seenIcons = new List<Sprite>();
    static readonly List<List<int>> potions = new List<List<int>>();
    static Dictionary<string, int> forge;
    static string anito;   // Babaylan's Anito roster at the camp   // slot levels, gems, sockets and crystals at the camp (GearForge.SaveState)
    static int runStr, runInt, runDex;   // STR / INT / DEX from stat potions this run

    // ------------------------------------------------------------------ save file (user 2026-12-14)
    // The camp snapshot is also written to PlayerPrefs ("run_save", JSON) every time a camp opens and when
    // you die / go to the main menu, so the title screen can CONTINUE the run after the game is closed.
    // NEW RUN and the Champion screen delete it.
    private const string DiskKey = "run_save";
    public static GearIcons Icons;        // set by RoomManager: item pictures are rebuilt from the catalog on load
    static bool fromDisk;                 // a CONTINUE is not a retry (no Tries++)
    static bool fromDiskIcons;            // items came from the save file: rebuild every picture

    [System.Serializable]
    private class SaveFile
    {
        public int version = 1, hero, stage, gold, maxHealth, str, intel, dex;
        public float speed, maxEnergy, blessingArmor;
        public List<GearItem> equipped = new List<GearItem>(), bag = new List<GearItem>();
        public List<int> foundIds = new List<int>();
        public List<string> potions = new List<string>();
        public List<string> forgeKeys = new List<string>();
        public List<int> forgeValues = new List<int>();
        public string anito;
    }

    public static bool HasDiskSave => PlayerPrefs.HasKey(DiskKey);
    public static int DiskStage => Peek()?.stage ?? 0;
    public static int DiskHero => Peek()?.hero ?? 0;

    private static SaveFile Peek()
    {
        if (!HasDiskSave) return null;
        try { return JsonUtility.FromJson<SaveFile>(PlayerPrefs.GetString(DiskKey)); }
        catch { return null; }
    }

    private static void WriteDisk()
    {
        if (!HasSnapshot) return;
        SaveFile f = new SaveFile
        {
            hero = Hero, stage = Stage, gold = gold, maxHealth = maxHealth, str = runStr, intel = runInt, dex = runDex,
            speed = speed, maxEnergy = maxEnergy, blessingArmor = blessingArmor, anito = anito
        };
        f.equipped.AddRange(equipped);
        f.bag.AddRange(bag);
        f.foundIds.AddRange(foundIds);
        foreach (List<int> held in potions) f.potions.Add(string.Join(",", held));
        if (forge != null) foreach (KeyValuePair<string, int> kv in forge) { f.forgeKeys.Add(kv.Key); f.forgeValues.Add(kv.Value); }
        PlayerPrefs.SetString(DiskKey, JsonUtility.ToJson(f));
        PlayerPrefs.Save();
    }

    // Title screen CONTINUE: fills the snapshot from the save file; then Pending = true starts it.
    public static bool LoadDisk()
    {
        SaveFile f = Peek();
        if (f == null || f.hero < 1 || f.stage < 1) return false;
        Clear();
        Hero = f.hero; Stage = f.stage; gold = f.gold; maxHealth = f.maxHealth;
        runStr = f.str; runInt = f.intel; runDex = f.dex;
        speed = f.speed; maxEnergy = f.maxEnergy; blessingArmor = f.blessingArmor; anito = f.anito;
        equipped.Clear(); bag.Clear(); foundIds.Clear(); seenIcons.Clear(); potions.Clear();
        equipped.AddRange(f.equipped);
        bag.AddRange(f.bag);
        foundIds.AddRange(f.foundIds);
        foreach (string held in f.potions)
        {
            List<int> list = new List<int>();
            if (!string.IsNullOrEmpty(held)) foreach (string n in held.Split(',')) if (int.TryParse(n, out int v)) list.Add(v);
            potions.Add(list);
        }
        forge = new Dictionary<string, int>();
        for (int i = 0; i < f.forgeKeys.Count && i < f.forgeValues.Count; i++) forge[f.forgeKeys[i]] = f.forgeValues[i];
        HasSnapshot = true;
        fromDisk = true;
        fromDiskIcons = true;
        return true;
    }

    public static void DeleteDisk()
    {
        PlayerPrefs.DeleteKey(DiskKey);
        PlayerPrefs.Save();
    }

    // Saved sprites don't survive a restart: give every item its picture back from the gear catalog.
    private static void FixIcon(GearItem item)
    {
        if (item == null || item.catalogId < 0) return;
        foreach (CatalogEntry entry in GearCatalog.All)
            if (entry.id == item.catalogId) { item.icon = entry.Icon(Icons); return; }
    }

    // This project starts Play mode WITHOUT a domain reload (Enter Play Mode Options), so static fields would
    // keep the last session's snapshot. Wipe them every time Play starts (a scene reload inside one session
    // does not run this, so R = retry still works).
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay()
    {
        Clear();
        equipped.Clear(); bag.Clear(); foundIds.Clear(); seenIcons.Clear(); potions.Clear();
        forge = null;
        anito = null;
        fromDisk = false;
        fromDiskIcons = false;
        runStr = runInt = runDex = 0;
    }

    public static void Capture(int hero, int stage, GameObject player, PotionBar.Slot[] potionSlots)
    {
        if (player == null) return;
        if (!HasSnapshot || Stage != stage || Hero != hero) Tries = 0;
        Hero = hero;
        Stage = stage;

        PlayerCurrency currency = player.GetComponent<PlayerCurrency>();
        gold = currency != null ? currency.relics : 0;

        PlayerController walker = player.GetComponent<PlayerController>();
        speed = walker != null ? walker.speed : 0f;
        PlayerHealth health = player.GetComponent<PlayerHealth>();
        maxHealth = health != null ? health.maxHealth : 0;
        PlayerEnergy energy = player.GetComponent<PlayerEnergy>();
        maxEnergy = energy != null ? energy.maxEnergy : 0f;
        // Keep it without INT, so permanent INT bought during a failed try still counts.
        PlayerStats stats = player.GetComponent<PlayerStats>();
        if (stats != null) maxEnergy -= stats.TotalInt * PlayerStats.EnergyPerInt;

        equipped.Clear(); bag.Clear(); foundIds.Clear(); seenIcons.Clear();
        PlayerGear gear = player.GetComponent<PlayerGear>();
        blessingArmor = gear != null ? gear.blessingArmorPct : 0f;
        if (gear != null)
        {
            equipped.AddRange(gear.equipped.Values);
            bag.AddRange(gear.bag);
            foundIds.AddRange(gear.foundIds);
            seenIcons.AddRange(gear.seenIcons);
        }

        potions.Clear();
        if (potionSlots != null)
            foreach (PotionBar.Slot slot in potionSlots) potions.Add(slot != null ? new List<int>(slot.held) : new List<int>());

        forge = GearForge.SaveState();
        anito = AnitoRoster.Save();
        if (stats != null) { runStr = stats.strength; runInt = stats.intelligence; runDex = stats.dexterity; }
        HasSnapshot = true;
        WriteDisk();
    }

    // On death (user 2026-12-13): the loot from the failed try is kept - gold, every item picked up (worn +
    // bag + what counts as found), potions left, crystals / gems / forge levels and Anito spirits. Max HP,
    // energy, speed and blessings stay as they were at the camp.
    public static void KeepLoot(GameObject player, PotionBar.Slot[] potionSlots)
    {
        if (!HasSnapshot || player == null) return;
        PlayerCurrency currency = player.GetComponent<PlayerCurrency>();
        if (currency != null) gold = currency.relics;
        PlayerGear gear = player.GetComponent<PlayerGear>();
        if (gear != null)
        {
            equipped.Clear(); bag.Clear(); foundIds.Clear(); seenIcons.Clear();
            equipped.AddRange(gear.equipped.Values);
            bag.AddRange(gear.bag);
            foundIds.AddRange(gear.foundIds);
            seenIcons.AddRange(gear.seenIcons);
        }
        if (potionSlots != null)
        {
            potions.Clear();
            foreach (PotionBar.Slot slot in potionSlots) potions.Add(slot != null ? new List<int>(slot.held) : new List<int>());
        }
        forge = GearForge.SaveState();
        anito = AnitoRoster.Save();
        WriteDisk();
    }

    // Right after the scene reload: gold, gear and potions (the hero and its components exist by now).
    public static void RestoreItems(GameObject player, PotionBar.Slot[] potionSlots)
    {
        if (player == null) return;
        if (fromDisk) fromDisk = false; else Tries++;
        foreach (GearItem item in equipped) if (item != null && item.icon == null || fromDiskIcons) FixIcon(item);
        foreach (GearItem item in bag) if (item != null && item.icon == null || fromDiskIcons) FixIcon(item);
        fromDiskIcons = false;

        PlayerStats stats = player.GetComponent<PlayerStats>();
        if (stats != null && stats.strength + stats.intelligence + stats.dexterity == 0)
        {
            if (runStr > 0) stats.Add(PlayerStats.Stat.STR, runStr);
            if (runInt > 0) stats.Add(PlayerStats.Stat.INT, runInt);
            if (runDex > 0) stats.Add(PlayerStats.Stat.DEX, runDex);
        }

        PlayerCurrency currency = player.GetComponent<PlayerCurrency>();
        if (currency != null) currency.relics = gold;
        if (forge != null) GearForge.LoadState(forge);
        if (anito != null) AnitoRoster.Load(anito);   // crystals, slot levels and gems as they were at the camp

        PlayerGear gear = player.GetComponent<PlayerGear>();
        if (gear != null)
        {
            gear.equipped.Clear();
            gear.bag.Clear();
            foreach (GearItem item in equipped) gear.TryAdd(item);   // empty slot = worn
            gear.bag.AddRange(bag);
            foreach (int id in foundIds) gear.foundIds.Add(id);
            foreach (Sprite icon in seenIcons) gear.seenIcons.Add(icon);
        }

        if (potionSlots != null)
            for (int i = 0; i < potionSlots.Length && i < potions.Count; i++)
                if (potionSlots[i] != null) { potionSlots[i].held.Clear(); potionSlots[i].held.AddRange(potions[i]); }
    }

    // A moment later (after PlayerStats has added its permanent INT energy): the exact max HP / energy
    // and walk speed you had at the camp, all full.
    public static void RestoreBody(GameObject player)
    {
        if (player == null) return;
        PlayerController walker = player.GetComponent<PlayerController>();
        if (walker != null && speed > 0f) walker.speed = speed;
        PlayerHealth health = player.GetComponent<PlayerHealth>();
        if (health != null && maxHealth > 0) health.SetMaxHealth(maxHealth);
        PlayerGear gear = player.GetComponent<PlayerGear>();
        if (gear != null) { gear.blessingArmorPct = blessingArmor; gear.Refresh(); }
        PlayerEnergy energy = player.GetComponent<PlayerEnergy>();
        if (energy != null && maxEnergy > 0f)
        {
            PlayerStats stats = player.GetComponent<PlayerStats>();
            energy.maxEnergy = maxEnergy + (stats != null ? stats.TotalInt * PlayerStats.EnergyPerInt : 0);
            energy.GainEnergy(energy.maxEnergy);
        }
    }

    public static void Clear()
    {
        HasSnapshot = false;
        Pending = false;
        ToBoss = false;
        Tries = 0;
        elitePity.Clear();
        gearGiven.Clear();
    }
}
