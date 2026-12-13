using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Everything the UI says about one hero: the "?" pop-up, the skill slots and the splash card.
// Filled in on the HeroHUD component (on the RoomManager object).
[System.Serializable]
public class HeroInfo
{
    public string heroName;
    public string role;
    public Sprite portrait;

    public SkillInfo attack = new SkillInfo();   // Space
    public SkillInfo skillQ = new SkillInfo();
    public SkillInfo skillE = new SkillInfo();
}

[System.Serializable]
public class SkillInfo
{
    public string skillName;
    public string description;
    public Sprite icon;
}

// The panel in the top-left corner: portrait, HP bar, energy/mana bar, gold, stage, and the
// Q and E skills with their timers (bottom-left). Replaces the old plain texts and slider (those are
// hidden, not deleted; PlayerHUD still works out the stage and room text).
public class HeroHUD : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite panelSprite;
    public Sprite barSprite;
    public Sprite barFillSprite;
    public Sprite skillSlotSprite;
    public Sprite questionSprite;
    public Sprite ribbonSprite;
    public Sprite swordSprite;
    public Sprite coinSprite;

    [Header("Heroes: Bagani, Pintados, Babaylan")]
    public HeroInfo[] heroes;

    public Color hpColor = new Color(0.95f, 0.25f, 0.28f, 1f);
    public Color energyColor = new Color(1f, 0.72f, 0.2f, 1f);
    public Color manaColor = new Color(0.3f, 0.6f, 1f, 1f);
    public float size = 0.9f;

    private const float FillWidth = 222f;

    private class SkillSlot
    {
        public SkillInfo info;
        public float cost;
        public System.Func<float> timeLeft;   // seconds the skill is still active
        public System.Func<bool> isOn;        // active without a timer (the bear)

        public RectTransform box;
        public Image back, icon, dark;
        public TextMeshProUGUI status;
        public Image chip;                    // coloured pill behind the READY / NEED text
        public float longest;                 // the timer's starting value
        public float blockedUntil;            // red flash after a press that couldn't fire
    }

    private CharacterSelectManager select;
    private string anitoShown;

    public static Sprite AnitoFace(GameObject prefab)
    {
        if (prefab == null) return null;
        EnemySpriteAnimator a = prefab.GetComponentInChildren<EnemySpriteAnimator>(true);
        return a != null && a.idleFrames != null && a.idleFrames.Length > 0 ? a.idleFrames[0] : null;
    }
    private HeroInfo hero;
    private PlayerHealth health;
    private PlayerEnergy energy;
    private PlayerCurrency currency;
    private PlayerHUD oldHud;
    private GameObject canvasObject;
    private SkillSplash splash;
    private Image hpFill, energyFill;
    private TextMeshProUGUI hpText, energyText, goldText, placeText, statsText;
    // Stage / room strip under the panel (gradient in the stage's theme colour).
    private Image stripBack, stripShine, stageChip, roomChip;
    private TextMeshProUGUI stageNumberText, roomChipText;
    private Image[] pips;
    private string placeShown;
    private PlayerStats stats;
    private SkillSlot slotQ, slotE;

    private static HeroHUD instance;

    void Awake()
    {
        instance = this;
        HeroTexts.Apply(heroes);   // names / texts come from code, not the scene
    }

    public HeroInfo Info(int heroNumber)
    {
        return heroes != null && heroNumber >= 1 && heroNumber <= heroes.Length ? heroes[heroNumber - 1] : null;
    }

    // Hides the old HUD. Called when the game starts, so it isn't on the hero select screen.
    public void HideOldHud(PlayerHUD hud, PlayerHealth playerHealth)
    {
        oldHud = hud;
        if (hud != null)
        {
            foreach (TextMeshProUGUI text in new[] { hud.energyText, hud.skillStatusText, hud.secondSkillStatusText, hud.weaponText, hud.roomText, hud.relicsText, hud.dungeonText })
            {
                if (text != null) text.gameObject.SetActive(false);
            }
        }
        if (playerHealth != null && playerHealth.healthBar != null) playerHealth.healthBar.gameObject.SetActive(false);
    }

    // Called once a hero is picked.
    public void Show(CharacterSelectManager manager, int heroNumber)
    {
        select = manager;
        hero = Info(heroNumber);
        energy = manager.energy;
        if (hero == null || energy == null) return;

        health = energy.GetComponent<PlayerHealth>();
        currency = energy.GetComponent<PlayerCurrency>();
        Build(heroNumber);
    }

    // Skill scripts call this when a skill is used: shows the splash card.
    // name: a different title (weapon specials use the weapon's skill name).
    public static void SkillUsed(KeyCode key, string name = null)
    {
        if (instance == null || instance.hero == null || instance.splash == null) return;
        int heroNo = instance.select != null ? instance.select.HeroNumber : 0;
        if (heroNo == 2 && key == KeyCode.Q) GameAudio.Play(Sfx.BowDraw, 0.8f);
        else if (heroNo != 1) GameAudio.Play(Sfx.MagicCast, 0.7f);   // Bagani's sword + shield have their own sounds

        SkillSlot slot = key == KeyCode.Q ? instance.slotQ : instance.slotE;
        instance.splash.Play(instance.hero.portrait, name ?? slot.info.skillName);
        slot.box.localScale = Vector3.one * 1.25f;
    }

    // A skill key was pressed but the skill can't go off (not enough energy, already on, HP full...).
    // Before this the press did nothing at all, which looked like a broken key.
    private float lastBlocked;
    public static void SkillBlocked(KeyCode key, string why)
    {
        if (instance == null || instance.health == null) return;
        if (Time.unscaledTime - instance.lastBlocked < 0.35f) return;
        instance.lastBlocked = Time.unscaledTime;
        GameAudio.Play(Sfx.ShieldBlock, 0.35f, 0.55f, 0.3f);   // "can't" thud
        DamagePopup.ShowAbove(instance.health, why, new Color(1f, 0.55f, 0.45f, 1f));
        SkillSlot slot = key == KeyCode.Q ? instance.slotQ : instance.slotE;
        if (slot != null && slot.box != null)
        {
            slot.box.localScale = Vector3.one * 0.85f;   // a small "no" bump (UpdateSlot eases it back)
            slot.blockedUntil = Time.unscaledTime + 0.3f;
        }
    }

    public static string Need(float cost) => "NEED " + Mathf.CeilToInt(cost) + " " + (instance != null && instance.oldHud != null ? instance.oldHud.energyLabel.ToUpper() : "ENERGY");

    // With a special sword/bow on, the Q slot shows the weapon's skill (icon, cost, cooldown).
    private WeaponSkill weaponSkill;
    private float defaultQCost;
    private System.Func<float> defaultQTimer;
    private WeaponSpecial shownSpecial;

    private void UpdateWeaponQ()
    {
        if (weaponSkill == null) weaponSkill = health.GetComponent<WeaponSkill>();
        WeaponSpecial special = weaponSkill != null ? weaponSkill.Special : WeaponSpecial.None;
        if (special == shownSpecial) return;

        if (shownSpecial == WeaponSpecial.None)
        {
            defaultQCost = slotQ.cost;
            defaultQTimer = slotQ.timeLeft;
        }
        shownSpecial = special;

        if (special == WeaponSpecial.None)
        {
            slotQ.icon.sprite = slotQ.info.icon;
            slotQ.cost = defaultQCost;
            slotQ.timeLeft = defaultQTimer;
        }
        else
        {
            Sprite icon = weaponSkill.Icon(special);
            slotQ.icon.sprite = icon != null ? icon : slotQ.info.icon;
            slotQ.cost = weaponSkill.Cost;
            slotQ.timeLeft = () => weaponSkill.CooldownLeft;
        }
    }

    public float Cost(CharacterSelectManager m, int heroNumber, bool q)
    {
        switch (heroNumber)
        {
            case 1: return q ? m.meleeAttack.specialEnergyCost : m.shield.shieldEnergyCost;
            case 2: return q ? m.pintadosSkill.skillEnergyCost : m.poisonThrow.skillEnergyCost;
            default: return q ? m.babaylanSkill.skillManaCost : m.summonPet.CurrentCost;
        }
    }

    void Update()
    {
        if (canvasObject == null) return;
        if (health == null)   // the hero died
        {
            canvasObject.SetActive(false);
            return;
        }

        int hp = Mathf.Max(0, health.currentHealth);
        SetBar(hpFill, (float)hp / health.maxHealth);
        SetBar(energyFill, energy.currentEnergy / energy.maxEnergy);
        hpText.text = "HP  " + hp + " / " + health.maxHealth;
        energyText.text = oldHud.energyLabel.ToUpper() + "  " + Mathf.RoundToInt(energy.currentEnergy) + " / " + Mathf.RoundToInt(energy.maxEnergy);

        if (currency != null) goldText.text = currency.relics.ToString();
        if (stats == null) stats = health.GetComponent<PlayerStats>();
        if (stats != null) statsText.text = "<color=#FF8A70>STR</color> " + stats.Base(PlayerStats.Stat.STR) + "  <color=#7FB2FF>INT</color> " + stats.Base(PlayerStats.Stat.INT)
            + "  <color=#8FE07A>DEX</color> " + stats.Base(PlayerStats.Stat.DEX) + "   <color=#C9A2FF>KRISTAL " + CrystalBank.Count + "</color>";
        UpdatePlace();

        // Babaylan: the E slot follows the Anito picked in the book (its cost and its face).
        if (select != null && select.summonPet != null && select.summonPet.enabled && slotE != null)
        {
            slotE.cost = select.summonPet.CurrentCost;
            if (anitoShown != AnitoRoster.Chosen)
            {
                anitoShown = AnitoRoster.Chosen;
                Sprite face = AnitoFace(AnitoRoster.Find(anitoShown));
                if (face != null && slotE.icon != null) { slotE.icon.sprite = face; slotE.icon.preserveAspect = true; slotE.icon.color = AnitoAlly.SpiritTint; }
            }
        }

        UpdateWeaponQ();
        UpdateSlot(slotQ);
        UpdateSlot(slotE);
    }

    // The stage strip: theme colour, number, name, path pips (camp - fights - boss) and a chip for this room.
    private void UpdatePlace()
    {
        RoomManager rooms = GetComponent<RoomManager>();
        if (rooms == null || stripBack == null) return;
        int stage = rooms.CurrentDungeonNumber;
        RoomType type = rooms.CurrentRoomType;
        string key = stage + "|" + type + "|" + rooms.CurrentRoomNumber + "|" + rooms.RoomsBeforeBoss;
        if (key == placeShown) return;
        placeShown = key;

        Color theme = StageTheme.Glow(stage);
        Color deep = UIKit.Dim(theme, 0.32f);
        stripBack.sprite = UIKit.Gradient(UIKit.Alpha(deep, 0.95f), UIKit.Alpha(deep, 0.35f), true, 8f);
        stageChip.color = UIKit.Dim(theme, 0.6f);
        stageNumberText.text = "STAGE " + stage;
        placeText.text = rooms.CurrentStageName;
        placeText.color = Color.Lerp(theme, Color.white, 0.55f);

        string label; Color chip;
        switch (type)
        {
            case RoomType.Start: label = "CAMP"; chip = new Color(0.25f, 0.5f, 0.75f, 1f); break;
            case RoomType.Boss: label = "BOSS"; chip = new Color(0.75f, 0.12f, 0.1f, 1f); break;
            case RoomType.Elite: label = "ELITE"; chip = new Color(0.5f, 0.22f, 0.7f, 1f); break;
            case RoomType.Shop: label = "SHRINE"; chip = new Color(0.75f, 0.55f, 0.15f, 1f); break;
            case RoomType.Treasure: label = "TREASURE"; chip = new Color(0.8f, 0.62f, 0.12f, 1f); break;
            default: label = "FIGHT " + rooms.CurrentRoomNumber + "/" + rooms.RoomsBeforeBoss; chip = new Color(0.42f, 0.4f, 0.38f, 1f); break;
        }
        roomChip.color = chip;
        roomChipText.text = label;

        // Pips: one per fight room + the boss; lit up to where you are.
        int fights = Mathf.Max(1, rooms.RoomsBeforeBoss);
        int at = type == RoomType.Start ? 0 : type == RoomType.Boss ? fights + 1 : Mathf.Clamp(rooms.CurrentRoomNumber, 0, fights);
        int count = Mathf.Min(pips.Length, fights + 1);
        for (int i = 0; i < pips.Length; i++)
        {
            pips[i].gameObject.SetActive(i < count);
            bool boss = i == count - 1;
            bool done = i + 1 < at || (type == RoomType.Boss && !boss);
            bool here = i + 1 == at;
            pips[i].color = here ? (boss ? new Color(1f, 0.35f, 0.3f, 1f) : Color.Lerp(theme, Color.white, 0.4f))
                          : done ? UIKit.Alpha(theme, 0.85f) : new Color(1f, 1f, 1f, boss ? 0.35f : 0.2f);
            pips[i].rectTransform.sizeDelta = Vector2.one * (here ? 13f : boss ? 11f : 9f);
        }
    }

    // Slides smoothly to the new value.
    private static void SetBar(Image fill, float value)
    {
        fill.fillAmount = Mathf.Lerp(fill.fillAmount, Mathf.Clamp01(value), Time.unscaledDeltaTime * 10f);
    }

    private void UpdateSlot(SkillSlot slot)
    {
        if (slot == null || slot.box == null || energy == null) return;
        slot.box.localScale = Vector3.Lerp(slot.box.localScale, Vector3.one, Time.unscaledDeltaTime * 8f);

        float left = slot.timeLeft != null ? slot.timeLeft() : 0f;
        bool on = slot.isOn != null && slot.isOn();
        bool canCast = energy.currentEnergy >= slot.cost;

        // While active: a shadow sweeps around the icon and the seconds count down.
        slot.longest = left > 0f ? Mathf.Max(slot.longest, left) : 0f;
        slot.dark.fillAmount = left > 0f ? 1f - left / slot.longest : 0f;

        bool active = left > 0f || on;
        slot.back.color = active ? new Color(1f, 0.9f, 0.4f, 1f) : canCast ? Color.white : new Color(0.5f, 0.5f, 0.5f, 1f);
        if (Time.unscaledTime < slot.blockedUntil) slot.back.color = new Color(1f, 0.4f, 0.35f, 1f);
        slot.icon.color = active || canCast ? Color.white : new Color(1f, 1f, 1f, 0.45f);
        slot.status.text = left > 0f ? left.ToString("0.0") + "s" : on ? "ACTIVE" : canCast ? "READY" : "NEED " + slot.cost;
        slot.status.color = Color.white;
        if (slot.chip != null)
            slot.chip.color = active ? new Color(0.78f, 0.58f, 0.12f, 0.95f) : canCast ? new Color(0.22f, 0.55f, 0.25f, 0.95f) : new Color(0.6f, 0.18f, 0.15f, 0.95f);
    }

    // ---------------------------------------------------------------- building the panel

    private void Build(int heroNumber)
    {
        canvasObject = RoomIntro.NewScreenCanvas("HeroHUDCanvas", 10);
        canvasObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();   // for the BAYONG button

        // Everything hangs off one corner object, so "size" scales the whole panel.
        RectTransform root = new GameObject("Corner", typeof(RectTransform)).GetComponent<RectTransform>();
        root.SetParent(canvasObject.transform, false);
        root.anchorMin = root.anchorMax = new Vector2(0f, 1f);
        root.pivot = new Vector2(0f, 1f);
        root.anchoredPosition = new Vector2(12f, -10f);
        root.sizeDelta = new Vector2(420f, 150f);
        root.localScale = Vector3.one * size;

        Image panel = Box("Panel", root, panelSprite, 0f, 0f, 420f, 150f, Image.Type.Sliced);
        panel.pixelsPerUnitMultiplier = 2f;

        Image portrait = Box("Portrait", root, hero.portrait, -140f, 0f, 120f, 120f, Image.Type.Simple);
        portrait.preserveAspect = true;

        hpFill = Bar(root, 32f, hpColor, out hpText);
        energyFill = Bar(root, -16f, heroNumber == 3 ? manaColor : energyColor, out energyText);

        Image coin = Box("Coin", root, coinSprite, -40f, -51f, 26f, 26f, Image.Type.Simple);
        coin.preserveAspect = true;
        goldText = Text("Gold", root, 24f, new Color(1f, 0.88f, 0.4f, 1f), 10f, -51f, 70f, 28f);
        goldText.alignment = TextAlignmentOptions.Left;

        statsText = Text("Stats", root, 17f, new Color(0.85f, 0.85f, 0.95f, 1f), 122f, -51f, 170f, 24f);
        statsText.alignment = TextAlignmentOptions.Left;

        // Stage and room: a gradient strip in the stage's colour, STAGE badge, name, path pips, room chip.
        stripBack = Box("Strip", root, UIKit.Gradient(Color.white, Color.white, true, 8f), 0f, -94f, 410f, 34f, Image.Type.Simple);
        stripShine = Box("StripShine", root, UIKit.Gradient(new Color(1f, 1f, 1f, 0.28f), new Color(1f, 1f, 1f, 0f), false, 6f), 0f, -86f, 404f, 14f, Image.Type.Simple);
        Image rim = Box("StripRim", root, UIKit.Rim, 0f, -94f, 412f, 36f, Image.Type.Sliced);
        rim.color = UIKit.Alpha(UIKit.Gold, 0.55f);
        stageChip = Box("StageChip", root, UIKit.Pill, -160f, -94f, 82f, 26f, Image.Type.Sliced);
        stageNumberText = Text("StageNo", stageChip.transform, 14f, Color.white, 0f, 1f, 76f, 22f);
        stageNumberText.fontStyle = FontStyles.Bold;
        placeText = Text("Place", root, 16f, Color.white, -38f, -94f, 160f, 26f);
        placeText.alignment = TextAlignmentOptions.MidlineLeft;
        placeText.fontStyle = FontStyles.Bold;
        pips = new Image[4];
        for (int i = 0; i < pips.Length; i++)
            pips[i] = Box("Pip" + i, root, MonsterSkillFX.Disc(), 62f + i * 15f, -94f, 10f, 10f, Image.Type.Simple);
        roomChip = Box("RoomChip", root, UIKit.Pill, 160f, -94f, 84f, 26f, Image.Type.Sliced);
        roomChipText = Text("RoomChip", roomChip.transform, 13f, Color.white, 0f, 1f, 78f, 22f);
        roomChipText.fontStyle = FontStyles.Bold;

        // BAYONG (bag) button just right of the panel: click it or press I (cleared rooms only).
        RoomManager rooms = GetComponent<RoomManager>();
        Sprite bagSprite = rooms != null && rooms.bookSprites != null ? rooms.bookSprites.bagIcon : null;
        Image bagGlow = Box("BagGlow", root, HeroAura.GlowSprite, 252f, 22f, 86f, 86f, Image.Type.Simple);
        bagGlow.color = new Color(1f, 0.8f, 0.45f, 0.35f);
        Image bag = Box("Bayong", root, bagSprite, 252f, 26f, 54f, 62f, Image.Type.Simple);
        bag.preserveAspect = true;
        bag.raycastTarget = true;
        UnityEngine.UI.Button bagButton = bag.gameObject.AddComponent<UnityEngine.UI.Button>();
        bagButton.navigation = new UnityEngine.UI.Navigation { mode = UnityEngine.UI.Navigation.Mode.None };
        bagButton.onClick.AddListener(() =>
        {
            PlayerGear gear = FindAnyObjectByType<PlayerGear>();
            if (gear != null && Time.timeScale > 0f && !MagicBook.IsOpen) gear.OpenBag();
        });
        Image bagKey = Box("BagKey", root, HeroAura.GlowSprite, 230f, -6f, 30f, 30f, Image.Type.Simple);
        bagKey.color = new Color(0.05f, 0.05f, 0.1f, 0.9f);
        Text("BagKeyText", root, 17f, Color.white, 230f, -6f, 26f, 26f).text = "I";

        // Q and E sit in the bottom-left corner; the potion slots continue the same row.
        RectTransform bottom = new GameObject("BottomCorner", typeof(RectTransform)).GetComponent<RectTransform>();
        bottom.SetParent(canvasObject.transform, false);
        bottom.anchorMin = bottom.anchorMax = Vector2.zero;
        bottom.anchoredPosition = Vector2.zero;
        bottom.sizeDelta = Vector2.zero;

        slotQ = Slot(bottom, "Q", hero.skillQ, 62f, heroNumber, true);
        slotE = Slot(bottom, "E", hero.skillE, 160f, heroNumber, false);

        // Timers.
        if (heroNumber == 1)
        {
            slotE.timeLeft = () => select.shield.TimeLeft;
        }
        else if (heroNumber == 2)
        {
            slotQ.timeLeft = () => select.pintadosSkill.TimeLeft;
            slotE.timeLeft = () => PoisonZone.TimeLeft;
        }
        else
        {
            slotQ.timeLeft = () => select.babaylanSkill != null ? select.babaylanSkill.TimeLeft : 0f;
            slotE.isOn = () => select.summonPet.HasPet;
            slotE.timeLeft = () => AnitoAlly.Current != null ? AnitoAlly.Current.UltimateLeft : 0f;   // ultimate cooldown
        }

        splash = canvasObject.AddComponent<SkillSplash>();
        // The flying sword only suits Bagani; on Pintados / Babaylan it read as a big arrow behind the face.
        splash.Setup(panelSprite, ribbonSprite, heroNumber == 1 ? swordSprite : null);
    }

    private Image Bar(RectTransform root, float y, Color color, out TextMeshProUGUI label)
    {
        Image frame = Box("Bar", root, barSprite, 66f, y, 250f, 46f, Image.Type.Sliced);
        frame.pixelsPerUnitMultiplier = 1.1f;

        Image fill = Box("Fill", root, barFillSprite, 66f, y + 2f, FillWidth, 22f, Image.Type.Filled);
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        fill.fillAmount = 0f;
        fill.color = color;

        label = Text("Label", root, 18f, Color.white, 66f, y + 2f, FillWidth, 24f);
        return fill;
    }

    private SkillSlot Slot(RectTransform root, string key, SkillInfo info, float x, int heroNumber, bool q)
    {
        SkillSlot slot = new SkillSlot { info = info, cost = Cost(select, heroNumber, q) };

        slot.back = Box("Skill" + key, root, skillSlotSprite, x, PotionBar.RowY, 84f, 84f, Image.Type.Simple);
        slot.box = slot.back.rectTransform;

        slot.icon = Box("Icon", slot.box, info.icon, 0f, 3f, 48f, 48f, Image.Type.Simple);
        slot.icon.preserveAspect = true;

        slot.dark = Box("Timer", slot.box, barFillSprite, 0f, 4f, 66f, 64f, Image.Type.Filled);
        slot.dark.fillMethod = Image.FillMethod.Radial360;
        slot.dark.fillOrigin = (int)Image.Origin360.Top;
        slot.dark.fillAmount = 0f;
        slot.dark.color = new Color(0f, 0f, 0f, 0.55f);

        TextMeshProUGUI keyText = Text("Key", slot.box, 24f, Color.white, -24f, 26f, 28f, 28f);
        keyText.text = key;

        slot.chip = Box("StatusChip", root, UIKit.Pill, x, PotionBar.RowY - 55f, 88f, 22f, Image.Type.Sliced);
        slot.status = Text("Status", root, 14f, Color.white, x, PotionBar.RowY - 54f, 84f, 20f);
        slot.status.fontStyle = FontStyles.Bold;
        return slot;
    }

    private static Image Box(string name, Transform parent, Sprite sprite, float x, float y, float width, float height, Image.Type type)
    {
        Image image = RoomIntro.NewImage(name, parent, sprite);
        image.type = type;
        RoomIntro.Place(image.rectTransform, new Vector2(x, y), new Vector2(width, height));
        return image;
    }

    private static TextMeshProUGUI Text(string name, Transform parent, float fontSize, Color color, float x, float y, float width, float height)
    {
        TextMeshProUGUI text = RoomIntro.NewText(name, parent, color, fontSize);
        text.fontSizeMin = 10f;
        RoomIntro.Place(text.rectTransform, new Vector2(x, y), new Vector2(width, height));
        return text;
    }
}
