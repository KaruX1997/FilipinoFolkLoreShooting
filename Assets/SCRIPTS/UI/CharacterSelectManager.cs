using UnityEngine;
using UnityEngine.UI;

public class CharacterSelectManager : MonoBehaviour
{
    public GameObject selectPanel;
    public PlayerShield shield;
    public PintadosSkill pintadosSkill;
    public BabaylanSkill babaylanSkill;
    public PoisonThrowSkill poisonThrow;
    public SummonPetSkill summonPet;
    public RoomManager roomManager;
    public PlayerHUD playerHUD;

    // Swapped per character so the held weapon prop matches who you picked.
    public SpriteRenderer weaponVisual;
    public Sprite baganiWeaponSprite;
    public Sprite pintadosWeaponSprite;
    public Sprite babaylanWeaponSprite;

    // Only Bagani carries a shield.
    public GameObject shieldProp;

    // Bagani doesn't fire projectiles at all — he swings his sword via MeleeAttack instead
    // of PlayerShooter. baganiWeapon is only used to label the HUD ("Weapon: Sword Slash").
    public PlayerShooter shooter;
    public MeleeAttack meleeAttack;
    public BulletPool baganiWeapon;

    public PlayerEnergy energy;

    [System.Serializable]
    public class HeroStats
    {
        public float maxEnergy = 100f;
        public string energyLabel = "Energy";
        public int maxHealth = 100;
        [Range(0f, 1f)] public float armorBlockChance = 0f;
    }

    // Edit these directly in the Inspector to tune each hero independently —
    // Bagani's shield + special slash both draw from energy, so he gets the biggest pool.
    public HeroStats baganiStats = new HeroStats { maxEnergy = 200f, energyLabel = "Energy", maxHealth = 10, armorBlockChance = 0.25f };
    public HeroStats pintadosStats = new HeroStats { maxEnergy = 100f, energyLabel = "Energy", maxHealth = 7 };
    public HeroStats babaylanStats = new HeroStats { maxEnergy = 100f, energyLabel = "Mana", maxHealth = 6 };

    // Bagani's painted rig. Picking him hides the placeholder block-body and shows this
    // rig instead, then points the walk animation + hand-held props at its limbs.
    [Header("Bagani painted rig")]
    public GameObject baganiRig;
    public SpriteRenderer defaultBody;
    public GameObject[] defaultRigParts;
    public PlayerWalkAnimator walkAnimator;
    public Transform baganiLeftLeg;
    public Transform baganiRightLeg;
    public Transform baganiLeftArm;
    public Transform baganiRightArm;
    public Transform baganiLeftHand;
    public Transform baganiRightHand;
    public PropFollowHand weaponFollow;
    public PropFollowHand shieldFollow;

    // Pixel-art sprites from the Game Sprite pack (Archer / Monk .aseprite dragged under
    // Player, each with a HeroSpriteAnimator). Hidden until their hero is picked.
    [Header("Pixel-art hero sprites")]
    public GameObject baganiSprite;     // the pack's blue Warrior (replaces the painted rig)
    public GameObject pintadosSprite;
    public GameObject babaylanSprite;

    // Babaylan's own starting weapon (Fire Bolt), so she doesn't share Pintados' gun.
    public BulletPool babaylanWeapon;

    // Pintados' own starting weapon (arrows from the Archer sprite pack).
    public BulletPool pintadosWeapon;

    // The left-side panel, the "?" pop-ups and the skill splash cards.
    public HeroHUD heroHUD;

    private bool selected;

    private static bool IsPartOf(Transform t, GameObject hero) =>
        hero != null && (t.IsChildOf(hero.transform) || hero.transform.IsChildOf(t));

