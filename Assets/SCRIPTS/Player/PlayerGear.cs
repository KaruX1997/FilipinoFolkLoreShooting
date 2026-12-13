using System.Collections.Generic;
using UnityEngine;

// The hero's gear: what's equipped (one per slot) and the bag (spare items).
// Added to the Player at run start by RoomManager. Press I in a safe room to open the BAG.
public class PlayerGear : MonoBehaviour
{
    public const int BagSize = 100000;   // no limit (2026-12-13): keep every item you find, swap them in STORAGE

    // Caps so gear can't make you unkillable.
    public float blessingArmorPct;   // Bagani's TIBAY boss-blessing cards (UI/BossBlessing)
    public const float MaxArmorPct = 50f, MaxBlockPct = 60f, MaxCritPct = 60f;

    public int heroNumber;   // 1 Bagani, 2 Pintados, 3 Babaylan
    public readonly Dictionary<GearSlot, GearItem> equipped = new Dictionary<GearSlot, GearItem>();
    public readonly List<GearItem> bag = new List<GearItem>();

    // Totals of everything equipped.
    public float DamagePct { get; private set; }
    public float AttackSpeedPct { get; private set; }
    public float ArmorPct { get; private set; }
    public float BlockPct { get; private set; }
    public float CritPct { get; private set; }
    public float EnergyRegen { get; private set; }
    public float HpRegen { get; private set; }

    public bool BagFull => bag.Count >= BagSize;

    // Hiyas gem effects (Player/GearForge), rebuilt with the totals.
    public GearForge.Totals Gems { get; private set; } = new GearForge.Totals();

    // Icons already dropped this run, so new drops look different (GearFactory).
    public readonly HashSet<Sprite> seenIcons = new HashSet<Sprite>();
    public readonly HashSet<int> foundIds = new HashSet<int>();   // GearCatalog ids found this run (magic book)

    public const float MaxMoveSpeedPct = 40f;
    public float MoveSpeedPct { get; private set; }

    // How many worn items share each element ("Bisa"): 2 = +15% damage, 3+ = elemental bursts.
    public readonly Dictionary<Element, int> elementCount = new Dictionary<Element, int>();
    public Element SetElement { get; private set; }   // element with 3+ pieces (None if none)
    public float SetDamagePct { get; private set; }

    public bool HasPower(GearPower power)
    {
        foreach (GearItem item in equipped.Values) if (item != null && item.power == power) return true;
        return false;
    }

    // The slots this hero has: only Bagani carries a shield (Kalasag).
    public GearSlot[] Slots => heroNumber == 1
        ? new[] { GearSlot.Weapon, GearSlot.Shield, GearSlot.Belt, GearSlot.Amulet }
        : new[] { GearSlot.Weapon, GearSlot.Belt, GearSlot.Amulet };

    private PlayerHealth health;
    private PlayerEnergy energy;
    private PlayerStats stats;
    private float hpRegenSaved;

    void Awake()
    {
        health = GetComponent<PlayerHealth>();
        energy = GetComponent<PlayerEnergy>();
        stats = GetComponent<PlayerStats>();
    }

    void Start() => Recalculate();   // gems + slot levels count even before the first item

    void Update()
    {
        // Amulet regen (Time.deltaTime is 0 while a menu is open, so it pauses too).
        if (EnergyRegen > 0f && energy != null) energy.GainEnergy(EnergyRegen * Time.deltaTime);

        if (HpRegen > 0f && health != null && health.currentHealth > 0 && health.currentHealth < health.maxHealth)
        {
            hpRegenSaved += HpRegen * Time.deltaTime;
            if (hpRegenSaved >= 1f)
            {
                int whole = Mathf.FloorToInt(hpRegenSaved);
                hpRegenSaved -= whole;
                health.Heal(whole);
            }
        }

        if (Input.GetKeyDown(KeyCode.I) && Time.timeScale > 0f) OpenBag();
    }

    public void OpenBag()
    {
        // I = look at what you wear (cards, anywhere). Swapping: the STORAGE button there (camp + Shrine only).
        EquipCards.Open(this);
    }

    // The element of the item worn in a slot (None if empty or plain).
    public Element ElementOf(GearSlot slot) => equipped.TryGetValue(slot, out GearItem item) && item != null ? item.element : Element.None;

    public bool CanUse(GearSlot slot) => slot != GearSlot.Shield || heroNumber == 1;

    // Slot Enhance + gems (Player/GearForge) changed: work the totals out again.
    public void Refresh() => Recalculate();


    // Old per-item enhance: now raises the item's SLOT instead (kept for old callers).
    public bool Enhance(GearItem item)
    {
        if (item == null) return false;
        bool done = GearForge.LevelUp(heroNumber, item.slot);
        Recalculate();
        return done;
    }

    // A new item: goes straight on if that slot is empty, otherwise into the bag.
    public bool TryAdd(GearItem item)
    {
        if (item != null && (CanUse(item.slot) && !equipped.ContainsKey(item.slot) || !BagFull)) GearCatalog.Discover(item.catalogId);
        if (CanUse(item.slot) && !equipped.ContainsKey(item.slot))
        {
            equipped[item.slot] = item;
            Recalculate();
            EquipSound(item, 0.3f);   // auto-equipped from the floor
            return true;
        }
        if (BagFull) return false;
        bag.Add(item);
        return true;
    }

