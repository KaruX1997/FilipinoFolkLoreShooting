using System.Collections.Generic;
using UnityEngine;

// The Shrine's ENHANCE forge. Kept in PlayerPrefs but reset at every NEW run (ResetRun); a stage retry restores
// what you had at that stage's camp.
//
// 1) SLOT levels: the +level belongs to the hero's slot (Sandata / Kalasag / Sinturon / Anting-anting), not to
//    the item, so swapping weapons for a boss never wastes crystals. +1 level = that slot's item numbers +8%,
//    max +10. Weapon slot milestones: +5 = Q skill damage +15%, +10 = +30% and Q costs 10% less.
// 2) HIYAS gems: element gems in the slots' sockets (weapon 2, others 1), removable for free, any gem in any slot.
//    Each gem gives its element's buff AND turns part of every hit into its element ("infusion": a wrong-element
//    weapon still gets some weak-element damage). A gem whose element matches the item in that slot resonates (x1.5).
//    3 gems of one element + tier merge into the next tier: Butil -> Bato -> Hiyas -> Mutya.
// PlayerGear.Recalculate reads all of this (Totals), GearPowers runs the on-hit parts.
public static class GearForge
{
    public const int MaxLevel = 10;
    public const float PerLevel = 0.08f;
    public const int MaxTier = 4;
    public const int MakePrice = 8;       // crystals for a new tier-1 gem of your choice
    public const float Resonance = 1.5f;
    public const float MaxInfusion = 0.6f;

    public static readonly string[] TierNames = { "", "Butil", "Bato", "Hiyas", "Mutya" };
    public static readonly float[] TierPower = { 0f, 1f, 2f, 3.5f, 6f };

    public static readonly Element[] GemElements =
    {
        Element.Fire, Element.Ice, Element.Lightning, Element.Poison, Element.Water, Element.Wind,
        Element.Earth, Element.Light, Element.Dark, Element.Death, Element.Blood, Element.Spirit
    };

    // ---------------------------------------------------------------- slot levels

    private static string LevelKey(int hero, GearSlot slot) => "forge_lv_h" + hero + "_" + slot;
    public static int Level(int hero, GearSlot slot) => PlayerPrefs.GetInt(LevelKey(hero, slot), 0);
    public static int LevelPrice(int level) => 3 + 2 * level;   // +0 -> +1 costs 3 ... +9 -> +10 costs 21 (120 in all)
    public static float Multiplier(int hero, GearSlot slot) => 1f + PerLevel * Level(hero, slot);

    public static bool LevelUp(int hero, GearSlot slot)
    {
        int level = Level(hero, slot);
        if (level >= MaxLevel || !CrystalBank.Spend(LevelPrice(level))) return false;
        PlayerPrefs.SetInt(LevelKey(hero, slot), level + 1);
        PlayerPrefs.Save();
        GameAudio.Play(Sfx.SwordClash, 0.9f, 1.1f, 0f);   // hammer on the anvil
        GameAudio.Play(Sfx.Levelup, 0.5f, 1.2f, 0f);
        return true;
    }

    // Developer MAX ALL: every slot of this hero at +10.
    public static void SetMaxLevels(int hero)
    {
        foreach (GearSlot slot in System.Enum.GetValues(typeof(GearSlot))) PlayerPrefs.SetInt(LevelKey(hero, slot), MaxLevel);
        PlayerPrefs.Save();
    }

    // Weapon slot milestones.
    public static float SkillBoost(int hero) { int l = Level(hero, GearSlot.Weapon); return l >= 10 ? 1.3f : l >= 5 ? 1.15f : 1f; }
    public static float SkillCost(int hero) => Level(hero, GearSlot.Weapon) >= 10 ? 0.9f : 1f;

    // ---------------------------------------------------------------- gem bag

    private static string GemKey(Element element, int tier) => "gem_" + element + "_" + tier;
    public static int Count(Element element, int tier) => PlayerPrefs.GetInt(GemKey(element, tier), 0);

    public static void AddGem(Element element, int tier, int amount = 1)
    {
        if (element == Element.None || tier < 1 || tier > MaxTier) return;
        PlayerPrefs.SetInt(GemKey(element, tier), Count(element, tier) + amount);
        PlayerPrefs.Save();
    }

    private static bool TakeGem(Element element, int tier)
    {
        if (Count(element, tier) <= 0) return false;
        PlayerPrefs.SetInt(GemKey(element, tier), Count(element, tier) - 1);
        return true;
    }

    public static bool Merge(Element element, int tier)
    {
        if (tier >= MaxTier || Count(element, tier) < 3) return false;
        PlayerPrefs.SetInt(GemKey(element, tier), Count(element, tier) - 3);
        GameAudio.Play(Sfx.Sparkle, 0.8f, 0.9f, 0f);
        GameAudio.PlayElement(element, 0.5f);
        AddGem(element, tier + 1);
        return true;
    }

