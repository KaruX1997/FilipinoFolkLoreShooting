using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The sprites of the magic book (sprite2/magic Book, cut into sprite1/random Sprites/UI/MagicBook).
[System.Serializable]
public class BookSprites
{
    public Sprite openBook;
    public Sprite bagIcon;      // the BAYONG button on the hero panel (HeroHUD)
    public Sprite closedBook;
    [Tooltip("Fire, Water, Earth, Air, then the plain Fire, Water, Earth, Air medallions.")]
    public Sprite[] emblems;
    [Tooltip("The 20 big skill icons: 1-5 fire, 6-10 water, 11-15 earth, 16-20 air.")]
    public Sprite[] powerIcons;
}

// AKLAT (magic book), press B anywhere (the game pauses). Bookmarks on the right:
// BAYANI = your hero's stats, skills, powers and element set; then the library (AKLATAN) of every
// weapon, shield, belt and amulet in the game: their element, skill or power and which stats they
// roll (the numbers are "?" because they are random); BISA = what matching elements do;
// MAPA = every stage: a little map, its monsters, elite, boss, hazards and its WEAK / RESIST elements.
public class MagicBook : MonoBehaviour
{
    private static readonly Color Ink = new Color(0.27f, 0.16f, 0.1f, 1f);
    private static readonly Color Faded = new Color(0.45f, 0.35f, 0.28f, 1f);

    public static bool IsOpen { get; private set; }

    private enum Page { Hero, Weapons, Shields, Belts, Amulets, Sets, Stages }
    private static readonly string[] PageNames = { "BAYANI", "SANDATA", "KALASAG", "SINTURON", "ANTING-ANTING", "BISA", "MAPA" };

    private RoomManager rooms;
    private BookSprites art;
    private GameObject canvasObject;
    private Transform leftPage, rightPage;
    private Page page = Page.Hero;
    private CatalogEntry selected;
    private int selectedStage = -1;  // MAPA: which stage is open (-1 = the one you're in)
    private int libraryPage;          // the library shows 25 items per page
    private const int PerPage = 25;
    private float openedAt;
    private readonly List<Image> tabs = new List<Image>();

    private GameObject buttonCanvas;

    public void Setup(RoomManager roomManager)
    {
        rooms = roomManager;
        art = roomManager != null ? roomManager.bookSprites : null;
        BuildCornerButton();
    }

    // The only extra icon on the game screen: a small book in the top-right corner (click it or press B).
    private void BuildCornerButton()
    {
        if (buttonCanvas != null) return;
        buttonCanvas = RoomIntro.NewScreenCanvas("BookButtonCanvas", 11);
        buttonCanvas.AddComponent<GraphicRaycaster>();

        RectTransform corner = new GameObject("Corner", typeof(RectTransform)).GetComponent<RectTransform>();
        corner.SetParent(buttonCanvas.transform, false);
        corner.anchorMin = corner.anchorMax = corner.pivot = new Vector2(1f, 1f);
        corner.anchoredPosition = new Vector2(-14f, -10f);
        corner.sizeDelta = new Vector2(80f, 110f);

        Image glow = RoomIntro.NewImage("Glow", corner, HeroAura.GlowSprite);
        glow.color = new Color(0.55f, 0.75f, 1f, 0.45f);
        RoomIntro.Place(glow.rectTransform, Vector2.zero, new Vector2(110f, 110f));

        Image book = RoomIntro.NewImage("Book", corner, art?.closedBook);
        book.preserveAspect = true;
        book.raycastTarget = true;
        RoomIntro.Place(book.rectTransform, Vector2.zero, new Vector2(64f, 100f));
        Button button = book.gameObject.AddComponent<Button>();
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(() => { if (!IsOpen && Time.timeScale > 0f && !GearScreen.IsOpen && !ShopScreen.IsOpen) Open(); });

        // No key badge on the icon (the B key still opens the book).
    }

    void Update()
    {
        if (!IsOpen)
        {
            if (Input.GetKeyDown(KeyCode.B) && Time.timeScale > 0f && !GearScreen.IsOpen && !ShopScreen.IsOpen) Open();
            return;
        }
        if (canvasObject == null) return;
        if (Time.unscaledTime - openedAt < 0.1f) return;
        if (Input.GetKeyDown(KeyCode.B) || Input.GetKeyDown(KeyCode.Escape)) Close();
        // Arrow keys / A-D flip the bookmarks.
        if (Input.GetKeyDown(KeyCode.RightArrow)) Show(Step(1));
        if (Input.GetKeyDown(KeyCode.LeftArrow)) Show(Step(-1));
    }

    void OnDestroy()
    {
        if (buttonCanvas != null) Destroy(buttonCanvas);
        if (canvasObject != null) Close();
    }

    private void Open()
    {
        IsOpen = true;
        openedAt = Time.unscaledTime;
        Time.timeScale = 0f;
        Build();
        Show(page);
    }

    private void Close()
    {
        IsOpen = false;
        Time.timeScale = 1f;
        if (canvasObject != null) Destroy(canvasObject);
        canvasObject = null;
        tabs.Clear();
    }

    // ---------------------------------------------------------------- frame

