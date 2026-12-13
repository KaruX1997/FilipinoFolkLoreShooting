using System.Collections.Generic;
using UnityEngine;

// Decides which portals appear between rooms (Docs/Stage_Design.md, section B).
// A stage = N fight rooms then the boss.
//  - Every stage has exactly ONE Elite room (guaranteed, never the first fight): at that depth
//    the ELITE portal is the only fight portal (the Shop may sit next to it).
//  - All other depths offer COMBAT.
//  - SHOP is offered once per stage at a random depth. It's a side room: it doesn't
//    count as a fight, and after it you get the same choice again.
//  - After the last fight: the BOSS portal (maybe with the Shop next to it).
[System.Serializable]
public class PathRules
{
    [Header("Elite")]
    public int minElitesPerStage = 1;   // the game plan: exactly 1 Elite per stage
    public int maxElitesPerStage = 1;
    public int eliteMinDepth = 2;

    // When an Elite portal is offered, chance that there is NO Combat portal next to it.
    // 1 = the Elite can't be skipped.
    [Range(0f, 1f)] public float noCombatChance = 1f;

    [Header("Shop")]
    public bool shopEachStage = true;

    // Planned at the start of each stage (not saved in the scene).
    private readonly HashSet<int> eliteDepths = new HashSet<int>();
    private int shopDepth = -1;

    // Call when a stage starts. fights = number of fight rooms before the boss.
    public void PlanStage(int fights) => PlanStage(fights, null);

    // canBeElite: which fight depths may hold the Elite (hand-made rooms without monsters can't).
    public void PlanStage(int fights, System.Predicate<int> canBeElite)
    {
        eliteDepths.Clear();

        List<int> candidates = new List<int>();
        for (int depth = Mathf.Max(1, eliteMinDepth); depth <= fights; depth++)
            if (canBeElite == null || canBeElite(depth)) candidates.Add(depth);
        if (candidates.Count == 0 && canBeElite != null)
            for (int depth = 1; depth <= fights; depth++) if (canBeElite(depth)) candidates.Add(depth);

        int eliteCount = Mathf.Min(candidates.Count, Random.Range(minElitesPerStage, maxElitesPerStage + 1));
        for (int i = 0; i < eliteCount; i++)
        {
            int pick = Random.Range(0, candidates.Count);
            eliteDepths.Add(candidates[pick]);
            candidates.RemoveAt(pick);
        }

        // Depth fights + 1 = the choice right before the boss.
        shopDepth = shopEachStage ? Random.Range(2, fights + 2) : -1;
    }

    // nextDepth = the fight number the portals lead to (fights + 1 = the boss).
    public List<RoomType> GenerateOffer(int nextDepth, int fights, bool shopAlreadyUsed)
    {
        List<RoomType> offer = new List<RoomType>();

        if (nextDepth > fights)
        {
            offer.Add(RoomType.Boss);
            if (!shopAlreadyUsed && shopDepth == nextDepth) offer.Add(RoomType.Shop);
            return offer;
        }

        bool elite = eliteDepths.Contains(nextDepth);
        bool shop = !shopAlreadyUsed && shopDepth == nextDepth;

        if (!(elite && Random.value < noCombatChance)) offer.Add(RoomType.Combat);
        if (elite) offer.Add(RoomType.Elite);
        if (shop) offer.Add(RoomType.Shop);

        Shuffle(offer);
        return offer;
    }

    private static void Shuffle(List<RoomType> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