    public static bool Make(Element element)
    {
        if (!CrystalBank.Spend(MakePrice)) return false;
        GameAudio.Play(Sfx.Sparkle, 0.7f, 1.2f, 0f);
        AddGem(element, 1);
        return true;
    }

    // ---------------------------------------------------------------- sockets (per hero, per slot)

    public static int Sockets(GearSlot slot) => slot == GearSlot.Weapon ? 2 : 1;
    private static string SocketKey(int hero, GearSlot slot, int index) => "sock_h" + hero + "_" + slot + "_" + index;

    public static bool GetSocket(int hero, GearSlot slot, int index, out Element element, out int tier)
    {
        int code = PlayerPrefs.GetInt(SocketKey(hero, slot, index), 0);
        element = (Element)(code / 10);
        tier = code % 10;
        return code > 0;
    }

    // Puts a gem from the bag into a socket (the old one goes back to the bag).
    public static bool Socket(int hero, GearSlot slot, int index, Element element, int tier)
    {
        if (!TakeGem(element, tier)) return false;
        Unsocket(hero, slot, index);
        PlayerPrefs.SetInt(SocketKey(hero, slot, index), (int)element * 10 + tier);
        PlayerPrefs.Save();
        GameAudio.Play(Sfx.SwordClash, 0.5f, 1.5f, 0f);   // gem clicks into the socket
        GameAudio.PlayElement(element, 0.5f);
        return true;
    }

    public static void Unsocket(int hero, GearSlot slot, int index)
    {
        if (GetSocket(hero, slot, index, out Element element, out int tier)) AddGem(element, tier);
        PlayerPrefs.SetInt(SocketKey(hero, slot, index), 0);
        PlayerPrefs.Save();
    }

    // ---------------------------------------------------------------- per run (2026-12-13, user)
    // Slot levels, gems, sockets and crystals belong to ONE run: a new run starts from zero (ResetRun, called by
    // RoomManager.BeginRun); a stage retry puts back what you had at that stage's camp (StageRetry Save/LoadState).
    private static IEnumerable<string> AllKeys()
    {
        GearSlot[] slots = { GearSlot.Weapon, GearSlot.Shield, GearSlot.Belt, GearSlot.Amulet };
        for (int hero = 1; hero <= 3; hero++)
            foreach (GearSlot slot in slots)
            {
                yield return LevelKey(hero, slot);
                for (int i = 0; i < 2; i++) yield return SocketKey(hero, slot, i);
            }
        foreach (Element e in GemElements)
            for (int t = 1; t <= MaxTier; t++) yield return GemKey(e, t);
        yield return CrystalBank.CountKey;
    }

    public static Dictionary<string, int> SaveState()
    {
        Dictionary<string, int> state = new Dictionary<string, int>();
        foreach (string key in AllKeys()) state[key] = PlayerPrefs.GetInt(key, 0);
        return state;
    }

    public static void LoadState(Dictionary<string, int> state)
    {
        foreach (string key in AllKeys()) PlayerPrefs.SetInt(key, state != null && state.TryGetValue(key, out int v) ? v : 0);
        PlayerPrefs.Save();
    }

    public static void ResetRun() => LoadState(null);

    // ---------------------------------------------------------------- what the gems do

    public class Totals
    {
        public float critPct, attackSpeedPct, armorPct, hpRegen;           // plain stats (PlayerGear adds them)
        public float burnChance, chillChance, poisonChance, curseChance;   // on hit (GearPowers)
        public float bossDamagePct, executePct, lifestealChance, skillCostCut;
        public readonly List<KeyValuePair<Element, float>> infusion = new List<KeyValuePair<Element, float>>();
    }

    // value = the gem's strength (tier power x resonance).
    public static void ApplyGem(Totals t, Element element, float value)
    {
        switch (element)
        {
            case Element.Fire: t.burnChance += 0.06f * value; break;
            case Element.Ice: t.chillChance += 0.06f * value; break;
            case Element.Lightning: t.critPct += 3f * value; break;
            case Element.Poison: t.poisonChance += 0.06f * value; break;
            case Element.Water: t.hpRegen += 0.4f * value; break;
            case Element.Wind: t.attackSpeedPct += 4f * value; break;
            case Element.Earth: t.armorPct += 3f * value; break;
            case Element.Light: t.bossDamagePct += 6f * value; break;
            case Element.Dark: t.curseChance += 0.04f * value; break;
            case Element.Death: t.executePct += 0.03f * value; break;
            case Element.Blood: t.lifestealChance += 0.05f * value; break;
            case Element.Spirit: t.skillCostCut += 0.04f * value; break;
        }
        float share = 0.04f * value;
        int at = t.infusion.FindIndex(p => p.Key == element);
        if (at >= 0) t.infusion[at] = new KeyValuePair<Element, float>(element, t.infusion[at].Value + share);
        else t.infusion.Add(new KeyValuePair<Element, float>(element, share));
    }