    private void Build()
    {
        canvasObject = RoomIntro.NewScreenCanvas("MagicBookCanvas", 86);
        canvasObject.AddComponent<GraphicRaycaster>();
        Transform root = canvasObject.transform;

        Image shade = RoomIntro.NewImage("Shade", root, null);
        RoomIntro.Stretch(shade.rectTransform);
        shade.color = new Color(0.02f, 0.02f, 0.08f, 0.75f);

        Image book = RoomIntro.NewImage("Book", root, art?.openBook);
        book.preserveAspect = true;
        RoomIntro.Place(book.rectTransform, new Vector2(-30f, -10f), new Vector2(886f, 659f));
        if (art?.openBook == null) book.color = new Color(0.9f, 0.84f, 0.65f, 1f);

        leftPage = Area("Left", root, new Vector2(-240f, -2f), new Vector2(340f, 540f));
        rightPage = Area("Right", root, new Vector2(170f, -2f), new Vector2(340f, 540f));

        // Bookmarks down the right side of the book.
        RoomIntro intro = rooms != null ? rooms.GetComponent<RoomIntro>() : null;
        Sprite ribbon = intro != null ? intro.ribbonSprite : null;
        for (int i = 0; i < PageNames.Length; i++)
        {
            Page target = (Page)i;
            Image tab = RoomIntro.NewImage("Tab" + i, root, ribbon);
            tab.type = Image.Type.Sliced;
            tab.pixelsPerUnitMultiplier = 2.6f;
            tab.raycastTarget = true;
            RoomIntro.Place(tab.rectTransform, new Vector2(500f, TabY(i)), new Vector2(200f, 52f));
            Button button = tab.gameObject.AddComponent<Button>();
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(() => Show(target));
            Label(tab.transform, PageNames[i], Color.white, 18f, Vector2.zero, new Vector2(170f, 30f));
            tabs.Add(tab);
        }

        Image closed = RoomIntro.NewImage("Cover", root, art?.closedBook);
        closed.preserveAspect = true;
        RoomIntro.Place(closed.rectTransform, new Vector2(-540f, 250f), new Vector2(90f, 140f));
        closed.enabled = art?.closedBook != null;
        Label(root, "AKLAT", new Color(1f, 0.9f, 0.6f, 1f), 30f, new Vector2(-540f, 160f), new Vector2(200f, 40f));
        Label(root, "B / Esc = isara     < > = lipat", new Color(1f, 1f, 1f, 0.7f), 18f, new Vector2(-30f, -330f), new Vector2(600f, 28f));
    }

    private void Show(Page target)
    {
        page = target;
        selected = null;
        libraryPage = 0;
        for (int i = 0; i < tabs.Count; i++)
        {
            tabs[i].color = i == (int)page ? Color.white : new Color(0.6f, 0.6f, 0.6f, 1f);
            tabs[i].rectTransform.anchoredPosition = new Vector2(i == (int)page ? 480f : 500f, TabY(i));
        }
        Redraw();
    }

    private static float TabY(int i) => 240f - i * 63f;

    // The next/previous page with the arrow keys.
    private Page Step(int direction) => (Page)(((int)page + direction + PageNames.Length) % PageNames.Length);

    private void Redraw()
    {
        Clear(leftPage);
        Clear(rightPage);
        switch (page)
        {
            case Page.Hero: HeroPage(); break;
            case Page.Sets: SetsPage(); break;
            case Page.Stages: StagesPage(); break;
            default: LibraryPage(); break;
        }
    }

    // ---------------------------------------------------------------- BAYANI

