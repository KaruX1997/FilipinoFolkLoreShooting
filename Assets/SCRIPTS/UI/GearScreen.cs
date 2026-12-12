using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The BAYONG (bag) window (press I in a cleared/safe room). Left: what you wear (Weapon, Shield,
// Belt, Amulet). Right: the bag. Click an item to see its stats, then EQUIP / TAKE OFF / THROW.
// The game pauses while it's open. I or Esc closes it.
public class GearScreen : MonoBehaviour
{
    private static readonly Color Ink = new Color(0.25f, 0.14f, 0.1f, 1f);
    private static readonly Color Paper = new Color(1f, 0.93f, 0.8f, 1f);

    public static bool IsOpen { get; private set; }

    private class Cell
    {
        public Image back;
        public Image icon;
        public GearItem item;
        public GearSlot slot;      // for the worn cells
        public bool worn;
    }

    private PlayerGear gear;
    private GameObject canvasObject;
    private readonly List<Cell> wornCells = new List<Cell>();
    private readonly List<Cell> bagCells = new List<Cell>();
    private readonly List<TextMeshProUGUI> wornNames = new List<TextMeshProUGUI>();
    private TextMeshProUGUI details, statsLine, actionText;
    private GameObject actionButton, throwButton;
    private GearItem selected;
    private bool selectedWorn;
    private float openedAt;

    public static void Open(PlayerGear gear)
    {
        if (IsOpen || ShopScreen.IsOpen || MagicBook.IsOpen || gear == null) return;

        GearScreen screen = new GameObject("GearScreen").AddComponent<GearScreen>();
        screen.gear = gear;
        screen.Build();
        screen.openedAt = Time.unscaledTime;

        IsOpen = true;
        Time.timeScale = 0f;
    }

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
            if (!gear.Unequip(selected.slot)) { details.text = "Puno na ang bayong."; return; }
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

    private void DoThrow()
    {
        if (selected == null) return;
        gear.Throw(selected);
        selected = null;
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
            wornNames[i].text = "<b>" + GearFactory.SlotName(wornCells[i].slot) + "</b>\n" +
                (item != null ? item.name : "wala (empty)");
            wornNames[i].color = item != null ? item.DisplayColor * 0.6f + Ink * 0.4f : Ink;
        }

        for (int i = 0; i < bagCells.Count; i++)
        {
            bagCells[i].item = i < gear.bag.Count ? gear.bag[i] : null;
            ShowCell(bagCells[i]);
        }

        PlayerStats stats = gear.GetComponent<PlayerStats>();
        statsLine.text = stats == null ? "" :
            "STR " + stats.TotalStr + "   INT " + stats.TotalInt + "   DEX " + stats.TotalDex +
            (gear.heroNumber == 1 ? "   |   Baluti " + Mathf.RoundToInt(gear.ArmorPct) + "%   Salag " + Mathf.RoundToInt(gear.BlockPct) + "%" : "   |") +
            "   Sapol " + Mathf.RoundToInt(gear.CritPct) + "%   Bawi " + gear.EnergyRegen.ToString("0.#") + "/s";

        if (selected == null || (!gear.bag.Contains(selected) && !gear.equipped.ContainsValue(selected)))
        {
            selected = null;
            details.text = "Pumili ng gamit.\n(Click an item.)\n\nNakukuha ang gamit sa Elite, Boss at Treasure room.";
            actionButton.SetActive(false);
            throwButton.SetActive(false);
            return;
        }

        string text = "<color=#" + ColorUtility.ToHtmlStringRGB(selected.DisplayColor * 0.7f) + "><b>" +
                      selected.name + "</b></color>\n" +
                      (selected.element != Element.None ? GearItem.ElementWord(selected.element) + " " : "") +
                      GearFactory.SlotName(selected.slot) + " (" + GearFactory.KindMeaning(selected.kind) + ")\n\n" +
                      string.Join("\n", selected.Lines());

        if (!selectedWorn && gear.equipped.TryGetValue(selected.slot, out GearItem now))
        {
            text += "\n\n<size=80%>Suot ngayon: " + now.name + "\n" + string.Join("\n", now.Lines()) + "</size>";
        }
        details.text = text;

        actionButton.SetActive(gear.CanUse(selected.slot));
        actionText.text = selectedWorn ? "HUBARIN" : "ISUOT";
        throwButton.SetActive(true);
    }

    private static void ShowCell(Cell cell)
    {
        cell.icon.sprite = cell.item != null ? cell.item.icon : null;
        cell.icon.enabled = cell.item != null && cell.item.icon != null;
        cell.back.color = cell.item != null ? Color.Lerp(Paper, cell.item.DisplayColor, 0.45f) : Paper * 0.85f;
    }

    private void Build()
    {
        canvasObject = RoomIntro.NewScreenCanvas("GearCanvas", 85);
        canvasObject.AddComponent<GraphicRaycaster>();
        Transform root = canvasObject.transform;

        RoomManager rooms = FindAnyObjectByType<RoomManager>();
        RoomIntro intro = rooms != null ? rooms.GetComponent<RoomIntro>() : null;
        Sprite paper = intro != null ? intro.paperSprite : null;
        Sprite ribbon = intro != null ? intro.ribbonSprite : null;

        Image shade = RoomIntro.NewImage("Shade", root, null);
        RoomIntro.Stretch(shade.rectTransform);
        shade.color = new Color(0f, 0f, 0f, 0.65f);

        Box("Board", root, paper, 0f, -15f, 1180f, 630f);
        Image title = Box("Ribbon", root, ribbon, 0f, 295f, 520f, 110f);
        title.pixelsPerUnitMultiplier = 1.5f;
        Text("Title", root, "BAYONG", Color.white, 46f, 0f, 297f, 300f, 60f);

        statsLine = Text("Stats", root, "", Ink, 20f, 0f, 225f, 1100f, 30f);

        // Worn gear, down the left side.
        Text("WornTitle", root, "SUOT", Ink, 24f, -440f, 185f, 300f, 32f);
        GearSlot[] slots = gear.Slots;   // Pintados and Babaylan have no shield slot
        for (int i = 0; i < slots.Length; i++)
        {
            float y = 120f - i * 105f;
            Cell cell = MakeCell(root, paper, -510f, y);
            cell.worn = true;
            cell.slot = slots[i];
            wornCells.Add(cell);

            TextMeshProUGUI name = Text("WornName" + i, root, "", Ink, 19f, -360f, y, 200f, 80f);
            name.alignment = TextAlignmentOptions.Left;
            wornNames.Add(name);
        }

        // The bag, 4 x 3.
        Text("BagTitle", root, "LAMAN (" + PlayerGear.BagSize + ")", Ink, 24f, 55f, 185f, 300f, 32f);
        for (int i = 0; i < PlayerGear.BagSize; i++)
        {
            Cell cell = MakeCell(root, paper, -110f + (i % 4) * 110f, 120f - (i / 4) * 110f);
            bagCells.Add(cell);
        }

        // Item details + buttons on the right.
        Box("DetailsBack", root, paper, 425f, 20f, 300f, 330f).color = Paper * 0.95f;
        details = Text("Details", root, "", Ink, 18f, 425f, 30f, 270f, 300f);
        details.alignment = TextAlignmentOptions.TopLeft;
        details.enableAutoSizing = false;
        details.fontSize = 18f;

        actionButton = Button(root, ribbon, "Action", 360f, -185f, 150f, DoAction, out actionText);
        throwButton = Button(root, ribbon, "Throw", 505f, -185f, 130f, DoThrow, out TextMeshProUGUI throwText);
        throwText.text = "ITAPON";

        Text("Hint", root, "Makakapagpalit lang ng gamit kapag wala nang kalaban.", Ink, 18f, 0f, -255f, 700f, 26f);
        Button(root, ribbon, "Close", 0f, -298f, 260f, () => Destroy(gameObject), out TextMeshProUGUI closeText);
        closeText.text = "ISARA (I / Esc)";

        Refresh();
    }

    private Cell MakeCell(Transform root, Sprite paper, float x, float y)
    {
        Cell cell = new Cell();
        cell.back = Box("Cell", root, paper, x, y, 96f, 96f);
        cell.back.pixelsPerUnitMultiplier = 2.5f;
        cell.back.raycastTarget = true;
        Button button = cell.back.gameObject.AddComponent<Button>();
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(() => Select(cell));

        cell.icon = RoomIntro.NewImage("Icon", cell.back.transform, null);
        cell.icon.preserveAspect = true;
        RoomIntro.Place(cell.icon.rectTransform, Vector2.zero, new Vector2(70f, 70f));
        return cell;
    }

    private GameObject Button(Transform root, Sprite ribbon, string name, float x, float y, float width,
                              UnityEngine.Events.UnityAction onClick, out TextMeshProUGUI label)
    {
        Image back = Box(name, root, ribbon, x, y, width, 58f);
        back.pixelsPerUnitMultiplier = 2.6f;
        back.raycastTarget = true;
        UnityEngine.UI.Button button = back.gameObject.AddComponent<UnityEngine.UI.Button>();
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(onClick);
        label = Text("Label", back.transform, "", Color.white, 20f, 0f, 2f, width - 30f, 32f);
        return back.gameObject;
    }

    private static Image Box(string name, Transform parent, Sprite sprite, float x, float y, float width, float height)
    {
        Image image = RoomIntro.NewImage(name, parent, sprite);
        image.type = Image.Type.Sliced;
        RoomIntro.Place(image.rectTransform, new Vector2(x, y), new Vector2(width, height));
        return image;
    }

    private static TextMeshProUGUI Text(string name, Transform parent, string content, Color color, float size,
                                        float x, float y, float width, float height)
    {
        TextMeshProUGUI text = RoomIntro.NewText(name, parent, color, size);
        text.text = content;
        RoomIntro.Place(text.rectTransform, new Vector2(x, y), new Vector2(width, height));
        return text;
    }
}
