using System.Collections.Generic;
using UnityEngine;

// Decides which portals appear between rooms (Docs/Stage_Design.md, section B).
// A stage = N fight rooms (Combat or Elite, your choice) then the boss.
//  - Every offer has a COMBAT portal, except sometimes when ELITE is offered: then
//    Combat can be missing, so you must take the Elite (or the Shop, if it's there).
//  - ELITE is offered on 1-2 random depths per stage (never the first fight).
//  - SHOP is offered once per stage at a random depth. It's a side room: it doesn't
//    count as a fight, and after it you get the same choice again.
//  - After the last fight: the BOSS portal (maybe with the Shop next to it).
[System.Serializable]
public class PathRules
{
    [Header("Elite")]
    public int minElitesPerStage = 1;
    public int maxElitesPerStage = 2;
    public int eliteMinDepth = 2;

    // When an Elite portal is offered, chance that there is NO Combat portal next to it.
    [Range(0f, 1f)] public float noCombatChance = 0.35f;

    [Header("Shop")]
    public bool shopEachStage = true;

    // Planned at the start of each stage (not saved in the scene).
    private readonly HashSet<int> eliteDepths = new HashSet<int>();
    private int shopDepth = -1;

    // Call when a stage starts. fights = number of fight rooms before the boss.
    public void PlanStage(int fights)
    {
        eliteDepths.Clear();

        List<int> candidates = new List<int>();
        for (int depth = Mathf.Max(1, eliteMinDepth); depth <= fights; depth++) candidates.Add(depth);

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