    private void HeroPage()
    {
        PlayerHealth health = GetComponent<PlayerHealth>();
        PlayerEnergy energy = GetComponent<PlayerEnergy>();
        PlayerStats stats = GetComponent<PlayerStats>();
        PlayerGear gear = GetComponent<PlayerGear>();
        PlayerHUD oldHud = FindAnyObjectByType<PlayerHUD>();
        HeroHUD hud = rooms != null ? rooms.GetComponent<HeroHUD>() : null;
        int heroNumber = gear != null ? gear.heroNumber : 1;
        HeroInfo info = hud != null ? hud.Info(heroNumber) : null;
        string energyName = oldHud != null ? oldHud.energyLabel : "Energy";

        // Left page: who you are and your numbers.
        if (info != null && info.portrait != null)
        {
            Image portrait = RoomIntro.NewImage("Portrait", leftPage, info.portrait);
            portrait.preserveAspect = true;
            RoomIntro.Place(portrait.rectTransform, new Vector2(0f, 200f), new Vector2(110f, 110f));
        }
        Label(leftPage, info != null ? info.heroName : "Bayani", Ink, 30f, new Vector2(0f, 125f), new Vector2(320f, 38f));
        Label(leftPage, info != null ? info.role : "", Faded, 17f, new Vector2(0f, 95f), new Vector2(320f, 24f));

        string text = "";
        if (health != null) text += "<b>HP</b>  " + health.currentHealth + " / " + health.maxHealth + "\n";
        if (energy != null) text += "<b>" + energyName + "</b>  " + Mathf.RoundToInt(energy.currentEnergy) + " / " + Mathf.RoundToInt(energy.maxEnergy) + "\n\n";
        if (stats != null)
        {
            text += "<b>STR " + stats.TotalStr + "</b>  <size=80%>+5% normal attack damage each</size>\n";
            text += "<b>INT " + stats.TotalInt + "</b>  <size=80%>+5 " + energyName.ToLower() + ", +5% skill power each</size>\n";
            text += "<b>DEX " + stats.TotalDex + "</b>  <size=80%>+3% attack speed each</size>\n";
            text += "<size=75%><color=#7a5a40>Stat potions in the shop (STATS tab) raise these for good.</color></size>\n\n";
        }
        if (gear != null)
        {
            text += "<b>Mula sa gamit (from gear)</b>\n<size=85%>";
            text += "Damage +" + Mathf.RoundToInt(gear.DamagePct) + "%   Attack speed +" + Mathf.RoundToInt(gear.AttackSpeedPct) + "%\n";
            text += "Crit " + Mathf.RoundToInt(gear.CritPct) + "%   Move speed +" + Mathf.RoundToInt(gear.MoveSpeedPct) + "%\n";
            text += "Armor " + Mathf.RoundToInt(gear.ArmorPct) + "%   Block " + Mathf.RoundToInt(gear.BlockPct) + "%\n";
            text += "Regen " + gear.HpRegen.ToString("0.#") + " HP/s, " + gear.EnergyRegen.ToString("0.#") + " " + energyName.ToLower() + "/s</size>";
        }
        Paragraph(leftPage, text, new Vector2(0f, -110f), new Vector2(320f, 300f), 19f);

        // Right page: skills, powers, set.
        string skills = "<b>MGA KAKAYAHAN (skills)</b>\n\n";
        if (info != null)
        {
            skills += "<b>[Space] " + info.attack.skillName + "</b>\n<size=85%>" + info.attack.description + "</size>\n\n";
            WeaponSkill weaponSkill = GetComponent<WeaponSkill>();
            if (WeaponSkill.TakesQ(gameObject))
                skills += "<b>[Q] " + WeaponSkill.SpecialName(weaponSkill.Special) + "</b>  <size=75%>(from your weapon)</size>\n<size=85%>" + WeaponSkill.SpecialText(weaponSkill.Special) + "</size>\n\n";
            else
                skills += "<b>[Q] " + info.skillQ.skillName + "</b>\n<size=85%>" + info.skillQ.description + "</size>\n\n";
            skills += "<b>[E] " + info.skillE.skillName + "</b>\n<size=85%>" + info.skillE.description + "</size>\n\n";
        }

        if (gear != null)
        {
            skills += "<b>MGA KAPANGYARIHAN (powers)</b>\n";
            bool any = false;
            foreach (GearItem item in gear.equipped.Values)
            {
                if (item == null) continue;
                string line = item.power != GearPower.None ? GearCatalog.PowerName(item.power) + ": " + GearCatalog.PowerText(item.power)
                            : item.slot == GearSlot.Shield && item.element != Element.None ? ElementFX.PowerName(item.slot, item.element) + ": " + ElementFX.PowerText(item.slot, item.element)
                            : item.slot == GearSlot.Weapon && item.special == WeaponSpecial.None && item.element != Element.None ? ElementFX.PowerText(item.slot, item.element)
                            : "";
                if (line == "") continue;
                skills += "<size=85%><color=#" + Hex(item.DisplayColor * 0.65f) + ">• " + line + "</color></size>\n";
                any = true;
            }
            if (!any) skills += "<size=85%><color=#7a5a40>Wear a belt or amulet to get a power.</color></size>\n";

            skills += "\n<b>BISA</b>  <size=85%>" + SetSummary(gear) + "</size>";
        }
        Paragraph(rightPage, skills, Vector2.zero, new Vector2(330f, 530f), 19f);
    }

    private string SetSummary(PlayerGear gear)
    {
        string text = "";
        foreach (KeyValuePair<Element, int> pair in gear.elementCount)
        {
            if (pair.Value < 2) continue;
            text += "\n<color=#" + Hex(GearItem.ElementColor(pair.Key) * 0.7f) + ">" + GearItem.ElementWord(pair.Key) + " x" + pair.Value + "</color>: +15% damage" +
                    (pair.Value >= 3 ? ", " + GearCatalog.SetText(pair.Key) : "");
        }
        return text == "" ? "\n<color=#7a5a40>Wear 2+ items of the same element.</color>" : text;
    }

    // ---------------------------------------------------------------- AKLATAN (library)