    void Start()
    {
        // Hero card lines from HeroTexts (the scene's copy can be stale).
        string[] cards = { "HeroCard_Bagani", "HeroCard_Pintados", "HeroCard_Babaylan" };
        for (int i = 0; i < cards.Length; i++)
        {
            GameObject card = GameObject.Find(cards[i]);
            Transform desc = card != null ? card.transform.Find("Description") : null;
            TMPro.TextMeshProUGUI text = desc != null ? desc.GetComponent<TMPro.TextMeshProUGUI>() : null;
            if (text != null) text.text = HeroTexts.All[i].card;
        }
        if (baganiSprite != null) baganiSprite.SetActive(false);
        if (pintadosSprite != null) pintadosSprite.SetActive(false);
        if (babaylanSprite != null) babaylanSprite.SetActive(false);

        // Old hero sprites still parked under the Player (e.g. the Monk the girl replaced) stay hidden,
        // so they never stack on top of the chosen hero.
        if (energy != null)
        {
            foreach (HeroSpriteAnimator old in energy.GetComponentsInChildren<HeroSpriteAnimator>(true))
            {
                if (!IsPartOf(old.transform, baganiSprite) && !IsPartOf(old.transform, pintadosSprite) && !IsPartOf(old.transform, babaylanSprite))
                    old.gameObject.SetActive(false);
            }
        }

        if (heroHUD != null)
        {
            heroHUD.HideOldHud(playerHUD, energy != null ? energy.GetComponent<PlayerHealth>() : null);
            AddQuestionMark("HeroCard_Bagani", 1);
            AddQuestionMark("HeroCard_Pintados", 2);
            AddQuestionMark("HeroCard_Babaylan", 3);
        }
        ApplyLocks();

        // The title screen comes first (once per Play; not after a retry or a NEW RUN reload).
        if (TitleScreen.ShouldShow) TitleScreen.Show(FindAnyObjectByType<RoomManager>(), heroHUD);
    }

