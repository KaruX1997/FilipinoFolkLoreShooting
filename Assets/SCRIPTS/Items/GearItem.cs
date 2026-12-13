using System;
using System.Collections.Generic;
using UnityEngine;

public enum GearSlot { Weapon, Shield, Belt, Amulet }
public enum Rarity { Common, Rare, Epic, Legendary }

// The element of a weapon or shield: its effects, its colour and the aura around the hero.
public enum Element { None, Fire, Ice, Lightning, Poison, Water, Wind, Earth, Light, Dark, Death, Blood, Spirit }

// The Q skill a sword or bow gives (WeaponSkill). Swords: slashes; bows: special arrows.
public enum WeaponSpecial
{
    None,
    FireSlash, WaterSlash, LightningSlash, PoisonSlash, WindSlash, UltimateSlash,
    FireArrow, FrostArrow, PoisonArrow, LightningArrow, EarthArrow,
    DarkSlash, DeathSlash, BloodSlash, SpiritSlash,
    LightArrow, DarkArrow, DeathArrow, BloodArrow, SpiritArrow,
    IceSlash, EarthSlash, WaterArrow, WindArrow   // added for the element chart (keep at the end: saved as numbers)
}

// One piece of gear (a sword, bow, staff, shield, belt or amulet). Dropped by Elites, Bosses
// and Treasure rooms, kept in the bag (PlayerGear) and swapped in the BAG screen (I key).
// Stats are percent bonuses (10 = +10%) or stat points.
[Serializable]
public class GearItem
{
    public string name;
    public GearSlot slot;
    public Rarity rarity;
    public Sprite icon;
    public string kind;            // "Kampilan", "Pana", ... (Filipino name of the item type)

    public float damagePct;        // more damage on attacks
    public float attackSpeedPct;   // faster attacks
    public float armorPct;         // less damage taken
    public float blockPct;         // chance to block a hit completely
    public float critPct;          // chance to hit for double damage
    public float energyRegen;      // energy/mana per second
    public float hpRegen;          // HP per second
    public int str, intel, dex;    // stat points
    public WeaponSpecial special;  // the Q skill of a sword or bow
    public Element element;        // fire, ice, lightning, ... (matching elements = "Bisa" set bonus)
    public float moveSpeedPct;     // faster walking
    public GearPower power;        // belts and amulets: their passive power (Player/GearPowers)
    public int catalogId = -1;     // which GearCatalog entry it is
    public int enhance;            // old per-item Enhance level (unused since slot enhance, kept for old saves)
    public string baseName;        // the name without the "+N" (set on the first enhance)
    public string lore;

    // The colour this item shows in (its element; plain gold for belts and amulets).
    public Color DisplayColor => element != Element.None ? ElementColor(element) : new Color(1f, 0.85f, 0.45f, 1f);

    public static Color ElementColor(Element element)
    {
        switch (element)
        {
            case Element.Fire: return new Color(1f, 0.5f, 0.15f, 1f);
            case Element.Ice: return new Color(0.5f, 0.85f, 1f, 1f);
            case Element.Lightning: return new Color(0.75f, 0.6f, 1f, 1f);
            case Element.Poison: return new Color(0.5f, 0.95f, 0.35f, 1f);
            case Element.Water: return new Color(0.3f, 0.65f, 1f, 1f);
            case Element.Wind: return new Color(0.7f, 1f, 0.8f, 1f);
            case Element.Earth: return new Color(0.8f, 0.6f, 0.35f, 1f);
            case Element.Light: return new Color(1f, 0.9f, 0.4f, 1f);
            case Element.Dark: return new Color(0.6f, 0.3f, 0.95f, 1f);
            case Element.Death: return new Color(0.7f, 0.85f, 0.7f, 1f);
            case Element.Blood: return new Color(0.9f, 0.12f, 0.2f, 1f);
            case Element.Spirit: return new Color(0.45f, 1f, 0.95f, 1f);
            default: return Color.white;
        }
    }

    // Tagalog element word: Apoy, Yelo, Kidlat, ...
    public static string ElementWord(Element element)
    {
        switch (element)
        {
            case Element.Fire: return "Apoy";
            case Element.Ice: return "Yelo";
            case Element.Lightning: return "Kidlat";
            case Element.Poison: return "Lason";
            case Element.Water: return "Tubig";
            case Element.Wind: return "Hangin";
            case Element.Earth: return "Lupa";
            case Element.Light: return "Liwanag";
            case Element.Dark: return "Dilim";
            case Element.Death: return "Kamatayan";
            case Element.Blood: return "Dugo";
            case Element.Spirit: return "Diwa";
            default: return "";
        }
    }