    private void LibraryPage()
    {
        GearSlot slot = page == Page.Weapons ? GearSlot.Weapon : page == Page.Shields ? GearSlot.Shield
                      : page == Page.Belts ? GearSlot.Belt : GearSlot.Amulet;
        List<CatalogEntry> list = new List<CatalogEntry>();
        foreach (CatalogEntry entry in GearCatalog.All) if (entry.slot == slot) list.Add(entry);
        PlayerGear gear = GetComponent<PlayerGear>();
        int pages = Mathf.Max(1, (list.Count + PerPage - 1) / PerPage);
        libraryPage = Mathf.Clamp(libraryPage, 0, pages - 1);
        int first = libraryPage * PerPage;
        if (selected == null && list.Count > 0) selected = list[first];

        int found = 0;
        foreach (CatalogEntry entry in list) if (GearCatalog.IsDiscovered(entry.id)) found++;
        Label(leftPage, PageNames[(int)page], Ink, 28f, new Vector2(0f, 240f), new Vector2(320f, 36f));
        Label(leftPage, "Natuklasan (found): " + found + " / " + list.Count, Faded, 16f, new Vector2(0f, 210f), new Vector2(320f, 22f));

        int columns = 5;
        float cell = 58f;
        for (int i = 0; i < PerPage && first + i < list.Count; i++)
        {
            CatalogEntry entry = list[first + i];
            Vector2 position = new Vector2(-2f * (cell + 4f) + (i % columns) * (cell + 4f), 160f - (i / columns) * (cell + 4f));
            Image back = RoomIntro.NewImage("Cell" + i, leftPage, null);
            back.color = entry == selected ? new Color(GearItem.ElementColor(entry.element).r, GearItem.ElementColor(entry.element).g, GearItem.ElementColor(entry.element).b, 0.75f)
                                           : new Color(0.55f, 0.42f, 0.3f, 0.25f);
            back.raycastTarget = true;
            RoomIntro.Place(back.rectTransform, position, new Vector2(cell, cell));
            Button button = back.gameObject.AddComponent<Button>();
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(() => { selected = entry; Redraw(); });

            // Found items (picked up once, any run) are highlighted: golden glow + a star.
            bool known = GearCatalog.IsDiscovered(entry.id);
            if (known)
            {
                Image shine = RoomIntro.NewImage("Found", back.transform, HeroAura.GlowSprite);
                shine.color = new Color(1f, 0.85f, 0.3f, 0.85f);
                RoomIntro.Place(shine.rectTransform, Vector2.zero, new Vector2(cell + 14f, cell + 14f));
            }

            Image icon = RoomIntro.NewImage("Icon", back.transform, entry.Icon(rooms != null ? rooms.gearIcons : null));
            icon.preserveAspect = true;
            RoomIntro.Place(icon.rectTransform, Vector2.zero, new Vector2(cell - 10f, cell - 10f));
            if (!known) icon.color = new Color(1f, 1f, 1f, 0.8f);

            if (known && WeaponSkill.Effects?.sparkle != null && WeaponSkill.Effects.sparkle.Length > 0)
            {
                Image star = RoomIntro.NewImage("Star", back.transform, WeaponSkill.Effects.sparkle[0]);
                star.preserveAspect = true;
                star.color = new Color(1f, 0.9f, 0.35f, 1f);
                RoomIntro.Place(star.rectTransform, new Vector2(-cell * 0.35f, cell * 0.35f), new Vector2(20f, 20f));
            }

            // A small coloured dot = its element.
            Image dot = RoomIntro.NewImage("Element", back.transform, HeroAura.GlowSprite);
            dot.color = GearItem.ElementColor(entry.element);
            RoomIntro.Place(dot.rectTransform, new Vector2(cell * 0.35f, -cell * 0.35f), new Vector2(18f, 18f));
        }

        PageButtons(pages);
        if (selected != null) Details(selected, gear);
    }

    // < 1/3 > under the grid when a list has more than one page.
    private void PageButtons(int pages)
    {
        if (pages <= 1) return;
        Label(leftPage, (libraryPage + 1) + " / " + pages, Ink, 20f, new Vector2(0f, -205f), new Vector2(120f, 30f));
        Arrow("<", -110f, () => { libraryPage = (libraryPage + pages - 1) % pages; selected = null; Redraw(); });
        Arrow(">", 110f, () => { libraryPage = (libraryPage + 1) % pages; selected = null; Redraw(); });
    }

    private void Arrow(string text, float x, UnityEngine.Events.UnityAction onClick)
    {
        Image back = RoomIntro.NewImage("Arrow" + text, leftPage, HeroAura.GlowSprite);
        back.color = new Color(0.45f, 0.3f, 0.2f, 0.8f);
        back.raycastTarget = true;
        RoomIntro.Place(back.rectTransform, new Vector2(x, -205f), new Vector2(46f, 46f));
        Button button = back.gameObject.AddComponent<Button>();
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(onClick);
        Label(back.transform, text, Color.white, 26f, Vector2.zero, new Vector2(40f, 40f));
    }

