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
        HasSnapshot = true;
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
    }

    // Right after the scene reload: gold, gear and potions (the hero and its components exist by now).
    public static void RestoreItems(GameObject player, PotionBar.Slot[] potionSlots)
    {
        if (player == null) return;
        Tries++;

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
