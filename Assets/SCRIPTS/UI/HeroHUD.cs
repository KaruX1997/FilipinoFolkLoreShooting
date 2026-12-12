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
        public float longest;                 // the timer's starting value
    }

    private CharacterSelectManager select;
    private HeroInfo hero;
    private PlayerHealth health;
    private PlayerEnergy energy;
    private PlayerCurrency currency;
    private PlayerHUD oldHud;
    private GameObject canvasObject;
    private SkillSplash splash;
    private Image hpFill, energyFill;
    private TextMeshProUGUI hpText, energyText, goldText, placeText, statsText;
    private PlayerStats stats;
    private SkillSlot slotQ, slotE;

    private static HeroHUD instance;

    void Awake()
    {
        instance = this;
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

        SkillSlot slot = key == KeyCode.Q ? instance.slotQ : instance.slotE;
        instance.splash.Play(instance.hero.portrait, name ?? slot.info.skillName);
        slot.box.localScale = Vector3.one * 1.25f;
    }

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
            default: return q ? m.babaylanSkill.skillManaCost : m.summonPet.skillManaCost;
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
        if (stats != null) statsText.text = "STR " + stats.strength + "  INT " + stats.intelligence + "  DEX " + stats.dexterity;
        placeText.text = oldHud.dungeonText.text + "   |   " + oldHud.roomText.text + "";

        UpdateWeaponQ();
        UpdateSlot(slotQ);
        UpdateSlot(slotE);
    }

    // Slides smoothly to the new value.
    private static void SetBar(Image fill, float value)
    {
        fill.fillAmount = Mathf.Lerp(fill.fillAmount, Mathf.Clamp01(value), Time.unscaledDeltaTime * 10f);
    }

    private void UpdateSlot(SkillSlot slot)
    {
        slot.box.localScale = Vector3.Lerp(slot.box.localScale, Vector3.one, Time.unscaledDeltaTime * 8f);

        float left = slot.timeLeft != null ? slot.timeLeft() : 0f;
        bool on = slot.isOn != null && slot.isOn();
        bool canCast = energy.currentEnergy >= slot.cost;

        // While active: a shadow sweeps around the icon and the seconds count down.
        slot.longest = left > 0f ? Mathf.Max(slot.longest, left) : 0f;
        slot.dark.fillAmount = left > 0f ? 1f - left / slot.longest : 0f;

        bool active = left > 0f || on;
        slot.back.color = active ? new Color(1f, 0.9f, 0.4f, 1f) : canCast ? Color.white : new Color(0.5f, 0.5f, 0.5f, 1f);
        slot.icon.color = active || canCast ? Color.white : new Color(1f, 1f, 1f, 0.45f);
        slot.status.text = left > 0f ? left.ToString("0.0") + "s" : on ? "ACTIVE" : canCast ? "READY" : "NEED " + slot.cost;
        slot.status.color = active ? new Color(1f, 0.9f, 0.4f, 1f) : canCast ? new Color(0.7f, 1f, 0.7f, 1f) : new Color(1f, 0.6f, 0.6f, 1f);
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

        // Stage and room, on a dark strip under the panel.
        Image strip = Box("Strip", root, null, 0f, -92f, 400f, 30f, Image.Type.Simple);
        strip.color = new Color(0.1f, 0.1f, 0.14f, 0.75f);
        placeText = Text("Place", root, 18f, Color.white, 0f, -92f, 390f, 26f);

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
            slotE.isOn = () => select.summonPet.HasPet;
        }

        splash = canvasObject.AddComponent<SkillSplash>();
        splash.Setup(panelSprite, ribbonSprite, swordSprite);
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

        slot.status = Text("Status", root, 17f, Color.white, x, PotionBar.RowY - 55f, 96f, 24f);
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