    private void Details(CatalogEntry entry, PlayerGear gear)
    {

        Sprite icon = entry.Icon(rooms != null ? rooms.gearIcons : null);
        Color color = GearItem.ElementColor(entry.element);

        // Row 1: the item (glowing in its element colour) and its element medallion.
        Image glow = RoomIntro.NewImage("Glow", rightPage, HeroAura.GlowSprite);
        glow.color = new Color(color.r, color.g, color.b, 0.6f);
        RoomIntro.Place(glow.rectTransform, new Vector2(-90f, 205f), new Vector2(150f, 150f));
        Image big = RoomIntro.NewImage("Icon", rightPage, icon);
        big.preserveAspect = true;
        RoomIntro.Place(big.rectTransform, new Vector2(-90f, 205f), new Vector2(100f, 100f));

        Image emblem = RoomIntro.NewImage("Emblem", rightPage, Emblem(entry.element, out Color emblemTint));
        emblem.preserveAspect = true;
        emblem.color = emblemTint;
        RoomIntro.Place(emblem.rectTransform, new Vector2(80f, 215f), new Vector2(110f, 64f));
        Label(rightPage, GearItem.ElementWord(entry.element).ToUpper(), color * 0.7f + Ink * 0.3f, 18f, new Vector2(80f, 172f), new Vector2(160f, 24f));

        // Row 2: name, kind, who can use it, lore.
        string header = "<size=120%><b><color=#" + Hex(color * 0.6f + Ink * 0.4f) + ">" + entry.name + "</color></b></size>\n";
        header += "<size=85%>" + entry.kind + " (" + GearFactory.KindMeaning(entry.kind) + ")  •  " + WhoUses(entry.hero) + "</size>\n";
        header += "<i><size=80%><color=#7a5a40>\"" + entry.lore + "\"</color></size></i>";
        Paragraph(rightPage, header, new Vector2(0f, 105f), new Vector2(330f, 95f), 19f);

        // Row 3: its skill or power, with its icon on the left.
        string skillName = "", skillText = "";
        Sprite skillIcon = null;
        if (entry.special != WeaponSpecial.None)
        {
            skillName = "[Q] " + WeaponSkill.SpecialName(entry.special);
            skillText = WeaponSkill.SpecialText(entry.special);
            WeaponSkill weaponSkill = GetComponent<WeaponSkill>();
            if (weaponSkill != null) skillIcon = weaponSkill.Icon(entry.special);
        }
        else if (entry.power != GearPower.None)
        {
            skillName = GearCatalog.PowerName(entry.power);
            skillText = GearCatalog.PowerText(entry.power);
            if (art?.powerIcons != null && art.powerIcons.Length > 0) skillIcon = art.powerIcons[GearCatalog.PowerIcon(entry.power) % art.powerIcons.Length];
        }
        else if (entry.element != Element.None)
        {
            skillName = ElementFX.PowerName(entry.slot, entry.element);
            skillText = ElementFX.PowerText(entry.slot, entry.element);
        }
        if (skillIcon == null && entry.element != Element.None) skillIcon = Emblem(entry.element, out _);

        Image skillBack = RoomIntro.NewImage("SkillBack", rightPage, null);
        skillBack.color = new Color(color.r, color.g, color.b, 0.18f);
        RoomIntro.Place(skillBack.rectTransform, new Vector2(0f, 10f), new Vector2(334f, 88f));
        if (skillIcon != null)
        {
            Image iconImage = RoomIntro.NewImage("SkillIcon", rightPage, skillIcon);
            iconImage.preserveAspect = true;
            RoomIntro.Place(iconImage.rectTransform, new Vector2(-132f, 10f), new Vector2(56f, 56f));
        }
        TextMeshProUGUI skill = Paragraph(rightPage, "<b>" + skillName + "</b>\n<size=85%>" + skillText + "</size>",
                                          new Vector2(skillIcon != null ? 32f : 0f, 10f), new Vector2(skillIcon != null ? 262f : 320f, 80f), 18f);
        skill.alignment = TextAlignmentOptions.MidlineLeft;

        // Row 4: which numbers it rolls (random, so "?") and whether you found it.
        string text = "<b>Mga numero (random)</b>\n";
        foreach (StatKind stat in entry.stats) text += "<size=90%>+?" + GearCatalog.StatName(stat) + "</size>\n";
        text += "\n<size=80%>" + (GearCatalog.IsDiscovered(entry.id) ? "<color=#a07010><b>Natuklasan na (found)</b></color>"
                                                                      : "<color=#7a5a40>Hindi pa natutuklasan (not found yet)</color>") +
                (gear != null && gear.foundIds.Contains(entry.id) ? "  <color=#7a5a40>• dropped this run</color>" : "") + "</size>";
        Paragraph(rightPage, text, new Vector2(0f, -150f), new Vector2(330f, 210f), 19f);
    }

    private static string WhoUses(int hero) =>
        hero == 1 ? "Bagani only" : hero == 2 ? "Pintados only" : hero == 3 ? "Babaylan only" : "any hero";

    // ---------------------------------------------------------------- BISA (element sets)

    private void SetsPage()
    {
        Label(leftPage, "BISA", Ink, 30f, new Vector2(0f, 240f), new Vector2(320f, 38f));
        Paragraph(leftPage,
            "Every weapon, shield, belt and amulet has an <b>element</b>.\n\n" +
            "Wear items with the <b>same element</b> and they wake each other up:\n\n" +
            "<b>2 items:</b> +15% damage\n" +
            "<b>3 items:</b> 1 in 4 of your hits bursts with that element\n" +
            "<b>4 items</b> (Bagani): 1 in 3 hits\n\n" +
            "<size=85%><color=#7a5a40>Example: Pana ni Anitun Tabu + Sinturon ng Kulog + Agimat ng Bagyo = three Kidlat items: " +
            "every 6th hit thunder (belt), thunder every 6 s (amulet), and lightning bursts on your hits (Bisa).</color></size>\n\n" +
            "<size=85%>Keep different sets in your bag and swap them for each room.</size>",
            new Vector2(0f, -40f), new Vector2(320f, 460f), 19f);

        Element[] elements = { Element.Fire, Element.Ice, Element.Lightning, Element.Poison, Element.Water, Element.Wind,
                               Element.Earth, Element.Light, Element.Dark, Element.Death, Element.Blood, Element.Spirit };
        PlayerGear gear = GetComponent<PlayerGear>();
        for (int i = 0; i < elements.Length; i++)
        {
            Element element = elements[i];
            float y = 245f - i * 43f;
            Image emblem = RoomIntro.NewImage("Emblem" + i, rightPage, Emblem(element, out Color tint));
            emblem.preserveAspect = true;
            emblem.color = tint;
            RoomIntro.Place(emblem.rectTransform, new Vector2(-135f, y), new Vector2(62f, 38f));

            int worn = 0;
            if (gear != null) gear.elementCount.TryGetValue(element, out worn);
            string line = "<b><color=#" + Hex(GearItem.ElementColor(element) * 0.6f + Ink * 0.4f) + ">" + GearItem.ElementWord(element) + "</color></b>" +
                          (worn > 0 ? "  <size=80%>(suot: " + worn + ")</size>" : "") + "\n<size=80%>3+: " + GearCatalog.SetText(element) + "</size>";
            TextMeshProUGUI text = Paragraph(rightPage, line, new Vector2(30f, y), new Vector2(270f, 42f), 15f);
            text.alignment = TextAlignmentOptions.Left;
        }
    }


    // ---------------------------------------------------------------- MAPA (stages)

