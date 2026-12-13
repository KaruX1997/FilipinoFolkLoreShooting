using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The I key: one big card per piece of gear you're WEARING (no bag here). Each card shows the item's
// picture, element, stats, its skill / power with effect tags (BURN, STUN, KNOCK UP, ...), the stages
// whose monsters are weak to it or resist it, and the hazards it wards. Works anywhere (look only);
// the STORAGE button (camp + Shrine hub only, RoomManager.CanSwapGear) opens the swap window (GearScreen).
// The game pauses while it's open; I or Esc closes it.
public class EquipCards : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    private PlayerGear gear;
    private GameObject canvasObject;
    private float openedAt;

    public static void Open(PlayerGear gear)
    {
        if (IsOpen || GearScreen.IsOpen || ShopScreen.IsOpen || MagicBook.IsOpen || EnhanceScreen.IsOpen || gear == null) return;
        EquipCards screen = new GameObject("EquipCards").AddComponent<EquipCards>();
        screen.gear = gear;
        screen.Build();
        screen.openedAt = Time.unscaledTime;
        IsOpen = true;
        Time.timeScale = 0f;
    }

    void Update()
    {
        if (Time.unscaledTime - openedAt < 0.1f) return;
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.I)) Destroy(gameObject);
    }

    void OnDestroy()
    {
        IsOpen = false;
        if (!GearScreen.IsOpen) Time.timeScale = 1f;
        if (canvasObject != null) Destroy(canvasObject);
    }

    // ---------------------------------------------------------------- building

    private void Build()
    {
        canvasObject = RoomIntro.NewScreenCanvas("EquipCanvas", 85);
        canvasObject.AddComponent<GraphicRaycaster>();
        Transform root = canvasObject.transform;
        RoomManager rooms = FindAnyObjectByType<RoomManager>();

        UIKit.Shade(root, 0.8f);
        UIKit.Title(root, "SUOT · MY GEAR", 318f, 420f);

        PlayerStats stats = gear.GetComponent<PlayerStats>();
        string line = stats == null ? "" :
            "<color=#E8705A>STR " + stats.TotalStr + "</color>     <color=#6FA0E8>INT " + stats.TotalInt + "</color>     <color=#7CCB6A>DEX " + stats.TotalDex + "</color>" +
            "     Crit " + Mathf.RoundToInt(gear.CritPct) + "%" +
            "     Armor " + Mathf.RoundToInt(gear.ArmorPct) + "%" + (gear.heroNumber == 1 ? "     Block " + Mathf.RoundToInt(gear.BlockPct) + "%" : "");
        UIKit.Slot(root, new Vector2(0f, 263f), new Vector2(760f, 32f), new Color(0.45f, 0.38f, 0.34f, 1f));
        UIKit.Text(root, line, UIKit.Cream, 17f, new Vector2(0f, 264f), new Vector2(740f, 28f));

        GearSlot[] slots = gear.Slots;
        const float cardW = 296f, gap = 14f;
        float startX = -(slots.Length - 1) * (cardW + gap) / 2f;
        for (int i = 0; i < slots.Length; i++)
        {
            gear.equipped.TryGetValue(slots[i], out GearItem item);
            BuildCard(root, slots[i], item, startX + i * (cardW + gap), 2f, cardW, 470f, rooms);
        }

        // Bisa (matching elements).
        string set = "";
        foreach (KeyValuePair<Element, int> pair in gear.elementCount)
        {
            if (pair.Value < 2) continue;
            set += "<color=#" + UIKit.Hex(Color.Lerp(GearItem.ElementColor(pair.Key), Color.white, 0.3f)) + "><b>BISA NG " + GearItem.ElementWord(pair.Key).ToUpper() + " (" + pair.Value + ")</b></color>: +" +
                   Mathf.RoundToInt(GearCatalog.SetDamageBonus) + "% damage, " + GearCatalog.SetStatText(pair.Key) + (pair.Value >= 3 ? ", " + GearCatalog.SetText(pair.Key) : "") + "     ";
        }
        if (set == "") set = "<color=#" + UIKit.Hex(UIKit.Muted) + ">Wear 2 items of one element for a Bisa set bonus (+damage), 3 for a burst on hit.</color>";
        UIKit.Text(root, set, UIKit.Cream, 16f, new Vector2(0f, -256f), new Vector2(1200f, 26f));

        bool canSwap = rooms == null || rooms.CanSwapGear;
        if (canSwap)
            UIKit.Button(root, "OPEN STORAGE", new Vector2(-150f, -305f), new Vector2(240f, 44f), UIKit.Blue, () =>
            {
                Destroy(gameObject);
                IsOpen = false;
                GearScreen.Open(gear);
            });
        else
            UIKit.Text(root, "Swap gear at the Camp or the Shrine.", UIKit.Muted, 15f, new Vector2(-180f, -305f), new Vector2(360f, 26f)).fontStyle = FontStyles.Italic;
        UIKit.Button(root, "CLOSE  (I / Esc)", new Vector2(150f, -305f), new Vector2(240f, 44f), UIKit.Stone, () => Destroy(gameObject), 16f);
    }

    private void BuildCard(Transform root, GearSlot slot, GearItem item, float x, float y, float w, float h, RoomManager rooms)
    {
        Color tone = item != null ? item.DisplayColor : new Color(0.6f, 0.55f, 0.5f, 1f);

        // Soft element glow behind the card, then the gold-rimmed wood card.
        UIKit.Glow(root, new Vector2(x, y), new Vector2(w + 90f, h + 70f), new Color(tone.r, tone.g, tone.b, item != null ? 0.32f : 0.1f));
        Transform t = UIKit.Panel(root, new Vector2(x, y), new Vector2(w, h)).transform;

        // Header plate in the element colour with the slot name (+ slot level).
        int level = GearForge.Level(gear.heroNumber, slot);
        UIKit.Chip(t, GearFactory.SlotName(slot).ToUpper(), new Vector2(0f, h / 2f - 26f), new Vector2(w - 40f, 28f), Color.Lerp(tone, Color.black, 0.35f), 16f);
        if (level > 0) UIKit.Chip(t, "+" + level, new Vector2(w / 2f - 40f, h / 2f - 26f), new Vector2(38f, 20f), UIKit.Dim(UIKit.Gold, 0.7f), 12f);

        if (item == null)
        {
            UIKit.Slot(t, new Vector2(0f, h / 2f - 105f), new Vector2(96f, 96f), new Color(0.4f, 0.36f, 0.34f, 1f));
            UIKit.Text(t, "Nothing worn", UIKit.Muted, 18f, new Vector2(0f, 0f), new Vector2(w - 40f, 30f));
            UIKit.Text(t, "Find gear from Elites, bosses and treasure rooms.", UIKit.Muted, 14f, new Vector2(0f, -40f), new Vector2(w - 50f, 60f)).fontStyle = FontStyles.Italic;
            return;
        }

        // Picture in a slot on an element glow.
        UIKit.Slot(t, new Vector2(0f, h / 2f - 105f), new Vector2(104f, 104f), Color.Lerp(new Color(0.5f, 0.45f, 0.42f, 1f), tone, 0.35f));
        UIKit.Glow(t, new Vector2(0f, h / 2f - 105f), new Vector2(110f, 110f), new Color(tone.r, tone.g, tone.b, 0.55f));
        UIKit.Picture(t, item.icon, new Vector2(0f, h / 2f - 105f), new Vector2(80f, 80f));

        TextMeshProUGUI name = UIKit.Text(t, item.name, Color.Lerp(tone, Color.white, 0.4f), 19f, new Vector2(0f, h / 2f - 172f), new Vector2(w - 30f, 26f));
        name.fontSizeMin = 11f;
        string sub = (item.element != Element.None ? GearItem.ElementWord(item.element) + " (" + item.element + ")  ·  " : "") + GearFactory.KindMeaning(item.kind);
        UIKit.Text(t, sub, UIKit.Muted, 13f, new Vector2(0f, h / 2f - 194f), new Vector2(w - 30f, 18f)).fontStyle = FontStyles.Normal;
        UIKit.Sliced("Rule", t, null, new Vector2(0f, h / 2f - 208f), new Vector2(w - 50f, 2f), new Color(UIKit.Gold.r, UIKit.Gold.g, UIKit.Gold.b, 0.5f));

        UIKit.Body(t, Details(item, rooms), UIKit.Cream, 13.5f, new Vector2(0f, -h / 2f + 122f), new Vector2(w - 32f, 236f));
    }

    // ---------------------------------------------------------------- the text on a card

    private static string Details(GearItem item, RoomManager rooms)
    {
        List<string> parts = new List<string>();

        // Stats.
        List<string> stats = new List<string>();
        if (item.damagePct > 0f) stats.Add("+" + Mathf.RoundToInt(item.damagePct) + "% damage");
        if (item.attackSpeedPct > 0f) stats.Add("+" + Mathf.RoundToInt(item.attackSpeedPct) + "% attack speed");
        if (item.armorPct > 0f) stats.Add("+" + Mathf.RoundToInt(item.armorPct) + "% armor");
        if (item.blockPct > 0f) stats.Add("+" + Mathf.RoundToInt(item.blockPct) + "% block");
        if (item.critPct > 0f) stats.Add("+" + Mathf.RoundToInt(item.critPct) + "% crit");
        if (item.energyRegen > 0f) stats.Add("+" + item.energyRegen.ToString("0.#") + " energy/s");
        if (item.hpRegen > 0f) stats.Add("+" + item.hpRegen.ToString("0.#") + " HP/s");
        if (item.moveSpeedPct > 0f) stats.Add("+" + Mathf.RoundToInt(item.moveSpeedPct) + "% move speed");
        if (item.str > 0) stats.Add("+" + item.str + " STR");
        if (item.intel > 0) stats.Add("+" + item.intel + " INT");
        if (item.dex > 0) stats.Add("+" + item.dex + " DEX");
        if (stats.Count > 0) parts.Add("<color=#F2C75C><b>STATS</b></color>  " + string.Join("  ·  ", stats));

        // Skill / power + effect tags.
        string skillName = "", skillText = "", key = "";
        if (item.special != WeaponSpecial.None)
        {
            skillName = WeaponSkill.SpecialName(item.special);
            skillText = WeaponSkill.SpecialText(item.special);
            key = "Q  ";
        }
        else if (item.power != GearPower.None)
        {
            skillName = GearCatalog.PowerName(item.power);
            skillText = GearCatalog.PowerText(item.power);
            key = "PASSIVE  ";
        }
        else if (item.element != Element.None)
        {
            skillName = ElementFX.PowerName(item.slot, item.element);
            skillText = ElementFX.PowerText(item.slot, item.element);
            key = item.slot == GearSlot.Shield ? "E  " : item.slot == GearSlot.Weapon ? "ON HIT  " : "";
        }
        if (skillName != "")
        {
            parts.Add("<color=#F2C75C><b>" + key + skillName + "</b></color>\n" + skillText);
            string tags = Tags(skillText);
            if (tags != "") parts.Add(tags);
        }

        // Element: which stages it's strong / weak in.
        if (item.element != Element.None)
        {
            List<string> strong = new List<string>(), weak = new List<string>();
            int count = rooms != null && rooms.dungeons != null ? rooms.dungeons.Length : 12;
            for (int s = 1; s <= count; s++)
            {
                if (System.Array.IndexOf(ElementChart.WeakOf(s), item.element) >= 0) strong.Add(StageName(rooms, s));
                if (System.Array.IndexOf(ElementChart.ResistOf(s), item.element) >= 0) weak.Add(StageName(rooms, s));
            }
            parts.Add("<color=#7CE068><b>GOOD VS</b></color> " + (strong.Count > 0 ? string.Join(", ", strong) : "-") +
                      "\n<color=#FF7563><b>RESISTED IN</b></color> " + (weak.Count > 0 ? string.Join(", ", weak) : "-"));

            if (item.slot != GearSlot.Weapon)
            {
                List<string> wards = new List<string>();
                foreach (Element hazard in new[] { Element.Fire, Element.Poison, Element.Earth, Element.Wind, Element.Ice, Element.Dark })
                    if (ElementChart.Wards(item.element, hazard)) wards.Add(HazardWord(hazard));
                if (wards.Count > 0) parts.Add("<color=#7FB2FF><b>WARDS</b></color> half damage from " + string.Join(", ", wards));
            }
        }

        if (!string.IsNullOrEmpty(item.lore)) parts.Add("<i><color=#B8A48A>" + item.lore + "</color></i>");
        return string.Join("\n\n", parts);
    }

    // Effect chips read from the skill's own description.
    private static string Tags(string text)
    {
        string t = text.ToLower();
        List<string> tags = new List<string>();
        void Tag(bool when, string word, string hex) { if (when) tags.Add("<mark=#" + hex + "AA><color=#FFFFFF> " + word + " </color></mark>"); }
        Tag(t.Contains("burn") || t.Contains("on fire") || t.Contains("flame"), "BURN", "D84315");
        Tag(t.Contains("stun"), "STUN", "F9A825");
        Tag(t.Contains("knock") && t.Contains("up") || t.Contains("throws enemies up"), "KNOCK UP / AIRBORNE", "6A1B9A");
        Tag(t.Contains("push") || t.Contains("back") && !t.Contains("up"), "KNOCK BACK", "1565C0");
        Tag(t.Contains("freez"), "FREEZE", "0288D1");
        Tag(t.Contains("slow") || t.Contains("chill"), "SLOW", "4FC3F7");
        Tag(t.Contains("poison"), "POISON", "558B2F");
        Tag(t.Contains("curse"), "CURSE", "4A148C");
        Tag(t.Contains("reap"), "REAP", "37474F");
        Tag(t.Contains("heal"), "LIFESTEAL / HEAL", "C62828");
        Tag(t.Contains("spirit") || t.Contains("chase"), "HOMING", "7E57C2");
        Tag(t.Contains("jump") || t.Contains("chain"), "CHAIN", "5E35B1");
        Tag(t.Contains("area") || t.Contains("around") || t.Contains("blast") || t.Contains("burst") || t.Contains("cloud") || t.Contains("explod"), "AREA", "8D6E63");
        Tag(t.Contains("pierce") || t.Contains("every enemy it passes"), "PIERCE", "455A64");
        return string.Join(" ", tags);
    }

    private static string StageName(RoomManager rooms, int stage)
    {
        if (rooms != null && rooms.dungeons != null && stage - 1 < rooms.dungeons.Length && rooms.dungeons[stage - 1] != null)
            return stage + " " + rooms.dungeons[stage - 1].dungeonName;
        return "Stage " + stage;
    }

    private static string HazardWord(Element hazard)
    {
        switch (hazard)
        {
            case Element.Fire: return "lava & fire";
            case Element.Poison: return "poison";
            case Element.Earth: return "spikes & thorns";
            case Element.Wind: return "darts";
            case Element.Ice: return "frost";
            case Element.Dark: return "curses";
            default: return hazard.ToString();
        }
    }

    private static string Hex(Color c) => ColorUtility.ToHtmlStringRGB(c * 0.75f);
}