    // Locked heroes (HeroUnlocks): the card goes dark, its button stops working and a lock plate says
    // which stage unlocks it.
    // Small "DEV MODE" chip in the top-right corner of the hero select while developer mode is on.
    private GameObject devChip;
    private void ShowDevChip()
    {
        if (devChip != null) Destroy(devChip);
        if (!DevMode.On || selectPanel == null) return;
        Image chip = UIKit.Chip(selectPanel.transform, "DEV MODE  (K)", Vector2.zero, new Vector2(150f, 24f), new Color(0.55f, 0.2f, 0.7f, 1f), 13f);
        RectTransform rt = chip.rectTransform;
        rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-90f, -20f);
        devChip = chip.gameObject;
    }

    private void ApplyLocks()
    {
        ShowDevChip();
        string[] cards = { "HeroCard_Bagani", "HeroCard_Pintados", "HeroCard_Babaylan" };
        for (int i = 0; i < cards.Length; i++)
        {
            int hero = i + 1;
            Transform card = selectPanel != null ? selectPanel.transform.Find(cards[i]) : null;
            if (card == null || HeroUnlocks.IsUnlocked(hero)) continue;

            Button button = card.GetComponent<Button>();
            if (button != null) button.interactable = false;
            Transform infoButton = card.Find("InfoButton");
            foreach (Graphic g in card.GetComponentsInChildren<Graphic>(true))
            {
                if (infoButton != null && g.transform.IsChildOf(infoButton)) continue;   // the "?" stays bright
                Color c = g.color;
                bool portrait = g.transform.name == "Portrait" || (g.transform.parent != null && g.transform.parent.name == "Portrait");
                g.color = portrait ? new Color(0.04f, 0.03f, 0.06f, c.a) : new Color(c.r * 0.45f, c.g * 0.42f, c.b * 0.5f, c.a);
            }

            Image shade = RoomIntro.NewImage("LockShade", card, UIKit.Gradient(new Color(0.08f, 0.04f, 0.12f, 0.35f), new Color(0.05f, 0.02f, 0.05f, 0.75f), false, 4f));
            shade.type = Image.Type.Sliced;
            RoomIntro.Stretch(shade.rectTransform);
            shade.raycastTarget = false;

            GameObject plate = new GameObject("LockPlate", typeof(RectTransform));
            plate.transform.SetParent(card, false);
            RectTransform pr = (RectTransform)plate.transform;
            pr.anchorMin = new Vector2(0.06f, 0.36f);
            pr.anchorMax = new Vector2(0.94f, 0.62f);
            pr.offsetMin = pr.offsetMax = Vector2.zero;
            Image back = plate.AddComponent<Image>();
            back.sprite = UIKit.Gradient(new Color(0.5f, 0.1f, 0.12f, 0.95f), new Color(0.16f, 0.02f, 0.04f, 0.95f), false, 8f);
            back.type = Image.Type.Sliced;
            back.raycastTarget = false;
            TMPro.TextMeshProUGUI label = RoomIntro.NewText("Lock", plate.transform, UIKit.Gold, 22f);
            label.text = "<b>LOCKED</b>\n<size=70%><color=#FFF0D0>Reach Stage " + HeroUnlocks.StageFor(hero) + " to unlock</color></size>";
            label.alignment = TMPro.TextAlignmentOptions.Center;
            RoomIntro.Stretch(label.rectTransform);
            if (infoButton != null) infoButton.SetAsLastSibling();   // "?" still readable
        }
    }

    private bool Locked(int hero)
    {
        if (HeroUnlocks.IsUnlocked(hero) || StageRetry.Pending) return false;
        GameAudio.Play(Sfx.ShieldBlock, 0.5f, 0.55f, 0.2f);
        return true;
    }

    // Puts a "?" button on the top-right corner of a hero card.
    private void AddQuestionMark(string cardName, int heroNumber)
    {
        Transform cardTransform = selectPanel != null ? selectPanel.transform.Find(cardName) : null;
        if (cardTransform == null) return;

        Image badge = RoomIntro.NewImage("InfoButton", cardTransform, heroHUD.questionSprite);
        badge.preserveAspect = true;
        badge.raycastTarget = true;
        RectTransform rt = badge.rectTransform;
        rt.anchorMin = new Vector2(0.82f, 0.86f);
        rt.anchorMax = new Vector2(1.08f, 1.06f);
        rt.offsetMin = rt.offsetMax = Vector2.zero;

        TMPro.TextMeshProUGUI mark = RoomIntro.NewText("Mark", badge.transform, Color.white, 40f);
        mark.text = "?";
        RoomIntro.Stretch(mark.rectTransform);

        badge.gameObject.AddComponent<Button>().onClick.AddListener(() => HeroInfoPopup.Open(this, heroHUD, heroNumber));
    }

    void Update()
    {
        // Retry after dying (Room/StageRetry): pick the same hero again by itself.
        if (!selected && StageRetry.Pending) { SelectHero(StageRetry.Hero); return; }
        if (selected || HeroInfoPopup.IsOpen || TitleScreen.IsOpen) return;

        // Presentation helper (MacBook-friendly, no F keys): U unlocks every hero, L = fresh player, only
        // Pintados (reloads the select screen).
        // K = developer mode on/off (Stage Gate SHRINE button + shrine debug key).
        if (Input.GetKeyDown(KeyCode.K))
        {
            DevMode.Toggle();
            GameAudio.Play(DevMode.On ? Sfx.Sparkle : Sfx.Door, 0.8f);
            ShowDevChip();
            return;
        }

        if (Input.GetKeyDown(KeyCode.U) || Input.GetKeyDown(KeyCode.L))
        {
            if (Input.GetKeyDown(KeyCode.U)) HeroUnlocks.SetAllUnlocked(true);
            else HeroUnlocks.ResetToFresh();
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
            return;
        }

        if (Input.GetKeyDown(KeyCode.Alpha1)) SelectHero(1);
        else if (Input.GetKeyDown(KeyCode.Alpha2)) SelectHero(2);
        else if (Input.GetKeyDown(KeyCode.Alpha3)) SelectHero(3);
    }

    // Called by the hero cards' Buttons on the select screen (1 = Bagani, 2 = Pintados,
    // 3 = Babaylan) — the same picks as pressing the number keys.
    public void SelectHero(int heroNumber)
    {
        if (selected || Locked(heroNumber)) return;

        if (heroNumber == 1) SelectBagani();
        else if (heroNumber == 2) SelectPintados();
        else if (heroNumber == 3) SelectBabaylan();
    }

    private void SelectBagani()
    {
        SetEnabled(shield, true);
        SetEnabled(pintadosSkill, false);
        SetEnabled(babaylanSkill, false);
        SetEnabled(poisonThrow, false);
        SetEnabled(summonPet, false);
        SetEnabled(shooter, false);
        SetEnabled(meleeAttack, true);
        SetWeaponSprite(baganiWeaponSprite);
        ApplyStats(baganiStats);

        // The Warrior sprite has its own sword and shield; the old painted rig is the fallback.
        if (baganiSprite != null)
        {
            SetShieldPropVisible(false);
            ShowHeroSprite(baganiSprite);
        }
        else
        {
            SetShieldPropVisible(true);
            ShowBaganiRig();
        }

        // shooter stays disabled (never fires), but still labels the HUD correctly.
        if (shooter != null && baganiWeapon != null)
        {
            shooter.weapons = new BulletPool[] { baganiWeapon };
        }

        ConfirmSelection(1);
    }

    private void SelectPintados()
    {
        SetEnabled(shield, false);
        SetEnabled(pintadosSkill, true);
        SetEnabled(babaylanSkill, false);
        SetEnabled(poisonThrow, true);
        SetEnabled(summonPet, false);
        SetEnabled(shooter, true);
        SetEnabled(meleeAttack, false);
        SetWeaponSprite(pintadosWeaponSprite);
        SetShieldPropVisible(false);
        ApplyStats(pintadosStats);
        ShowHeroSprite(pintadosSprite);

        if (shooter != null && pintadosWeapon != null)
        {
            shooter.weapons = new BulletPool[] { pintadosWeapon };
        }

        ConfirmSelection(2);
    }

    private void SelectBabaylan()
    {
        SetEnabled(shield, false);
        SetEnabled(pintadosSkill, false);
        SetEnabled(babaylanSkill, true);
        SetEnabled(poisonThrow, false);
        SetEnabled(summonPet, true);
        SetEnabled(shooter, true);
        SetEnabled(meleeAttack, false);
        SetWeaponSprite(babaylanWeaponSprite);
        SetShieldPropVisible(false);
        ApplyStats(babaylanStats);
        ShowHeroSprite(babaylanSprite);

        if (shooter != null && babaylanWeapon != null)
        {
            shooter.weapons = new BulletPool[] { babaylanWeapon };
        }

        ConfirmSelection(3);
    }

    private void SetEnabled(Behaviour skill, bool isEnabled)
    {
        if (skill != null)
        {
            skill.enabled = isEnabled;
        }
    }

    private void SetWeaponSprite(Sprite sprite)
    {
        if (weaponVisual != null && sprite != null)
        {
            weaponVisual.sprite = sprite;
        }
    }

    private void SetShieldPropVisible(bool isVisible)
    {
        if (shieldProp != null)
        {
            shieldProp.SetActive(isVisible);
        }
    }

    private void ShowBaganiRig()
    {
        if (baganiRig == null) return;

        baganiRig.SetActive(true);
        HideDefaultBody();

        if (walkAnimator != null)
        {
            walkAnimator.leftLeg = baganiLeftLeg;
            walkAnimator.rightLeg = baganiRightLeg;
            walkAnimator.leftArm = baganiLeftArm;
            walkAnimator.rightArm = baganiRightArm;
        }

        if (weaponFollow != null) weaponFollow.target = baganiRightHand;
        if (shieldFollow != null) shieldFollow.target = baganiLeftHand;
    }

    // Swaps the placeholder block-body for a pixel-art sprite hero. Does nothing if the
    // sprite isn't assigned yet, so the old body still shows instead of an empty Player.
    private void ShowHeroSprite(GameObject heroSprite)
    {
        if (heroSprite == null) return;

        heroSprite.SetActive(true);
        HideDefaultBody();

        // The sprite has its own weapon (bow / staff) and animations, so the placeholder
        // held-weapon prop and the limb-swing animator aren't needed.
        if (weaponVisual != null) weaponVisual.enabled = false;
        if (walkAnimator != null) walkAnimator.enabled = false;
    }

    private void HideDefaultBody()
    {
        if (defaultBody != null)
        {
            defaultBody.enabled = false;
        }

        foreach (GameObject part in defaultRigParts)
        {
            if (part != null) part.SetActive(false);
        }
    }

    private void ApplyStats(HeroStats stats)
    {
        if (energy != null)
        {
            energy.maxEnergy = stats.maxEnergy;
            energy.currentEnergy = stats.maxEnergy;
        }

        SetEnergyLabel(stats.energyLabel);

        PlayerHealth health = energy != null ? energy.GetComponent<PlayerHealth>() : FindFirstObjectByType<PlayerHealth>();
        if (health != null)
        {
            health.SetMaxHealth(stats.maxHealth);
            health.armorBlockChance = stats.armorBlockChance;
        }
    }

    private void SetEnergyLabel(string label)
    {
        if (playerHUD != null)
        {
            playerHUD.energyLabel = label;
        }
    }

    public int HeroNumber { get; private set; }

    private void ConfirmSelection(int heroNumber)
    {
        selected = true;
        HeroNumber = heroNumber;
        if (heroHUD != null) heroHUD.Show(this, heroNumber);

        if (selectPanel != null)
        {
            selectPanel.SetActive(false);
        }

        if (roomManager != null)
        {
            roomManager.BeginRun();
        }
    }
}