    private static readonly string[] Themes = { "Gubat (forest)", "Guho (ruins)", "Bulkan (volcano)", "Libingan (undead)", "Yelo (ice)", "Sumpa (curse + castle)" };

    private void StagesPage()
    {
        DungeonConfig[] built = rooms != null ? rooms.dungeons : null;
        int builtCount = built != null ? built.Length : 0;
        int total = Mathf.Max(StageGateScreen.PlannedStages.Length, builtCount);
        int current = rooms != null ? rooms.CurrentDungeonNumber - 1 : 0;
        if (selectedStage < 0 || selectedStage >= total) selectedStage = Mathf.Clamp(current, 0, total - 1);

        Label(leftPage, "MAPA", Ink, 30f, new Vector2(0f, 240f), new Vector2(320f, 38f));
        Label(leftPage, "Mga yugto (stages)", Faded, 16f, new Vector2(0f, 212f), new Vector2(320f, 22f));

        for (int i = 0; i < total; i++)
        {
            int index = i;
            bool isBuilt = i < builtCount;
            float y = 178f - i * 36f;
            Image back = RoomIntro.NewImage("Stage" + i, leftPage, null);
            back.color = i == selectedStage ? new Color(0.85f, 0.65f, 0.3f, 0.6f) : new Color(0.55f, 0.42f, 0.3f, i % 2 == 0 ? 0.22f : 0.12f);
            back.raycastTarget = true;
            RoomIntro.Place(back.rectTransform, new Vector2(0f, y), new Vector2(320f, 32f));
            Button button = back.gameObject.AddComponent<Button>();
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(() => { selectedStage = index; Redraw(); });

            string name = isBuilt ? built[i].dungeonName : StageGateScreen.PlannedStages[i];
            string marker = i == current ? "  <size=75%><color=#a0601a>(nandito ka)</color></size>" : "";
            TextMeshProUGUI text = Label(back.transform, (i + 1) + ". " + name + marker, isBuilt ? Ink : Faded, 18f, new Vector2(8f, 0f), new Vector2(300f, 30f));
            text.alignment = TextAlignmentOptions.MidlineLeft;
            text.richText = true;
            if (!isBuilt) text.fontStyle = FontStyles.Italic;
        }

        StageDetails(selectedStage, selectedStage < builtCount ? built[selectedStage] : null);
    }

    private void StageDetails(int index, DungeonConfig stage)
    {
        int number = index + 1;
        string name = stage != null ? stage.dungeonName : StageGateScreen.PlannedStages[index];
        string theme = Themes[Mathf.Clamp(index / 2, 0, Themes.Length - 1)];

        // The little map: the stage's ground, a river if it has one, a few of its props and its monsters.
        RectTransform map = new GameObject("Map", typeof(RectTransform)).GetComponent<RectTransform>();
        map.SetParent(rightPage, false);
        RoomIntro.Place(map, new Vector2(0f, 175f), new Vector2(320f, 170f));
        map.gameObject.AddComponent<RectMask2D>();
        Image frame = RoomIntro.NewImage("Frame", rightPage, null);
        frame.color = new Color(0.3f, 0.18f, 0.1f, 0.9f);
        RoomIntro.Place(frame.rectTransform, new Vector2(0f, 175f), new Vector2(328f, 178f));
        frame.transform.SetSiblingIndex(map.GetSiblingIndex());

        if (stage == null)
        {
            Image fog = RoomIntro.NewImage("Unknown", map, null);
            RoomIntro.Stretch(fog.rectTransform);
            fog.color = new Color(0.25f, 0.22f, 0.2f, 1f);
            Label(map, "?", new Color(1f, 1f, 1f, 0.5f), 80f, Vector2.zero, new Vector2(120f, 120f));
        }
        else DrawMap(map, stage);

        // Name, theme, then the facts.
        string header = "<size=120%><b>" + number + ". " + name + "</b></size>\n<size=85%><color=#7a5a40>" + theme +
                        (stage == null ? "  •  hindi pa bukas (not built yet)" : "") + "</color></size>";
        Paragraph(rightPage, header, new Vector2(0f, 55f), new Vector2(330f, 56f), 19f).alignment = TextAlignmentOptions.Top;

        string text = "<b>" + ElementChart.Describe(number) + "</b>\n";
        if (stage != null)
        {
            text += "\n<b>Halimaw (monsters):</b> " + MonsterList(stage) + "\n";
            text += "<b>Elite:</b> " + Pretty(stage.elitePrefab != null ? stage.elitePrefab : stage.enemyPrefab) + "  <size=80%>(x3 HP)</size>\n";
            string twist = ElementChart.DescribeTwist(stage.bossPrefab);
            text += "<b>Boss:</b> " + Pretty(stage.bossPrefab) + (stage.isChapterBoss ? "  <size=80%>(chapter boss)</size>" : "") +
                    (twist.Length > 0 ? "\n<size=85%>  " + twist + "</size>" : "") + "\n";
            text += "<b>Panganib (hazards):</b> " + HazardList(stage) + "\n";
            text += "<b>Paligid:</b> <size=85%>" + Surroundings(stage) + "</size>\n";
            text += "<size=80%><color=#7a5a40>" + stage.roomsBeforeBoss + " rooms before the boss.  Hit the WEAK elements, wear a shield/belt/amulet that wards the hazards (half damage).</color></size>";
        }
        else text += "\n<size=85%><color=#7a5a40>Coming in a later update. Its weak and resist elements are already known.</color></size>";
        Paragraph(rightPage, text, new Vector2(0f, -140f), new Vector2(330f, 330f), 17f);
    }

