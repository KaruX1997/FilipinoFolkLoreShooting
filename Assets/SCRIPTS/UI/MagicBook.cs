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
    [Tooltip("Fire, Water, Earth, Air, the plain Fire, Water, Earth, Air medallions, then Ice, Lightning, Poison, Light, Dark, Death, Blood, Spirit.")]
    public Sprite[] emblems;
    [Tooltip("The 20 big skill icons: 1-5 fire, 6-10 water, 11-15 earth, 16-20 air.")]
    public Sprite[] powerIcons;
}

// AKLAT (magic book), press B anywhere (the game pauses). Bookmarks on the right:
// BAYANI = your hero's stats, skills, powers and element set; then the library (AKLATAN) of every
// weapon, shield, belt and amulet in the game: their element, skill or power and which stats they
// roll (the numbers are "?" because they are random); BISA = what matching elements do;
// MAPA = every stage: its painting, theme, monsters, elite, boss and its WEAK / RESIST elements.
public class MagicBook : MonoBehaviour
{
    private static readonly Color Ink = new Color(0.27f, 0.16f, 0.1f, 1f);
    private static readonly Color Faded = new Color(0.45f, 0.35f, 0.28f, 1f);

    public static bool IsOpen { get; private set; }

    private enum Page { Hero, Weapons, Shields, Belts, Amulets, Sets, Stages, Monsters, Forge, Anito, Guide }
    private static readonly string[] PageNames = { "BAYANI", "SANDATA", "KALASAG", "SINTURON", "ANTING-ANTING", "BISA", "MAPA", "HALIMAW", "PANDAY", "ANITO", "GABAY" };

    private RoomManager rooms;
    private BookSprites art;
    private GameObject canvasObject;
    private Transform leftPage, rightPage;
    private Page page = Page.Hero;
    private CatalogEntry selected;
    private int selectedStage = -1;  // MAPA: which stage is open (-1 = the one you're in)
    private string selectedAnito;     // ANITO: roster name shown on the right page
    private int selectedMonster = -1; // HALIMAW: stage index * 2 (+1 = boss)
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

    // From the pause menu: open the book (guide = straight to the GABAY controls page).
    public void OpenFromPause(bool guide)
    {
        if (IsOpen) return;
        if (guide) page = Page.Guide;
        Open();
    }

    private void Open()
    {
        GameAudio.Play(Sfx.Door, 0.45f, 1.3f);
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
            RoomIntro.Place(tab.rectTransform, new Vector2(500f, TabY(i)), new Vector2(200f, 50f));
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

    private static float TabY(int i) => 250f - i * 51f;   // 11 bookmarks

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
            case Page.Monsters: MonstersPage(); break;
            case Page.Forge: ForgePage(); break;
            case Page.Anito: AnitoPage(); break;
            case Page.Guide: GuidePage(); break;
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
            Image halo = RoomIntro.NewImage("Halo", leftPage, HeroAura.GlowSprite);
            halo.color = new Color(1f, 0.82f, 0.35f, 0.55f);
            RoomIntro.Place(halo.rectTransform, new Vector2(0f, 200f), new Vector2(170f, 150f));
            Image portrait = RoomIntro.NewImage("Portrait", leftPage, info.portrait);
            portrait.preserveAspect = true;
            RoomIntro.Place(portrait.rectTransform, new Vector2(0f, 200f), new Vector2(110f, 110f));
        }
        Label(leftPage, info != null ? info.heroName : "Bayani", Ink, 30f, new Vector2(0f, 125f), new Vector2(320f, 38f));
        Label(leftPage, info != null ? info.role : "", Faded, 17f, new Vector2(0f, 95f), new Vector2(320f, 24f));

        Color gold = new Color(0.78f, 0.58f, 0.18f, 1f);
        Color heading = new Color(0.45f, 0.25f, 0.12f, 1f);
        Header("BODY", new Vector2(0f, 62f), heading, leftPage);
        string text = "";
        if (health != null) text += "<b><color=#b02a22>HP</color></b>  " + health.currentHealth + " / " + health.maxHealth + "      ";
        if (energy != null) text += "<b><color=#2a6ab0>" + energyName + "</color></b>  " + Mathf.RoundToInt(energy.currentEnergy) + " / " + Mathf.RoundToInt(energy.maxEnergy);
        Paragraph(leftPage, text, new Vector2(0f, 36f), new Vector2(320f, 26f), 17f).alignment = TextAlignmentOptions.Center;

        if (stats != null)
        {
            Header("STATS", new Vector2(0f, 6f), heading, leftPage);
            StatChip("STR", stats.TotalStr, "+5% normal attack damage", new Color(0.7f, 0.2f, 0.15f, 1f), -22f);
            StatChip("INT", stats.TotalInt, "+5 " + energyName.ToLower() + ", +5% skill power", new Color(0.2f, 0.35f, 0.7f, 1f), -50f);
            StatChip("DEX", stats.TotalDex, "+3% attack speed", new Color(0.25f, 0.55f, 0.25f, 1f), -78f);
            TextMeshProUGUI note = Label(leftPage, "Stat potions: shop STATS tab (gold), this run only.", Faded, 11f, new Vector2(0f, -100f), new Vector2(320f, 16f));
            note.fontStyle = FontStyles.Italic;
        }
        if (gear != null)
        {
            Header("FROM GEAR", new Vector2(0f, -124f), heading, leftPage);
            string g = "Damage <b>+" + Mathf.RoundToInt(gear.DamagePct) + "%</b>      Attack speed <b>+" + Mathf.RoundToInt(gear.AttackSpeedPct) + "%</b>\n" +
                       "Crit <b>" + Mathf.RoundToInt(gear.CritPct) + "%</b>      Move speed <b>+" + Mathf.RoundToInt(gear.MoveSpeedPct) + "%</b>\n" +
                       "Armor <b>" + Mathf.RoundToInt(gear.ArmorPct) + "%</b>      Block <b>" + Mathf.RoundToInt(gear.BlockPct) + "%</b>\n" +
                       "Regen <b>" + gear.HpRegen.ToString("0.#") + "</b> HP/s,  <b>" + gear.EnergyRegen.ToString("0.#") + "</b> " + energyName.ToLower() + "/s";
            TextMeshProUGUI t = Paragraph(leftPage, g, new Vector2(0f, -185f), new Vector2(320f, 100f), 15f);
            t.alignment = TextAlignmentOptions.Center;
        }

        // Right page: skills (icon rows), powers, sets.
        Header("SKILLS", new Vector2(0f, 245f), heading);
        if (info != null)
        {
            SkillCard("Space", info.attack.icon, info.attack.skillName, info.attack.description, 195f);
            WeaponSkill weaponSkill = GetComponent<WeaponSkill>();
            if (WeaponSkill.TakesQ(gameObject))
                SkillCard("Q", weaponSkill.Icon(weaponSkill.Special), WeaponSkill.SpecialName(weaponSkill.Special) + "  <size=70%><color=#7a5a40>(from your weapon)</color></size>",
                          WeaponSkill.SpecialText(weaponSkill.Special), 115f);
            else
                SkillCard("Q", info.skillQ.icon, info.skillQ.skillName, info.skillQ.description, 115f);
            bool babaylan = heroNumber == 3;
            SkillCard("E", info.skillE.icon,
                      info.skillE.skillName + (babaylan ? "  <size=70%><color=#2a6f86>(" + AnitoRoster.NameOf(AnitoRoster.Chosen) + ")</color></size>" : ""),
                      info.skillE.description, 35f);
        }

