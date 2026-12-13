using UnityEngine;

// Element weaknesses (Docs/Stage_Design.md, "Element chart").
// Every stage's monsters are WEAK to 2 elements (x1.5 damage, statuses last longer) and
// RESIST 2 (x0.6 damage, statuses last half as long). Nothing is immune. A monster with an
// EnemyElement component can add its own twist on top (e.g. a boss).
// The element of a hit = the element of the hero's equipped weapon (normal attacks and Q skills),
// or the element of the effect itself (shield nova, set bursts, burn/poison ticks, spirit wisps).
public static class ElementChart
{
    public const float WeakMultiplier = 1.5f;
    public const float ResistMultiplier = 0.6f;
    public const float WeakStatusFactor = 1.4f;
    public const float ResistStatusFactor = 0.5f;
    public const float HazardWardFactor = 0.5f;   // hazard damage when your armour matches it

    // Index 0 = stage 1. Two weak, two resist per stage.
    // BALANCED (2026-12-13): every element is WEAK in exactly 2 stages and RESISTED in exactly 2 stages;
    // every boss twist (EnemyElement) uses each element once as a weakness and once as a resistance,
    // and never repeats its own stage's lists. So every element is the "pro" pick in 3 places.
    private static readonly Element[][] Weak =
    {
        new[] { Element.Fire, Element.Wind },          //  1 Forest Edge: plants burn and get cut
        new[] { Element.Poison, Element.Dark },        //  2 Enchanted Forest: goblins sicken, the fae wood fears the dark
        new[] { Element.Ice, Element.Blood },          //  3 Old Ruins: cold-blooded lizards, beasts that bleed
        new[] { Element.Poison, Element.Lightning },   //  4 Cave Ruins: orcs sicken, wet tunnels carry lightning
        new[] { Element.Water, Element.Ice },          //  5 Volcano Slopes: put the fire out
        new[] { Element.Earth, Element.Dark },         //  6 Lava Core: bury the flame, darkness smothers it
        new[] { Element.Light, Element.Spirit },       //  7 Graveyard: lay the ghosts to rest
        new[] { Element.Earth, Element.Spirit },       //  8 Catacombs: smash the bones, free the trapped souls
        new[] { Element.Fire, Element.Death },         //  9 Snow Field: melt them; the cold already half-killed them
        new[] { Element.Lightning, Element.Blood },    // 10 Frozen Cave: ice conducts, whelps bleed
        new[] { Element.Light, Element.Water },        // 11 Dracula's Castle: sunlight, holy water
        new[] { Element.Wind, Element.Death },         // 12 Curse Land: a cleansing wind, death to the curse
    };

    private static readonly Element[][] Resist =
    {
        new[] { Element.Water, Element.Earth },        //  1 plants drink water, roots hold the earth
        new[] { Element.Light, Element.Spirit },       //  2 fae magic
        new[] { Element.Earth, Element.Poison },       //  3 stone, snakes
        new[] { Element.Dark, Element.Wind },          //  4 cave dwellers, still air
        new[] { Element.Fire, Element.Wind },          //  5 wind only fans the flames
        new[] { Element.Fire, Element.Poison },        //  6 dragon blood laughs at venom
        new[] { Element.Death, Element.Blood },        //  7 already dead, no blood
        new[] { Element.Death, Element.Dark },         //  8 the dead in the dark
        new[] { Element.Ice, Element.Water },          //  9
        new[] { Element.Ice, Element.Light },          // 10 the crystals reflect light
        new[] { Element.Blood, Element.Lightning },    // 11 vampires drink blood, lightning rods on every tower
        new[] { Element.Spirit, Element.Lightning },   // 12 the demon eats souls, storms rage
    };

    // Set by RoomManager whenever a stage starts (1-based).
    public static int CurrentStage = 1;

    public static Element[] WeakOf(int stage) => Weak[Mathf.Clamp(stage - 1, 0, Weak.Length - 1)];
    public static Element[] ResistOf(int stage) => Resist[Mathf.Clamp(stage - 1, 0, Resist.Length - 1)];