    // Tagalog rarity names: Common, Rare, Epic, Legendary.
    public static readonly string[] RarityNames = { "Karaniwan", "Bihira", "Dakila", "Alamat" };
    public static string RarityName(Rarity rarity) => RarityNames[(int)rarity];

    public static Color RarityColor(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Rare: return new Color(0.35f, 0.6f, 1f, 1f);
            case Rarity.Epic: return new Color(0.75f, 0.4f, 1f, 1f);
            case Rarity.Legendary: return new Color(1f, 0.6f, 0.15f, 1f);
            default: return new Color(0.85f, 0.85f, 0.85f, 1f);
        }
    }

    // The stat lines shown in the bag, e.g. "+12% damage".
    public List<string> Lines()
    {
        List<string> lines = new List<string>();
        if (damagePct > 0f) lines.Add("+" + Mathf.RoundToInt(damagePct) + "% lakas ng atake (damage)");
        if (attackSpeedPct > 0f) lines.Add("+" + Mathf.RoundToInt(attackSpeedPct) + "% bilis ng atake (attack speed)");
        if (armorPct > 0f) lines.Add("+" + Mathf.RoundToInt(armorPct) + "% baluti (armor)");
        if (blockPct > 0f) lines.Add("+" + Mathf.RoundToInt(blockPct) + "% salag (block)");
        if (critPct > 0f) lines.Add("+" + Mathf.RoundToInt(critPct) + "% sapol (critical hit)");
        if (energyRegen > 0f) lines.Add("+" + energyRegen.ToString("0.#") + " lakas/mana bawat segundo");
        if (hpRegen > 0f) lines.Add("+" + hpRegen.ToString("0.#") + " buhay (HP) bawat segundo");
        if (moveSpeedPct > 0f) lines.Add("+" + Mathf.RoundToInt(moveSpeedPct) + "% bilis ng lakad (move speed)");
        if (power != GearPower.None)
        {
            lines.Add("<b>" + GearCatalog.PowerName(power) + "</b>");
            lines.Add("<size=85%>" + GearCatalog.PowerText(power) + "</size>");
        }
        if (special != WeaponSpecial.None)
        {
            lines.Add("<b>Q: " + WeaponSkill.SpecialName(special) + "</b>");
            lines.Add("<size=85%>" + WeaponSkill.SpecialText(special) + "</size>");
        }
        else if (element != Element.None)
        {
            lines.Add("<b>" + ElementFX.PowerName(slot, element) + "</b>");
            lines.Add("<size=85%>" + ElementFX.PowerText(slot, element) + "</size>");
        }
        if (str > 0) lines.Add("+" + str + " STR");
        if (intel > 0) lines.Add("+" + intel + " INT");
        if (dex > 0) lines.Add("+" + dex + " DEX");
        return lines;
    }
}

// The icons each kind of gear can use (wired in the RoomManager Inspector).
[Serializable]
public class GearIcons
{
    public Sprite[] swords;
    public Sprite[] bows;
    public Sprite[] staffs;
    public Sprite[] shields;
    public Sprite[] belts;
    public Sprite[] amulets;
}

// Makes random gear. Better rarity and later stages = bigger numbers.
public static class GearFactory
{
    // Numbers at Stage 1, Common. Rarity multiplies them, each stage adds 15%.
    private static readonly float[] RarityPower = { 1f, 1.5f, 2.2f, 3f };
    private const float StagePower = 0.15f;

    // No rarities: every item is equally strong (1.6x the old Common), just different (element, skill, stats).
    // FLAT since 2026-12-13: a weapon found in stage 1 is as strong as one found in stage 12. The hero grows
    // through slot Enhance (crystals), Hiyas gems and stat potions instead. Every weapon's damage bonus is
    // exactly the same, and every item's numbers are FIXED (no random roll, 2026-12-13 user): the magic book
    // shows the exact stats of every item.
    private const float ItemPower = 1.6f;
    public static float Scale(Rarity rarity, int stage) => ItemPower;

    public enum DropKind { Any, Weapon, NotWeapon, Belt, Amulet }