    public static Totals Compute(int hero, IEnumerable<GearSlot> slots, Dictionary<GearSlot, GearItem> equipped)
    {
        Totals t = new Totals();
        foreach (GearSlot slot in slots)
        {
            equipped.TryGetValue(slot, out GearItem item);
            for (int i = 0; i < Sockets(slot); i++)
            {
                if (!GetSocket(hero, slot, i, out Element element, out int tier)) continue;
                bool resonant = item != null && item.element == element;
                ApplyGem(t, element, TierPower[Mathf.Clamp(tier, 1, MaxTier)] * (resonant ? Resonance : 1f));
            }
        }
        // Infusion is capped in total.
        float total = 0f;
        foreach (KeyValuePair<Element, float> p in t.infusion) total += p.Value;
        if (total > MaxInfusion)
            for (int i = 0; i < t.infusion.Count; i++)
                t.infusion[i] = new KeyValuePair<Element, float>(t.infusion[i].Key, t.infusion[i].Value * MaxInfusion / total);
        t.skillCostCut = Mathf.Min(t.skillCostCut, 0.4f);
        t.executePct = Mathf.Min(t.executePct, 0.15f);
        return t;
    }

    // "Fire Butil: 6% burn chance, 4% of hits as Fire" (tier 1, no resonance) for the forge screen.
    public static string Describe(Element element, int tier)
    {
        float v = TierPower[Mathf.Clamp(tier, 1, MaxTier)];
        string buff;
        switch (element)
        {
            case Element.Fire: buff = Pct(0.06f * v) + " chance to burn"; break;
            case Element.Ice: buff = Pct(0.06f * v) + " chance to chill (slow)"; break;
            case Element.Lightning: buff = "+" + Mathf.RoundToInt(3f * v) + "% crit"; break;
            case Element.Poison: buff = Pct(0.06f * v) + " chance to poison"; break;
            case Element.Water: buff = "+" + (0.4f * v).ToString("0.#") + " HP per second"; break;
            case Element.Wind: buff = "+" + Mathf.RoundToInt(4f * v) + "% attack speed"; break;
            case Element.Earth: buff = "+" + Mathf.RoundToInt(3f * v) + "% armor"; break;
            case Element.Light: buff = "+" + Mathf.RoundToInt(6f * v) + "% damage to Elites + Bosses"; break;
            case Element.Dark: buff = Pct(0.04f * v) + " chance to curse"; break;
            case Element.Death: buff = "reap monsters under " + Pct(0.03f * v) + " HP"; break;
            case Element.Blood: buff = Pct(0.05f * v) + " of hits heal 1 HP"; break;
            case Element.Spirit: buff = "skills cost " + Pct(0.04f * v) + " less"; break;
            default: buff = ""; break;
        }
        return buff + ", " + Pct(0.04f * v) + " of every hit as " + GearItem.ElementWord(element);
    }

    private static string Pct(float f) => Mathf.RoundToInt(f * 100f) + "%";

    public static string GemName(Element element, int tier) => GearItem.ElementWord(element) + " " + TierNames[Mathf.Clamp(tier, 1, MaxTier)];

    // A small faceted gem in the element's colour (pickup + UI), drawn once per element.
    private static readonly Dictionary<Element, Sprite> icons = new Dictionary<Element, Sprite>();
    // Mineral pictures from RoomManager.gemSprites (index = GemElements order). Missing ones = the drawn gem.
    public static void SetGemSprites(Sprite[] sprites)
    {
        icons.Clear();
        if (sprites == null) return;
        for (int i = 0; i < GemElements.Length && i < sprites.Length; i++)
            if (sprites[i] != null) icons[GemElements[i]] = sprites[i];
    }

    public static Sprite Icon(Element element)
    {
        if (icons.TryGetValue(element, out Sprite s) && s != null) return s;
        const int n = 16;
        Color baseColor = GearItem.ElementColor(element);
        Color32[] px = new Color32[n * n];
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            // A rounded hexagon gem.
            float dx = Mathf.Abs(x - 7.5f), dy = Mathf.Abs(y - 7.5f);
            if (dx + dy * 0.6f > 8f || dy > 6.5f) continue;
            bool edge = dx + dy * 0.6f > 7f || dy > 5.5f;
            float shade = y > 8 ? 1.25f : y > 5 ? 1f : 0.7f;
            if (x < 8 && y > 9) shade = 1.5f;
            Color c = edge ? baseColor * 0.35f : baseColor * shade;
            c.a = 1f;
            if (x == 5 && (y == 11 || y == 12) || x == 6 && y == 12) c = Color.white;
            px[y * n + x] = c;
        }
        Texture2D tex = new Texture2D(n, n) { filterMode = FilterMode.Point };
        tex.SetPixels32(px);
        tex.Apply();
        s = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 32f);
        icons[element] = s;
        return s;
    }
}