    // +1 = weak, -1 = resists, 0 = normal.
    public static int Verdict(GameObject enemy, Element element)
    {
        if (element == Element.None || enemy == null) return 0;

        EnemyElement own = enemy.GetComponent<EnemyElement>();
        if (own != null)
        {
            if (Contains(own.extraWeak, element)) return 1;
            if (Contains(own.extraResist, element)) return -1;
        }

        if (Contains(WeakOf(CurrentStage), element)) return 1;
        if (Contains(ResistOf(CurrentStage), element)) return -1;
        return 0;
    }

    public static float DamageMultiplier(int verdict) => verdict > 0 ? WeakMultiplier : verdict < 0 ? ResistMultiplier : 1f;

    // How much longer (or shorter) a status of this element lasts on this enemy.
    public static float StatusFactor(GameObject enemy, Element element)
    {
        int verdict = Verdict(enemy, element);
        return verdict > 0 ? WeakStatusFactor : verdict < 0 ? ResistStatusFactor : 1f;
    }

    // The element of the hero's equipped weapon (None without gear).
    public static Element AttackElement(Component attacker)
    {
        if (attacker == null) return Element.None;
        PlayerGear gear = attacker.GetComponentInParent<PlayerGear>();
        return gear != null ? gear.ElementOf(GearSlot.Weapon) : Element.None;
    }

    // Hazards hurt half as much if your shield, belt or amulet is attuned to them
    // (same element, or a counter: Water/Ice against Fire, Light against Poison...).
    public static float HazardFactor(Component player, Element hazard)
    {
        if (player == null || hazard == Element.None) return 1f;
        PlayerGear gear = player.GetComponentInParent<PlayerGear>();
        if (gear == null) return 1f;

        foreach (GearSlot slot in new[] { GearSlot.Shield, GearSlot.Belt, GearSlot.Amulet })
        {
            Element worn = gear.ElementOf(slot);
            if (worn != Element.None && Wards(worn, hazard)) return HazardWardFactor;
        }
        return 1f;
    }

    public static bool Wards(Element worn, Element hazard)
    {
        if (worn == hazard) return true;
        switch (hazard)
        {
            case Element.Fire: return worn == Element.Water || worn == Element.Ice;
            case Element.Ice: return worn == Element.Fire;
            case Element.Poison: return worn == Element.Light;
            case Element.Earth: return worn == Element.Wind;
            case Element.Wind: return worn == Element.Earth;
            case Element.Dark: return worn == Element.Light;
            default: return false;
        }
    }

    // "WEAK: Apoy Hangin   RESIST: Lason Tubig" in rich text, each word in its element colour
    // (darkened so it reads on the paper UI). Used by the Stage Gate and the loading screen.
    public static string Describe(int stage)
    {
        return "<color=#B3261E>WEAK:</color> " + Words(WeakOf(stage)) + "    <color=#5A5A64>RESIST:</color> " + Words(ResistOf(stage));
    }

    // The boss's own twist (EnemyElement on its prefab), for the boss loading screen. "" if none.
    public static string DescribeTwist(GameObject boss)
    {
        EnemyElement own = boss != null ? boss.GetComponent<EnemyElement>() : null;
        if (own == null) return "";
        string text = "";
        if (own.extraWeak != null && own.extraWeak.Length > 0) text += "also WEAK to " + Words(own.extraWeak);
        if (own.extraResist != null && own.extraResist.Length > 0) text += (text.Length > 0 ? ", " : "") + "RESISTS " + Words(own.extraResist);
        return text;
    }

    private static string Words(Element[] list)
    {
        string text = "";
        foreach (Element e in list)
        {
            Color c = GearItem.ElementColor(e) * 0.62f;
            c.a = 1f;
            text += "<color=#" + ColorUtility.ToHtmlStringRGB(c) + ">" + GearItem.ElementWord(e) + "</color> ";
        }
        return text.TrimEnd();
    }

    private static bool Contains(Element[] list, Element e)
    {
        if (list == null) return false;
        foreach (Element x in list) if (x == e) return true;
        return false;
    }
}