    private void DrawMap(RectTransform map, DungeonConfig stage)
    {
        Image ground = RoomIntro.NewImage("Ground", map, stage.groundSprite);
        RoomIntro.Stretch(ground.rectTransform);
        ground.type = Image.Type.Tiled;
        ground.pixelsPerUnitMultiplier = 2f;
        ground.color = stage.groundSprite != null ? stage.groundTint : new Color(0.35f, 0.55f, 0.3f, 1f);

        // River (top to bottom) with its bridge.
        if (stage.riverChance > 0f && rooms != null && rooms.riverWater != null && rooms.riverWater.Length > 0)
        {
            Image water = RoomIntro.NewImage("River", map, rooms.riverWater[0]);
            water.type = Image.Type.Tiled;
            water.pixelsPerUnitMultiplier = 2f;
            water.color = stage.waterTint;
            RoomIntro.Place(water.rectTransform, new Vector2(40f, 0f), new Vector2(46f, 180f));
            if (stage.bridgeSprite != null)
            {
                Image bridge = RoomIntro.NewImage("Bridge", map, stage.bridgeSprite);
                bridge.preserveAspect = true;
                RoomIntro.Place(bridge.rectTransform, new Vector2(40f, -5f), new Vector2(70f, 30f));
            }
        }

        // A tree line of the stage's own props along the top, a few more along the bottom.
        if (stage.decorationPrefabs != null && stage.decorationPrefabs.Length > 0)
        {
            int count = Mathf.Min(9, stage.decorationPrefabs.Length);
            for (int i = 0; i < count; i++)
            {
                GameObject prefab = stage.decorationPrefabs[(i * 7) % stage.decorationPrefabs.Length];
                Sprite sprite = SpriteOf(prefab);
                if (sprite == null) continue;
                bool top = i < 6;
                float x = top ? -140f + i * 50f : -120f + (i - 6) * 110f;
                float y = top ? 26f : -84f;   // the prop's base (pivot at the bottom)
                Image prop = RoomIntro.NewImage("Prop" + i, map, sprite);
                prop.preserveAspect = true;
                prop.color = stage.decorationTint;
                prop.rectTransform.pivot = new Vector2(0.5f, 0f);
                RoomIntro.Place(prop.rectTransform, new Vector2(x, y), new Vector2(54f, top ? 60f : 34f));
            }
        }

        // The monsters of the stage, standing on the trail: mobs, then the elite, then the boss (biggest).
        List<GameObject> cast = new List<GameObject>();
        if (stage.enemyPrefab != null) cast.Add(stage.enemyPrefab);
        if (stage.extraEnemyPrefabs != null) foreach (GameObject g in stage.extraEnemyPrefabs) if (g != null && !cast.Contains(g)) cast.Add(g);
        float mx = -135f;
        foreach (GameObject mob in cast)
        {
            Monster(map, mob, new Vector2(mx, -30f), 44f);
            mx += 46f;
        }
        if (stage.elitePrefab != null) Monster(map, stage.elitePrefab, new Vector2(mx + 8f, -30f), 58f);
        if (stage.bossPrefab != null) Monster(map, stage.bossPrefab, new Vector2(110f, -30f), 84f);
    }

    private void Monster(RectTransform map, GameObject prefab, Vector2 feet, float size)
    {
        Sprite sprite = SpriteOf(prefab);
        if (sprite == null) return;
        Image shadow = RoomIntro.NewImage("Shadow", map, HeroAura.GlowSprite);
        shadow.color = new Color(0f, 0f, 0f, 0.35f);
        RoomIntro.Place(shadow.rectTransform, feet + new Vector2(0f, 4f), new Vector2(size * 0.7f, size * 0.2f));
        Image look = RoomIntro.NewImage(prefab.name, map, sprite);
        look.preserveAspect = true;
        EnemySpriteAnimator animator = prefab.GetComponentInChildren<EnemySpriteAnimator>(true);
        SpriteRenderer renderer = animator != null ? animator.GetComponent<SpriteRenderer>() : null;
        if (renderer != null) look.color = renderer.color;
        RoomIntro.Place(look.rectTransform, feet + new Vector2(0f, size / 2f), new Vector2(size, size));
    }

    // The picture of a prefab: an enemy's first idle frame, else its first sprite.
    private static Sprite SpriteOf(GameObject prefab)
    {
        if (prefab == null) return null;
        EnemySpriteAnimator animator = prefab.GetComponentInChildren<EnemySpriteAnimator>(true);
        if (animator != null && animator.idleFrames != null && animator.idleFrames.Length > 0 && animator.idleFrames[0] != null) return animator.idleFrames[0];
        foreach (SpriteRenderer r in prefab.GetComponentsInChildren<SpriteRenderer>(true))
            if (r.sprite != null && r.enabled) return r.sprite;
        return null;
    }

    // "Mob_ForestKapre2" -> "Forest Kapre"
    private static string Pretty(GameObject prefab)
    {
        if (prefab == null) return "?";
        string n = prefab.name;
        foreach (string prefix in new[] { "Mob_", "Elite_", "Boss_", "Enemy_", "Deco_" }) if (n.StartsWith(prefix)) n = n.Substring(prefix.Length);
        if (n == "Spawn_Item") return "Red Warrior";
        if (n == "Boss") return "Black Lancer";
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        for (int i = 0; i < n.Length; i++)
        {
            char c = n[i];
            if (char.IsDigit(c) || c == '_') continue;
            if (i > 0 && char.IsUpper(c) && sb.Length > 0 && sb[sb.Length - 1] != ' ') sb.Append(' ');
            sb.Append(c);
        }
        return sb.Length > 0 ? sb.ToString().Trim() : prefab.name;
    }

