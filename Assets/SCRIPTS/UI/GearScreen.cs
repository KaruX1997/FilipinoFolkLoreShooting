using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The BAYONG (bag) window (press I in a cleared/safe room). Left: what you wear (Weapon, Shield,
// Belt, Amulet). Middle: the bag (no limit, pages of 12). Right: COMPARE - the item you clicked next to the
// one you wear in that slot, every stat with its difference (green = better, red = worse). Then ISUOT / HUBARIN.
// No THROW: every item is unique, so you keep them all.
// The game pauses while it's open. I or Esc closes it.
public class GearScreen : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    private class Cell
    {
        public Image back;
        public Image icon;
        public Image glow;
        public Image rim;
        public GearItem item;
        public GearSlot slot;      // for the worn cells
        public bool worn;
    }

    private PlayerGear gear;
    private GameObject canvasObject;
    private readonly List<Cell> wornCells = new List<Cell>();
    private readonly List<Cell> bagCells = new List<Cell>();
    private readonly List<TextMeshProUGUI> wornNames = new List<TextMeshProUGUI>();
    private TextMeshProUGUI details, wornDetails, statsLine, actionText, pickedHead, wornHead;
    private Image pickedIcon, wornIcon, pickedGlow, wornGlow;
    private GameObject actionButton;
    private GearItem selected;
    private bool selectedWorn;
    private float openedAt;

    public static void Open(PlayerGear gear)
    {
        if (IsOpen || ShopScreen.IsOpen || MagicBook.IsOpen || gear == null) return;
        GameAudio.Play(Sfx.ChestOpen, 0.5f, 1.2f);

        GearScreen screen = new GameObject("GearScreen").AddComponent<GearScreen>();
        screen.gear = gear;
        screen.Build();
        screen.openedAt = Time.unscaledTime;

        IsOpen = true;
        Time.timeScale = 0f;
    }

    private const int PerPage = 12;
    private int bagPage;
    private TextMeshProUGUI bagTitle;

    void Update()
    {
        // (skip the same I press that opened it)
        if (Time.unscaledTime - openedAt < 0.1f) return;
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.I)) Destroy(gameObject);
    }

    void OnDestroy()
    {
        IsOpen = false;
        Time.timeScale = 1f;
        if (canvasObject != null) Destroy(canvasObject);
    }

    // ---------------------------------------------------------------- actions

    private void Select(Cell cell)
    {
        selected = cell.item;
        selectedWorn = cell.worn;
        Refresh();
    }

    private void DoAction()
    {
        if (selected == null) return;
        if (selectedWorn)
        {
            if (!gear.Unequip(selected.slot)) { details.text = "The bag is full."; return; }
            selectedWorn = false;
        }
        else
        {
            if (!gear.CanUse(selected.slot)) return;
            gear.Equip(selected);
            selectedWorn = true;
        }
        Refresh();
    }

    // ---------------------------------------------------------------- drawing

    private void Refresh()
    {
        foreach (Cell cell in wornCells)
        {
            gear.equipped.TryGetValue(cell.slot, out cell.item);
            ShowCell(cell);
        }
        for (int i = 0; i < wornCells.Count; i++)
        {
            GearItem item = wornCells[i].item;
            wornNames[i].text = "<size=75%><color=#" + UIKit.Hex(UIKit.Muted) + ">" + GearFactory.SlotName(wornCells[i].slot).ToUpper() +
                                (GearForge.Level(gear.heroNumber, wornCells[i].slot) > 0 ? "  +" + GearForge.Level(gear.heroNumber, wornCells[i].slot) : "") + "</color></size>\n" +
                                (item != null ? "<color=#" + UIKit.Hex(Bright(item)) + ">" + item.name + "</color>" : "<color=#" + UIKit.Hex(UIKit.Muted) + "><i>empty</i></color>") +
                                (item != null && item.element != Element.None ? "\n<size=75%>" + GearItem.ElementWord(item.element) + "</size>" : "");
        }

        // No bag limit: 12 cells a page, < > to turn.
        int pages = Mathf.Max(1, (gear.bag.Count + PerPage - 1) / PerPage);
        bagPage = Mathf.Clamp(bagPage, 0, pages - 1);
        for (int i = 0; i < bagCells.Count; i++)
        {
            int index = bagPage * PerPage + i;
            bagCells[i].item = index < gear.bag.Count ? gear.bag[index] : null;
            ShowCell(bagCells[i]);
        }
        bagTitle.text = "PAGE " + (bagPage + 1) + " / " + pages + "   ·   " + gear.bag.Count + " ITEMS";

        PlayerStats stats = gear.GetComponent<PlayerStats>();
        statsLine.text = stats == null ? "" :
            "<color=#E8705A>STR " + stats.TotalStr + "</color>     <color=#6FA0E8>INT " + stats.TotalInt + "</color>     <color=#7CCB6A>DEX " + stats.TotalDex + "</color>" +
            "     <color=#" + UIKit.Hex(UIKit.Muted) + ">|</color>     Crit " + Mathf.RoundToInt(gear.CritPct) + "%" +
            (gear.heroNumber == 1 ? "     Armor " + Mathf.RoundToInt(gear.ArmorPct) + "%     Block " + Mathf.RoundToInt(gear.BlockPct) + "%" : "") +
            "     Regen " + gear.EnergyRegen.ToString("0.#") + "/s";

        if (selected == null || (!gear.bag.Contains(selected) && !gear.equipped.ContainsValue(selected)))
        {
            selected = null;
            ShowPicture(pickedIcon, pickedGlow, null);
            ShowPicture(wornIcon, wornGlow, null);
            pickedHead.text = "PICKED";
            wornHead.text = "WORN";
            details.text = "<color=#" + UIKit.Hex(UIKit.Muted) + ">Click an item in the bag or on the left.\n\nIt shows here next to what you wear in that slot, every number with its difference.</color>";
            wornDetails.text = "";
            actionButton.SetActive(false);
            return;
        }

        gear.equipped.TryGetValue(selected.slot, out GearItem now);
        GearItem other = selectedWorn ? null : now;   // compare a bag item with the worn one
        pickedHead.text = selectedWorn ? "WORN" : "PICKED";
        ShowPicture(pickedIcon, pickedGlow, selected);
        details.text = Describe(selected, other);
        wornHead.text = "WORN NOW";
        ShowPicture(wornIcon, wornGlow, selectedWorn ? null : now);
        wornDetails.text = selectedWorn ? "<color=#" + UIKit.Hex(UIKit.Muted) + ">This is what you wear in the " + GearFactory.SlotName(selected.slot) + " slot.\n\nHUBARIN puts it back in the bag.</color>"
                         : now != null ? Describe(now, null)
                         : "<color=#" + UIKit.Hex(UIKit.Muted) + ">Nothing worn in this slot.\n\nISUOT puts it on.</color>";

        actionButton.SetActive(gear.CanUse(selected.slot));
        actionText.text = selectedWorn ? "HUBARIN  (take off)" : "ISUOT  (wear)";
        actionButton.GetComponent<Button>().colors = Colors(selectedWorn ? UIKit.Red : UIKit.Good);
    }

    private static ColorBlock Colors(Color c)
    {
        ColorBlock colors = ColorBlock.defaultColorBlock;
        colors.normalColor = c;
        colors.selectedColor = c;
        colors.highlightedColor = Color.Lerp(c, Color.white, 0.25f);
        colors.pressedColor = c * 0.75f;
        colors.fadeDuration = 0.06f;
        return colors;
    }

    // The item colour, lifted so it reads on dark wood.
    private static Color Bright(GearItem item) => Color.Lerp(item.DisplayColor, Color.white, 0.35f);

    private static void ShowPicture(Image icon, Image glow, GearItem item)
    {
        icon.sprite = item != null ? item.icon : null;
        icon.enabled = item != null && item.icon != null;
        glow.enabled = item != null;
        if (item != null) glow.color = new Color(item.DisplayColor.r, item.DisplayColor.g, item.DisplayColor.b, 0.55f);
    }

    // One item for the compare panels. With `against`, every number shows its difference (green better, red worse).
    private string Describe(GearItem item, GearItem against)
    {
        string text = "<color=#" + UIKit.Hex(Bright(item)) + "><b>" + item.name + "</b></color>\n" +
                      "<size=80%><color=#" + UIKit.Hex(UIKit.Muted) + ">" + (item.element != Element.None ? GearItem.ElementWord(item.element) + " · " : "") +
                      GearFactory.SlotName(item.slot) + " (" + GearFactory.KindMeaning(item.kind) + ")</color></size>\n\n";
        foreach (string[] row in StatRows(item, against)) text += "<color=#" + UIKit.Hex(UIKit.Muted) + ">" + row[0] + "</color>  <b>" + row[1] + "</b>" + row[2] + "\n";
        string skill = item.special != WeaponSpecial.None ? "Q: " + WeaponSkill.SpecialName(item.special)
                     : item.power != GearPower.None ? GearCatalog.PowerName(item.power)
                     : item.element != Element.None ? ElementFX.PowerName(item.slot, item.element) : "";
        string what = item.special != WeaponSpecial.None ? WeaponSkill.SpecialText(item.special)
                    : item.power != GearPower.None ? GearCatalog.PowerText(item.power)
                    : item.element != Element.None ? ElementFX.PowerText(item.slot, item.element) : "";
        if (skill.Length > 0) text += "\n<color=#" + UIKit.Hex(UIKit.Gold) + "><b>" + skill + "</b></color>\n<size=85%>" + what + "</size>";
        return text;
    }

    // [label, value, diff] for every stat either item has.
    private static List<string[]> StatRows(GearItem a, GearItem b)
    {
        List<string[]> rows = new List<string[]>();
        void Row(string label, float va, float vb, string unit, string format = "0")
        {
            if (va <= 0f && (b == null || vb <= 0f)) return;
            string diff = "";
            if (b != null)
            {
                float d = va - vb;
                if (Mathf.Abs(d) >= 0.05f)
                    diff = "  <color=#" + UIKit.Hex(d > 0f ? UIKit.GoodText : UIKit.BadText) + ">" + (d > 0f ? "+" : "") + d.ToString(format) + "</color>";
            }
            rows.Add(new[] { label, va.ToString(format) + unit, diff });
        }
        GearItem z = b;
        Row("Damage", a.damagePct, z != null ? z.damagePct : 0f, "%");
        Row("Atk speed", a.attackSpeedPct, z != null ? z.attackSpeedPct : 0f, "%");
        Row("Crit", a.critPct, z != null ? z.critPct : 0f, "%");
        Row("Armor", a.armorPct, z != null ? z.armorPct : 0f, "%");
        Row("Block", a.blockPct, z != null ? z.blockPct : 0f, "%");
        Row("Move", a.moveSpeedPct, z != null ? z.moveSpeedPct : 0f, "%");
        Row("Energy/s", a.energyRegen, z != null ? z.energyRegen : 0f, "", "0.#");
        Row("HP/s", a.hpRegen, z != null ? z.hpRegen : 0f, "", "0.#");
        Row("STR", a.str, z != null ? z.str : 0f, "");
        Row("INT", a.intel, z != null ? z.intel : 0f, "");
        Row("DEX", a.dex, z != null ? z.dex : 0f, "");
        return rows;
    }

    private void ShowCell(Cell cell)
    {
        bool has = cell.item != null;
        cell.icon.sprite = has ? cell.item.icon : null;
        cell.icon.enabled = has && cell.item.icon != null;
        cell.back.color = has ? Color.Lerp(new Color(0.5f, 0.45f, 0.42f, 1f), cell.item.DisplayColor, 0.35f) : new Color(0.36f, 0.32f, 0.3f, 1f);
        cell.glow.enabled = has;
        if (has) cell.glow.color = new Color(cell.item.DisplayColor.r, cell.item.DisplayColor.g, cell.item.DisplayColor.b, 0.5f);
        cell.rim.enabled = has && cell.item == selected;
    }

    private void Build()
    {
        canvasObject = RoomIntro.NewScreenCanvas("GearCanvas", 85);
        canvasObject.AddComponent<GraphicRaycaster>();
        Transform root = canvasObject.transform;

        UIKit.Shade(root);
        UIKit.Panel(root, new Vector2(0f, -12f), new Vector2(1220f, 640f));
        UIKit.Title(root, "BAYONG · STORAGE", 300f, 440f);

        UIKit.Slot(root, new Vector2(0f, 248f), new Vector2(1140f, 34f), new Color(0.45f, 0.38f, 0.34f, 1f));
        statsLine = UIKit.Text(root, "", UIKit.Cream, 17f, new Vector2(0f, 249f), new Vector2(1120f, 30f));

        // Worn gear, down the left side.
        UIKit.Header(root, "SUOT · WORN", new Vector2(-440f, 205f), 300f, UIKit.Red, 150f);
        GearSlot[] slots = gear.Slots;   // Pintados and Babaylan have no shield slot
        for (int i = 0; i < slots.Length; i++)
        {
            float y = 140f - i * 98f;
            UIKit.Slot(root, new Vector2(-440f, y), new Vector2(300f, 88f), new Color(0.4f, 0.34f, 0.3f, 0.6f));
            Cell cell = MakeCell(root, -535f, y, 76f);
            cell.worn = true;
            cell.slot = slots[i];
            wornCells.Add(cell);

            TextMeshProUGUI name = UIKit.Text(root, "", UIKit.Cream, 15f, new Vector2(-392f, y), new Vector2(190f, 80f));
            name.alignment = TextAlignmentOptions.MidlineLeft;
            name.fontSizeMin = 9f;
            wornNames.Add(name);
        }

        // The bag, 4 x 3.
        UIKit.Header(root, "LAMAN · BAG", new Vector2(-40f, 205f), 400f, UIKit.Blue, 150f);
        for (int i = 0; i < PerPage; i++)
        {
            Cell cell = MakeCell(root, -172f + (i % 4) * 88f, 140f - (i / 4) * 92f, 82f);
            bagCells.Add(cell);
        }
        UIKit.Button(root, "<", new Vector2(-190f, -148f), new Vector2(48f, 34f), UIKit.Stone, () => { bagPage--; Refresh(); }, 20f);
        UIKit.Button(root, ">", new Vector2(110f, -148f), new Vector2(48f, 34f), UIKit.Stone, () => { bagPage++; Refresh(); }, 20f);
        bagTitle = UIKit.Text(root, "", UIKit.Muted, 13f, new Vector2(-40f, -148f), new Vector2(240f, 24f));

        // COMPARE on the right: the clicked item next to the one worn in that slot.
        UIKit.Header(root, "COMPARE", new Vector2(390f, 205f), 400f, UIKit.Purple, 150f);
        details = ComparePanel(root, 292f, out pickedHead, out pickedIcon, out pickedGlow);
        wornDetails = ComparePanel(root, 488f, out wornHead, out wornIcon, out wornGlow);

        actionText = UIKit.Button(root, "ISUOT", new Vector2(390f, -200f), new Vector2(260f, 44f), UIKit.Good, DoAction, 18f);
        actionButton = actionText.transform.parent.gameObject;

        UIKit.Text(root, "Gear can only be swapped at the Camp or the Shrine.", UIKit.Muted, 14f, new Vector2(-200f, -262f), new Vector2(600f, 22f)).fontStyle = FontStyles.Italic;
        UIKit.Button(root, "CLOSE  (I / Esc)", new Vector2(390f, -262f), new Vector2(260f, 40f), UIKit.Stone, () => Destroy(gameObject), 16f);

        Refresh();
    }

    // A compare panel: heading chip, picture on a glow, then text that shrinks to fit.
    private TextMeshProUGUI ComparePanel(Transform root, float x, out TextMeshProUGUI head, out Image icon, out Image glow)
    {
        Transform back = UIKit.Slot(root, new Vector2(x, -5f), new Vector2(188f, 340f), new Color(0.45f, 0.38f, 0.34f, 1f)).transform;
        Image chip = UIKit.Chip(back, "", new Vector2(0f, 158f), new Vector2(110f, 20f), UIKit.Dim(UIKit.Gold, 0.55f));
        head = chip.GetComponentInChildren<TextMeshProUGUI>();
        glow = UIKit.Glow(back, new Vector2(0f, 112f), new Vector2(90f, 70f), Color.white);
        icon = UIKit.Picture(back, null, new Vector2(0f, 112f), new Vector2(58f, 58f));
        TextMeshProUGUI text = UIKit.Body(back, "", UIKit.Cream, 14f, new Vector2(0f, -45f), new Vector2(172f, 230f));
        return text;
    }

    private Cell MakeCell(Transform root, float x, float y, float size)
    {
        Cell cell = new Cell();
        cell.back = UIKit.Slot(root, new Vector2(x, y), new Vector2(size, size), Color.white);
        cell.back.raycastTarget = true;
        Button button = cell.back.gameObject.AddComponent<Button>();
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(() => Select(cell));
        ColorBlock colors = ColorBlock.defaultColorBlock;
        colors.highlightedColor = new Color(1.25f, 1.2f, 1.1f, 1f);
        colors.colorMultiplier = 1.3f;
        button.colors = colors;
        button.targetGraphic = cell.back;

        cell.glow = UIKit.Glow(cell.back.transform, Vector2.zero, new Vector2(size * 0.95f, size * 0.95f), Color.white);
        cell.icon = UIKit.Picture(cell.back.transform, null, Vector2.zero, new Vector2(size * 0.7f, size * 0.7f));
        cell.rim = UIKit.Sliced("Rim", cell.back.transform, UIKit.Rim, Vector2.zero, new Vector2(size + 6f, size + 6f), UIKit.Gold);
        cell.rim.raycastTarget = false;
        return cell;
    }
}