    // Puts a bag item on; whatever was in that slot goes back into the bag.
    public void Equip(GearItem item)
    {
        if (!bag.Contains(item) || !CanUse(item.slot)) return;
        bag.Remove(item);
        if (equipped.TryGetValue(item.slot, out GearItem old)) bag.Add(old);
        equipped[item.slot] = item;
        Recalculate();
        EquipSound(item);
    }

    // Putting gear on: weapons ring, shields clank, belts/amulets jingle, plus the item's element.
    public static void EquipSound(GearItem item, float minGap = 0f)
    {
        if (item == null) return;
        if (item.slot == GearSlot.Weapon) GameAudio.Play(Sfx.SwordClash, 0.7f, 1.25f, minGap);
        else if (item.slot == GearSlot.Shield) GameAudio.Play(Sfx.ShieldBlock, 0.8f, 1f, minGap);
        else { GameAudio.Play(Sfx.Pickup, 0.7f, 0.9f, minGap); GameAudio.Play(Sfx.Coin, 0.4f, 1.3f, minGap); }
        if (item.element != Element.None) GameAudio.PlayElement(item.element, 0.4f);
    }

    public bool Unequip(GearSlot slot)
    {
        if (!equipped.TryGetValue(slot, out GearItem item) || BagFull) return false;
        equipped.Remove(slot);
        bag.Add(item);
        Recalculate();
        GameAudio.Play(Sfx.Door, 0.4f, 1.4f, 0f);
        return true;
    }

    public void Throw(GearItem item)
    {
        if (bag.Remove(item)) return;
        foreach (KeyValuePair<GearSlot, GearItem> pair in equipped)
        {
            if (pair.Value == item)
            {
                equipped.Remove(pair.Key);
                Recalculate();
                return;
            }
        }
    }

    private void Recalculate()
    {
        float damage = 0f, speed = 0f, armor = 0f, block = 0f, crit = 0f, regen = 0f, hp = 0f, move = 0f;
        int str = 0, intel = 0, dex = 0;
        elementCount.Clear();
        foreach (KeyValuePair<GearSlot, GearItem> pair in equipped)
        {
            GearItem item = pair.Value;
            if (item == null) continue;
            float f = GearForge.Multiplier(heroNumber, pair.Key);   // the slot's Enhance level (+8% a level)
            move += item.moveSpeedPct * f;
            if (item.element != Element.None)
            {
                elementCount.TryGetValue(item.element, out int count);
                elementCount[item.element] = count + 1;
            }
            damage += item.damagePct * f; speed += item.attackSpeedPct * f; armor += item.armorPct * f;
            block += item.blockPct * f; crit += item.critPct * f; regen += item.energyRegen * f; hp += item.hpRegen * f;
            str += Mathf.RoundToInt(item.str * f); intel += Mathf.RoundToInt(item.intel * f); dex += Mathf.RoundToInt(item.dex * f);
        }
        // Hiyas gems in the slot sockets.
        Gems = GearForge.Compute(heroNumber, Slots, equipped);
        crit += Gems.critPct; speed += Gems.attackSpeedPct; armor += Gems.armorPct; hp += Gems.hpRegen;
        Element oldSet = SetElement;
        SetElement = Element.None;
        SetDamagePct = 0f;
        foreach (KeyValuePair<Element, int> pair in elementCount)
        {
            if (pair.Value >= 2)
            {
                SetDamagePct = GearCatalog.SetDamageBonus;
                switch (GearCatalog.SetStat(pair.Key))   // the set's stat (GearCatalog.SetStatText)
                {
                    case StatKind.Str: str += GearCatalog.SetStatPoints; break;
                    case StatKind.Dex: dex += GearCatalog.SetStatPoints; break;
                    case StatKind.Int: intel += GearCatalog.SetStatPoints; break;
                    default: armor += GearCatalog.SetArmorPct; break;
                }
            }
            if (pair.Value >= 3) SetElement = pair.Key;
        }
        damage += SetDamagePct;
        armor += blessingArmorPct;

        MoveSpeedPct = Mathf.Min(MaxMoveSpeedPct, move);
        PlayerController walker = GetComponent<PlayerController>();
        if (walker != null) walker.gearSpeedMultiplier = 1f + MoveSpeedPct / 100f;

        // Say it when a 3-piece set wakes up.
        if (SetElement != Element.None && SetElement != oldSet)
        {
            PlayerHealth health = GetComponent<PlayerHealth>();
            if (health != null) DamagePopup.ShowAbove(health, "BISA NG " + GearItem.ElementWord(SetElement).ToUpper() + "!", GearItem.ElementColor(SetElement));
        }

        DamagePct = damage;
        AttackSpeedPct = speed;
        ArmorPct = Mathf.Min(MaxArmorPct, armor);
        BlockPct = Mathf.Min(MaxBlockPct, block);
        CritPct = Mathf.Min(MaxCritPct, crit);
        EnergyRegen = regen;
        HpRegen = hp;

        if (stats == null) stats = GetComponent<PlayerStats>();
        if (stats != null) stats.SetGearPoints(str, intel, dex);
    }
}
