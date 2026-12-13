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
        if (selected || HeroInfoPopup.IsOpen) return;

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SelectBagani();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SelectPintados();
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SelectBabaylan();
        }
    }

    // Called by the hero cards' Buttons on the select screen (1 = Bagani, 2 = Pintados,
    // 3 = Babaylan) — the same picks as pressing the number keys.
    public void SelectHero(int heroNumber)
    {
        if (selected) return;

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