    // Drop chances: Common, Rare, Epic, Legendary.
    public static readonly float[] EliteOdds = { 0.6f, 0.35f, 0.05f, 0f };
    public static readonly float[] TreasureOdds = { 0f, 0.6f, 0.35f, 0.05f };
    public static readonly float[] BossOdds = { 0f, 0f, 0.7f, 0.3f };

    public static Rarity RollRarity(float[] odds)
    {
        float roll = UnityEngine.Random.value;
        for (int i = 0; i < odds.Length; i++)
        {
            roll -= odds[i];
            if (roll < 0f) return (Rarity)i;
        }
        return Rarity.Common;
    }

    // Every item gets its own name: "<kind> ng <thing>", legendaries "<kind> ni <hero of legend>".
    private static readonly string[] Epithets =
    {
        "Apoy", "Bagyo", "Buwan", "Araw", "Kidlat", "Hangin", "Dagat", "Bundok", "Gubat", "Tala",
        "Dilim", "Liwanag", "Ulan", "Lindol", "Agila", "Buwaya", "Sawa", "Baboy-ramo", "Ninuno",
        "Diwata", "Tikbalang", "Kapre", "Aswang", "Manananggal", "Duwende", "Sigbin", "Bakunawa",
        "Sarimanok", "Anito", "Mangkukulam", "Bulkan", "Bahaghari", "Hamog", "Ilog", "Talon"
    };
    private static readonly string[] LegendHeroes =
    {
        "Lam-ang", "Bernardo Carpio", "Mayari", "Apolaki", "Bathala", "Dumalapdap", "Humadapnon",
        "Labaw Donggon", "Sidapa", "Amihan", "Kabunian", "Tungkung Langit"
    };

    // hero: 1 Bagani (sword + shield), 2 Pintados (bow), 3 Babaylan (staff).
    // Picks a named item from GearCatalog this hero can use (ones not found yet this run first)
    // and rolls its numbers. gear (optional) remembers what was found.
    public static GearItem Roll(int hero, Rarity rarity, int stage, GearIcons icons, PlayerGear gear = null)
        => RollUnique(hero, DropKind.Any, null, 0f, icons, gear);

    // UNIQUE drops: an item drops at most once per run (gear.foundIds; a stage retry restores the list
    // from the camp snapshot, so items lost on death can drop again). Returns null when nothing of that
    // kind is left. prefer + preferChance: lean toward these elements (the stage's / boss's weaknesses).
    public static GearItem RollUnique(int hero, DropKind kind, Element[] prefer, float preferChance, GearIcons icons, PlayerGear gear)
    {
        List<CatalogEntry> fresh = new List<CatalogEntry>();
        foreach (CatalogEntry option in GearCatalog.ForHero(hero))
        {
            if (kind == DropKind.Weapon && option.slot != GearSlot.Weapon) continue;
            if (kind == DropKind.NotWeapon && option.slot == GearSlot.Weapon) continue;
            if (kind == DropKind.Belt && option.slot != GearSlot.Belt) continue;
            if (kind == DropKind.Amulet && option.slot != GearSlot.Amulet) continue;
            if (gear != null && gear.foundIds.Contains(option.id)) continue;
            fresh.Add(option);
        }
        if (fresh.Count == 0) return null;
        if (prefer != null && prefer.Length > 0 && UnityEngine.Random.value < preferChance)
        {
            List<CatalogEntry> fit = fresh.FindAll(e => System.Array.IndexOf(prefer, e.element) >= 0);
            if (fit.Count > 0) fresh = fit;
        }
        return Make(fresh[UnityEngine.Random.Range(0, fresh.Count)], 1, icons, gear);
    }

    // The exact (fixed) numbers of a catalog item, for the magic book - nothing is marked as found.
    public static GearItem Preview(CatalogEntry entry)
    {
        GearItem item = new GearItem { name = entry.name, slot = entry.slot, kind = entry.kind, element = entry.element };
        foreach (StatKind stat in entry.stats) GearCatalog.Apply(item, stat, ItemPower);
        if (entry.slot == GearSlot.Weapon && item.damagePct > 0f) item.damagePct = 10f * ItemPower;
        AddBaseRegen(item);
        return item;
    }