    private static string MonsterList(DungeonConfig stage)
    {
        List<string> names = new List<string>();
        if (stage.enemyPrefab != null) names.Add(Pretty(stage.enemyPrefab));
        if (stage.extraEnemyPrefabs != null)
            foreach (GameObject g in stage.extraEnemyPrefabs) { string n = Pretty(g); if (g != null && !names.Contains(n)) names.Add(n); }
        return names.Count > 0 ? string.Join(", ", names) : "?";
    }

    private static string HazardList(DungeonConfig stage)
    {
        if (stage.hazards == null || stage.hazards.Length == 0 || stage.hazardsPerRoom <= 0) return "<size=85%>none</size>";
        List<string> names = new List<string>();
        foreach (FieldHazard h in stage.hazards)
        {
            switch (h)
            {
                case FieldHazard.ThornPatch: names.Add("thorns <size=80%>(" + Word(Element.Earth) + ")</size>"); break;
                case FieldHazard.PoisonPond: names.Add("poison ponds <size=80%>(" + Word(Element.Poison) + ")</size>"); break;
                case FieldHazard.SpikeField: names.Add("spikes <size=80%>(" + Word(Element.Earth) + ")</size>"); break;
                case FieldHazard.ArrowTurret: names.Add("dart turrets <size=80%>(" + Word(Element.Wind) + ")</size>"); break;
                default: names.Add(h.ToString()); break;
            }
        }
        return string.Join(", ", names);
    }

    private static string Word(Element e) => "<color=#" + Hex(GearItem.ElementColor(e) * 0.62f) + ">" + GearItem.ElementWord(e) + "</color>";

    private static string Surroundings(DungeonConfig stage)
    {
        List<string> bits = new List<string>();
        switch (stage.ambient)
        {
            case AmbientKind.Fireflies: bits.Add("fireflies"); break;
            case AmbientKind.Leaves: bits.Add("falling leaves"); break;
            case AmbientKind.Spores: bits.Add("spores"); break;
            case AmbientKind.Embers: bits.Add("embers"); break;
            case AmbientKind.Snow: bits.Add("snow"); break;
            case AmbientKind.Ash: bits.Add("ash"); break;
        }
        if (stage.riverChance > 0f) bits.Add("rivers + bridges");
        if (stage.villagers > 0) bits.Add(stage.villagers + " villagers at camp");
        if (stage.lanternRadius > 0f) bits.Add("dark (lantern)");
        else if (stage.lightIntensity < 0.75f) bits.Add("dim light");
        return bits.Count > 0 ? string.Join(", ", bits) : "quiet";
    }

    // ---------------------------------------------------------------- helpers

    // The book has 4 coloured medallions (fire, water, earth, air) + plain ones; the others are tinted.
    private Sprite Emblem(Element element, out Color tint)
    {
        tint = Color.white;
        int index = 0;
        switch (element)
        {
            case Element.Fire: index = 0; break;
            case Element.Water: index = 1; break;
            case Element.Earth: index = 2; break;
            case Element.Wind: index = 3; break;
            case Element.Ice: index = 5; tint = new Color(0.75f, 0.95f, 1f, 1f); break;
            case Element.Lightning: index = 7; tint = new Color(0.85f, 0.75f, 1f, 1f); break;
            case Element.Poison: index = 6; tint = new Color(0.65f, 1f, 0.55f, 1f); break;
            case Element.Light: index = 4; tint = new Color(1f, 0.95f, 0.6f, 1f); break;
            case Element.Dark: index = 7; tint = new Color(0.55f, 0.35f, 0.85f, 1f); break;
            case Element.Death: index = 6; tint = new Color(0.75f, 0.8f, 0.7f, 1f); break;
            case Element.Blood: index = 4; tint = new Color(1f, 0.35f, 0.4f, 1f); break;
            case Element.Spirit: index = 5; tint = new Color(0.55f, 1f, 0.95f, 1f); break;
        }
        return art?.emblems != null && index < art.emblems.Length ? art.emblems[index] : null;
    }

    private static Transform Area(string name, Transform parent, Vector2 position, Vector2 size)
    {
        RectTransform area = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        area.SetParent(parent, false);
        RoomIntro.Place(area, position, size);
        return area;
    }

    private static void Clear(Transform area)
    {
        for (int i = area.childCount - 1; i >= 0; i--) Destroy(area.GetChild(i).gameObject);
    }

    private static TextMeshProUGUI Label(Transform parent, string content, Color color, float size, Vector2 position, Vector2 box)
    {
        TextMeshProUGUI text = RoomIntro.NewText("Text", parent, color, size);
        text.text = content;
        RoomIntro.Place(text.rectTransform, position, box);
        return text;
    }

    private static TextMeshProUGUI Paragraph(Transform parent, string content, Vector2 position, Vector2 box, float size)
    {
        TextMeshProUGUI text = Label(parent, content, Ink, size, position, box);
        text.fontStyle = FontStyles.Normal;
        text.alignment = TextAlignmentOptions.TopLeft;
        text.fontSizeMin = 11f;
        text.richText = true;
        return text;
    }

    private static string Hex(Color color) => ColorUtility.ToHtmlStringRGB(color);
}
