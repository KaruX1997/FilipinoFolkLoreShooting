using System.Collections.Generic;
using UnityEngine;

// Babaylan's spirit roster (Anito). She starts with a plant spirit; every Elite and stage Boss she beats joins
// the roster, and E calls the one picked in the magic book (ANITO page). Kept for the run (StageRetry saves it
// at each camp); a new run starts with only the plant again.
public static class AnitoRoster
{
    public const string Starter = "Mob_Plant1";

    private static readonly List<string> unlocked = new List<string> { Starter };
    public static string Chosen { get; private set; } = Starter;
    public static IReadOnlyList<string> Unlocked => unlocked;

    // Play mode starts without a domain reload: wipe the roster like every other static.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay() => ResetRun();

    public static void ResetRun()
    {
        unlocked.Clear();
        unlocked.Add(Starter);
        Chosen = Starter;
    }

    public static string Save() => Chosen + "|" + string.Join(",", unlocked);

    public static void Load(string state)
    {
        if (string.IsNullOrEmpty(state)) return;
        string[] parts = state.Split('|');
        unlocked.Clear();
        if (parts.Length > 1) foreach (string n in parts[1].Split(',')) if (n.Length > 0 && !unlocked.Contains(n)) unlocked.Add(n);
        if (!unlocked.Contains(Starter)) unlocked.Insert(0, Starter);
        Chosen = unlocked.Contains(parts[0]) ? parts[0] : Starter;
    }

    public static void Choose(string prefabName)
    {
        if (unlocked.Contains(prefabName)) Chosen = prefabName;
    }

    public static bool Has(string prefabName) => unlocked.Contains(prefabName);

    // An Elite or a stage Boss just died: its spirit joins (true = new). Summoned helpers don't count.
    public static bool Unlock(GameObject monster)
    {
        if (monster == null || monster.GetComponent<Summoned>() != null) return false;
        string n = PrefabName(monster);
        if (Find(n) == null || unlocked.Contains(n)) return false;
        unlocked.Add(n);
        return true;
    }

    public static string PrefabName(GameObject monster) => monster.name.Replace("(Clone)", "").Trim();

    // The prefab of a roster name, looked up in the stages' monster lists.
    public static GameObject Find(string prefabName)
    {
        RoomManager rooms = Object.FindAnyObjectByType<RoomManager>();
        if (rooms == null || rooms.dungeons == null) return null;
        foreach (DungeonConfig d in rooms.dungeons)
        {
            if (d == null) continue;
            if (Match(d.elitePrefab, prefabName)) return d.elitePrefab;
            if (Match(d.bossPrefab, prefabName)) return d.bossPrefab;
            if (Match(d.enemyPrefab, prefabName)) return d.enemyPrefab;
            foreach (GameObject[] list in new[] { d.extraEnemyPrefabs, d.bossHelperPrefabs, d.eliteHelperPrefabs })
                if (list != null) foreach (GameObject g in list) if (Match(g, prefabName)) return g;
        }
        return null;
    }

    private static bool Match(GameObject g, string n) => g != null && g.name == n;

    public enum Rank { Spirit, Elite, Boss }
    public static Rank RankOf(string prefabName) =>
        prefabName.StartsWith("Boss_") ? Rank.Boss : prefabName.StartsWith("Elite_") ? Rank.Elite : Rank.Spirit;

    public static int Cost(string prefabName)
    {
        switch (RankOf(prefabName)) { case Rank.Boss: return 10; case Rank.Elite: return 8; default: return 5; }
    }

    // Which stage it comes from (for its strength: later spirits are stronger, like the monsters were).
    public static int StageOf(string prefabName)
    {
        RoomManager rooms = Object.FindAnyObjectByType<RoomManager>();
        if (rooms == null || rooms.dungeons == null) return 1;
        for (int i = 0; i < rooms.dungeons.Length; i++)
        {
            DungeonConfig d = rooms.dungeons[i];
            if (d != null && (Match(d.elitePrefab, prefabName) || Match(d.bossPrefab, prefabName))) return i + 1;
        }
        return 1;
    }

    public static string NameOf(string prefabName)
    {
        if (prefabName == Starter) return "Diwata ng Halaman";
        MonsterLore.Entry lore = MonsterLore.Of(prefabName);
        if (lore != null) return lore.name;
        string n = prefabName;
        foreach (string prefix in new[] { "Mob_", "Elite_", "Boss_" }) if (n.StartsWith(prefix)) n = n.Substring(prefix.Length);
        return n;
    }
}