    public static GearItem Make(CatalogEntry entry, int stage, GearIcons icons, PlayerGear gear = null)
    {
        float k = Scale(Rarity.Common, stage);   // fixed numbers
        GearItem item = new GearItem
        {
            name = entry.name, slot = entry.slot, kind = entry.kind, element = entry.element, special = entry.special,
            power = entry.power, catalogId = entry.id, lore = entry.lore, icon = entry.Icon(icons)
        };
        foreach (StatKind stat in entry.stats) GearCatalog.Apply(item, stat, k);
        // Same damage on every weapon: the difference is the element and the skill, not the number.
        if (entry.slot == GearSlot.Weapon && item.damagePct > 0f) item.damagePct = 10f * ItemPower;
        RollBonus(item, entry);
        AddBaseRegen(item);
        if (gear != null)
        {
            gear.foundIds.Add(entry.id);
            if (item.icon != null) gear.seenIcons.Add(item.icon);
        }
        return item;
    }

    // Every dropped item also gets BonusStats random extra stats from this pool (any hero can roll any of
    // them: a mage wants DEX too). Never one the item already has. Shown like the item's other stats.
    // Skills cost little (Q 10, E 5) and energy/mana never regenerates by itself, so every belt and amulet
    // also refills it (per second, on top of any regen stat). The forge's slot Enhance raises it (+8% a level).
    public const float BeltEnergyRegen = 1.0f, AmuletEnergyRegen = 1.6f;
    private static void AddBaseRegen(GearItem item)
    {
        if (item.slot == GearSlot.Belt) item.energyRegen += BeltEnergyRegen;
        else if (item.slot == GearSlot.Amulet) item.energyRegen += AmuletEnergyRegen;
    }

    public const int BonusStats = 2;
    private static readonly StatKind[] BonusPool =
        { StatKind.Str, StatKind.Int, StatKind.Dex, StatKind.AttackSpeed, StatKind.Crit, StatKind.Armor, StatKind.MoveSpeed, StatKind.HpRegen };

    private static void RollBonus(GearItem item, CatalogEntry entry)
    {
        List<StatKind> pool = new List<StatKind>();
        foreach (StatKind stat in BonusPool) if (entry.stats == null || System.Array.IndexOf(entry.stats, stat) < 0) pool.Add(stat);
        for (int i = 0; i < BonusStats && pool.Count > 0; i++)
        {
            StatKind pick = pool[UnityEngine.Random.Range(0, pool.Count)];
            pool.Remove(pick);
            // Stat points: 1-3; percent stats: 50-100% of a normal roll.
            bool points = pick == StatKind.Str || pick == StatKind.Int || pick == StatKind.Dex;
            GearCatalog.Apply(item, pick, points ? UnityEngine.Random.Range(1, 4) / 0.7f * 0.999f : ItemPower * UnityEngine.Random.Range(0.5f, 1f));
        }
    }

    public static string SlotName(GearSlot slot)
    {
        switch (slot)
        {
            case GearSlot.Weapon: return "Sandata";
            case GearSlot.Shield: return "Kalasag";
            case GearSlot.Belt: return "Sinturon";
            default: return "Anting-anting";
        }
    }

    // What the Filipino name means, for the bag screen.
    public static string KindMeaning(string kind)
    {
        switch (kind)
        {
            case "Kampilan": case "Kalis": case "Barong": case "Talibong": case "Panabas": case "Sundang": case "Bolo": case "Pinuti": return "sword";
            case "Pana": case "Busog": return "bow";
            case "Tungkod": case "Baston": return "staff";
            case "Kalasag": case "Taming": return "shield";
            case "Sinturon": case "Bigkis": return "belt";
            case "Anting-anting": case "Agimat": case "Mutya": case "Perlas": case "Balahibo": case "Ugat": case "Mata": return "amulet";
            default: return "";
        }
    }

    private static Element PickElement(params Element[] options) => options[UnityEngine.Random.Range(0, options.Length)];

    private static HashSet<Sprite> seen;

    // A random icon, preferring ones that haven't dropped yet this run.
    private static Sprite Pick(Sprite[] sprites)
    {
        if (sprites == null || sprites.Length == 0) return null;
        List<Sprite> fresh = new List<Sprite>();
        foreach (Sprite sprite in sprites) if (sprite != null && (seen == null || !seen.Contains(sprite))) fresh.Add(sprite);
        if (fresh.Count == 0) return sprites[UnityEngine.Random.Range(0, sprites.Length)];
        return fresh[UnityEngine.Random.Range(0, fresh.Count)];
    }
}