        if (gear != null)
        {
            Header("POWERS", new Vector2(0f, -15f), heading);
            string powers = "";
            foreach (GearItem item in gear.equipped.Values)
            {
                if (item == null) continue;
                string line = item.power != GearPower.None ? "<b>" + GearCatalog.PowerName(item.power) + "</b>: " + GearCatalog.PowerText(item.power)
                            : item.slot == GearSlot.Shield && item.element != Element.None ? "<b>" + ElementFX.PowerName(item.slot, item.element) + "</b>: " + ElementFX.PowerText(item.slot, item.element)
                            : item.slot == GearSlot.Weapon && item.special == WeaponSpecial.None && item.element != Element.None ? ElementFX.PowerText(item.slot, item.element)
                            : "";
                if (line == "") continue;
                powers += "<color=#" + Hex(item.DisplayColor * 0.65f) + ">• " + line + "</color>\n";
            }
            if (powers == "") powers = "<color=#7a5a40><i>Wear a belt or amulet to get a power.</i></color>";
            Paragraph(rightPage, powers, new Vector2(0f, -85f), new Vector2(330f, 120f), 14f).fontSizeMin = 9f;

            Header("BISA", new Vector2(0f, -160f), heading);
            Paragraph(rightPage, SetSummary(gear).TrimStart('\n'), new Vector2(0f, -215f), new Vector2(330f, 90f), 14f).fontSizeMin = 9f;
        }
    }

    // "STR [12]  +5% normal attack damage" with a coloured number chip.
    private void StatChip(string stat, int value, string text, Color colour, float y)
    {
        Image chip = RoomIntro.NewImage("Stat" + stat, leftPage, null);
        chip.color = colour;
        RoomIntro.Place(chip.rectTransform, new Vector2(-120f, y), new Vector2(76f, 22f));
        Label(chip.transform, stat + "  " + value, Color.white, 14f, Vector2.zero, new Vector2(76f, 22f));
        TextMeshProUGUI t = Label(leftPage, text, Ink, 13f, new Vector2(48f, y), new Vector2(230f, 22f));
        t.alignment = TextAlignmentOptions.MidlineLeft;
    }

    // One skill row: key chip, icon in a gold ring, name, description.
    private void SkillCard(string key, Sprite icon, string name, string text, float y)
    {
        Image back = RoomIntro.NewImage("Skill" + key, rightPage, null);
        back.color = new Color(0.55f, 0.42f, 0.3f, 0.15f);
        RoomIntro.Place(back.rectTransform, new Vector2(0f, y), new Vector2(330f, 74f));
        Image ring = RoomIntro.NewImage("Ring", back.transform, MonsterSkillFX.Disc());
        ring.color = new Color(0.78f, 0.58f, 0.18f, 1f);
        RoomIntro.Place(ring.rectTransform, new Vector2(-132f, 4f), new Vector2(54f, 54f));
        Image inner = RoomIntro.NewImage("Inner", ring.transform, MonsterSkillFX.Disc());
        inner.color = new Color(0.2f, 0.13f, 0.09f, 1f);
        RoomIntro.Place(inner.rectTransform, Vector2.zero, new Vector2(48f, 48f));
        if (icon != null)
        {
            Image pic = RoomIntro.NewImage("Icon", ring.transform, icon);
            pic.preserveAspect = true;
            RoomIntro.Place(pic.rectTransform, Vector2.zero, new Vector2(40f, 40f));
        }
        Image chip = RoomIntro.NewImage("Key", back.transform, null);
        chip.color = new Color(0.6f, 0.12f, 0.1f, 1f);
        RoomIntro.Place(chip.rectTransform, new Vector2(-132f, -28f), new Vector2(46f, 15f));
        Label(chip.transform, key.ToUpperInvariant(), Color.white, 10f, Vector2.zero, new Vector2(46f, 15f));
        TextMeshProUGUI title = Label(back.transform, name, Ink, 16f, new Vector2(30f, 24f), new Vector2(256f, 22f));
        title.alignment = TextAlignmentOptions.MidlineLeft;
        title.fontStyle = FontStyles.Bold;
        title.fontSizeMin = 10f;
        TextMeshProUGUI body = Paragraph(back.transform, text, new Vector2(30f, -10f), new Vector2(256f, 46f), 12f);
        body.alignment = TextAlignmentOptions.TopLeft;
        body.fontSizeMin = 8f;
    }

    private string SetSummary(PlayerGear gear)
    {
        string text = "";
        foreach (KeyValuePair<Element, int> pair in gear.elementCount)
        {
            if (pair.Value < 2) continue;
            text += "\n<color=#" + Hex(GearItem.ElementColor(pair.Key) * 0.7f) + ">" + GearItem.ElementWord(pair.Key) + " x" + pair.Value + "</color>: +15% damage, " + GearCatalog.SetStatText(pair.Key) +
                    (pair.Value >= 3 ? ", " + GearCatalog.SetText(pair.Key) : "");
        }
        return text == "" ? "\n<color=#7a5a40><i>Wear 2+ items of the same element.</i></color>" : text;
    }

    // ---------------------------------------------------------------- AKLATAN (library)

    private void LibraryPage()
    {
        GearSlot slot = page == Page.Weapons ? GearSlot.Weapon : page == Page.Shields ? GearSlot.Shield
                      : page == Page.Belts ? GearSlot.Belt : GearSlot.Amulet;
        // Your hero's items first (usable), then the other heroes' items (locked, shown dark).
        PlayerGear gear = GetComponent<PlayerGear>();
        int myHero = gear != null ? gear.heroNumber : 1;
        List<CatalogEntry> list = new List<CatalogEntry>();
        foreach (CatalogEntry entry in GearCatalog.All) if (entry.slot == slot && Usable(entry, myHero)) list.Add(entry);
        int mine = list.Count;
        foreach (CatalogEntry entry in GearCatalog.All) if (entry.slot == slot && !Usable(entry, myHero)) list.Add(entry);
        int pages = Mathf.Max(1, (list.Count + PerPage - 1) / PerPage);
        libraryPage = Mathf.Clamp(libraryPage, 0, pages - 1);
        int first = libraryPage * PerPage;
        if (selected == null && list.Count > 0) selected = list[first];
        if (selected != null && !Usable(selected, myHero)) selected = null;
        if (selected == null) for (int i = first; i < list.Count && i < first + PerPage; i++) if (Usable(list[i], myHero)) { selected = list[i]; break; }

        int found = 0;
        foreach (CatalogEntry entry in list) if (Usable(entry, myHero) && GearCatalog.IsDiscovered(entry.id)) found++;
        Color theme = SlotTheme(slot);
        Banner(leftPage, PageNames[(int)page], theme, 240f);

        // Found bar: gold fill over a dark groove.
        UIKit.GradientBox(leftPage, new Vector2(0f, 205f), new Vector2(260f, 20f), new Color(0.3f, 0.22f, 0.16f, 0.55f), new Color(0.45f, 0.34f, 0.24f, 0.35f), false, 9f);
        float fill = mine > 0 ? found / (float)mine : 0f;
        if (fill > 0f)
        {
            Image bar = UIKit.GradientBox(leftPage, new Vector2(-130f + 130f * fill, 205f), new Vector2(Mathf.Max(18f, 260f * fill), 20f),
                                          new Color(1f, 0.85f, 0.35f, 1f), theme, true, 9f);
            bar.name = "FoundFill";
        }
        Label(leftPage, "FOUND  " + found + " / " + mine, Color.white, 12f, new Vector2(0f, 205f), new Vector2(250f, 18f));

        int columns = 5;
        float cell = 58f;
        for (int i = 0; i < PerPage && first + i < list.Count; i++)
        {
            CatalogEntry entry = list[first + i];
            Vector2 position = new Vector2(-2f * (cell + 4f) + (i % columns) * (cell + 4f), 160f - (i / columns) * (cell + 4f));
            // Yours + obtained = bright with a star; yours, not obtained yet = faded but visible;
            // another hero's = locked (dark shape, hero name, can't be opened).
            bool usable = Usable(entry, myHero);
            bool known = usable && GearCatalog.IsDiscovered(entry.id);
            bool picked = entry == selected;
            Color element = GearItem.ElementColor(entry.element);
            if (!usable) element = new Color(0.24f, 0.21f, 0.22f, 1f);
            else if (!known) element = Color.Lerp(element, new Color(0.62f, 0.58f, 0.55f, 1f), 0.6f);

            // Behind the picked one: a big glow in its colour.
            if (picked) UIKit.Glow(leftPage, position, new Vector2(cell + 30f, cell + 30f), UIKit.Alpha(GearItem.ElementColor(entry.element), 0.75f));

            // The cell: a gradient from a light tint of its element (top) to a deep shade (bottom).
            float cellAlpha = usable ? (known ? 1f : 0.55f) : 0.85f;
            Image back = RoomIntro.NewImage("Cell" + i, leftPage, UIKit.Gradient(UIKit.Alpha(Color.Lerp(element, Color.white, usable ? 0.45f : 0.12f), 0.95f * cellAlpha),
                                                                                    UIKit.Alpha(element * 0.42f, cellAlpha), false, 8f));
            back.raycastTarget = usable;
            RoomIntro.Place(back.rectTransform, position, new Vector2(cell, cell));
            Button button = back.gameObject.AddComponent<Button>();
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.targetGraphic = back;
            ColorBlock colors = ColorBlock.defaultColorBlock;
            colors.highlightedColor = new Color(1.2f, 1.2f, 1.15f, 1f);
            colors.colorMultiplier = 1.25f;
            button.colors = colors;
            button.interactable = usable;
            if (usable) button.onClick.AddListener(() => { selected = entry; Redraw(); });

            // Inner shine across the top half.
            UIKit.GradientBox(back.transform, new Vector2(0f, cell * 0.22f), new Vector2(cell - 8f, cell * 0.42f), new Color(1f, 1f, 1f, 0.35f), new Color(1f, 1f, 1f, 0f), false, 6f);

            Image icon = RoomIntro.NewImage("Icon", back.transform, entry.Icon(rooms != null ? rooms.gearIcons : null));
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            RoomIntro.Place(icon.rectTransform, Vector2.zero, new Vector2(cell - 12f, cell - 12f));
            if (!usable) icon.color = new Color(0.05f, 0.04f, 0.06f, 0.8f);
            else if (!known) icon.color = new Color(1f, 1f, 1f, 0.42f);

            if (!usable)
            {
                // Whose it is, on a small dark plate.
                Image plate = UIKit.GradientBox(back.transform, new Vector2(0f, -cell * 0.36f), new Vector2(cell - 4f, 15f),
                                                new Color(0.35f, 0.1f, 0.12f, 0.95f), new Color(0.15f, 0.03f, 0.05f, 0.95f), false, 5f);
                plate.raycastTarget = false;
                Label(plate.transform, HeroUnlocks.Name(entry.hero).ToUpper(), new Color(1f, 0.85f, 0.7f, 1f), 9f, Vector2.zero, new Vector2(cell - 6f, 14f)).fontSizeMin = 6f;
                Label(back.transform, "LOCK", new Color(0.75f, 0.7f, 0.78f, 0.9f), 11f, new Vector2(0f, 4f), new Vector2(cell - 8f, 16f)).fontSizeMin = 8f;
            }

            if (picked) UIKit.Sliced("Rim", back.transform, UIKit.Rim, Vector2.zero, new Vector2(cell + 6f, cell + 6f), UIKit.Gold).raycastTarget = false;

            // Found items (picked up once, any run): a gold star in the corner.
            if (known && WeaponSkill.Effects?.sparkle != null && WeaponSkill.Effects.sparkle.Length > 0)
            {
                Image star = RoomIntro.NewImage("Star", back.transform, WeaponSkill.Effects.sparkle[0]);
                star.preserveAspect = true;
                star.raycastTarget = false;
                star.color = new Color(1f, 0.9f, 0.35f, 1f);
                RoomIntro.Place(star.rectTransform, new Vector2(-cell * 0.34f, cell * 0.34f), new Vector2(20f, 20f));
            }
        }

        PageButtons(pages);
        if (selected != null) Details(selected, gear);
    }

    // Can this hero wear it? (hero 0 = anyone)
    private static bool Usable(CatalogEntry entry, int hero) => entry.hero == 0 || entry.hero == hero;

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
        Image back = RoomIntro.NewImage("Arrow" + text, leftPage, UIKit.Gradient(new Color(0.75f, 0.55f, 0.32f, 1f), new Color(0.32f, 0.2f, 0.12f, 1f), false, 20f));
        back.raycastTarget = true;
        RoomIntro.Place(back.rectTransform, new Vector2(x, -205f), new Vector2(42f, 42f));
        Button button = back.gameObject.AddComponent<Button>();
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(onClick);
        Label(back.transform, text, Color.white, 26f, Vector2.zero, new Vector2(40f, 40f));
    }

    private void Details(CatalogEntry entry, PlayerGear gear)
    {
        Sprite icon = entry.Icon(rooms != null ? rooms.gearIcons : null);
        Color color = GearItem.ElementColor(entry.element);
        Color deep = color * 0.45f; deep.a = 1f;
        Color inkish = Color.Lerp(color, Ink, 0.55f);

        // Hero card: a gradient from the element colour down into the page, the item glowing on it.
        UIKit.GradientBox(rightPage, new Vector2(0f, 192f), new Vector2(336f, 132f), UIKit.Alpha(color, 0.7f), UIKit.Alpha(Color.Lerp(color, Color.white, 0.6f), 0.08f), false, 10f);
        UIKit.GradientBox(rightPage, new Vector2(0f, 250f), new Vector2(336f, 16f), new Color(1f, 1f, 1f, 0.35f), new Color(1f, 1f, 1f, 0f), false, 8f);
        UIKit.Glow(rightPage, new Vector2(-95f, 190f), new Vector2(170f, 150f), UIKit.Alpha(Color.Lerp(color, Color.white, 0.3f), 0.85f));
        Image big = RoomIntro.NewImage("Icon", rightPage, icon);
        big.preserveAspect = true;
        RoomIntro.Place(big.rectTransform, new Vector2(-95f, 190f), new Vector2(104f, 104f));

        Image emblem = RoomIntro.NewImage("Emblem", rightPage, Emblem(entry.element, out Color emblemTint));
        emblem.preserveAspect = true;
        emblem.color = emblemTint;
        RoomIntro.Place(emblem.rectTransform, new Vector2(85f, 212f), new Vector2(100f, 58f));
        Image chip = UIKit.GradientBox(rightPage, new Vector2(85f, 168f), new Vector2(124f, 22f), Color.Lerp(color, Color.white, 0.15f), deep, true, 10f);
        Label(chip.transform, GearItem.ElementWord(entry.element).ToUpper(), Color.white, 13f, new Vector2(0f, 1f), new Vector2(118f, 20f));

        // Name on a banner that melts into the page, then kind / who and the lore.
        UIKit.GradientBox(rightPage, new Vector2(0f, 110f), new Vector2(336f, 30f), UIKit.Alpha(color, 0.55f), UIKit.Alpha(color, 0f), true, 6f);
        TextMeshProUGUI name = Label(rightPage, entry.name, inkish, 19f, new Vector2(0f, 110f), new Vector2(320f, 28f));
        name.alignment = TextAlignmentOptions.MidlineLeft;
        name.fontSizeMin = 11f;
        Label(rightPage, entry.kind + " (" + GearFactory.KindMeaning(entry.kind) + ")  •  " + WhoUses(entry.hero), Faded, 12f,
              new Vector2(0f, 88f), new Vector2(330f, 18f)).fontStyle = FontStyles.Normal;
        TextMeshProUGUI lore = Paragraph(rightPage, "<i>\"" + entry.lore + "\"</i>", new Vector2(0f, 63f), new Vector2(326f, 32f), 12f);
        lore.color = new Color(0.48f, 0.35f, 0.25f, 1f);
        lore.alignment = TextAlignmentOptions.Center;
        lore.fontSizeMin = 8f;

        // Its skill or power, on a gradient plate with its icon in a ring.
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

        UIKit.GradientBox(rightPage, new Vector2(0f, 2f), new Vector2(336f, 84f), UIKit.Alpha(deep, 0.85f), UIKit.Alpha(color, 0.35f), true, 10f);
        UIKit.GradientBox(rightPage, new Vector2(0f, 34f), new Vector2(330f, 16f), new Color(1f, 1f, 1f, 0.22f), new Color(1f, 1f, 1f, 0f), false, 8f);
        if (skillIcon != null)
        {
            Image ring = RoomIntro.NewImage("Ring", rightPage, MonsterSkillFX.Disc());
            ring.color = UIKit.Gold;
            RoomIntro.Place(ring.rectTransform, new Vector2(-132f, 2f), new Vector2(60f, 60f));
            Image inner = RoomIntro.NewImage("Inner", rightPage, MonsterSkillFX.Disc());
            inner.color = new Color(0.12f, 0.08f, 0.06f, 1f);
            RoomIntro.Place(inner.rectTransform, new Vector2(-132f, 2f), new Vector2(54f, 54f));
            Image iconImage = RoomIntro.NewImage("SkillIcon", rightPage, skillIcon);
            iconImage.preserveAspect = true;
            RoomIntro.Place(iconImage.rectTransform, new Vector2(-132f, 2f), new Vector2(44f, 44f));
        }
        TextMeshProUGUI skill = Paragraph(rightPage, "<b><color=#FFE08A>" + skillName + "</color></b>\n<size=85%>" + skillText + "</size>",
                                          new Vector2(skillIcon != null ? 32f : 0f, 2f), new Vector2(skillIcon != null ? 258f : 316f, 76f), 15f);
        skill.color = Color.white;
        skill.alignment = TextAlignmentOptions.MidlineLeft;
        skill.fontSizeMin = 8f;

        // Its exact numbers, each with a gradient bar (longest = the best of that stat in the whole catalog).
        GearItem preview = GearFactory.Preview(entry);
        int slotLevel = gear != null ? GearForge.Level(gear.heroNumber, entry.slot) : 0;
        float boost = GearForge.Multiplier(gear != null ? gear.heroNumber : 1, entry.slot);
        Header("STATS", new Vector2(0f, -60f), Color.Lerp(color, Ink, 0.45f));
        int k = 0;
        foreach (StatKind stat in entry.stats)
        {
            float y = -86f - k * 26f;
            float value = Number(GearCatalog.StatValue(preview, stat));
            float best = BestOf(stat);
            Label(rightPage, StatShort(stat), Ink, 11f, new Vector2(-112f, y), new Vector2(112f, 18f))
                .alignment = TextAlignmentOptions.MidlineLeft;
            UIKit.GradientBox(rightPage, new Vector2(30f, y), new Vector2(150f, 12f), new Color(0.35f, 0.25f, 0.18f, 0.25f), new Color(0.35f, 0.25f, 0.18f, 0.12f), true, 6f);
            float part = best > 0f ? Mathf.Clamp01(value / best) : 0f;
            if (part > 0f)
                UIKit.GradientBox(rightPage, new Vector2(-45f + 75f * part, y), new Vector2(Mathf.Max(12f, 150f * part), 12f), Color.Lerp(color, Color.white, 0.45f), deep, true, 6f);
            string unit = GearCatalog.StatName(stat).StartsWith("%") ? "%" : stat == StatKind.EnergyRegen || stat == StatKind.HpRegen ? "/s" : "";
            TextMeshProUGUI num = Label(rightPage, "+" + GearCatalog.StatValue(preview, stat) + unit +
                                        (slotLevel > 0 ? "  <color=#2E8B2E>" + GearCatalog.StatValue(preview, stat, boost) + unit + "</color>" : ""),
                                        inkish, 13f, new Vector2(140f, y), new Vector2(64f, 18f));
            num.alignment = TextAlignmentOptions.MidlineRight;
            k++;
        }
        float bottom = -86f - k * 26f;
        if (slotLevel > 0)
            Label(rightPage, "green = with your slot +" + slotLevel, new Color(0.18f, 0.5f, 0.18f, 1f), 11f, new Vector2(0f, bottom), new Vector2(320f, 16f)).fontStyle = FontStyles.Italic;

        // Found / not found ribbon at the bottom.
        bool known = GearCatalog.IsDiscovered(entry.id);
        Image ribbon = UIKit.GradientBox(rightPage, new Vector2(0f, -238f), new Vector2(300f, 24f),
                                         known ? new Color(1f, 0.85f, 0.35f, 0.95f) : new Color(0.55f, 0.5f, 0.46f, 0.6f),
                                         known ? new Color(0.75f, 0.45f, 0.1f, 0.95f) : new Color(0.4f, 0.36f, 0.33f, 0.6f), true, 12f);
        Label(ribbon.transform, (known ? "FOUND" : "NOT FOUND YET") + (gear != null && gear.foundIds.Contains(entry.id) ? "  ·  dropped this run" : ""),
              Color.white, 12f, new Vector2(0f, 1f), new Vector2(290f, 22f));
    }

    private static string StatShort(StatKind stat)
    {
        switch (stat)
        {
            case StatKind.Damage: return "DAMAGE";
            case StatKind.AttackSpeed: return "ATTACK SPEED";
            case StatKind.Armor: return "ARMOR";
            case StatKind.Block: return "BLOCK";
            case StatKind.Crit: return "CRIT";
            case StatKind.EnergyRegen: return "ENERGY REGEN";
            case StatKind.HpRegen: return "HP REGEN";
            case StatKind.MoveSpeed: return "MOVE SPEED";
            default: return stat.ToString().ToUpperInvariant();
        }
    }

    private static float Number(string text) => float.TryParse(text, out float v) ? v : 0f;

    private static readonly Dictionary<StatKind, float> bestStat = new Dictionary<StatKind, float>();

    // The highest value of a stat over every item in the catalog (for the bar lengths).
    private static float BestOf(StatKind stat)
    {
        if (bestStat.TryGetValue(stat, out float best)) return best;
        best = 0f;
        foreach (CatalogEntry e in GearCatalog.All)
            if (System.Array.IndexOf(e.stats, stat) >= 0) best = Mathf.Max(best, Number(GearCatalog.StatValue(GearFactory.Preview(e), stat)));
        bestStat[stat] = best;
        return best;
    }

    // The page colour of each gear library.
    private static Color SlotTheme(GearSlot slot)
    {
        switch (slot)
        {
            case GearSlot.Weapon: return new Color(0.78f, 0.22f, 0.16f, 1f);
            case GearSlot.Shield: return new Color(0.28f, 0.46f, 0.74f, 1f);
            case GearSlot.Belt: return new Color(0.8f, 0.52f, 0.16f, 1f);
            default: return new Color(0.56f, 0.3f, 0.78f, 1f);
        }
    }

    // A page title on a banner that glows in the middle and fades out to both sides.
    private void Banner(Transform page, string title, Color colour, float y)
    {
        UIKit.GradientBox(page, new Vector2(-83f, y), new Vector2(166f, 40f), UIKit.Alpha(colour, 0f), UIKit.Alpha(colour, 0.95f), true, 0f);
        UIKit.GradientBox(page, new Vector2(83f, y), new Vector2(166f, 40f), UIKit.Alpha(colour, 0.95f), UIKit.Alpha(colour, 0f), true, 0f);
        UIKit.GradientBox(page, new Vector2(0f, y + 8f), new Vector2(300f, 14f), new Color(1f, 1f, 1f, 0.25f), new Color(1f, 1f, 1f, 0f), false, 0f);
        Label(page, title, Color.white, 26f, new Vector2(0f, y), new Vector2(320f, 36f)).characterSpacing = 4f;
    }

    private static string WhoUses(int hero) =>
        hero == 1 ? "Bagani only" : hero == 2 ? "Pintados only" : hero == 3 ? "Babaylan only" : "any hero";

    // ---------------------------------------------------------------- PANDAY (the forge rules, every fixed number)

    private void ForgePage()
    {
        PlayerGear gear = GetComponent<PlayerGear>();
        int hero = gear != null ? gear.heroNumber : 1;

        Label(leftPage, "PANDAY", Ink, 30f, new Vector2(0f, 240f), new Vector2(320f, 38f));
        Label(leftPage, "the forge: every number, fixed", Faded, 16f, new Vector2(0f, 210f), new Vector2(320f, 22f));
        string left =
            "<color=#8a5a14><b>ITEMS</b></color>\n<size=85%>Every item is unique and its numbers are fixed. All weapons do <b>+16% damage</b>; " +
            "they differ by element, skill and side stats.</size>\n\n" +
            "<color=#8a5a14><b>ENHANCE</b></color>  <size=80%>(Shrine, crystals)</size>\n<size=85%>Levels belong to the SLOT, not the item: swap freely. " +
            "Each level = <b>+" + Mathf.RoundToInt(GearForge.PerLevel * 100f) + "%</b> to the worn item's numbers, max +" + GearForge.MaxLevel + ".\n" +
            "Weapon slot +5: Q skill +15% damage.  +10: +30% and costs 10% less.\n";
        string prices = "Price: ";
        for (int l = 0; l < GearForge.MaxLevel; l++) prices += GearForge.LevelPrice(l) + (l < GearForge.MaxLevel - 1 ? " / " : "");
        left += prices + "</size>\n";
        if (gear != null)
        {
            left += "<size=85%>Yours: ";
            foreach (GearSlot slot in gear.Slots) left += GearFactory.SlotName(slot) + " +" + GearForge.Level(hero, slot) + "  ";
            left += "</size>\n";
        }
        left += "\n<color=#8a5a14><b>DROPS</b></color>\n<size=85%>" +
                "Gear only comes from Elites, Bosses and chests.\n" +
                "Elite: a weapon (50% a PRO element for the stage, the 3rd Elite surely) + 1 gem + 3 crystals\n" +
                "Boss: a weapon + shield / belt / amulet + 2 gems + 6 crystals\n" +
                "Chests (1-2 in every fight room, far corners): weapon + amulet OR belt + amulet, + gold\n" +
                "Treasure room: any item + 1 gem + 2 crystals + LOTS of gold\n" +
                "Monsters: gold + energy, 15% a crystal. Belts / amulets refill energy too.\n" +
                "Gold buys potions + STR / INT / DEX potions.</size>\n\n" +
                "<color=#8a5a14><b>THE RUN</b></color>\n<size=85%>Crystals, levels and gems last the whole run. Died? RETRY BOSS (B) or BACK TO CAMP (R): you keep your gold, gear and potions, and gear you already got on that stage drops as gold, so retries farm gold for potions. " +
                "A new run starts from zero.</size>";
        Paragraph(leftPage, left, new Vector2(0f, -45f), new Vector2(330f, 440f), 17f).fontSizeMin = 8f;

        Label(rightPage, "HIYAS (gems)", Ink, 26f, new Vector2(0f, 240f), new Vector2(320f, 34f));
        string right = "<size=85%>Sockets: weapon 2, others 1. Any gem in any slot, taking it out is free. " +
                       "Same element as the item = <b>x" + GearForge.Resonance.ToString("0.#") + "</b>.\n" +
                       "3 of a tier merge into 1 of the next: ";
        for (int t = 1; t <= GearForge.MaxTier; t++)
            right += GearForge.TierNames[t] + " x" + GearForge.TierPower[t].ToString("0.#") + (t < GearForge.MaxTier ? " > " : "");
        right += ". New Butil: " + GearForge.MakePrice + " crystals.</size>";
        Paragraph(rightPage, right, new Vector2(0f, 172f), new Vector2(330f, 96f), 15f).fontSizeMin = 8f;
        Header("ONE BUTIL (x1) GIVES", new Vector2(0f, 114f), new Color(0.45f, 0.25f, 0.12f, 1f));
        Element[] gems = GearForge.GemElements;
        float rowH = Mathf.Min(26f, 300f / Mathf.Max(1, gems.Length));
        for (int k = 0; k < gems.Length; k++)
        {
            float y = 90f - k * rowH;
            if (k % 2 == 0)
            {
                Image band = RoomIntro.NewImage("Band", rightPage, null);
                band.color = new Color(0.55f, 0.42f, 0.3f, 0.12f);
                RoomIntro.Place(band.rectTransform, new Vector2(0f, y), new Vector2(330f, rowH));
            }
            Sprite emblem = Emblem(gems[k], out _);
            if (emblem != null)
            {
                Image icon = RoomIntro.NewImage("Gem", rightPage, emblem);
                icon.preserveAspect = true;
                RoomIntro.Place(icon.rectTransform, new Vector2(-150f, y), new Vector2(rowH - 2f, rowH - 2f));
            }
            TextMeshProUGUI line = Label(rightPage, "<b><color=#" + Hex(Color.Lerp(GearItem.ElementColor(gems[k]), Ink, 0.45f)) + ">" + GearItem.ElementWord(gems[k]) +
                                         "</color></b>  " + GearForge.Describe(gems[k], 1), Ink, 12f, new Vector2(18f, y), new Vector2(300f, rowH));
            line.alignment = TextAlignmentOptions.MidlineLeft;
            line.enableAutoSizing = true;
            line.fontSizeMin = 8f;
            line.fontSizeMax = 12f;
        }
        TextMeshProUGUI caps = Label(rightPage, "Caps: extra element hits 60%, skill cost -40%, reap 15%.", Faded, 11f,
                                     new Vector2(0f, 90f - gems.Length * rowH - 4f), new Vector2(330f, 16f));
        caps.fontStyle = FontStyles.Italic;
    }

    // ---------------------------------------------------------------- BISA (element sets)

    private void SetsPage()
    {
        Banner(leftPage, "BISA", new Color(0.82f, 0.6f, 0.15f, 1f), 240f);
        Paragraph(leftPage, "Every item has an <b>element</b>. Wear items of the <b>same element</b> and they wake each other up.",
                  new Vector2(0f, 186f), new Vector2(320f, 50f), 15f).alignment = TextAlignmentOptions.Center;

        // The three set tiers as gradient cards, each warmer than the last.
        string[] counts = { "2", "3", "4" };
        string[] texts = { "+15% damage + a stat (STR, DEX, INT or armor - list on the right)", "1 in 4 of your hits bursts with that element", "1 in 3 hits burst  (Bagani only: 4 slots)" };
        Color[] tops = { new Color(0.95f, 0.85f, 0.55f, 0.95f), new Color(1f, 0.72f, 0.35f, 0.95f), new Color(1f, 0.5f, 0.3f, 0.95f) };
        Color[] bottoms = { new Color(0.65f, 0.5f, 0.25f, 0.95f), new Color(0.75f, 0.38f, 0.12f, 0.95f), new Color(0.6f, 0.15f, 0.12f, 0.95f) };
        for (int k = 0; k < 3; k++)
        {
            float y = 120f - k * 64f;
            UIKit.GradientBox(leftPage, new Vector2(0f, y), new Vector2(320f, 56f), tops[k], bottoms[k], false, 10f);
            UIKit.GradientBox(leftPage, new Vector2(0f, y + 16f), new Vector2(312f, 18f), new Color(1f, 1f, 1f, 0.3f), new Color(1f, 1f, 1f, 0f), false, 8f);
            Image badge = RoomIntro.NewImage("Count", leftPage, MonsterSkillFX.Disc());
            badge.color = new Color(0.25f, 0.12f, 0.06f, 0.9f);
            RoomIntro.Place(badge.rectTransform, new Vector2(-128f, y), new Vector2(42f, 42f));
            Label(badge.transform, counts[k], UIKit.Gold, 22f, new Vector2(0f, 1f), new Vector2(40f, 40f));
            Label(leftPage, "ITEMS", Color.white, 10f, new Vector2(-128f, y - 24f), new Vector2(50f, 12f));
            TextMeshProUGUI t = Label(leftPage, texts[k], Color.white, 15f, new Vector2(30f, y), new Vector2(240f, 48f));
            t.alignment = TextAlignmentOptions.MidlineLeft;
            t.enableWordWrapping = true;
            t.fontSizeMin = 9f;
        }

        UIKit.GradientBox(leftPage, new Vector2(0f, -110f), new Vector2(320f, 96f), new Color(0.55f, 0.42f, 0.3f, 0.22f), new Color(0.55f, 0.42f, 0.3f, 0.05f), false, 10f);
        TextMeshProUGUI example = Paragraph(leftPage,
            "<b>Example</b>: Pana ni Anitun Tabu + Sinturon ng Kulog + Agimat ng Bagyo = three Kidlat items: " +
            "thunder every 6th hit (belt), thunder every 6 s (amulet) and lightning bursts on your hits (Bisa).",
            new Vector2(0f, -110f), new Vector2(306f, 88f), 13f);
        example.color = new Color(0.42f, 0.3f, 0.2f, 1f);
        example.fontSizeMin = 8f;
        Paragraph(leftPage, "<i>Keep different sets in storage and swap them at the Camp or the Shrine before a hard stage.</i>",
                  new Vector2(0f, -195f), new Vector2(310f, 40f), 13f).alignment = TextAlignmentOptions.Center;

        // Right page: one gradient strip per element.
        Element[] elements = { Element.Fire, Element.Ice, Element.Lightning, Element.Poison, Element.Water, Element.Wind,
                               Element.Earth, Element.Light, Element.Dark, Element.Death, Element.Blood, Element.Spirit };
        PlayerGear gear = GetComponent<PlayerGear>();
        for (int i = 0; i < elements.Length; i++)
        {
            Element element = elements[i];
            Color c = GearItem.ElementColor(element);
            Color deep = c * 0.42f; deep.a = 1f;
            float y = 245f - i * 43f;
            int worn = 0;
            if (gear != null) gear.elementCount.TryGetValue(element, out worn);

            // Pale tail with the set text, then the strong head with medallion + name.
            UIKit.GradientBox(rightPage, new Vector2(30f, y), new Vector2(276f, 38f), UIKit.Alpha(c, worn >= 2 ? 0.45f : 0.28f), UIKit.Alpha(c, 0.04f), true, 8f);
            UIKit.GradientBox(rightPage, new Vector2(-112f, y), new Vector2(112f, 38f), UIKit.Alpha(deep, 0.95f), UIKit.Alpha(Color.Lerp(c, Color.white, 0.1f), 0.95f), true, 8f);
            UIKit.GradientBox(rightPage, new Vector2(-112f, y + 9f), new Vector2(108f, 14f), new Color(1f, 1f, 1f, 0.3f), new Color(1f, 1f, 1f, 0f), false, 6f);
            if (worn >= 2) UIKit.Glow(rightPage, new Vector2(-150f, y), new Vector2(60f, 50f), UIKit.Alpha(Color.Lerp(c, Color.white, 0.4f), 0.9f));

            Image emblem = RoomIntro.NewImage("Emblem" + i, rightPage, Emblem(element, out Color tint));
            emblem.preserveAspect = true;
            emblem.color = tint;
            RoomIntro.Place(emblem.rectTransform, new Vector2(-148f, y), new Vector2(36f, 34f));
            TextMeshProUGUI word = Label(rightPage, GearItem.ElementWord(element).ToUpper(), Color.white, 13f, new Vector2(-96f, y + 1f), new Vector2(70f, 20f));
            word.alignment = TextAlignmentOptions.MidlineLeft;
            word.fontSizeMin = 8f;

            TextMeshProUGUI text = Label(rightPage, "<b>2:</b> " + GearCatalog.SetStatText(element) + "   <b>3+:</b> " + GearCatalog.SetText(element), Color.Lerp(c, Ink, 0.7f), 11f,
                                         new Vector2(36f, y), new Vector2(200f, 36f));
            text.alignment = TextAlignmentOptions.MidlineLeft;
            text.fontStyle = FontStyles.Normal;
            text.enableWordWrapping = true;
            text.fontSizeMin = 7f;

            // Worn pips: up to 4, lit for each item of this element you wear.
            for (int p = 0; p < 4; p++)
            {
                Image pip = RoomIntro.NewImage("Pip", rightPage, MonsterSkillFX.Disc());
                pip.color = p < worn ? Color.Lerp(c, Color.white, 0.25f) : new Color(0.4f, 0.32f, 0.25f, 0.3f);
                RoomIntro.Place(pip.rectTransform, new Vector2(150f, y + 12f - p * 8f), new Vector2(7f, 7f));
            }
        }
    }


    // ---------------------------------------------------------------- MAPA (stages)

    private static readonly string[] Themes = { "Forest", "Ruins", "Volcano", "Undead", "Ice", "Castle + Curse" };

    // ---------------------------------------------------------------- HALIMAW
    // The hierarchy of Elites and Bosses: the strongest (last stage) at the top. Click one for its biography.
    private void MonstersPage()
    {
        DungeonConfig[] built = rooms != null ? rooms.dungeons : null;
        int count = built != null ? built.Length : 0;
        if (count == 0) { Label(leftPage, "HALIMAW", Ink, 30f, new Vector2(0f, 240f), new Vector2(320f, 38f)); return; }
        int current = rooms.CurrentDungeonNumber - 1;
        if (selectedMonster < 0 || selectedMonster >= count * 2) selectedMonster = Mathf.Clamp(current, 0, count - 1) * 2 + 1;

        Label(leftPage, "HALIMAW", Ink, 30f, new Vector2(0f, 240f), new Vector2(320f, 38f));
        Label(leftPage, "Monsters - strongest on top", Faded, 15f, new Vector2(0f, 214f), new Vector2(320f, 22f));
        Label(leftPage, "ELITE", new Color(0.45f, 0.2f, 0.6f, 1f), 13f, new Vector2(-62f, 196f), new Vector2(136f, 18f));
        Label(leftPage, "BOSS", new Color(0.6f, 0.12f, 0.1f, 1f), 13f, new Vector2(88f, 196f), new Vector2(150f, 18f));

        float rowHeight = Mathf.Min(31f, 400f / count);
        for (int row = 0; row < count; row++)
        {
            int stage = count - 1 - row;          // last stage on top
            float y = 176f - row * rowHeight;
            Image back = RoomIntro.NewImage("Row" + stage, leftPage, null);
            back.color = stage == current ? new Color(0.85f, 0.65f, 0.3f, 0.35f) : new Color(0.55f, 0.42f, 0.3f, row % 2 == 0 ? 0.18f : 0.08f);
            RoomIntro.Place(back.rectTransform, new Vector2(0f, y), new Vector2(330f, rowHeight - 2f));
            Label(back.transform, (stage + 1).ToString(), Ink, 15f, new Vector2(-150f, 0f), new Vector2(26f, rowHeight));
            MonsterChip(back.transform, built[stage].elitePrefab != null ? built[stage].elitePrefab : built[stage].enemyPrefab, stage * 2,
                        new Vector2(-62f, 0f), new Vector2(136f, rowHeight - 4f), new Color(0.45f, 0.2f, 0.6f, 1f));
            MonsterChip(back.transform, built[stage].bossPrefab, stage * 2 + 1,
                        new Vector2(88f, 0f), new Vector2(150f, rowHeight - 4f), new Color(0.6f, 0.12f, 0.1f, 1f));
        }

        int s = selectedMonster / 2;
        bool boss = selectedMonster % 2 == 1;
        DungeonConfig stageConfig = built[s];
        GameObject prefab = boss ? stageConfig.bossPrefab : (stageConfig.elitePrefab != null ? stageConfig.elitePrefab : stageConfig.enemyPrefab);
        MonsterBio(prefab, s + 1, stageConfig, boss);
    }

    private void MonsterChip(Transform parent, GameObject prefab, int index, Vector2 position, Vector2 size, Color rank)
    {
        Image chip = RoomIntro.NewImage("Chip" + index, parent, null);
        bool on = index == selectedMonster;
        chip.color = on ? new Color(rank.r, rank.g, rank.b, 0.85f) : new Color(rank.r, rank.g, rank.b, 0.18f);
        chip.raycastTarget = true;
        RoomIntro.Place(chip.rectTransform, position, size);
        Button button = chip.gameObject.AddComponent<Button>();
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.onClick.AddListener(() => { selectedMonster = index; Redraw(); });

        Sprite sprite = SpriteOf(prefab);
        if (sprite != null)
        {
            Image icon = RoomIntro.NewImage("Icon", chip.transform, sprite);
            icon.preserveAspect = true;
            icon.color = TintOf(prefab);
            RoomIntro.Place(icon.rectTransform, new Vector2(-size.x / 2f + size.y / 2f + 2f, 0f), new Vector2(size.y + 4f, size.y + 4f));
        }
        TextMeshProUGUI text = Label(chip.transform, Pretty(prefab), on ? Color.white : Ink, 13f, new Vector2(size.y / 2f + 4f, 0f), new Vector2(size.x - size.y - 8f, size.y));
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.enableAutoSizing = true;
        text.fontSizeMin = 9f;
        text.fontSizeMax = 13f;
    }

    // Right page, top to bottom (all English): the monster on its own stage's painting, its folklore name in
    // its rank colour, title, SPECIAL SKILLS (a row per skill: the element's medallion + name in the element's
    // colour + one short line; the ultimate last on a gold plate), then STORY.
    private void MonsterBio(GameObject prefab, int number, DungeonConfig stage, bool boss)
    {
        MonsterLore.Entry lore = prefab != null ? MonsterLore.Of(prefab.name) : null;
        Color rank = boss ? new Color(0.6f, 0.12f, 0.1f, 1f) : new Color(0.45f, 0.2f, 0.6f, 1f);
        Color gold = new Color(0.78f, 0.58f, 0.18f, 1f);

        // Portrait: gold-edged frame, the stage's painting inside (cropped), a glow and the monster on it.
        Image border = RoomIntro.NewImage("Frame", rightPage, null);
        border.color = gold;
        RoomIntro.Place(border.rectTransform, new Vector2(0f, 192f), new Vector2(312f, 136f));
        Image inner = RoomIntro.NewImage("Window", border.transform, null);
        inner.color = new Color(0.12f, 0.08f, 0.06f, 1f);
        RoomIntro.Place(inner.rectTransform, Vector2.zero, new Vector2(306f, 130f));
        inner.gameObject.AddComponent<RectMask2D>();
        Sprite picture = rooms != null && rooms.stageMapSprites != null && number >= 1 && number <= rooms.stageMapSprites.Length
            ? rooms.stageMapSprites[number - 1] : null;
        if (picture != null)
        {
            Image view = RoomIntro.NewImage("Stage", inner.transform, picture);
            float h = 306f * picture.rect.height / Mathf.Max(1f, picture.rect.width);
            view.color = new Color(0.8f, 0.8f, 0.8f, 1f);
            RoomIntro.Place(view.rectTransform, Vector2.zero, new Vector2(306f, Mathf.Max(130f, h)));
        }
        Image shade = RoomIntro.NewImage("Shade", inner.transform, HeroAura.GlowSprite);
        shade.color = new Color(rank.r, rank.g, rank.b, 0.55f);
        RoomIntro.Place(shade.rectTransform, new Vector2(0f, -46f), new Vector2(220f, 60f));
        Monster((RectTransform)inner.transform, prefab, new Vector2(0f, -60f), 118f);
        Image chip = RoomIntro.NewImage("Rank", border.transform, null);
        chip.color = rank;
        RoomIntro.Place(chip.rectTransform, new Vector2(-112f, 56f), new Vector2(78f, 20f));
        Label(chip.transform, boss ? (stage.isChapterBoss ? "FINAL BOSS" : "BOSS") : "ELITE", Color.white, 12f, Vector2.zero, new Vector2(78f, 20f));
        Image stageChip = RoomIntro.NewImage("StageChip", border.transform, null);
        stageChip.color = new Color(0.15f, 0.1f, 0.08f, 0.85f);
        RoomIntro.Place(stageChip.rectTransform, new Vector2(116f, 56f), new Vector2(70f, 20f));
        Label(stageChip.transform, "STAGE " + number, gold, 12f, Vector2.zero, new Vector2(70f, 20f));

        // Name + title, with a gold rule under them.
        Label(rightPage, Pretty(prefab).ToUpperInvariant(), rank, 26f, new Vector2(0f, 106f), new Vector2(330f, 30f));
        if (lore != null)
        {
            TextMeshProUGUI title = Label(rightPage, lore.title, Faded, 14f, new Vector2(0f, 84f), new Vector2(330f, 18f));
            title.fontStyle = FontStyles.Italic;
        }
        Rule(new Vector2(0f, 71f), gold);

        // SPECIAL SKILLS rows
        float y = 56f;
        Header("SPECIAL SKILLS", new Vector2(0f, y), rank);
        y -= 22f;
        MonsterSkills skills = prefab != null ? prefab.GetComponent<MonsterSkills>() : null;
        List<MonsterSkill> list = new List<MonsterSkill>();
        if (skills != null && skills.skills != null)
        {
            foreach (MonsterSkill sk in skills.skills) if (!sk.ultimate) list.Add(sk);
            foreach (MonsterSkill sk in skills.skills) if (sk.ultimate) list.Add(sk);
        }
        bool aura = skills != null && skills.auraRadius > 0f && skills.auraDamage > 0;
        int rows = list.Count + (aura ? 1 : 0);
        float rowH = rows > 0 ? Mathf.Clamp(170f / rows, 24f, 32f) : 24f;
        if (rows == 0)
        {
            TextMeshProUGUI none = Paragraph(rightPage, "<color=#7a5a40>No special skills yet - it fights hand to hand.</color>",
                                             new Vector2(0f, y - 10f), new Vector2(310f, 22f), 13f);
            y -= 26f;
        }
        foreach (MonsterSkill sk in list)
        {
            SkillRow(sk.name, sk.ultimate ? DescribeSkill(sk) : ShortSkill(sk), sk.element, sk.ultimate, y, rowH);
            y -= rowH;
        }
        if (aura)
        {
            SkillRow("Aura", "Standing close keeps hurting you.", skills.auraElement, false, y, rowH);
            y -= rowH;
        }

        // STORY
        y -= 6f;
        Header("STORY", new Vector2(0f, y), rank);
        float top = y - 12f, bottom = -262f;
        TextMeshProUGUI story = Paragraph(rightPage, lore != null ? lore.bio : "<color=#7a5a40>Its story is not written yet.</color>",
                                          new Vector2(0f, (top + bottom) / 2f), new Vector2(316f, Mathf.Max(30f, top - bottom)), 14f);
        story.fontSizeMin = 9f;
        story.fontStyle = FontStyles.Italic;
    }

    // A section header: a coloured plate with white letters and gold ends.
    private void Header(string caption, Vector2 at, Color colour, Transform page = null)
    {
        if (page == null) page = rightPage;
        Image plate = RoomIntro.NewImage("Header" + caption, page, null);
        plate.color = colour;
        RoomIntro.Place(plate.rectTransform, at, new Vector2(150f, 18f));
        Label(plate.transform, caption, Color.white, 12f, Vector2.zero, new Vector2(150f, 18f));
        Rule(at + new Vector2(-118f, 0f), new Color(0.78f, 0.58f, 0.18f, 1f), 70f, page);
        Rule(at + new Vector2(118f, 0f), new Color(0.78f, 0.58f, 0.18f, 1f), 70f, page);
    }

    private void Rule(Vector2 at, Color colour, float width = 300f, Transform page = null)
    {
        Image line = RoomIntro.NewImage("Rule", page != null ? page : rightPage, null);
        line.color = colour;
        RoomIntro.Place(line.rectTransform, at, new Vector2(width, 2f));
    }

    // One skill: the element's medallion, the name in the element's colour, a short line. Ultimate = gold plate.
    private void SkillRow(string name, string text, Element element, bool ultimate, float y, float height)
    {
        if (ultimate)
        {
            Image plate = RoomIntro.NewImage("UltPlate", rightPage, null);
            plate.color = new Color(0.95f, 0.78f, 0.3f, 0.35f);
            RoomIntro.Place(plate.rectTransform, new Vector2(0f, y - height / 2f + 2f), new Vector2(318f, height - 2f));
        }
        Sprite emblem = element != Element.None ? Emblem(element, out _) : null;
        if (emblem != null)
        {
            Image icon = RoomIntro.NewImage("Emblem", rightPage, emblem);
            icon.preserveAspect = true;
            RoomIntro.Place(icon.rectTransform, new Vector2(-145f, y - height / 2f + 2f), new Vector2(20f, 20f));
        }
        Color c = element != Element.None ? Color.Lerp(GearItem.ElementColor(element), Ink, 0.45f) : Ink;
        string head = (ultimate ? "<color=#9a6a08>ULTIMATE · </color>" : "") + "<color=#" + Hex(c) + "><b>" + name + "</b></color>";
        TextMeshProUGUI line = Paragraph(rightPage, head + "  <size=88%>" + text + "</size>",
                                         new Vector2(14f, y - height / 2f + 2f), new Vector2(290f, height - 2f), 13f);
        line.alignment = TextAlignmentOptions.MidlineLeft;
        line.fontSizeMin = 8f;
    }

    // Every skill of the monster as one short line (read from its MonsterSkills); the ultimate last, in gold.
    private static string SkillsText(GameObject prefab)
    {
        MonsterSkills skills = prefab != null ? prefab.GetComponent<MonsterSkills>() : null;
        if (skills == null || skills.skills == null || skills.skills.Length == 0)
            return "<size=90%><color=#7a5a40>No special skills yet - it fights hand to hand.</color></size>\n";
        string normal = "", ult = "";
        foreach (MonsterSkill s in skills.skills)
        {
            if (s.ultimate)
                ult += "<color=#b07a10><b>ULTIMATE · " + s.name + "</b></color><size=90%> - " + DescribeSkill(s) + "</size>\n";
            else normal += "<size=90%>• <b>" + s.name + "</b> - " + ShortSkill(s) + "</size>\n";
        }
        if (skills.auraRadius > 0f && skills.auraDamage > 0)
            normal += "<size=90%>• <b>Aura</b> - standing close keeps hurting you (" + ElementWord(skills.auraElement) + ").</size>\n";
        return normal + ult;
    }

    // The first sentence of DescribeSkill plus the control it causes, kept short.
    private static string ShortSkill(MonsterSkill s)
    {
        string full = DescribeSkill(s);
        int dot = full.IndexOf(". ");
        string what = dot > 0 ? full.Substring(0, dot + 1) : full;
        switch (s.control)
        {
            case SkillControl.Knock: what += " Knocks back."; break;
            case SkillControl.Stun: what += " Stuns."; break;
            case SkillControl.Airborne: what += " Launches you."; break;
            case SkillControl.Freeze: what += " Freezes."; break;
            case SkillControl.Possess: what += " Possesses you."; break;
        }
        if (s.stacks > 1) what += " Stacks x" + s.stacks + ".";
        return what;
    }

    private static string DescribeSkill(MonsterSkill s)
    {
        string e = s.element != Element.None ? ElementWord(s.element) + " " : "";
        string what;
        switch (s.kind)
        {
            case SkillKind.Shot: what = s.spread >= 360f ? "Throws a ring of " + s.count + " " + e + "shots all around." : "Throws " + (s.count > 1 ? s.count + " " : "a ") + e + "shot" + (s.count > 1 ? "s" : "") + " at you."; break;
            case SkillKind.Breath: what = "Breathes a cone of " + e + "flames in front of it."; break;
            case SkillKind.Charge: what = "Charges at you" + (s.repeat > 0 ? " " + (s.repeat + 1) + " times in a row" : "") + "."; break;
            case SkillKind.Leap: what = "Leaps high and slams down where you stand."; break;
            case SkillKind.Nova: what = "Bursts out in a " + e + "ring around itself."; break;
            case SkillKind.Cloud: what = "Leaves a lingering " + e + "cloud where you stand."; break;
            case SkillKind.Rain: what = "Calls " + s.count + " " + e + "strikes down from above."; break;
            case SkillKind.Gaze: what = "Its gaze turns you to stone if it can see you."; break;
            case SkillKind.Lash: what = "Lashes out in a long line."; break;
            case SkillKind.Ambush: what = "Sinks out of sight and bursts up under you."; break;
            case SkillKind.Doom: what = "Strikes you wherever you are - it can't be outrun."; break;
            case SkillKind.Sanctuary: what = "Blasts the whole room, except one gold circle" + (s.repeat > 0 ? ", " + (s.repeat + 1) + " times" : "") + "."; break;
            case SkillKind.Field: what = "Rains " + s.count + " " + e + "strikes over the whole room."; break;
            case SkillKind.Drain: what = "A blood tether drains your life for " + s.power.ToString("0") + " s and heals it."; break;
            case SkillKind.Quake: what = "Slams the ground " + s.count + " times, each ring wider."; break;
            case SkillKind.Hook: what = "Throws a chain that drags you right to it, then sweeps around itself."; break;
            case SkillKind.Guard: what = "Raises its shield: takes half damage for " + s.power.ToString("0.#") + " s."; break;
            case SkillKind.Rally: what = "War-cry: nearby monsters move faster for " + s.status.ToString("0") + " s."; break;
            case SkillKind.Summon: what = "Calls " + s.count + " " + (s.summon != null ? Pretty(s.summon) : "helpers") + " to its side."; break;
            default: what = s.kind.ToString(); break;
        }
        string extra = "";
        switch (s.control)
        {
            case SkillControl.Knock: extra += " Knocks you back."; break;
            case SkillControl.Stun: extra += " Stuns you."; break;
            case SkillControl.Airborne: extra += " Throws you into the air."; break;
            case SkillControl.Freeze: extra += " Freezes you solid."; break;
            case SkillControl.Possess: extra += " Possesses you, then marks you for death."; break;
        }
        if (s.kind != SkillKind.Gaze && s.status > 0f)
        {
            switch (s.element)
            {
                case Element.Poison: extra += s.status > 100f ? " Poison that never ends by itself." : " Poisons you."; break;
                case Element.Fire: extra += " Burns you."; break;
                case Element.Ice: case Element.Water: extra += " Chills you."; break;
                case Element.Lightning: extra += " Shocks you still."; break;
                case Element.Dark: case Element.Death: case Element.Spirit: extra += " Fills you with fear."; break;
                case Element.Earth: extra += " Slows you."; break;
            }
        }
        if (s.stacks > 1) extra += " Stacks up to x" + s.stacks + ".";
        if (s.selfHeal > 0f && s.kind != SkillKind.Drain) extra += " Heals it.";
        if (s.flies) extra += " It takes to the air while casting.";
        if (s.cureSprout) extra += " A healing sprout grows nearby - step on it.";
        if (s.counter == SkillCounter.Break && !s.ultimate) extra += " Hit it hard while it glows to stop it.";
        if (s.kind == SkillKind.Drain && !s.ultimate) extra += " Run far away to break the tether.";
        if (s.fromStage > 1) extra += " (Only in stage " + s.fromStage + ".)";
        if (s.onDeath) what = "When it dies: " + (s.kind == SkillKind.Cloud ? "leaves a sticky puddle that slows you." : what);
        return what + extra;
    }

    private static string ElementWord(Element element) => element == Element.None ? "" : element.ToString().ToLowerInvariant();

    // [A, A, B] -> "2 A, B"
    private static string HelperList(GameObject[] helpers)
    {
        if (helpers == null) return "";
        List<string> order = new List<string>();
        Dictionary<string, int> counts = new Dictionary<string, int>();
        foreach (GameObject g in helpers)
        {
            if (g == null) continue;
            string n = Pretty(g);
            if (!counts.ContainsKey(n)) { counts[n] = 0; order.Add(n); }
            counts[n]++;
        }
        List<string> parts = new List<string>();
        foreach (string n in order) parts.Add(counts[n] > 1 ? counts[n] + " " + n : n);
        return string.Join(", ", parts);
    }

    private static Color TintOf(GameObject prefab)
    {
        if (prefab == null) return Color.white;
        EnemySpriteAnimator animator = prefab.GetComponentInChildren<EnemySpriteAnimator>(true);
        SpriteRenderer renderer = animator != null ? animator.GetComponent<SpriteRenderer>() : null;
        return renderer != null ? renderer.color : Color.white;
    }

    private void StagesPage()
    {
        DungeonConfig[] built = rooms != null ? rooms.dungeons : null;
        int builtCount = built != null ? built.Length : 0;
        int total = Mathf.Max(StageGateScreen.PlannedStages.Length, builtCount);
        int current = rooms != null ? rooms.CurrentDungeonNumber - 1 : 0;
        if (selectedStage < 0 || selectedStage >= total) selectedStage = Mathf.Clamp(current, 0, total - 1);

        Label(leftPage, "MAPA", Ink, 30f, new Vector2(0f, 240f), new Vector2(320f, 38f));
        Label(leftPage, "The 12 stages - pick one", Faded, 15f, new Vector2(0f, 214f), new Vector2(320f, 22f));

        for (int i = 0; i < total; i++)
        {
            int index = i;
            bool isBuilt = i < builtCount;
            bool picked = i == selectedStage;
            Color theme = ThemeInk(i + 1);
            float y = 180f - i * 36f;
            Image back = RoomIntro.NewImage("Stage" + i, leftPage, null);
            back.color = picked ? new Color(0.95f, 0.78f, 0.38f, 0.75f) : new Color(0.55f, 0.42f, 0.3f, i % 2 == 0 ? 0.2f : 0.1f);
            back.raycastTarget = true;
            RoomIntro.Place(back.rectTransform, new Vector2(0f, y), new Vector2(320f, 32f));
            Button button = back.gameObject.AddComponent<Button>();
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(() => { selectedStage = index; Redraw(); });

            // theme colour strip + number badge on the left
            Image strip = RoomIntro.NewImage("Strip", back.transform, null);
            strip.color = theme;
            RoomIntro.Place(strip.rectTransform, new Vector2(-157f, 0f), new Vector2(5f, 32f));
            Image badge = RoomIntro.NewImage("Badge", back.transform, MonsterSkillFX.Disc());
            badge.color = picked ? new Color(0.6f, 0.12f, 0.1f, 1f) : new Color(0.35f, 0.22f, 0.14f, 0.85f);
            RoomIntro.Place(badge.rectTransform, new Vector2(-134f, 0f), new Vector2(26f, 26f));
            Label(badge.transform, (i + 1).ToString(), Color.white, 13f, Vector2.zero, new Vector2(26f, 26f));

            string name = isBuilt ? built[i].dungeonName : StageGateScreen.PlannedStages[i];
            TextMeshProUGUI text = Label(back.transform, name, isBuilt ? Ink : Faded, 17f, new Vector2(0f, 0f), new Vector2(210f, 30f));
            text.alignment = TextAlignmentOptions.MidlineLeft;
            if (!isBuilt) text.fontStyle = FontStyles.Italic;
            if (picked) text.fontStyle = FontStyles.Bold;

            if (i == current)
            {
                Image here = RoomIntro.NewImage("Here", back.transform, null);
                here.color = new Color(0.25f, 0.5f, 0.2f, 0.9f);
                RoomIntro.Place(here.rectTransform, new Vector2(88f, 0f), new Vector2(54f, 16f));
                Label(here.transform, "YOU", Color.white, 10f, Vector2.zero, new Vector2(54f, 16f));
            }
            // the stage's boss, small, on the right
            if (isBuilt && built[i].bossPrefab != null)
            {
                Image face = RoomIntro.NewImage("Boss", back.transform, SpriteOf(built[i].bossPrefab));
                face.preserveAspect = true;
                face.color = TintOf(built[i].bossPrefab);
                RoomIntro.Place(face.rectTransform, new Vector2(140f, 0f), new Vector2(30f, 30f));
            }
        }

        StageDetails(selectedStage, selectedStage < builtCount ? built[selectedStage] : null);
    }

    // A darker, readable version of the stage's theme colour (for ink on paper).
    private static Color ThemeInk(int stage) => Color.Lerp(StageTheme.Glow(stage), Ink, 0.45f);

    // Right page: the painting in a gold frame, the stage name in its theme colour, WEAK / RESIST medallions,
    // its normal monsters as portraits, then the Elite and Boss as two cards.
    private void StageDetails(int index, DungeonConfig stage)
    {
        int number = index + 1;
        string name = stage != null ? stage.dungeonName : StageGateScreen.PlannedStages[index];
        string theme = Themes[Mathf.Clamp(index / 2, 0, Themes.Length - 1)];
        Color gold = new Color(0.78f, 0.58f, 0.18f, 1f);
        Color ink = ThemeInk(number);

        Image border = RoomIntro.NewImage("Frame", rightPage, null);
        border.color = gold;
        RoomIntro.Place(border.rectTransform, new Vector2(0f, 182f), new Vector2(326f, 158f));
        RectTransform map = new GameObject("Map", typeof(RectTransform)).GetComponent<RectTransform>();
        map.SetParent(rightPage, false);
        RoomIntro.Place(map, new Vector2(0f, 182f), new Vector2(320f, 152f));
        map.gameObject.AddComponent<RectMask2D>();
        if (stage == null)
        {
            Image fog = RoomIntro.NewImage("Unknown", map, null);
            RoomIntro.Stretch(fog.rectTransform);
            fog.color = new Color(0.25f, 0.22f, 0.2f, 1f);
            Label(map, "?", new Color(1f, 1f, 1f, 0.5f), 80f, Vector2.zero, new Vector2(120f, 120f));
        }
        else DrawMap(map, stage);
        Image stageChip = RoomIntro.NewImage("StageChip", rightPage, null);
        stageChip.color = new Color(0.15f, 0.1f, 0.08f, 0.9f);
        RoomIntro.Place(stageChip.rectTransform, new Vector2(-122f, 250f), new Vector2(72f, 20f));
        Label(stageChip.transform, "STAGE " + number, gold, 12f, Vector2.zero, new Vector2(72f, 20f));

        Label(rightPage, name.ToUpperInvariant(), ink, 24f, new Vector2(0f, 87f), new Vector2(330f, 28f));
        TextMeshProUGUI sub = Label(rightPage, theme + (stage == null ? "  -  coming later" : ""), Faded, 13f,
                                    new Vector2(0f, 66f), new Vector2(330f, 18f));
        sub.fontStyle = FontStyles.Italic;
        Rule(new Vector2(0f, 54f), gold);

        ElementRow("WEAK", new Color(0.65f, 0.15f, 0.12f, 1f), ElementChart.WeakOf(number), 36f);
        ElementRow("RESIST", new Color(0.4f, 0.38f, 0.36f, 1f), ElementChart.ResistOf(number), 12f);
        if (stage == null) return;

        Header("MONSTERS", new Vector2(0f, -14f), ink);
        List<GameObject> mobs = new List<GameObject>();
        if (stage.enemyPrefab != null) mobs.Add(stage.enemyPrefab);
        if (stage.extraEnemyPrefabs != null)
            foreach (GameObject g in stage.extraEnemyPrefabs)
                if (g != null && !mobs.Contains(g) && mobs.FindIndex(m => Pretty(m) == Pretty(g) && SpriteOf(m) == SpriteOf(g)) < 0) mobs.Add(g);
        int n = Mathf.Min(mobs.Count, 5);
        float step = n > 0 ? Mathf.Min(70f, 320f / n) : 70f;
        for (int k = 0; k < n; k++)
        {
            float x = -step * (n - 1) / 2f + step * k;
            Image plate = RoomIntro.NewImage("MobPlate", rightPage, HeroAura.GlowSprite);
            plate.color = new Color(ink.r, ink.g, ink.b, 0.35f);
            RoomIntro.Place(plate.rectTransform, new Vector2(x, -66f), new Vector2(54f, 16f));
            Monster((RectTransform)rightPage, mobs[k], new Vector2(x, -70f), 46f);
            TextMeshProUGUI mobName = Label(rightPage, Pretty(mobs[k]), Ink, 11f, new Vector2(x, -82f), new Vector2(step, 16f));
            mobName.fontSizeMin = 8f;
        }

        GameObject elite = stage.elitePrefab != null ? stage.elitePrefab : stage.enemyPrefab;
        FoeCard(elite, "ELITE", new Color(0.45f, 0.2f, 0.6f, 1f), new Vector2(-82f, -160f), number);
        FoeCard(stage.bossPrefab, stage.isChapterBoss ? "FINAL BOSS" : "BOSS", new Color(0.6f, 0.12f, 0.1f, 1f), new Vector2(82f, -160f), number);

        string twist = ElementChart.DescribeTwist(stage.bossPrefab);
        if (twist.Length > 0)
        {
            TextMeshProUGUI t = Paragraph(rightPage, "<b>Boss:</b> " + twist, new Vector2(0f, -240f), new Vector2(320f, 34f), 12f);
            t.alignment = TextAlignmentOptions.Center;
            t.fontSizeMin = 9f;
        }
    }

    // "WEAK  [medallion] Yelo  [medallion] Dugo" on one row.
    private void ElementRow(string caption, Color plateColour, Element[] elements, float y)
    {
        Image plate = RoomIntro.NewImage("Plate" + caption, rightPage, null);
        plate.color = plateColour;
        RoomIntro.Place(plate.rectTransform, new Vector2(-122f, y), new Vector2(64f, 18f));
        Label(plate.transform, caption, Color.white, 11f, Vector2.zero, new Vector2(64f, 18f));
        if (elements == null) return;
        for (int k = 0; k < elements.Length; k++)
        {
            float x = -60f + k * 104f;
            Sprite emblem = Emblem(elements[k], out _);
            if (emblem != null)
            {
                Image icon = RoomIntro.NewImage("Emblem", rightPage, emblem);
                icon.preserveAspect = true;
                RoomIntro.Place(icon.rectTransform, new Vector2(x, y), new Vector2(22f, 22f));
            }
            TextMeshProUGUI word = Label(rightPage, GearItem.ElementWord(elements[k]),
                                         Color.Lerp(GearItem.ElementColor(elements[k]), Ink, 0.4f), 14f, new Vector2(x + 48f, y), new Vector2(76f, 20f));
            word.alignment = TextAlignmentOptions.MidlineLeft;
            word.fontStyle = FontStyles.Bold;
        }
    }

    // A small card: portrait on a glow, rank chip, name. Click = open its HALIMAW biography.
    private void FoeCard(GameObject prefab, string rank, Color colour, Vector2 at, int stageNumber)
    {
        Image card = RoomIntro.NewImage("Card" + rank, rightPage, null);
        card.color = new Color(colour.r, colour.g, colour.b, 0.14f);
        card.raycastTarget = true;
        RoomIntro.Place(card.rectTransform, at, new Vector2(150f, 112f));
        Image edge = RoomIntro.NewImage("Edge", card.transform, null);
        edge.color = colour;
        RoomIntro.Place(edge.rectTransform, new Vector2(0f, 54f), new Vector2(150f, 4f));
        Image glow = RoomIntro.NewImage("Glow", card.transform, HeroAura.GlowSprite);
        glow.color = new Color(colour.r, colour.g, colour.b, 0.45f);
        RoomIntro.Place(glow.rectTransform, new Vector2(0f, -18f), new Vector2(110f, 26f));
        if (prefab != null) Monster((RectTransform)card.transform, prefab, new Vector2(0f, -24f), 66f);
        Image chip = RoomIntro.NewImage("Rank", card.transform, null);
        chip.color = colour;
        RoomIntro.Place(chip.rectTransform, new Vector2(0f, 40f), new Vector2(84f, 18f));
        Label(chip.transform, rank, Color.white, 11f, Vector2.zero, new Vector2(84f, 18f));
        TextMeshProUGUI who = Label(card.transform, prefab != null ? Pretty(prefab) : "?", Ink, 14f, new Vector2(0f, -44f), new Vector2(146f, 20f));
        who.fontStyle = FontStyles.Bold;
        who.fontSizeMin = 9f;
        if (prefab == null) return;
        Button button = card.gameObject.AddComponent<Button>();
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        bool boss = rank != "ELITE";
        button.onClick.AddListener(() => { selectedMonster = (stageNumber - 1) * 2 + (boss ? 1 : 0); page = Page.Monsters; Redraw(); });
    }

    // The stage's BOSS ROOM as one card: its ground, the stone stairs out (with themed crystals), the
    // stage's props along the back, the boss standing big in the middle with a name plate, and the
    // elite + monsters waiting in front of it.
    private void DrawMap(RectTransform map, DungeonConfig stage)
    {
        int number = rooms != null && rooms.dungeons != null ? System.Array.IndexOf(rooms.dungeons, stage) + 1 : 1;

        // The stage's own environment picture (the user's painted stage art), with the boss on it.
        Sprite picture = rooms != null && rooms.stageMapSprites != null && number >= 1 && number <= rooms.stageMapSprites.Length
            ? rooms.stageMapSprites[number - 1] : null;
        if (picture != null)
        {
            Image view = RoomIntro.NewImage("Picture", map, picture);
            RoomIntro.Stretch(view.rectTransform);
            Image shade = RoomIntro.NewImage("Shade", map, null);
            shade.color = new Color(0f, 0f, 0f, 0.25f);
            RoomIntro.Place(shade.rectTransform, new Vector2(0f, -70f), new Vector2(328f, 38f));
            if (stage.bossPrefab != null)
            {
                Image glow = RoomIntro.NewImage("BossAura", map, HeroAura.GlowSprite);
                glow.color = new Color(1f, 0.15f, 0.15f, 0.4f);
                RoomIntro.Place(glow.rectTransform, new Vector2(0f, -48f), new Vector2(120f, 40f));
                Monster(map, stage.bossPrefab, new Vector2(0f, -56f), 80f);
                Image plate = RoomIntro.NewImage("BossPlate", map, null);
                plate.color = new Color(0.35f, 0.05f, 0.05f, 0.85f);
                RoomIntro.Place(plate.rectTransform, new Vector2(0f, -76f), new Vector2(160f, 20f));
                Label(map, "BOSS: " + Pretty(stage.bossPrefab).ToUpper(), new Color(1f, 0.85f, 0.6f, 1f), 13f, new Vector2(0f, -76f), new Vector2(156f, 18f));
            }
            return;
        }
        Image ground = RoomIntro.NewImage("Ground", map, stage.groundSprite);
        RoomIntro.Stretch(ground.rectTransform);
        ground.type = Image.Type.Tiled;
        ground.pixelsPerUnitMultiplier = 2f;
        ground.color = stage.groundSprite != null ? stage.groundTint : new Color(0.35f, 0.55f, 0.3f, 1f);

        // Back wall band.
        Image wall = RoomIntro.NewImage("Wall", map, null);
        wall.color = new Color(0f, 0f, 0f, 0.35f);
        RoomIntro.Place(wall.rectTransform, new Vector2(0f, 72f), new Vector2(330f, 30f));

        // Props along the back, either side of the stairs.
        if (stage.decorationPrefabs != null && stage.decorationPrefabs.Length > 0)
        {
            float[] xs = { -140f, -105f, -70f, 70f, 105f, 140f };
            for (int i = 0; i < xs.Length; i++)
            {
                Sprite sprite = SpriteOf(stage.decorationPrefabs[(i * 7) % stage.decorationPrefabs.Length]);
                if (sprite == null) continue;
                Image prop = RoomIntro.NewImage("Prop" + i, map, sprite);
                prop.preserveAspect = true;
                prop.color = stage.decorationTint;
                prop.rectTransform.pivot = new Vector2(0.5f, 0f);
                RoomIntro.Place(prop.rectTransform, new Vector2(xs[i], 30f), new Vector2(44f, 52f));
            }
        }

        // The stairs out + crystals.
        StageArt art = rooms != null ? rooms.stageArt : null;
        if (art != null && art.stairs != null)
        {
            Image stairs = RoomIntro.NewImage("Stairs", map, art.stairs);
            stairs.preserveAspect = true;
            stairs.color = StageTheme.Stone(number);
            stairs.rectTransform.pivot = new Vector2(0.5f, 0f);
            RoomIntro.Place(stairs.rectTransform, new Vector2(0f, 40f), new Vector2(54f, 54f));
            if (art.crystal != null)
                foreach (float side in new[] { -1f, 1f })
                {
                    Image crystal = RoomIntro.NewImage("Crystal", map, art.crystal);
                    crystal.preserveAspect = true;
                    crystal.color = StageTheme.Glow(number);
                    crystal.rectTransform.pivot = new Vector2(0.5f, 0f);
                    RoomIntro.Place(crystal.rectTransform, new Vector2(side * 40f, 40f), new Vector2(20f, 26f));
                }
        }

        // Monsters in front, the elite, then the boss in the middle (biggest).
        List<GameObject> cast = new List<GameObject>();
        if (stage.enemyPrefab != null) cast.Add(stage.enemyPrefab);
        if (stage.extraEnemyPrefabs != null) foreach (GameObject g in stage.extraEnemyPrefabs) if (g != null && !cast.Contains(g)) cast.Add(g);
        for (int i = 0; i < cast.Count && i < 2; i++) Monster(map, cast[i], new Vector2(i == 0 ? -125f : 125f, -72f), 38f);
        if (stage.elitePrefab != null) Monster(map, stage.elitePrefab, new Vector2(-80f, -40f), 52f);
        if (stage.bossPrefab != null)
        {
            Image aura = RoomIntro.NewImage("BossAura", map, HeroAura.GlowSprite);
            aura.color = new Color(1f, 0.15f, 0.15f, 0.35f);
            RoomIntro.Place(aura.rectTransform, new Vector2(10f, -20f), new Vector2(150f, 60f));
            Monster(map, stage.bossPrefab, new Vector2(10f, -38f), 96f);

            Image plate = RoomIntro.NewImage("BossPlate", map, null);
            plate.color = new Color(0.35f, 0.05f, 0.05f, 0.85f);
            RoomIntro.Place(plate.rectTransform, new Vector2(10f, -72f), new Vector2(150f, 20f));
            Label(map, "BOSS: " + Pretty(stage.bossPrefab).ToUpper(), new Color(1f, 0.85f, 0.6f, 1f), 13f, new Vector2(10f, -72f), new Vector2(146f, 18f));
        }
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
        MonsterLore.Entry lore = MonsterLore.Of(prefab.name);
        if (lore != null) return lore.name;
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
            case Element.Ice: index = 8; break;
            case Element.Lightning: index = 9; break;
            case Element.Poison: index = 10; break;
            case Element.Light: index = 11; break;
            case Element.Dark: index = 12; break;
            case Element.Death: index = 13; break;
            case Element.Blood: index = 14; break;
            case Element.Spirit: index = 15; break;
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

    // ---------------------------------------------------------------- ANITO (Babaylan's spirits)

    // Left: every spirit she can get (the starter plant + each stage's Elite and Boss), locked ones dark with
    // "Stage N". Right: the picked spirit - picture, rank, cost, HP / bite with your INT, inherited skills and
    // the CALL button that makes E summon it.
    private void AnitoPage()
    {
        Label(leftPage, "ANITO", Ink, 30f, new Vector2(0f, 240f), new Vector2(320f, 38f));
        Label(leftPage, "Spirits of the monsters you beat", Faded, 15f, new Vector2(0f, 214f), new Vector2(320f, 22f));

        List<string> all = new List<string> { AnitoRoster.Starter };
        List<int> stageOf = new List<int> { 0 };
        if (rooms != null && rooms.dungeons != null)
            for (int i = 0; i < rooms.dungeons.Length; i++)
            {
                DungeonConfig d = rooms.dungeons[i];
                if (d == null) continue;
                if (d.elitePrefab != null && !all.Contains(d.elitePrefab.name)) { all.Add(d.elitePrefab.name); stageOf.Add(i + 1); }
                if (d.bossPrefab != null && !all.Contains(d.bossPrefab.name)) { all.Add(d.bossPrefab.name); stageOf.Add(i + 1); }
            }
        foreach (string n in AnitoRoster.Unlocked) if (!all.Contains(n)) { all.Add(n); stageOf.Add(0); }   // anything else she has

        int got = 0;
        foreach (string n in all) if (AnitoRoster.Has(n)) got++;
        Image barBack = UIKit.GradientBox(leftPage, new Vector2(0f, 192f), new Vector2(300f, 10f), new Color(0.3f, 0.22f, 0.15f, 0.5f), new Color(0.3f, 0.22f, 0.15f, 0.5f), true, 4f);
        float part = all.Count > 0 ? (float)got / all.Count : 0f;
        if (part > 0f) UIKit.GradientBox(leftPage, new Vector2(-150f + 150f * part, 192f), new Vector2(300f * part, 10f), new Color(0.4f, 0.95f, 1f, 1f), new Color(0.2f, 0.6f, 0.9f, 1f), true, 4f);
        Label(leftPage, got + " / " + all.Count + " CALLED", Faded, 11f, new Vector2(0f, 180f), new Vector2(300f, 14f));

        if (selectedAnito == null || !AnitoRoster.Has(selectedAnito)) selectedAnito = AnitoRoster.Chosen;

        const int columns = 5;
        float cell = 62f;
        int rowsNeeded = Mathf.CeilToInt(all.Count / (float)columns);
        cell = Mathf.Min(cell, 360f / Mathf.Max(1, rowsNeeded));
        for (int i = 0; i < all.Count; i++)
        {
            string n = all[i];
            int col = i % columns, row = i / columns;
            Vector2 at = new Vector2(-2f * cell + col * cell, 150f - cell / 2f - row * cell);
            AnitoCell(n, stageOf[i], at, cell - 6f);
        }

        AnitoDetails(selectedAnito);
    }

    private void AnitoCell(string n, int stage, Vector2 at, float size)
    {
        bool have = AnitoRoster.Has(n);
        bool picked = n == selectedAnito;
        bool chosen = n == AnitoRoster.Chosen;
        AnitoRoster.Rank rank = AnitoRoster.RankOf(n);
        Color rankColour = rank == AnitoRoster.Rank.Boss ? new Color(0.75f, 0.18f, 0.15f, 1f)
                         : rank == AnitoRoster.Rank.Elite ? new Color(0.5f, 0.25f, 0.7f, 1f) : new Color(0.25f, 0.6f, 0.35f, 1f);

        Image back = UIKit.GradientBox(leftPage, at, new Vector2(size, size),
                                       have ? Color.Lerp(rankColour, Color.white, 0.35f) : new Color(0.35f, 0.3f, 0.28f, 0.6f),
                                       have ? rankColour * 0.7f : new Color(0.2f, 0.17f, 0.15f, 0.7f), false, 6f);
        back.raycastTarget = true;
        if (have)
        {
            Button button = back.gameObject.AddComponent<Button>();
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.targetGraphic = back;
            button.onClick.AddListener(() => { selectedAnito = n; Redraw(); });
        }
        GameObject prefab = AnitoRoster.Find(n);
        if (have) UIKit.Glow(back.transform, Vector2.zero, new Vector2(size * 1.1f, size * 1.1f), new Color(0.45f, 1f, 1f, picked ? 0.7f : 0.3f));
        Image face = UIKit.Picture(back.transform, HeroHUD.AnitoFace(prefab), new Vector2(0f, 3f), new Vector2(size - 8f, size - 8f));
        face.color = have ? AnitoAlly.SpiritTint : new Color(0f, 0f, 0f, 0.75f);   // locked = a dark shape
        if (!have) Label(back.transform, stage > 0 ? "STAGE " + stage : "?", new Color(1f, 0.95f, 0.85f, 0.85f), 10f, new Vector2(0f, -size / 2f + 8f), new Vector2(size, 12f));
        if (picked) RimOn(back.transform, size);
        if (chosen) UIKit.Chip(back.transform, "E", new Vector2(size / 2f - 9f, size / 2f - 9f), new Vector2(18f, 16f), new Color(0.15f, 0.55f, 0.75f, 1f), 10f);
    }

    private static void RimOn(Transform parent, float size)
    {
        Image rim = RoomIntro.NewImage("Rim", parent, UIKit.Rim);
        rim.type = Image.Type.Sliced;
        rim.color = UIKit.Gold;
        RoomIntro.Place(rim.rectTransform, Vector2.zero, new Vector2(size + 6f, size + 6f));
    }

    private void AnitoDetails(string n)
    {
        GameObject prefab = AnitoRoster.Find(n);
        AnitoRoster.Rank rank = AnitoRoster.RankOf(n);
        Color rankColour = rank == AnitoRoster.Rank.Boss ? new Color(0.7f, 0.15f, 0.12f, 1f)
                         : rank == AnitoRoster.Rank.Elite ? new Color(0.45f, 0.22f, 0.62f, 1f) : new Color(0.22f, 0.52f, 0.3f, 1f);
        float y = 236f;

        // Portrait on a spirit glow.
        Image frame = UIKit.GradientBox(rightPage, new Vector2(0f, y - 62f), new Vector2(170f, 124f), new Color(0.35f, 0.75f, 0.85f, 1f), new Color(0.08f, 0.2f, 0.32f, 1f), false, 8f);
        UIKit.Glow(frame.transform, new Vector2(0f, -4f), new Vector2(150f, 120f), new Color(0.5f, 1f, 1f, 0.55f));
        UIKit.Picture(frame.transform, HeroHUD.AnitoFace(prefab), new Vector2(0f, 0f), new Vector2(112f, 112f)).color = AnitoAlly.SpiritTint;
        RimOn(frame.transform, 0f);
        frame.transform.Find("Rim").GetComponent<RectTransform>().sizeDelta = new Vector2(176f, 130f);
        UIKit.Chip(frame.transform, rank == AnitoRoster.Rank.Boss ? "BOSS SPIRIT" : rank == AnitoRoster.Rank.Elite ? "ELITE SPIRIT" : "STARTER", new Vector2(0f, -56f), new Vector2(110f, 18f), rankColour, 11f);
        y -= 134f;

        Label(rightPage, AnitoRoster.NameOf(n), rankColour, 24f, new Vector2(0f, y), new Vector2(320f, 30f));
        y -= 22f;
        MonsterLore.Entry lore = MonsterLore.Of(n);
        string title = n == AnitoRoster.Starter ? "A little forest spirit that spits poison seeds" : lore != null ? lore.title : "";
        Label(rightPage, title, Faded, 13f, new Vector2(0f, y), new Vector2(320f, 18f)).fontStyle = FontStyles.Italic;
        y -= 24f;

        // Numbers with the current INT.
        float power = 1f;
        PlayerStats stats = rooms != null ? FindAnyObjectByType<PlayerStats>() : null;
        if (stats != null) power = stats.SkillMultiplier;
        float skillScale = AnitoAlly.Stats(n, power, out int hp, out int bite);
        UIKit.Chip(rightPage, "MANA " + AnitoRoster.Cost(n), new Vector2(-105f, y), new Vector2(92f, 20f), new Color(0.2f, 0.45f, 0.85f, 1f), 12f);
        UIKit.Chip(rightPage, "HP " + hp, new Vector2(0f, y), new Vector2(92f, 20f), new Color(0.7f, 0.2f, 0.2f, 1f), 12f);
        UIKit.Chip(rightPage, "BITE " + bite, new Vector2(105f, y), new Vector2(92f, 20f), new Color(0.75f, 0.5f, 0.15f, 1f), 12f);
        y -= 26f;

        Header("SKILLS", new Vector2(0f, y), rankColour);
        y -= 18f;
        List<MonsterSkill> list = new List<MonsterSkill>();
        MonsterSkills ms = prefab != null ? prefab.GetComponent<MonsterSkills>() : null;
        if (ms != null && ms.skills != null) foreach (MonsterSkill sk in ms.skills) if (AnitoAlly.UsableSkill(sk)) list.Add(sk);
        if (list.Count == 0)
        {
            Label(rightPage, "Bites only - no skills of its own.", Faded, 13f, new Vector2(0f, y - 4f), new Vector2(310f, 20f));
            y -= 24f;
        }
        float rowH = list.Count > 0 ? Mathf.Clamp(110f / list.Count, 22f, 28f) : 22f;
        foreach (MonsterSkill sk in list)
        {
            SkillRow(sk.name, ShortSkill(sk).Replace("you", "enemies").Replace("You", "Enemies") + "  <color=#2a6f86>(" + Mathf.RoundToInt(sk.damage * skillScale) + " dmg)</color>", sk.element, false, y, rowH);
            y -= rowH;
        }

        // ULTIMATE (E again)
        MonsterSkill ult = AnitoAlly.UltimateOf(n);
        string ultName = ult != null ? ult.name : "Sigaw ng Diwata";
        string ultText = ult == null ? "A spirit burst: hurts and stuns enemies around it."
                       : ult.ultimate ? DescribeSkill(ult).Replace("you", "enemies").Replace("You", "Enemies")
                       : ShortSkill(ult).Replace("you", "enemies").Replace("You", "Enemies") + " - cast twice as hard";
        SkillRow("E AGAIN: " + ultName, ultText + "  <color=#2a6f86>(" + AnitoAlly.UltimateCost(n) + " mana, every 10 s)</color>",
                 ult != null ? ult.element : Element.Spirit, true, y, 30f);
        y -= 34f;

        y -= 8f;
        Label(rightPage, "E = call it.  E again = its ULTIMATE.  Weaker and slower than the real monster; grows with INT.",
              Faded, 11f, new Vector2(0f, Mathf.Max(y - 12f, -222f)), new Vector2(316f, 30f)).enableWordWrapping = true;

        bool chosen = n == AnitoRoster.Chosen;
        UIKit.Button(rightPage, chosen ? "E CALLS THIS ONE" : "CALL WITH E", new Vector2(0f, -252f), new Vector2(220f, 34f),
                     chosen ? new Color(0.2f, 0.55f, 0.7f, 1f) : new Color(0.2f, 0.6f, 0.3f, 1f),
                     () => { AnitoRoster.Choose(n); Redraw(); }, 15f, !chosen);
    }

    // ---------------------------------------------------------------- GABAY (guide: what to press, what happens)

    private void GuidePage()
    {
        PlayerGear gear = GetComponent<PlayerGear>();
        int heroNumber = gear != null ? gear.heroNumber : 1;
        HeroTexts.Hero hero = HeroTexts.Of(heroNumber);
        HeroHUD hud = rooms != null ? rooms.GetComponent<HeroHUD>() : null;
        HeroInfo info = hud != null ? hud.Info(heroNumber) : null;

        Label(leftPage, "GABAY", Ink, 30f, new Vector2(0f, 240f), new Vector2(320f, 38f));
        Label(leftPage, "What to press - for every hero", Faded, 15f, new Vector2(0f, 214f), new Vector2(320f, 22f));
        float y = 180f;
        float commonStep = Mathf.Min(52f, 430f / Mathf.Max(1, HeroTexts.Common.Length));
        foreach (string[] k in HeroTexts.Common) { KeyRow(leftPage, k, y, new Color(0.35f, 0.3f, 0.45f, 1f)); y -= commonStep; }

        Label(rightPage, info != null ? info.heroName.ToUpper() : "YOUR HERO", Ink, 26f, new Vector2(0f, 240f), new Vector2(320f, 34f));
        Label(rightPage, "Your skills and what to expect", Faded, 15f, new Vector2(0f, 214f), new Vector2(320f, 22f));
        if (hero == null) return;
        y = 180f;
        float step = Mathf.Min(64f, 430f / Mathf.Max(1, hero.keys.Length));
        foreach (string[] k in hero.keys)
        {
            Color c = k[0] == "PASSIVE" ? new Color(0.3f, 0.5f, 0.3f, 1f) : k[0].StartsWith("E") ? new Color(0.2f, 0.45f, 0.65f, 1f)
                    : k[0] == "Q" ? new Color(0.6f, 0.35f, 0.12f, 1f) : new Color(0.6f, 0.12f, 0.1f, 1f);
            KeyRow(rightPage, k, y, c);
            y -= step;
        }
    }

    // [KEY]  Name
    //        what to expect
    private void KeyRow(Transform page, string[] k, float y, Color keyColour)
    {
        Image back = UIKit.GradientBox(page, new Vector2(0f, y - 6f), new Vector2(330f, 46f),
                                       new Color(0.55f, 0.42f, 0.3f, 0.22f), new Color(0.55f, 0.42f, 0.3f, 0.06f), true, 6f);
        UIKit.Chip(back.transform, k[0], new Vector2(-122f, 0f), new Vector2(80f, 26f), keyColour, k[0].Length > 6 ? 10f : 13f);
        TextMeshProUGUI name = Label(back.transform, k[1], Ink, 15f, new Vector2(42f, 10f), new Vector2(236f, 20f));
        name.alignment = TextAlignmentOptions.MidlineLeft;
        name.fontStyle = FontStyles.Bold;
        if (k.Length > 2 && k[2] != "")
        {
            TextMeshProUGUI what = Label(back.transform, k[2], Faded, 11.5f, new Vector2(42f, -10f), new Vector2(236f, 26f));
            what.alignment = TextAlignmentOptions.TopLeft;
            what.enableWordWrapping = true;
            what.enableAutoSizing = true;
            what.fontSizeMin = 8f;
            what.fontSizeMax = 11.5f;
        }
    }
}
