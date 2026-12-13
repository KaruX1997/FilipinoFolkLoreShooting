using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[System.Serializable]
public class RoomConfig
{
    public string roomName = "Room";
    public int enemyCount = 5;
    public Vector2 spawnAreaMin = new Vector2(-8f, -4f);
    public Vector2 spawnAreaMax = new Vector2(8f, 4f);
    public Color groundColor = Color.white;

    // Interior width/height of this room's playable space; the walls resize to fit it,
    // so different RoomConfigs can be genuinely different shapes, not just recolored.
    public Vector2 roomSize = new Vector2(18f, 10f);

    // Optional floor tile, used only when the stage itself has no groundSprite.
    public Sprite groundSprite;
}

// What enemies drop, and the potions sold in the Shop.
[System.Serializable]
public class DropSettings
{
    public Sprite energySprite;
    public float energyPerDrop = 12f;

    // Chance a kill drops energy instead of gold. Higher when you're nearly out of energy.
    [Range(0f, 1f)] public float energyChance = 0.5f;
    [Range(0f, 1f)] public float lowEnergyChance = 0.75f;
    [Range(0f, 1f)] public float lowEnergyBelow = 0.3f;

    // A boss drops energy each time it loses this part of its HP.
    [Range(0.05f, 1f)] public float bossEnergyEvery = 0.25f;

    [Header("Shop potions (sizes, amounts and prices: Items/PotionTiers.cs)")]
    [Tooltip("Mini, Greater, Large, Full")] public Sprite[] healthPotionTiers;
    [Tooltip("Mini, Greater, Large, Full")] public Sprite[] spiritPotionTiers;
    [Tooltip("Mini, Greater, Large, Full")] public Sprite[] lunasPotionTiers;
    [Tooltip("Mini, Greater, Large, Full")] public Sprite[] speedPotionTiers;

    [Header("Stat potions (permanent for the run; amounts + prices: Items/PotionTiers.cs)")]
    [Tooltip("Small, Medium, Large (black)")] public Sprite[] strPotionTiers;
    [Tooltip("Small, Medium, Large (blue)")] public Sprite[] intPotionTiers;
    [Tooltip("Small, Medium, Large (white)")] public Sprite[] dexPotionTiers;
    public Sprite[] shopkeeperFrames;
}

// Frame sets for the villagers in start camps (one set is picked per villager).
[System.Serializable]
public class VillagerLooks
{
    public Sprite[] idle;
    public Sprite[] walk;
    public Sprite[] workIdle;      // e.g. a pawn holding an axe
    public Sprite[] workWalk;
    public Sprite[] work;          // chopping
    public Sprite[] carryIdle;     // e.g. carrying wood / meat
    public Sprite[] carryWalk;
}

// One stage of the run (the code still calls it a "dungeon"). Each stage is:
// Start room -> roomsBeforeBoss rooms picked through portals -> Boss room.
[System.Serializable]
public class DungeonConfig
{
    public string dungeonName = "Stage";
    public int roomsBeforeBoss = 4;

    // Last stage of a chapter: its boss is the chapter boss (e.g. Kapre).
    public bool isChapterBoss = false;

    public float enemyHealthMultiplier = 1f;
    public float enemyDamageMultiplier = 1f;

    // Leave empty to use the Spawner's default enemy and RoomManager's default boss.
    public GameObject enemyPrefab;
    public GameObject bossPrefab;

    [Tooltip("More normal monsters, mixed in with enemyPrefab (each enemy picks one at random).")]
    public GameObject[] extraEnemyPrefabs;
    [Tooltip("This stage's own Elite (mini-boss). Empty = a big tinted copy of the normal enemy.")]
    public GameObject elitePrefab;
    [Tooltip("Monsters that stand with the boss in its room (e.g. stage 1's boss as small helpers). Empty = the normal mix.")]
    public GameObject[] bossHelperPrefabs;
    [Tooltip("Monsters that stand with the Elite in its room. Empty = the normal mix.")]
    public GameObject[] eliteHelperPrefabs;
    [Tooltip("Spawned ON TOP of the normal monsters (random safe spots): every normal fight room / the Elite room / the Boss room.")]
    public GameObject[] extraFightMonsters;
    public GameObject[] extraEliteMonsters;
    public GameObject[] extraBossMonsters;

    [Header("Map size (bigger = more walking and exploring)")]
    [Tooltip("Fight rooms are this many times bigger (1.8 = 80% wider and taller). Boss rooms grow half as much.")]
    public float roomSizeMultiplier = 1f;
    public float enemyCountMultiplier = 1f;

    [Header("Hazards lying around this stage's fight rooms")]
    public FieldHazard[] hazards;
    public int hazardsPerRoom = 0;
    public Color hazardTint = Color.white;

    [Header("Life: ambient motes, a busier start camp")]
    public AmbientKind ambient = AmbientKind.None;
    public int ambientCount = 0;
    public Color ambientColor = new Color(1f, 0.95f, 0.5f, 1f);
    [Tooltip("This stage's start camp props (houses, carts...). Empty = RoomManager's startRoomDecorations.")]
    public GameObject[] startRoomDecorations;
    public int startRoomDecorationCount = 0;
    public int villagers = 0;
    [Tooltip("The same prop may appear this many times per room (0 = RoomManager's maxSameDecorationPerRoom).")]
    public int maxSameDecoration = 0;

    [Header("River (fight rooms)")]
    [Header("Hand-made rooms (Room/RoomBlueprints): which prefab for each piece. Empty = random rooms.")]
    public RoomKit kit;

    [Range(0f, 1f)] public float riverChance = 0f;   // chance a fight room has a river + bridge
    public Sprite bridgeSprite;                      // Bridge_Wood / Rope / StoneBlue / StoneOrange / White
    public Color waterTint = Color.white;            // tint the water (murky, glowing, lava...)

    [Header("Look of this stage (later stages = creepier)")]
    public Sprite groundSprite;
    public Color groundTint = Color.white;
    public Color wallTint = Color.white;
    public Color decorationTint = Color.white;

    // Props scattered in this stage's rooms. Empty = RoomManager's default decorations.
    public GameObject[] decorationPrefabs;
    public int decorationsPerRoom = 8;

    // Global Light 2D color/brightness. Lower = darker stage.
    public Color lightColor = Color.white;
    public float lightIntensity = 1f;

    // A light that follows the player. Radius 0 = no lantern.
    public float lanternRadius = 0f;
    public Color lanternColor = new Color(1f, 0.85f, 0.6f, 1f);
    public float lanternIntensity = 0.8f;

    // Drifting fog banks over the fight rooms (Room/DriftingFog): the creepy mood without darkness.
    // 0 = none. The colour's alpha is how thick each bank is (keep it low so monsters stay visible).
    public int fogBanks = 0;
    public Color fogColor = new Color(0.8f, 0.85f, 0.9f, 0.22f);

    public Color cameraBackground = new Color(0.19f, 0.3f, 0.47f, 1f);
}

// The run's brain. Every room is its own closed box, built far away from the last one.
// After a room is cleared, 2-3 portals appear near its right wall (see PathRules);
// standing in one builds the room of that portal's type, TELEPORTS the player (and pet)
// into it, and deletes the old room. After the boss, a portal leads to the next stage.
public class RoomManager : MonoBehaviour
{
    public RoomConfig[] roomConfigs;
    public DungeonConfig[] dungeons;
    public PathRules pathRules = new PathRules();

    public Spawner spawner;
    public SpriteRenderer ground;
    public GameObject roomClearedPanel;

    // Off = no banner between rooms; only the stage-clear banner shows once the whole
    // stage (including its boss) is beaten. Tick it to bring the per-room banner back.
    public bool showRoomClearedBanner = false;
    public GameObject lootBoxPrefab;

    public Transform wallTop;
    public Transform wallBottom;
    public Transform wallLeft;
    public Transform wallRight;
    public float wallThickness = 0.5f;

    // Rooms are separate places: each new room is built this far to the right of the last
    // one, so you can never see or walk into a neighbouring room.
    public float roomSpacing = 60f;

    // Kept for old scene data; no longer used (rooms don't touch anymore).
    public float roomGap = 0f;

    // Old single door between rooms. Portals replaced it; it stays hidden.
    public GameObject door;
    public SpriteRenderer doorSprite;
    public Color doorColor = new Color(0.2f, 0.9f, 0.9f, 1f);
    public Color portalColor = new Color(0.6f, 0.2f, 0.9f, 1f);

    // Handed to each spawned LootBox: BulletPool weapons live in the scene (not as
    // prefab assets), so LootBox.prefab itself can't hold a reference to them.
    public BulletPool[] weaponRewards;

    public GameObject bossPrefab;
    public Vector3 bossSpawnOffset = new Vector3(0f, 2f, 0f);
    public Color bossRoomColor = new Color(0.2f, 0.05f, 0.08f, 1f);
    public Vector2 bossRoomSize = new Vector2(20f, 11f);
    public GameObject dungeonCompletePanel;
    public GameObject runCompletePanel;

    // The safe room at the start of every stage (no enemies, portals open right away).
    public Vector2 baseRoomSize = new Vector2(10f, 8f);
    public Color baseRoomColor = new Color(0.35f, 0.25f, 0.15f, 1f);

    // Optional floor tiles for the base and boss rooms, used when a stage has no groundSprite.
    public Sprite baseRoomGroundSprite;
    public Sprite bossRoomGroundSprite;

    // Purely visual props (bushes, rocks, trees) scattered around each room. No colliders,
    // so they never block movement or bullets. Stages can override this list.
    public GameObject[] decorationPrefabs;
    public int decorationsPerRoom = 8;
    public int bossRoomDecorations = 4;

    // Keeps decorations away from the walls so they don't hide them.
    public float decorationEdgeMargin = 1.5f;

    // The same prop appears at most this many times in one room, so rooms don't look copy-pasted.
    public int maxSameDecorationPerRoom = 2;

    // Special rooms have their own look: blue camp (start), yellow market (shop), gold (treasure).
    public GameObject[] startRoomDecorations;
    [Header("Living rooms (ambient motes, villagers)")]
    public Sprite ambientSprite;     // a small soft dot (fireflies, spores, embers, snow)
    public Sprite leafSprite;        // falling leaves
    public VillagerLooks villagerLooks = new VillagerLooks();

    [Header("River art (Tools/river_art.py)")]
    public Sprite[] riverWater;       // flowing water frames
    public Sprite riverBank;
    public GameObject[] riverRocks;   // animated rocks in the current

    private Rect? currentRiver;       // room-local, so props and hazards keep out of the water
    [Tooltip("Stage 1's start room has a shopkeeper, so you can buy potions before room 1.")]
    public bool startRoomShop = false;   // camps have no shop any more: the shop is only in the SHRINE (user, 2026-12-13)
    [Tooltip("A gate in every start room: pick any stage (and its Fight / Elite / Boss room) to visit.")]
    public bool showStageGate = true;
    public Sprite stageGateSprite;
    [Tooltip("The SHRINE side room drawn as one picture (Room/HubLayout). Empty = the old shrine + shopkeeper room.")]
    public Sprite hubRoomSprite;
    [Tooltip("The 9 camp pictures in CampLayout.All order (Forest Hut ... Dragon's Castle). Empty = old tiled camp.")]
    public Sprite[] campSprites;
    // Props the sprite camps (Room/SpriteCamp, stages 1-4) are built from, looked up by prefab name.
    public GameObject[] campKit;
    // Seamless floors + wall panels for the sprite camps (sprite2/environment/CampTiles), looked up by sprite name.
    public Sprite[] campTiles;
    [Tooltip("One environment picture per stage (stage 1 first) for the magic book's MAPA page.")]
    public Sprite[] stageMapSprites;
    public Sprite storageChestSprite;
    [Tooltip("Crystal currency icon (mineral sprite).")]
    public Sprite crystalSprite;
    [Tooltip("Hiyas gem icons, same order as GearForge.GemElements (Fire, Ice, Lightning, Poison, Water, Wind, Earth, Light, Dark, Death, Blood, Spirit).")]
    public Sprite[] gemSprites;
    [Tooltip("Castle-pack pieces: stairs out of fight rooms, treasure room dais/chest/crystals/braziers (Room/StageTheme).")]
    public StageArt stageArt;
    public float stageGateScale = 1f;
    public int startRoomDecorationCount = 3;
    public GameObject[] shopRoomDecorations;
    public int shopRoomDecorationCount = 4;
    public GameObject[] treasureRoomDecorations;
    public int treasureRoomDecorationCount = 4;

    // Enemies never spawn closer than this (sideways) to where the player arrives.
    public float entrySafeDistance = 3.5f;

    [Header("Room types")]
    // Loot boxes lying around in fight rooms. 0 = none.
    [Range(0f, 1f)] public float combatLootBoxChance = 0f;

    // Off = boss and treasure rewards never offer a new weapon, weapon damage or attack speed.
    public bool weaponBuffRewards = false;

    [Header("Enemy drops and potions")]
    public DropSettings drops = new DropSettings();

    [Tooltip("Icons for random gear drops (Elite, Boss, Treasure room).")]
    public GearIcons gearIcons = new GearIcons();

    [Tooltip("Slash and burst sprites for the Q skills of special swords and bows.")]
    public SkillEffects skillEffects = new SkillEffects();

    // Beating a boss heals this part of max HP (0.5 = half).
    [Range(0f, 1f)] public float bossHealPercent = 0.5f;   // also after an Elite
    [Range(0f, 1f)] public float bigFightEnergyPercent = 0.3f;   // energy/mana back after an Elite or Boss
    [Tooltip("STAGE CLEAR ribbon per stage (stage 1 uses the first, and so on).")]
    public Sprite[] stageClearRibbons;
    public float eliteHealthMultiplier = 3f;
    public float eliteDamageMultiplier = 1.5f;
    public float eliteSizeMultiplier = 1.5f;
    public Color eliteTint = new Color(1f, 0.55f, 0.35f, 1f);
    public Color freeLootBoxTint = new Color(1f, 0.85f, 0.3f, 1f);
    public Sprite shrineSprite;
    public float shrineScale = 0.6f;

    [Header("Treasure room (rare, full of traps)")]
    public HazardSettings hazards = new HazardSettings();
    public Vector2 treasureRoomSize = new Vector2(16f, 18f);
    // Treasure rewards apply their buff this many times (better than a boss box).
    public int treasureBuffAmount = 2;

    [Header("Secret (one per stage, unlocks the Treasure room)")]
    public SecretSettings secrets = new SecretSettings();

    [Header("Portals")]
    public Sprite portalSprite;
    public float portalScale = 1.4f;
    // Sprite-Unlit-Default: portals and their icons glow even in dark stages.
    public Material glowMaterial;
    public static Material glowMaterialShared;
    [Tooltip("Magic book (B key) art.")]
    public BookSprites bookSprites;   // the same, for code-made glows (HeroAura, gear on the floor)
    public Sprite combatIcon;
    public Sprite eliteIcon;
    public Sprite eventIcon;
    public Sprite lootIcon;
    public Sprite shopIcon;
    public Sprite shrineIcon;
    public Sprite bossIcon;
    public Sprite nextStageIcon;
    public Sprite treasureIcon;

    [Header("Loading screen between rooms")]
    public RoomIntro roomIntro;

    [Header("Stage lighting")]
    public Light2D globalLight;

    // Room number within the CURRENT stage = the depth (0 = start room).
    public int CurrentRoomNumber => currentDepth;
    public int CurrentDungeonNumber { get; private set; } = 1;
    public int CurrentDepth => currentDepth;
    public RoomType CurrentRoomType { get; private set; } = RoomType.Start;
    public int RoomsBeforeBoss => CurrentStage != null ? FightsThisStage : 0;

    // Hand-made rooms: a stage with blueprints (and a wired kit) plays them in order.
    private bool UsesBlueprints =>
        CurrentStage != null && CurrentStage.kit != null && CurrentStage.kit.rocks != null && CurrentStage.kit.rocks.Length > 0
        && RoomBlueprints.Has(CurrentDungeonNumber);
    private int FightsThisStage => UsesBlueprints ? RoomBlueprints.Fights(CurrentDungeonNumber).Count : CurrentStage.roomsBeforeBoss;
    private RoomBlueprint currentBlueprint;   // the room we're in, if it is hand-made
    private RoomBlueprint pendingBlueprint;   // the next room MoveToNewRoom builds
    public string CurrentStageName => CurrentStage != null ? CurrentStage.dungeonName : "";
    public string PathHistoryText => pathHistory.Count == 0 ? "(camp)" : string.Join(" > ", pathHistory);

    private DungeonConfig CurrentStage =>
        dungeons != null && dungeons.Length > 0 ? dungeons[Mathf.Clamp(CurrentDungeonNumber - 1, 0, dungeons.Length - 1)] : null;

    private int enemiesRemaining;
    private bool roomAlreadyCleared;
    private int currentDepth;
    private bool shopOfferedThisStage;
    private bool treasureUsedThisStage;
    private bool secretFoundThisStage;
    private readonly List<RoomType> pathHistory = new List<RoomType>();
    private readonly List<GameObject> activePortals = new List<GameObject>();
    private Light2D lantern;
    private PotionBar potionBar;
    private PotionBar.Slot hpSlot;
    private PotionBar.Slot spiritSlot;
    private PotionBar.Slot speedSlot;
    private PotionBar.Slot lunasSlot;

    // No enemies left: the bag (I) can be opened.
    public bool IsRoomSafe => roomAlreadyCleared;

    // Gear can only be swapped in the stage's camp (Start room) and in the Shrine hub - never in a fight room,
    // not even after it's cleared (user's rule, 2026-12-13).
    public bool CanSwapGear => CurrentRoomType == RoomType.Start || CurrentRoomType == RoomType.Shop;
    private int roomSlot;

    // Everything belonging to the room the player is in (walls, floor, props, loot boxes,
    // shrine). Deleted when the player teleports out.
    private readonly List<GameObject> currentRoomObjects = new List<GameObject>();

    // Center and size of the current room, used to place the next room and its contents.
    private Vector3 currentRoomOffset;
    private Vector2 currentRoomSize;

    // Captured once at Start() and cloned for every room built after that, so each room
    // gets its own independent walls/ground instead of sharing one reused set.
    private Transform templateWallTop;
    private Transform templateWallBottom;
    private Transform templateWallLeft;
    private Transform templateWallRight;
    private SpriteRenderer templateGround;

    void Start()
    {
        CrystalBank.Mineral = crystalSprite;
        GearForge.SetGemSprites(gemSprites);
        templateWallTop = wallTop;
        templateWallBottom = wallBottom;
        templateWallLeft = wallLeft;
        templateWallRight = wallRight;
        templateGround = ground;

        if (templateWallTop != null) templateWallTop.gameObject.SetActive(false);
        if (templateWallBottom != null) templateWallBottom.gameObject.SetActive(false);
        if (templateWallLeft != null) templateWallLeft.gameObject.SetActive(false);
        if (templateWallRight != null) templateWallRight.gameObject.SetActive(false);
        if (templateGround != null) templateGround.gameObject.SetActive(false);
        if (door != null) door.SetActive(false);

        if (roomClearedPanel != null) roomClearedPanel.SetActive(false);
        if (dungeonCompletePanel != null) dungeonCompletePanel.SetActive(false);
        if (runCompletePanel != null) runCompletePanel.SetActive(false);
    }

    // Called by CharacterSelectManager once the player has picked a character.
    public void BeginRun()
    {
        runStartTime = Time.time;
        CrystalBank.RefundPermaStats();
        CurrentDungeonNumber = 1;
        roomSlot = 0;
        SetupPotionBar();

        // Retry after dying: back to that stage's camp with what you had there (Room/StageRetry).
        if (StageRetry.Pending && StageRetry.HasSnapshot && dungeons != null && dungeons.Length > 0)
        {
            StageRetry.Pending = false;
            CurrentDungeonNumber = Mathf.Clamp(StageRetry.Stage, 1, dungeons.Length);
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            StageRetry.Icons = gearIcons;
            StageRetry.RestoreItems(player, PotionSlots);
            StartCoroutine(RestoreBodySoon(player));
        }
        else { StageRetry.Clear(); GearForge.ResetRun(); AnitoRoster.ResetRun(); BossBlessing.RememberBase(GameObject.FindGameObjectWithTag("Player"), true); }   // a NEW run: no crystals, slot levels or gems

        // RETRY BOSS (YOU DIED screen): straight into this stage's boss room with the camp's gear.
        if (StageRetry.ToBoss)
        {
            StageRetry.ToBoss = false;
            JumpToStage(CurrentDungeonNumber, RoomType.Boss);
            return;
        }
        WithLoadingScreen(() => StartStage(true), true);
    }

    private PotionBar.Slot[] PotionSlots => new[] { hpSlot, spiritSlot, speedSlot, lunasSlot };

    // Two frames later, after PlayerStats.Start has added its permanent INT energy.
    private System.Collections.IEnumerator RestoreBodySoon(GameObject player)
    {
        yield return null;
        yield return null;
        StageRetry.RestoreBody(player);
    }

    // What StageRetry brings back if you die in this stage.
    // YOU DIED: the retry keeps the gold, gear and potions you have now (StageRetry.KeepLoot).
    public void KeepLootForRetry()
    {
        StageRetry.KeepLoot(GameObject.FindGameObjectWithTag("Player"), PotionSlots);
    }

    private void CaptureRetry()
    {
        CharacterSelectManager select = FindAnyObjectByType<CharacterSelectManager>();
        StageRetry.Capture(select != null ? select.HeroNumber : 1, CurrentDungeonNumber,
            GameObject.FindGameObjectWithTag("Player"), PotionSlots);
    }

    // ---------------------------------------------------------------- stage flow

    // Fresh path, flags and lighting for the current stage (start of a stage, or a gate jump).
    private void ResetStageState(DungeonConfig stage)
    {
        currentDepth = 0;
        gearDropsThisTry = 0;
        shopOfferedThisStage = false;
        treasureUsedThisStage = false;
        secretFoundThisStage = false;
        if (UsesBlueprints)
        {
            List<RoomBlueprint> rooms = RoomBlueprints.Fights(CurrentDungeonNumber);
            pathRules.PlanStage(FightsThisStage, depth => depth >= 1 && depth <= rooms.Count && rooms[depth - 1].HasFight);
        }
        else pathRules.PlanStage(FightsThisStage);
        pathHistory.Clear();
        CurrentRoomType = RoomType.Start;
        ApplyStageLighting(stage);
        ElementChart.CurrentStage = CurrentDungeonNumber;   // which monsters are weak to what
    }

    private void StartStage(bool firstRoomOfRun)
    {
        DungeonConfig stage = CurrentStage;
        ResetStageState(stage);

        // The camp built from real sprites (Room/SpriteCamp), where the stage has one.
        SpriteCamp spriteCamp = campKit != null && campKit.Length > 0 ? SpriteCamp.ForStage(CurrentDungeonNumber) : null;
        if (spriteCamp != null)
        {
            Vector3 campOffset = MoveToNewRoom(spriteCamp.size);
            BuildSpriteCamp(spriteCamp, campOffset, stage);
            enemiesRemaining = 0;
            roomAlreadyCleared = true;
            OfferPortals();
            CaptureRetry();
            return;
        }

        // The camp as one of the user's pictures (Room/CampLayout).
        int campIndex = CampLayout.IndexForStage(CurrentDungeonNumber);
        Sprite campSprite = campSprites != null && campIndex < campSprites.Length ? campSprites[campIndex] : null;
        if (campSprite != null)
        {
            CampLayout camp = CampLayout.All[campIndex];
            Vector3 campOffset = MoveToNewRoom(camp.RoomSize);
            BuildCampPicture(camp, campSprite, campOffset, stage);
            enemiesRemaining = 0;
            roomAlreadyCleared = true;
            OfferPortals();
            CaptureRetry();
            return;
        }

        Vector3 offset = MoveToNewRoom(baseRoomSize);

        // The first room of the run: the player starts in the middle, not at the edge.
        if (firstRoomOfRun) TeleportPlayer(offset);

        SetGroundLook(stage, baseRoomGroundSprite, baseRoomColor, firstRoomOfRun);

        // Stage 1 only: a shopkeeper in the start camp, so you can browse/buy before room 1.
        Rect keepClear = new Rect(0f, 0f, 0f, 0f);
        if (startRoomShop)   // every stage's camp (user, 2026-12-13: buy potions + permanent stats before a stage)
        {
            Vector3 keeperSpot = offset + new Vector3(-2.5f, 1.6f, 0f);
            SpawnShopkeeper(keeperSpot, null);
            CreateWorldLabel(keeperSpot + new Vector3(0f, 1.6f, 0f), "SHOP", new Color(0.4f, 1f, 0.5f, 1f));
            keepClear = new Rect(-4f, 0.4f, 3f, 3.6f);
        }

        // The Stage Gate (right of the shop): visit any stage to look at it.
        if (showStageGate)
        {
            Vector3 gateSpot = offset + new Vector3(1.2f, 1.7f, 0f);
            GameObject gate = CreateItem("StageGate", stageGateSprite != null ? stageGateSprite : nextStageIcon, gateSpot, stageGateScale, 0.6f);
            gate.AddComponent<ShopCounter>().onPlayerArrived = player => StageGateScreen.Open(this,
                roomIntro != null ? roomIntro.ribbonSprite : null,
                roomIntro != null ? roomIntro.paperSprite : null);
            CreateWorldLabel(gateSpot + new Vector3(0f, 1.5f, 0f), "STAGE GATE", new Color(0.75f, 0.6f, 1f, 1f));
            keepClear = keepClear.width > 0f ? new Rect(-4f, 0.4f, 6.5f, 3.6f) : new Rect(0f, 0.4f, 2.5f, 3.6f);
        }

        // A small camp along the top wall; the middle stays open for the portals.
        float halfW = baseRoomSize.x / 2f, halfH = baseRoomSize.y / 2f;
        bool ownCamp = stage.startRoomDecorations != null && stage.startRoomDecorations.Length > 0;
        SpawnDecorations(baseRoomSize, offset,
            ownCamp && stage.startRoomDecorationCount > 0 ? stage.startRoomDecorationCount : startRoomDecorationCount,
            ownCamp ? stage.startRoomDecorations : startRoomDecorations,
            new Rect(-halfW, halfH * 0.2f, baseRoomSize.x, halfH * 0.8f),
            keepClear.width > 0f ? (Rect?)keepClear : null, ownCamp);

        SpawnVillagers(stage.villagers, offset, baseRoomSize);
        SpawnAmbient(stage, offset, baseRoomSize, 0.5f);

        enemiesRemaining = 0;
        roomAlreadyCleared = true;
        OfferPortals();
        CaptureRetry();
    }

    // The camp picture: walls + furniture are solid, the middle piece (crystal / flame / throne / table)
    // is the Stage Gate, the battle portals open in front of it, and a storage chest swaps gear.
    private void BuildCampPicture(CampLayout camp, Sprite sprite, Vector3 offset, DungeonConfig stage)
    {
        foreach (Transform t in new[] { wallTop, wallBottom, wallLeft, wallRight, ground != null ? ground.transform : null })
            if (t != null) foreach (SpriteRenderer sr in t.GetComponentsInChildren<SpriteRenderer>()) sr.enabled = false;

        GameObject picture = new GameObject("Camp_" + camp.name);
        picture.transform.position = offset;
        SpriteRenderer art = picture.AddComponent<SpriteRenderer>();
        art.sprite = sprite;
        art.sortingOrder = -10;
        if (glowMaterial != null) art.sharedMaterial = glowMaterial;
        currentRoomObjects.Add(picture);

        Rect? gateBlock = null;
        foreach (Vector4 block in camp.blocks)
        {
            Rect r = camp.WorldRect(block, offset);
            GameObject wall = new GameObject("CampBlock");
            wall.transform.position = r.center;
            wall.AddComponent<BoxCollider2D>().size = r.size;
            currentRoomObjects.Add(wall);
            RoomArea.AddObstacle(r);
            // The gate sits inside its own block: its trigger reaches past the block's edge.
            if (block.x <= camp.gate.x && camp.gate.x <= block.z && block.y <= camp.gate.y && camp.gate.y <= block.w)
                gateBlock = r;
        }

        Vector3 gatePos = camp.World(camp.gate, offset);
        // Walk up to any side of the gate's block (a box trigger 0.4u bigger all round).
        GameObject gate = new GameObject("Camp_StageGate");
        Rect zone = gateBlock ?? new Rect(gatePos.x - 0.5f, gatePos.y - 0.5f, 1f, 1f);
        gate.transform.position = zone.center;
        BoxCollider2D gateTrigger = gate.AddComponent<BoxCollider2D>();
        gateTrigger.isTrigger = true;
        gateTrigger.size = zone.size + new Vector2(0.8f, 0.8f);
        currentRoomObjects.Add(gate);
        gate.AddComponent<ShopCounter>().onPlayerArrived = player =>
            StageGateScreen.Open(this, roomIntro != null ? roomIntro.ribbonSprite : null, roomIntro != null ? roomIntro.paperSprite : null);
        CreateWorldLabel(new Vector3(zone.center.x, zone.yMax + 0.5f, 0f), "STAGE GATE", new Color(0.75f, 0.85f, 1f, 1f));

        // Storage chest (gear swap: CanSwapGear is true in the camp).
        Vector3 chestPos = camp.World(camp.storage, offset);
        GameObject chest = CampStation("Storage", chestPos, 0.8f);
        if (storageChestSprite != null)
        {
            SpriteRenderer chestArt = chest.AddComponent<SpriteRenderer>();
            chestArt.sprite = storageChestSprite;
            chestArt.sortingOrder = 1;
            if (glowMaterial != null) chestArt.sharedMaterial = glowMaterial;
        }
        chest.AddComponent<ShopCounter>().onPlayerArrived = player =>
        {
            PlayerGear gear = player.GetComponent<PlayerGear>();
            if (gear != null) GearScreen.Open(gear);
        };
        CreateWorldLabel(chestPos + new Vector3(0f, 0.9f, 0f), "STORAGE", new Color(1f, 0.85f, 0.45f, 1f));

        // The picture has its own light.
        if (globalLight != null) { globalLight.color = Color.white; globalLight.intensity = 1f; }
        hubLit = true;

        SpawnAmbient(stage, offset, camp.RoomSize, 0.5f);

        TeleportPlayer(camp.World(camp.entry, offset));
        hubPortalSpots = new List<Vector3>();
        foreach (Vector2 p in camp.portals) hubPortalSpots.Add(camp.World(p, offset));
    }

    // ---------------------------------------------------------------- sprite camps (Room/SpriteCamp)

    private Dictionary<string, GameObject> campKitByName;
    private Sprite wallFaceOverride;                 // read by DressWalls, cleared with every new room
    private StageTheme.Kind? wallStyleOverride;

    public GameObject CampPrefab(string prefabName)
    {
        if (campKitByName == null)
        {
            campKitByName = new Dictionary<string, GameObject>();
            foreach (GameObject g in campKit) if (g != null) campKitByName[g.name] = g;
        }
        if (prefabName != null && campKitByName.TryGetValue(prefabName, out GameObject prefab)) return prefab;
        if (prefabName != null) Debug.LogWarning("[SpriteCamp] campKit has no " + prefabName);
        return null;
    }

    public Sprite CampTile(string tileName)
    {
        if (tileName == null || campTiles == null) return null;
        foreach (Sprite s in campTiles) if (s != null && s.name == tileName) return s;
        Debug.LogWarning("[SpriteCamp] campTiles has no " + tileName);
        return null;
    }

    private static Sprite SpriteOf(GameObject prefab)
    {
        SpriteRenderer sr = prefab != null ? prefab.GetComponentInChildren<SpriteRenderer>() : null;
        return sr != null ? sr.sprite : null;
    }

    // A tiled floor over a rect (any pivot), at the given sorting order.
    private void CampFloor(Sprite tile, Rect area, int order, Color tint)
    {
        if (tile == null) return;
        GameObject floor = new GameObject("CampFloor");
        SpriteRenderer sr = floor.AddComponent<SpriteRenderer>();
        sr.sprite = tile;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.tileMode = SpriteTileMode.Continuous;
        sr.size = area.size;
        sr.sortingOrder = order;
        sr.color = tint;
        Vector2 pivot = new Vector2(tile.pivot.x / tile.rect.width, tile.pivot.y / tile.rect.height);
        floor.transform.position = new Vector3(area.xMin + area.width * pivot.x, area.yMin + area.height * pivot.y, 0f);
        currentRoomObjects.Add(floor);
    }

    private void BuildSpriteCamp(SpriteCamp camp, Vector3 offset, DungeonConfig stage)
    {
        Vector2 half = camp.size / 2f;
        Rect inside = new Rect(offset.x - half.x, offset.y - half.y, camp.size.x, camp.size.y);

        // Floor: the camp's own tile, else the stage's ground; an optional plaza patch on top.
        if (ground != null) foreach (SpriteRenderer sr in ground.GetComponentsInChildren<SpriteRenderer>()) sr.enabled = false;
        Sprite floorTile = camp.floor != null ? CampTile(camp.floor) : stage.groundSprite;
        CampFloor(floorTile, inside, -7, camp.floor != null ? camp.floorTint : stage.groundTint);
        if (camp.patch != null)
            CampFloor(CampTile(camp.patch), new Rect(offset.x + camp.patchRect.x, offset.y + camp.patchRect.y, camp.patchRect.width, camp.patchRect.height), -6, camp.patchTint);

        // Lava channels (volcano camps): painted like the lava rooms, solid so nobody walks in.
        if (camp.lava.Count > 0)
        {
            WaterArt lava = new WaterArt(inside);
            foreach (SpriteCamp.Channel ch in camp.lava)
            {
                List<Vector2> points = new List<Vector2>();
                foreach (Vector2 p in ch.path) points.Add((Vector2)offset + p);
                lava.River(points, ch.width);
                for (int i = 0; i + 1 < points.Count; i++)
                {
                    Rect r = Rect.MinMaxRect(Mathf.Min(points[i].x, points[i + 1].x) - ch.width * 0.4f, Mathf.Min(points[i].y, points[i + 1].y) - ch.width * 0.4f,
                                             Mathf.Max(points[i].x, points[i + 1].x) + ch.width * 0.4f, Mathf.Max(points[i].y, points[i + 1].y) + ch.width * 0.4f);
                    GameObject block = new GameObject("CampLava_Block");
                    block.transform.position = r.center;
                    block.AddComponent<BoxCollider2D>().size = r.size;
                    RoomArea.AddObstacle(r);
                    currentRoomObjects.Add(block);
                }
            }
            lava.PaintLava(currentRoomObjects, -6);
        }

        // Walls: semi-high, in the camp's own texture (DressWalls reads these).
        wallFaceOverride = CampTile(camp.wallFace);
        wallStyleOverride = camp.wallStyle;
        WallDressing.FaceTint = camp.wallTint;

        // Props.
        Rect? gateBlock = null;
        for (int i = 0; i < camp.pieces.Count; i++)
        {
            SpriteCamp.Piece piece = camp.pieces[i];
            GameObject prefab = CampPrefab(piece.prefab);
            if (prefab == null) continue;
            GameObject prop = Instantiate(prefab);
            prop.name = piece.prefab;
            Bounds b0 = DecorBounds(prop);
            float scale = piece.width / Mathf.Max(0.01f, b0.size.x);
            prop.transform.localScale = Vector3.Scale(prop.transform.localScale, new Vector3(scale, scale, 1f));
            bool flat = (piece.flags & SpriteCamp.F.Flat) != 0;
            foreach (SpriteRenderer sr in prop.GetComponentsInChildren<SpriteRenderer>())
            {
                sr.color = piece.tint;
                if ((piece.flags & SpriteCamp.F.Flip) != 0) sr.flipX = !sr.flipX;
                if ((piece.flags & SpriteCamp.F.Glow) != 0 && glowMaterial != null) sr.sharedMaterial = glowMaterial;
                if (flat) sr.sortingOrder = (piece.flags & SpriteCamp.F.Top) != 0 ? -1 : -5;   // Top decals lie over the wall tops
            }
            // Feet (bottom of the picture) on the spot; flat decals are centred on it.
            Bounds b = DecorBounds(prop);
            Vector3 spot = offset + (Vector3)piece.at;
            Vector3 shift = flat ? spot - b.center : new Vector3(spot.x - b.center.x, spot.y - b.min.y, 0f);
            prop.transform.position += new Vector3(shift.x, shift.y, 0f);
            b = DecorBounds(prop);

            if (flat) { currentRoomObjects.Add(prop); continue; }
            GameObject holder = DepthSort.WrapProp(prop, b);
            if ((piece.flags & SpriteCamp.F.Top) != 0)
            {
                UnityEngine.Rendering.SortingGroup group = holder.GetComponent<UnityEngine.Rendering.SortingGroup>();
                if (group != null) group.sortingOrder = 1;   // sits on the table / rock below it
                FadeWhenBehind fade = holder.GetComponent<FadeWhenBehind>();
                if (fade != null) Destroy(fade);
            }
            if ((piece.flags & SpriteCamp.F.Solid) != 0)
            {
                DecorLayout.Solid(holder, b, 0.75f);
                if (i == camp.gate)
                {
                    BoxCollider2D box = holder.GetComponent<BoxCollider2D>();
                    if (box != null) gateBlock = new Rect((Vector2)holder.transform.TransformPoint(box.offset) - box.size / 2f, box.size);
                }
            }
            currentRoomObjects.Add(holder);
        }

        // The Stage Gate = the centrepiece: walk up to it from any side.
        Vector3 gatePos = camp.gate < camp.pieces.Count ? offset + (Vector3)camp.pieces[camp.gate].at : offset;
        Rect zone = gateBlock ?? new Rect(gatePos.x - 0.6f, gatePos.y - 0.3f, 1.2f, 0.6f);
        GameObject gate = new GameObject("Camp_StageGate");
        gate.transform.position = zone.center;
        BoxCollider2D trigger = gate.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = zone.size + new Vector2(0.9f, 0.9f);
        currentRoomObjects.Add(gate);
        gate.AddComponent<ShopCounter>().onPlayerArrived = player =>
            StageGateScreen.Open(this, roomIntro != null ? roomIntro.ribbonSprite : null, roomIntro != null ? roomIntro.paperSprite : null);
        CreateWorldLabel(new Vector3(gatePos.x, gatePos.y + 2.4f, 0f), "STAGE GATE", new Color(0.75f, 0.85f, 1f, 1f));

        // Storage chest (gear swap).
        Vector3 chestPos = offset + (Vector3)camp.storage;
        GameObject chest = CampStation("Storage", chestPos, 0.8f);
        if (storageChestSprite != null)
        {
            SpriteRenderer chestArt = chest.AddComponent<SpriteRenderer>();
            chestArt.sprite = storageChestSprite;
            DepthSort.Group(chest);
        }
        chest.AddComponent<ShopCounter>().onPlayerArrived = player =>
        {
            PlayerGear gear = player.GetComponent<PlayerGear>();
            if (gear != null) GearScreen.Open(gear);
        };
        CreateWorldLabel(chestPos + new Vector3(0f, 0.9f, 0f), "STORAGE", new Color(1f, 0.85f, 0.45f, 1f));

        // Bright, like the pictures were.
        if (globalLight != null) { globalLight.color = Color.white; globalLight.intensity = 1f; }
        hubLit = true;
        SpawnAmbient(stage, offset, camp.size, 0.5f);

        TeleportPlayer(offset + (Vector3)camp.entry);
        hubPortalSpots = new List<Vector3>();
        foreach (Vector2 p in camp.portals) hubPortalSpots.Add(offset + (Vector3)p);
        combatOnStairs = true;
    }

    private static Bounds DecorBounds(GameObject obj)
    {
        SpriteRenderer[] renderers = obj.GetComponentsInChildren<SpriteRenderer>();
        if (renderers.Length == 0) return new Bounds(obj.transform.position, Vector3.one * 0.5f);
        Bounds b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
        return b;
    }

    private GameObject CampStation(string name, Vector3 position, float radius)
    {
        GameObject station = new GameObject("Camp_" + name);
        station.transform.position = position;
        CircleCollider2D trigger = station.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = radius;
        currentRoomObjects.Add(station);
        return station;
    }

    // ---------------------------------------------------------------- life in the rooms

    // Hazards scattered over a fight room, away from the entrance, the portal side and each other.
    private void SpawnFieldHazards(DungeonConfig stage, Vector3 offset, Vector2 roomSize, int count)
    {
        if (stage.hazards == null || stage.hazards.Length == 0 || count <= 0) return;

        float halfW = roomSize.x / 2f, halfH = roomSize.y / 2f;
        Rect zone = new Rect(offset.x - halfW + 5f, offset.y - halfH + 1.6f, roomSize.x - 8f, roomSize.y - 3.2f);
        if (zone.width <= 0f || zone.height <= 0f) return;

        List<Vector2> used = new List<Vector2>();
        for (int i = 0; i < count; i++)
        {
            Vector2 spot = zone.center;
            for (int attempt = 0; attempt < 15; attempt++)
            {
                spot = new Vector2(Random.Range(zone.xMin, zone.xMax), Random.Range(zone.yMin, zone.yMax));
                bool free = true;
                foreach (Vector2 other in used) if (Vector2.Distance(spot, other) < 4f) { free = false; break; }
                if (currentRiver.HasValue && Mathf.Abs(spot.x - (offset.x + currentRiver.Value.center.x)) < currentRiver.Value.width / 2f + 1.8f)
                    free = false;   // not in (or right next to) the river
                if (free) break;
            }
            used.Add(spot);

            FieldHazard kind = stage.hazards[Random.Range(0, stage.hazards.Length)];
            FieldHazards.Build(kind, hazards, spot, offset, roomSize, CurrentDungeonNumber, stage.hazardTint, currentRoomObjects);
        }
    }

    private void SpawnAmbient(DungeonConfig stage, Vector3 offset, Vector2 roomSize, float amount)
    {
        int count = Mathf.RoundToInt(stage.ambientCount * amount * Mathf.Max(1f, roomSize.x * roomSize.y / 180f));
        Rect area = new Rect(offset.x - roomSize.x / 2f, offset.y - roomSize.y / 2f, roomSize.x, roomSize.y);
        AmbientLife life = AmbientLife.Create(stage.ambient, count, area, stage.ambientColor, ambientSprite, leafSprite, glowMaterial);
        if (life != null) currentRoomObjects.Add(life.gameObject);
        // Drifting fog is OFF (user 2026-12-14: no milky / blurry haze, clean rooms). Flip to true to bring it back.
        const bool driftingFog = false;
        if (driftingFog && stage.fogBanks > 0)
        {
            DriftingFog fog = DriftingFog.Create(area, Mathf.Max(1, Mathf.RoundToInt(stage.fogBanks * amount)), stage.fogColor);
            currentRoomObjects.Add(fog.gameObject);
        }
    }

    // Villagers strolling (and working) in the start camp, in its lower half.
    private void SpawnVillagers(int count, Vector3 offset, Vector2 roomSize)
    {
        VillagerLooks v = villagerLooks;
        if (count <= 0 || v == null || v.idle == null || v.idle.Length == 0) return;

        Rect area = new Rect(offset.x - roomSize.x / 2f + 1.2f, offset.y - roomSize.y / 2f + 1f, roomSize.x - 4f, roomSize.y * 0.45f);

        for (int i = 0; i < count; i++)
        {
            Vector3 spot = new Vector3(Random.Range(area.xMin, area.xMax), Random.Range(area.yMin, area.yMax), 0f);
            GameObject npc = new GameObject("Villager");
            npc.transform.position = spot;
            currentRoomObjects.Add(npc);
            npc.AddComponent<SpriteRenderer>();

            Villager villager = npc.AddComponent<Villager>();
            villager.area = area;
            int look = i % 3;
            if (look == 1 && v.workIdle != null && v.workIdle.Length > 0)
            {
                villager.idleFrames = v.workIdle; villager.walkFrames = v.workWalk; villager.workFrames = v.work;
            }
            else if (look == 2 && v.carryIdle != null && v.carryIdle.Length > 0)
            {
                villager.idleFrames = v.carryIdle; villager.walkFrames = v.carryWalk;
            }
            else
            {
                villager.idleFrames = v.idle; villager.walkFrames = v.walk;
            }
            npc.GetComponent<SpriteRenderer>().sprite = villager.idleFrames[0];
        }
    }

    // Stage Gate: go straight to a stage's start room, or one of its rooms to see the monsters.
    public void JumpToStage(int stageNumber, RoomType room)
    {
        if (dungeons == null || dungeons.Length == 0) return;

        CurrentDungeonNumber = Mathf.Clamp(stageNumber, 1, dungeons.Length);
        ClearPortals();
        if (dungeonCompletePanel != null) dungeonCompletePanel.SetActive(false);

        WithLoadingScreen(() =>
        {
            if (room == RoomType.Start) { StartStage(false); return; }

            DungeonConfig stage = CurrentStage;
            ResetStageState(stage);
            pathHistory.Add(room);
            CaptureRetry();   // dying after a Stage Gate jump retries THIS stage's camp

            switch (room)
            {
                case RoomType.Boss:
                    currentDepth = FightsThisStage + 1;
                    BuildBossRoom(stage);
                    break;
                case RoomType.Elite:
                    currentDepth = 2;
                    BuildFightRoom(true);
                    break;
                case RoomType.Shop:   // the Shrine hub (Stage Gate SHRINE button)
                    currentDepth = 1;
                    BuildShopRoom();
                    break;
                default:
                    currentDepth = 1;
                    BuildFightRoom(false);
                    break;
            }
        });
    }

    // Runs buildRoom behind the loading screen (or right away if there isn't one).
    private void WithLoadingScreen(System.Action buildRoom, bool startCovered = false)
    {
        if (roomIntro == null)
        {
            buildRoom();
            DressWalls();
            GameAudio.ForRoom(CurrentRoomType, CurrentDungeonNumber);
            return;
        }

        roomIntro.Play(() =>
        {
            buildRoom();
            DressWalls();
            GameAudio.ForRoom(CurrentRoomType, CurrentDungeonNumber);
            return DescribeRoom();
        }, startCovered);
    }

    // What the loading screen says about the room that was just built.
    // Semi-high, stage-styled walls over the plain wall colliders (camps / shrine keep their pictures).
    private void DressWalls()
    {
        try { WallDressing.Dress(wallPieces, currentRoomOffset, currentRoomSize, CurrentDungeonNumber, glowMaterial, currentRoomObjects, portalRoomRect, wallFaceOverride, wallStyleOverride); }
        catch (System.Exception e) { Debug.LogException(e); }
        wallPieces.Clear();

        // Camp-style gradient finish on fight / Elite / Boss rooms (Room/RoomGrade).
        RoomType type = CurrentRoomType;
        if (type == RoomType.Combat || type == RoomType.Elite || type == RoomType.Boss)
        {
            Rect inside = new Rect(currentRoomOffset.x - currentRoomSize.x / 2f, currentRoomOffset.y - currentRoomSize.y / 2f, currentRoomSize.x, currentRoomSize.y);
            // Clean look (user 2026-12-14): only crisp pixel pebbles/tufts; the soft glow/vignette layers (RoomGrade.Apply) are off.
            try { RoomGrade.FloorDetail(inside, CurrentDungeonNumber, currentRoomObjects); }
            catch (System.Exception e) { Debug.LogException(e); }
        }
    }

    private RoomIntro.Info DescribeRoom()
    {
        DungeonConfig stage = CurrentStage;
        RoomType type = CurrentRoomType;

        RoomIntro.Info info = new RoomIntro.Info();
        info.ribbon = "STAGE " + CurrentDungeonNumber + " - " + stage.dungeonName.ToUpper();
        info.floor = stage.groundSprite;
        info.floorTint = stage.groundTint;
        // Weak/resist info lives in the Magic Book's MAPA pages now, not on every loading card.

        switch (type)
        {
            case RoomType.Start:
                info.title = "STAGE " + CurrentDungeonNumber + " · CAMP";
                info.subtitle = "Swap gear, visit the Stage Gate, then step into a portal";
                break;
            case RoomType.Elite:
                info.title = "ROOM " + currentDepth;
                info.subtitle = "ELITE - a strong enemy guards a pile of gold";
                break;
            case RoomType.Shop:
                info.title = "SHRINE";
                info.subtitle = "Rest, shop, swap gear and enhance";
                break;
            case RoomType.Treasure:
                info.title = "TREASURE ROOM";
                info.subtitle = "Get past the traps!";
                break;
            case RoomType.Boss:
                info.title = stage.isChapterBoss ? "CHAPTER BOSS" : "BOSS ROOM";
                info.subtitle = "Defeat the boss!";
                break;
            default:
                info.title = "ROOM " + currentDepth;
                info.subtitle = "Defeat all the enemies";
                break;
        }

        // One icon per fight room, then the boss. The hero runs to the current one;
        // side rooms (Shop, Treasure) don't move along the path.
        info.path = new Sprite[FightsThisStage + 1];
        for (int i = 0; i < info.path.Length; i++) info.path[i] = combatIcon;
        info.path[info.path.Length - 1] = bossIcon;

        if (currentBlueprint != null)
        {
            info.subtitle = currentBlueprint.name.ToUpper() + " (" + currentBlueprint.tag + ")\n" + currentBlueprint.hint;
        }

        info.step = Mathf.Min(currentDepth, info.path.Length) - 1;
        info.walk = type != RoomType.Shop && type != RoomType.Treasure;
        if (type == RoomType.Elite) info.path[info.step] = eliteIcon;

        // Card look: painted stage map, theme colour, room chip, the boss's face in boss rooms.
        int n = CurrentDungeonNumber;
        info.stage = n;
        info.theme = StageTheme.Glow(n);
        info.picture = stageMapSprites != null && n - 1 < stageMapSprites.Length ? stageMapSprites[n - 1] : null;
        switch (type)
        {
            case RoomType.Start: info.kind = "CAMP"; info.kindColor = UIKit.Blue; break;
            case RoomType.Elite: info.kind = "ELITE"; info.kindColor = new Color(0.85f, 0.45f, 0.12f, 1f); break;
            case RoomType.Shop: info.kind = "SHRINE"; info.kindColor = new Color(0.2f, 0.6f, 0.55f, 1f); break;
            case RoomType.Treasure: info.kind = "TREASURE"; info.kindColor = new Color(0.85f, 0.68f, 0.15f, 1f); break;
            case RoomType.Boss: info.kind = stage.isChapterBoss ? "FINAL BOSS" : "BOSS"; info.kindColor = UIKit.Red; break;
            default: info.kind = "FIGHT " + Mathf.Max(1, currentDepth) + "/" + FightsThisStage; info.kindColor = UIKit.Stone; break;
        }
        if (type == RoomType.Boss)
        {
            GameObject boss = stage.bossPrefab != null ? stage.bossPrefab : bossPrefab;
            info.face = HeroHUD.AnitoFace(boss);
            SpriteRenderer look = boss != null ? boss.GetComponentInChildren<SpriteRenderer>(true) : null;
            if (look != null) info.faceColor = look.color;
            MonsterLore.Entry lore = boss != null ? MonsterLore.Of(boss.name) : null;
            if (lore != null) info.title = lore.name.ToUpper();
        }

        return info;
    }

    // Called by Portal when the player has stood in it long enough.
    public void ChoosePortal(Portal portal)
    {
        RoomType type = portal.roomType;
        ClearPortals();

        if (roomClearedPanel != null) roomClearedPanel.SetActive(false);
        if (dungeonCompletePanel != null) dungeonCompletePanel.SetActive(false);

        WithLoadingScreen(() => EnterPortal(type));
    }

    private void EnterPortal(RoomType type)
    {
        if (type == RoomType.NextStage)
        {
            CurrentDungeonNumber++;
            StartStage(false);
            foreach (int hero in HeroUnlocks.Reach(CurrentDungeonNumber)) HeroUnlockBanner.Show(hero);
            return;
        }

        pathHistory.Add(type);

        // The Shop is a side room: it doesn't count as one of the stage's fights.
        if (type == RoomType.Shop) { BuildShopRoom(); return; }
        if (type == RoomType.Treasure) { BuildTreasureRoom(); return; }

        currentDepth++;

        switch (type)
        {
            case RoomType.Boss: BuildBossRoom(CurrentStage); break;
            case RoomType.Elite: BuildFightRoom(true); break;
            default: BuildFightRoom(false); break;   // Combat (and Event until it exists)
        }
    }

    private int AliveInRoom()
    {
        int n = 0;
        Rect inside = RoomArea.Inside;
        foreach (EnemyHealth e in FindObjectsByType<EnemyHealth>())
        {
            if (e == null || e.currentHealth <= 0 || !e.isActiveAndEnabled) continue;
            Vector2 p = e.transform.position;
            if (inside.width < 1000f && !inside.Contains(p)) continue;   // another room's leftovers
            n++;
        }
        return n;
    }

    public void EnemyDefeated()
    {
        enemiesRemaining--;

        // Guards against a straggler enemy (still alive when the room's kill count is
        // already hit) re-triggering the clear a second time.
        if (enemiesRemaining > 0 || roomAlreadyCleared) return;

        // Safety: the count says 0 but monsters are still alive in this room (a spawn that wasn't counted) -
        // don't open the portals mid-fight; wait for them instead.
        int alive = AliveInRoom();
        if (alive > 0)
        {
            Debug.Log("[RoomManager] kill count hit 0 with " + alive + " monster(s) still alive - waiting for them");
            enemiesRemaining = alive;
            return;
        }

        roomAlreadyCleared = true;

        if (CurrentRoomType == RoomType.Boss)
        {
            bool lastStage = CurrentDungeonNumber >= dungeons.Length;

            if (lastStage)
            {
                ShowChampion();
                return;
            }

            // Boss: heal + energy back, gear + gold on the floor, the STAGE CLEAR banner,
            // and the portal to the next stage in the middle of the arena.
            HealPlayer(bossHealPercent);
            RefillEnergy(bigFightEnergyPercent);
            // The hero's growth: pick a blessing card (HP / energy-mana / walk speed), then the STAGE CLEAR banner.
            BossBlessing.Open(GameObject.FindGameObjectWithTag("Player"), this, ShowStageClear);

            DropGear(currentRoomOffset + new Vector3(-1.5f, -2.5f, 0f), GearFactory.DropKind.NotWeapon, 0.3f);
            DropGear(currentRoomOffset + new Vector3(-2.6f, -1.6f, 0f), GearFactory.DropKind.Weapon, 0.4f);   // + a weapon
            DropGem(currentRoomOffset + new Vector3(0f, -3.2f, 0f), 0.5f);
            DropGem(currentRoomOffset + new Vector3(0.8f, -3.2f, 0f), 0.5f);
            DropGoldPile(currentRoomOffset + new Vector3(1.5f, -2.5f, 0f));

            ClearPortals();
            if (currentBlueprint != null) SpawnPortals(new List<RoomType> { RoomType.NextStage });   // clamped inside
            else activePortals.Add(CreatePortal(RoomType.NextStage, currentRoomOffset + new Vector3(0f, 2.5f, 0f)));
            return;
        }

        // Elite: gear + gold, and the same heal + energy as a boss.
        if (CurrentRoomType == RoomType.Elite)
        {
            DropEliteGold();
            DropGear(currentRoomOffset + new Vector3(1.5f, 0f, 0f), GearFactory.DropKind.Weapon, 0.5f, true);
            DropGem(currentRoomOffset + new Vector3(2.4f, -0.6f, 0f), 0.5f);
            HealPlayer(bossHealPercent);
            RefillEnergy(bigFightEnergyPercent);
            PlayerHealth hero = FindAnyObjectByType<PlayerHealth>();
            if (hero != null) DamagePopup.ShowAbove(hero, RewardText(), new Color(0.6f, 1f, 0.6f, 1f));
        }

        if (showRoomClearedBanner && roomClearedPanel != null)
        {
            roomClearedPanel.SetActive(true);
        }

        OfferPortals();
    }

    // Should this kill drop energy (true) or gold (false)?
    public bool RollEnergyDrop(PlayerEnergy energy)
    {
        if (energy == null || drops.energySprite == null) return false;
        bool low = energy.currentEnergy < energy.maxEnergy * drops.lowEnergyBelow;
        return Random.value < (low ? drops.lowEnergyChance : drops.energyChance);
    }

    // Drops an energy bolt on the floor. It glows, so it shows up in dark stages.
    public void SpawnEnergy(Vector3 position)
    {
        GameObject bolt = CreateItem("EnergyPickup", drops.energySprite, position, 1.2f, 0.35f);
        bolt.AddComponent<EnergyPickup>().value = drops.energyPerDrop;
    }

    // A glowing sprite you can walk over, deleted together with the room.
    private GameObject CreateItem(string itemName, Sprite sprite, Vector3 position, float scale, float radius)
    {
        GameObject item = new GameObject(itemName);
        item.transform.position = RoomArea.SafeSpot(position);   // never in lava, a pit, water or on a trap
        item.transform.localScale = Vector3.one * scale;
        currentRoomObjects.Add(item);

        SpriteRenderer sr = item.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        if (glowMaterial != null) sr.sharedMaterial = glowMaterial;

        CircleCollider2D trigger = item.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = radius;
        return item;
    }

    // The potion slots at the bottom of the screen. Add one more AddSlot for a new potion.
    private void SetupPotionBar()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null || potionBar != null) return;

        PlayerHealth health = player.GetComponent<PlayerHealth>();
        PlayerEnergy energy = player.GetComponent<PlayerEnergy>();

        if (player.GetComponent<PlayerStats>() == null) player.AddComponent<PlayerStats>();
        PlayerGear gear = player.GetComponent<PlayerGear>();
        if (gear == null) gear = player.AddComponent<PlayerGear>();
        CharacterSelectManager select = FindAnyObjectByType<CharacterSelectManager>();
        gear.heroNumber = select != null ? select.HeroNumber : 1;
        WeaponSkill weaponSkill = player.GetComponent<WeaponSkill>();
        if (weaponSkill == null) weaponSkill = player.AddComponent<WeaponSkill>();
        weaponSkill.effects = skillEffects;
        WeaponSkill.Effects = skillEffects;
        glowMaterialShared = glowMaterial;
        if (player.GetComponent<HeroAura>() == null) player.AddComponent<HeroAura>();
        if (player.GetComponent<GearPowers>() == null) player.AddComponent<GearPowers>();
        if (player.GetComponent<MagicBook>() == null) player.AddComponent<MagicBook>().Setup(this);
        if (player.GetComponent<PauseMenu>() == null) player.AddComponent<PauseMenu>();

        potionBar = gameObject.AddComponent<PotionBar>();
        potionBar.Setup(health, roomIntro != null ? roomIntro.paperSprite : null);

        int[] restore = PotionTiers.Restore, lunas = PotionTiers.LunasRestore;
        hpSlot = potionBar.AddSlot(new PotionBar.Slot
        {
            tierIcons = drops.healthPotionTiers,
            isFull = () => health.currentHealth >= health.maxHealth,
            drink = t => health.Heal(PotionTiers.Amount(restore, t, health.maxHealth)),
            popup = t => PotionTiers.Label(restore, t) + " HP",
            popupColor = new Color(0.5f, 1f, 0.5f, 1f)
        });

        spiritSlot = potionBar.AddSlot(new PotionBar.Slot
        {
            tierIcons = drops.spiritPotionTiers,
            isFull = () => energy.currentEnergy >= energy.maxEnergy,
            drink = t => energy.GainEnergy(PotionTiers.Amount(restore, t, Mathf.CeilToInt(energy.maxEnergy))),
            popup = t => PotionTiers.Label(restore, t),
            popupColor = new Color(0.45f, 0.85f, 1f, 1f)
        });

        PlayerController walker = player.GetComponent<PlayerController>();
        speedSlot = potionBar.AddSlot(new PotionBar.Slot
        {
            tierIcons = drops.speedPotionTiers,
            isFull = () => walker.SpeedBoostLeft > 0f,
            drink = t => walker.StartSpeedBoost(PotionTiers.SpeedMultiplier[t], PotionTiers.SpeedSeconds[t]),
            timeLeft = () => walker.SpeedBoostLeft,
            popup = t => "FASTER!",
            popupColor = new Color(0.7f, 1f, 0.5f, 1f)
        });

        // Lunas Elixir: HP and energy/mana together (key 4).
        lunasSlot = potionBar.AddSlot(new PotionBar.Slot
        {
            tierIcons = drops.lunasPotionTiers,
            isFull = () => health.currentHealth >= health.maxHealth && energy.currentEnergy >= energy.maxEnergy,
            drink = t =>
            {
                health.Heal(PotionTiers.Amount(lunas, t, health.maxHealth));
                energy.GainEnergy(PotionTiers.Amount(lunas, t, Mathf.CeilToInt(energy.maxEnergy)));
            },
            popup = t => PotionTiers.Label(lunas, t) + " HP & " + PotionTiers.Label(lunas, t).TrimStart('+'),
            popupColor = new Color(1f, 0.85f, 0.35f, 1f)
        });
    }

    // Drops one UNIQUE piece of gear for the current hero (GearFactory.RollUnique). preferChance = how
    // often it leans toward the stage's weak elements + the boss's own weakness. Elite (elitePity): always a
    // weapon, and the 3rd Elite kill without a weapon of those elements always gives one. When every item of
    // that kind was already found this run, it drops gold + crystals instead.

    public const int TreasureGoldPiles = 8;

    // A room chest: a pair of gear (weapon + amulet, or amulet + belt) and gold. Gear only comes from chests,
    // Elites and Bosses (normal monsters drop gold and energy).
    private void ChestLoot(Vector3 at)
    {
        bool weaponPair = Random.value < 0.5f;
        DropGear(at + new Vector3(-0.9f, 0f, 0f), weaponPair ? GearFactory.DropKind.Weapon : GearFactory.DropKind.Belt, 0.2f);
        DropGear(at + new Vector3(0.9f, 0f, 0f), GearFactory.DropKind.Amulet, 0.2f);
        DropGoldPile(at + new Vector3(0f, -0.9f, 0f));
        DropGoldPile(at + new Vector3(1.2f, -0.6f, 0f));
    }
    private void DropGear(Vector3 position, GearFactory.DropKind kind, float preferChance, bool elitePity = false)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        PlayerGear gear = player != null ? player.GetComponent<PlayerGear>() : null;
        if (gear == null) return;

        int stageNumber = CurrentDungeonNumber;
        // Retrying a stage: the gear drops you already got on an earlier try come as gold now.
        gearDropsThisTry++;
        if (gearDropsThisTry <= StageRetry.GearGiven(stageNumber))
        {
            DropGoldPile(position);
            DropGoldPile(position + new Vector3(0.8f, 0f, 0f));
            DropGoldPile(position + new Vector3(-0.8f, 0f, 0f));
            return;
        }
        StageRetry.SetGearGiven(stageNumber, gearDropsThisTry);

        Element[] prefer = ProElements();
        bool hasPro = OwnsWeaponOf(gear, prefer);
        if (elitePity && !hasPro && StageRetry.ElitePity(stageNumber) >= 2) preferChance = 1f;

        GearItem item = GearFactory.RollUnique(gear.heroNumber, kind, prefer, preferChance, gearIcons, gear);
        if (elitePity)
        {
            bool gotPro = item != null && System.Array.IndexOf(prefer, item.element) >= 0;
            StageRetry.SetElitePity(stageNumber, hasPro || gotPro ? 0 : StageRetry.ElitePity(stageNumber) + 1);
        }
        if (item == null)
        {
            DropGoldPile(position);
            DropCrystals(position + new Vector3(0.8f, 0f, 0f), 2);
            return;
        }
        position = RoomArea.SafeSpot(position, 0.75f);
        GameObject drop = CreateItem("Gear_" + item.name, item.icon, position, 1.6f, 0.4f);
        drop.GetComponent<SpriteRenderer>().sortingOrder = 3;

        GearPickup pickup = drop.AddComponent<GearPickup>();
        pickup.item = item;
        bool pro = System.Array.IndexOf(prefer, item.element) >= 0;
        pickup.label = CreateWorldLabel(position + new Vector3(0f, 0.9f, 0f), item.name + (pro ? "  - PRO!" : ""), item.DisplayColor);
    }

    // The elements that are strong here: the stage's WEAK list + the boss's own weakness.
    public Element[] ProElements()
    {
        List<Element> list = new List<Element>(ElementChart.WeakOf(CurrentDungeonNumber));
        DungeonConfig stage = CurrentStage;
        EnemyElement twist = stage != null && stage.bossPrefab != null ? stage.bossPrefab.GetComponent<EnemyElement>() : null;
        if (twist != null && twist.extraWeak != null) foreach (Element e in twist.extraWeak) if (!list.Contains(e)) list.Add(e);
        return list.ToArray();
    }

    private static bool OwnsWeaponOf(PlayerGear gear, Element[] elements)
    {
        foreach (GearItem item in gear.equipped.Values) if (item != null && item.slot == GearSlot.Weapon && System.Array.IndexOf(elements, item.element) >= 0) return true;
        foreach (GearItem item in gear.bag) if (item != null && item.slot == GearSlot.Weapon && System.Array.IndexOf(elements, item.element) >= 0) return true;
        return false;
    }

    // A beaten Elite leaves a big pile of gold (the same one the stage's boss drops).
    private void DropEliteGold()
    {
        DungeonConfig stage = CurrentStage;
        GameObject boss = stage.bossPrefab != null ? stage.bossPrefab : bossPrefab;
        EnemyHealth bossHealth = boss != null ? boss.GetComponent<EnemyHealth>() : null;
        if (bossHealth == null || bossHealth.relicDropPrefab == null) return;

        currentRoomObjects.Add(Instantiate(bossHealth.relicDropPrefab, RoomArea.SafeSpot(currentRoomOffset), Quaternion.identity));
    }

    // Called by SecretSpot when the player finds it.
    public void SecretFound(Vector3 position)
    {
        if (secretFoundThisStage) return;
        secretFoundThisStage = true;

        CreateWorldLabel(position + new Vector3(0f, 1.6f, 0f), "Something stirs...", new Color(1f, 0.85f, 0.4f, 1f));

        // Room already cleared (portals are out): add the Treasure portal right away.
        if (roomAlreadyCleared && CurrentRoomType != RoomType.Boss)
        {
            activePortals.Add(CreatePortal(RoomType.Treasure, currentRoomOffset + new Vector3(currentRoomSize.x / 2f - 4f, 0f, 0f)));
        }
    }

    // Places the secret (random kind) somewhere in the room, away from the entrance
    // and the portal side, blended in with the stage's decoration tint.
    private void SpawnSecret(Vector2 roomSize, Vector3 offset, DungeonConfig stage)
    {
        SecretSpot.Kind kind = (SecretSpot.Kind)Random.Range(0, 3);
        Sprite sprite = kind == SecretSpot.Kind.BaleteTree ? secrets.baleteTree
                      : kind == SecretSpot.Kind.HiddenStone ? secrets.hiddenStone
                      : secrets.bush;
        if (sprite == null) return;

        float halfWidth = roomSize.x / 2f;
        float halfHeight = roomSize.y / 2f;
        Vector3 position = offset + new Vector3(
            Random.Range(-halfWidth + 4f, Mathf.Max(-halfWidth + 4f, halfWidth - 3.5f)),
            Random.Range(-halfHeight + 1.2f, halfHeight - 1.2f),
            0f);

        GameObject secretObject = new GameObject("Secret_" + kind);
        secretObject.transform.position = position;
        currentRoomObjects.Add(secretObject);

        SpriteRenderer sr = secretObject.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = -1;
        if (stage != null) sr.color = stage.decorationTint;

        CircleCollider2D trigger = secretObject.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = kind == SecretSpot.Kind.HiddenStone ? 0.4f : 0.55f;
        if (kind == SecretSpot.Kind.BaleteTree) trigger.offset = new Vector2(0f, -0.5f);

        SpriteRenderer sparkleRenderer = null;
        if (secrets.sparkle != null)
        {
            GameObject sparkleObject = new GameObject("Sparkle");
            sparkleObject.transform.SetParent(secretObject.transform, false);
            sparkleObject.transform.localPosition = new Vector3(0.25f, 0.3f, 0f);
            sparkleRenderer = sparkleObject.AddComponent<SpriteRenderer>();
            sparkleRenderer.sprite = secrets.sparkle;
            sparkleRenderer.sortingOrder = 5;
            if (glowMaterial != null) sparkleRenderer.sharedMaterial = glowMaterial;
        }

        secretObject.AddComponent<SecretSpot>().Setup(this, kind, sparkleRenderer);
    }

    // Testing only (StageDebugKeys F3): put a portal of this type in the middle of the room.
    public void DebugSpawnPortal(RoomType type)
    {
        activePortals.Add(CreatePortal(type, currentRoomOffset));
    }

    // Kept so the old Door script still compiles; portals replaced the door.
    public void EnterDoor()
    {
        if (roomClearedPanel != null) roomClearedPanel.SetActive(false);
        if (dungeonCompletePanel != null) dungeonCompletePanel.SetActive(false);
    }

    // ---------------------------------------------------------------- portals

    private void OfferPortals()
    {
        DungeonConfig stage = CurrentStage;
        List<RoomType> offer = pathRules.GenerateOffer(currentDepth + 1, FightsThisStage, shopOfferedThisStage);

        // Found this stage's secret and haven't been to the treasure yet: offer it.
        if (secretFoundThisStage && !treasureUsedThisStage) offer.Add(RoomType.Treasure);

        SpawnPortals(offer);
    }

    private void SpawnPortals(List<RoomType> types)
    {
        ClearPortals();

        // Hand-made room: the portals open in a row at its exit, the whole row kept inside the walls
        // (an exit in a corner used to push portals through the wall).
        if (currentBlueprint != null)
        {
            // Dry, clear, reachable floor near the design's exit (BlueprintBuilder.PortalSpots): never over a pit,
            // lava, ichor or water, never on a prop, never outside the walls.
            Vector3 exit = currentBlueprint.World(currentBlueprint.exit, currentRoomOffset);
            Vector3 entry = currentBlueprint.World(currentBlueprint.entry, currentRoomOffset);
            // The room's safe portal pads (reserved when it was built) light up and the portals rise on them;
            // only if there are more portals than pads do the extra ones look for their own spot.
            List<PortalPad> pads = PortalPad.Current.FindAll(p => p != null);
            int onPads = Mathf.Min(pads.Count, types.Count);
            int first = onPads == 1 && pads.Count == 3 ? 1 : 0;   // a single portal takes the middle pad
            for (int i = 0; i < onPads; i++)
            {
                PortalPad pad = pads[first + i];
                pad.LightUp(PortalColor(types[i]));
                activePortals.Add(CreatePortal(types[i], pad.transform.position));
            }
            if (types.Count > onPads)
            {
                List<Vector3> spots = BlueprintBuilder.PortalSpots(entry, exit, types.Count - onPads, RoomArea.Inside);
                for (int i = onPads; i < types.Count; i++) activePortals.Add(CreatePortal(types[i], spots[i - onPads]));
            }
            return;
        }

        if (hubPortalSpots != null && hubPortalSpots.Count > 0)
        {
            // Sprite camps: the way to the fight opens on the stairs (spot 1), the others beside them.
            if (combatOnStairs && hubPortalSpots.Count >= 3)
            {
                int fight = types.IndexOf(RoomType.Combat);
                if (fight < 0) fight = 0;
                int side = 0;
                for (int i = 0; i < types.Count; i++)
                {
                    int spot = i == fight ? 1 : (side++ == 0 ? 0 : 2);
                    if (i != fight && side > 2) spot = -1;
                    activePortals.Add(CreatePortal(types[i], spot >= 0 ? hubPortalSpots[spot] : RoomArea.SafeSpot(hubPortalSpots[1] + Vector3.up * 2.5f)));
                }
                return;
            }
            for (int i = 0; i < types.Count; i++)
                activePortals.Add(CreatePortal(types[i], i < hubPortalSpots.Count ? hubPortalSpots[i] : RoomArea.SafeSpot(hubPortalSpots[0] + Vector3.up * 2f)));
            return;
        }

        float x = currentRoomOffset.x + currentRoomSize.x / 2f - 1.3f;
        float usableHeight = currentRoomSize.y - 2.4f;
        float spacing = types.Count > 1 ? Mathf.Min(2.8f, usableHeight / (types.Count - 1)) : 0f;

        for (int i = 0; i < types.Count; i++)
        {
            float y = currentRoomOffset.y + (i - (types.Count - 1) / 2f) * spacing - 0.3f;
            activePortals.Add(CreatePortal(types[i], new Vector3(x, y, 0f)));
        }
    }

    private void ClearPortals()
    {
        foreach (GameObject portal in activePortals)
        {
            if (portal != null) Destroy(portal);
        }

        activePortals.Clear();
    }

    // Builds a portal out of plain parts: spinning ring + type icon + label.
    private GameObject CreatePortal(RoomType type, Vector3 position)
    {
        GameObject root = new GameObject("Portal_" + type);
        root.transform.position = position;

        CircleCollider2D trigger = root.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = 0.45f * portalScale;

        Color color = PortalColor(type);

        GameObject ring = new GameObject("Ring");
        ring.transform.SetParent(root.transform, false);
        ring.transform.localScale = Vector3.one * portalScale;
        SpriteRenderer ringRenderer = ring.AddComponent<SpriteRenderer>();
        ringRenderer.sprite = portalSprite;
        ringRenderer.color = color;
        ringRenderer.sortingOrder = 1;
        if (glowMaterial != null) ringRenderer.sharedMaterial = glowMaterial;

        Sprite icon = PortalIcon(type);
        if (icon != null)
        {
            GameObject iconObject = new GameObject("Icon");
            iconObject.transform.SetParent(root.transform, false);
            // Fit any icon (64 or 128 px) to about 0.7 units.
            float iconSize = Mathf.Max(icon.bounds.size.x, icon.bounds.size.y);
            iconObject.transform.localScale = Vector3.one * (iconSize > 0f ? 0.7f / iconSize : 0.7f);
            SpriteRenderer iconRenderer = iconObject.AddComponent<SpriteRenderer>();
            iconRenderer.sprite = icon;
            iconRenderer.sortingOrder = 3;
            if (glowMaterial != null) iconRenderer.sharedMaterial = glowMaterial;
        }

        // The boss portal shows THIS stage's boss on its red badge (its first idle frame, in its own colours).
        if (type == RoomType.Boss && CurrentStage != null && CurrentStage.bossPrefab != null)
        {
            EnemySpriteAnimator look = CurrentStage.bossPrefab.GetComponentInChildren<EnemySpriteAnimator>(true);
            Sprite face = look != null && look.idleFrames != null && look.idleFrames.Length > 0 ? look.idleFrames[0] : null;
            if (face != null)
            {
                GameObject faceObject = new GameObject("BossFace");
                faceObject.transform.SetParent(root.transform, false);
                faceObject.transform.localPosition = new Vector3(0f, -0.05f, 0f);
                float size = Mathf.Max(face.bounds.size.x, face.bounds.size.y);
                faceObject.transform.localScale = Vector3.one * (size > 0f ? 0.8f / size : 0.8f);
                SpriteRenderer faceRenderer = faceObject.AddComponent<SpriteRenderer>();
                faceRenderer.sprite = face;
                SpriteRenderer original = look.GetComponent<SpriteRenderer>();
                faceRenderer.color = original != null ? original.color : Color.white;
                faceRenderer.sortingOrder = 4;
                if (glowMaterial != null) faceRenderer.sharedMaterial = glowMaterial;
            }
        }

        GameObject label = new GameObject("Label");
        label.transform.SetParent(root.transform, false);
        label.transform.localPosition = new Vector3(0f, 0.5f * portalScale + 0.35f, 0f);
        TextMeshPro text = label.AddComponent<TextMeshPro>();
        text.text = PortalLabel(type);
        text.fontSize = 3f;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.Lerp(color, Color.white, 0.5f);
        text.outlineWidth = 0.25f;
        text.outlineColor = new Color32(0, 0, 0, 255);
        text.rectTransform.sizeDelta = new Vector2(4f, 1f);
        text.sortingOrder = 4;

        Portal portal = root.AddComponent<Portal>();
        portal.Setup(this, type, ring.transform);

        return root;
    }

    private Color PortalColor(RoomType type)
    {
        switch (type)
        {
            case RoomType.Combat: return new Color(0.95f, 0.9f, 0.8f, 1f);
            case RoomType.Elite: return new Color(1f, 0.45f, 0.15f, 1f);
            case RoomType.Event: return new Color(0.75f, 0.4f, 1f, 1f);
            case RoomType.Loot: return new Color(1f, 0.85f, 0.2f, 1f);
            case RoomType.Shop: return new Color(0.3f, 1f, 0.5f, 1f);
            case RoomType.Shrine: return new Color(0.4f, 0.85f, 1f, 1f);
            case RoomType.Boss: return new Color(1f, 0.12f, 0.15f, 1f);
            case RoomType.NextStage: return new Color(0.65f, 0.35f, 1f, 1f);
            case RoomType.Treasure: return new Color(1f, 0.7f, 0.05f, 1f);
            default: return Color.white;
        }
    }

    private Sprite PortalIcon(RoomType type)
    {
        switch (type)
        {
            case RoomType.Combat: return combatIcon;
            case RoomType.Elite: return eliteIcon;
            case RoomType.Event: return eventIcon;
            case RoomType.Loot: return lootIcon;
            case RoomType.Shop: return shrineIcon;
            case RoomType.Shrine: return shrineIcon;
            case RoomType.Boss: return bossIcon;
            case RoomType.NextStage: return nextStageIcon;
            case RoomType.Treasure: return treasureIcon;
            default: return null;
        }
    }

    private string PortalLabel(RoomType type)
    {
        switch (type)
        {
            case RoomType.Boss:
                return CurrentStage != null && CurrentStage.isChapterBoss ? "CHAPTER BOSS" : "BOSS";
            case RoomType.NextStage:
                return "STAGE " + (CurrentDungeonNumber + 1);
            case RoomType.Shop:
                return "SHRINE";
            default:
                return type.ToString().ToUpper();
        }
    }

    // ---------------------------------------------------------------- room builders

    private void BuildFightRoom(bool elite)
    {
        if (UsesBlueprints) { BuildBlueprintRoom(elite ? RoomType.Elite : RoomType.Combat); return; }

        DungeonConfig stage = CurrentStage;
        RoomConfig config = PickRoomConfig();
        float size = Mathf.Max(0.5f, stage.roomSizeMultiplier);
        Vector2 roomSize = config.roomSize * size;
        Vector3 offset = EnterNewRoom(roomSize, elite ? RoomType.Elite : RoomType.Combat);

        SetGroundLook(stage, config.groundSprite, config.groundColor, false);
        if (stage.riverChance > 0f && Random.value < stage.riverChance && riverWater != null && riverWater.Length > 0)
        {
            currentRiver = RiverBuilder.Build(offset, roomSize, riverWater, riverBank, stage.bridgeSprite, stage.waterTint,
                                              riverRocks, currentRoomObjects);
        }
        SpawnDecorations(roomSize, offset, Mathf.RoundToInt(StageDecorationCount(stage) * size * size));

        Vector2 areaMin = config.spawnAreaMin * size + (Vector2)offset;
        Vector2 areaMax = config.spawnAreaMax * size + (Vector2)offset;

        // Keep enemies a few steps away from where the player arrives (left side).
        areaMin.x = Mathf.Min(areaMax.x, Mathf.Max(areaMin.x, EntryPoint().x + entrySafeDistance));

        // The stage's secret hides in every fight room until the player finds it.
        if (!secretFoundThisStage && !treasureUsedThisStage) SpawnSecret(roomSize, offset, stage);

        SpawnFieldHazards(stage, offset, roomSize, Mathf.RoundToInt(stage.hazardsPerRoom * size));
        SpawnAmbient(stage, offset, roomSize, 1f);

        int baseCount = Mathf.Max(1, Mathf.RoundToInt(config.enemyCount * Mathf.Max(0.1f, stage.enemyCountMultiplier)));
        int normalEnemies = elite ? Mathf.Max(1, baseCount - 2) : baseCount;
        enemiesRemaining = normalEnemies;

        if (spawner != null)
        {
            spawner.StartSpawning(normalEnemies, areaMin, areaMax, stage.enemyHealthMultiplier, stage.enemyDamageMultiplier,
                stage.enemyPrefab, stage.extraEnemyPrefabs);
        }

        if (elite)
        {
            SpawnEliteEnemy(stage, areaMin, areaMax);
            enemiesRemaining++;
        }
        else if (Random.value < combatLootBoxChance)
        {
            Vector3 boxPosition = new Vector3(Random.Range(areaMin.x, areaMax.x), Random.Range(areaMin.y, areaMax.y), 0f);
            SpawnLootBox(boxPosition, -1);
        }
    }

    // One big, tinted, extra-tough copy of the stage's normal enemy.
    private GameObject SpawnEliteEnemy(DungeonConfig stage, Vector2 areaMin, Vector2 areaMax)
    {
        // The stage's own Elite monster if it has one, else a big tinted normal enemy.
        bool ownElite = stage.elitePrefab != null;
        GameObject prefab = ownElite ? stage.elitePrefab
                          : stage.enemyPrefab != null ? stage.enemyPrefab : (spawner != null ? spawner.itemPrefab : null);
        if (prefab == null) return null;

        Vector3 position = new Vector3((areaMin.x + areaMax.x) / 2f, (areaMin.y + areaMax.y) / 2f, 0f);
        GameObject elite = Instantiate(prefab, position, Quaternion.identity);
        elite.name = "Elite_" + prefab.name;

        ApplyDifficulty(elite, stage.enemyHealthMultiplier * eliteHealthMultiplier, stage.enemyDamageMultiplier * eliteDamageMultiplier);
        Balance.SetHealth(elite, Balance.EliteHP(CurrentDungeonNumber));   // the curve lives in Combat/Balance

        EnemyHealth eliteHealth = elite.GetComponent<EnemyHealth>();
        if (eliteHealth != null) { eliteHealth.SetBarColor(EnemyHealth.EliteBar); eliteHealth.isElite = true; }

        EnemySpriteAnimator look = elite.GetComponentInChildren<EnemySpriteAnimator>();
        if (look != null)
        {
            look.visualScale *= eliteSizeMultiplier;
            if (!ownElite) look.SetTint(eliteTint);   // a unique Elite keeps its own colours
        }
        return elite;
    }

    // Shrine room (side room, once per stage). You pick ONE:
    //  - REST: the old shrine, heals you fully and refills energy (the shopkeeper leaves), or
    //  - SHOP: step up to the shopkeeper to open the shop window (buying closes the shrine).
    private void BuildShopRoom()
    {
        if (hubRoomSprite != null) { BuildHubRoom(); return; }
        DungeonConfig stage = CurrentStage;
        RoomConfig config = PickRoomConfig();
        Vector3 offset = EnterNewRoom(config.roomSize, RoomType.Shop);
        shopOfferedThisStage = true;

        SetGroundLook(stage, config.groundSprite, config.groundColor, false);
        // Market buildings around the edges; the middle stays clear.
        SpawnDecorations(config.roomSize, offset, shopRoomDecorationCount, shopRoomDecorations,
            null, new Rect(-4.5f, -2f, 9.5f, 6.5f), false);

        // Both are above the middle, so you can walk straight to the portals past them.
        Shrine shrine = SpawnShrine(offset + new Vector3(-2f, 1.4f, 0f), 0.7f);
        CreateWorldLabel(shrine.transform.position + new Vector3(0f, 1.6f, 0f), "REST", new Color(0.5f, 0.9f, 1f, 1f));

        GameObject keeper = SpawnShopkeeper(offset + new Vector3(2f, 1.4f, 0f), shrine);
        GameObject keeperLabel = CreateWorldLabel(keeper.transform.position + new Vector3(0f, 1.6f, 0f), "SHOP", new Color(0.4f, 1f, 0.5f, 1f));

        shrine.onUsed = () =>
        {
            Destroy(keeper);
            Destroy(keeperLabel);
        };

        enemiesRemaining = 0;
        roomAlreadyCleared = true;
        OfferPortals();
    }

    // ---------------------------------------------------------------- Rest & Upgrade Hub
    // The SHRINE side room as the user's picture (Room/HubLayout): walk up to
    //   REST (beds: full HP + energy, once), the CRYSTAL (Stage Gate), the SHOP (potions; STATS tab = permanent
    //   stats for crystals), STORAGE (the chest: swap / drop gear) and ENHANCE (the forge: gear +1..+5 for crystals).
    // Everything works in one visit. Portals open on the big rug by the stairs.
    private int gearDropsThisTry;   // gear drops on this stage in this try (see StageRetry.GearGiven)
    private List<Vector3> hubPortalSpots;
    private bool combatOnStairs;   // sprite camps: the Combat portal takes the stairs spot
    private bool hubLit;

    // Developer mode MAX ALL (Stage Gate button, user 2026-12-14): every catalog item your hero can use
    // (into the bag, empty slots get worn; the book's saved stars are not touched), +9999 gold, +999 crystals, 3 top-tier (Mutya) gems of every
    // element, and every forge slot at +10. Only for this run (forge/gems reset on a new run like always).
    public void DevMaxAll()
    {
        if (!DevMode.On) return;
        PlayerGear gear = FindAnyObjectByType<PlayerGear>();
        if (gear != null)
        {
            int added = 0;
            foreach (CatalogEntry entry in GearCatalog.All)
            {
                if ((entry.hero != 0 && entry.hero != gear.heroNumber) || !gear.CanUse(entry.slot) || gear.foundIds.Contains(entry.id)) continue;
                GearItem item = GearFactory.Make(entry, CurrentDungeonNumber, gearIcons, gear);
                if (item == null) continue;
                gear.foundIds.Add(entry.id);
                // Straight into the bag / empty slot: NOT TryAdd, so the magic book's "obtained" stars
                // (saved for good) stay as the real player earned them.
                if (!gear.equipped.ContainsKey(item.slot)) gear.equipped[item.slot] = item;
                else gear.bag.Add(item);
                added++;
            }
            GearForge.SetMaxLevels(gear.heroNumber);
            foreach (Element element in GearForge.GemElements) GearForge.AddGem(element, GearForge.MaxTier, 3);
            gear.Refresh();
            Debug.Log("[DevMode] MAX ALL: " + added + " items added");
        }
        PlayerCurrency gold = FindAnyObjectByType<PlayerCurrency>();
        if (gold != null) gold.AddRelics(9999);
        CrystalBank.Add(999);
        PlayerHealth hero = FindAnyObjectByType<PlayerHealth>();
        if (hero != null) DamagePopup.ShowAbove(hero, "DEV: EVERYTHING MAXED!", new Color(0.85f, 0.55f, 1f, 1f));
        GameAudio.Play(Sfx.Levelup, 0.9f);
        GameAudio.Play(Sfx.Coin, 0.9f);
    }

    private void BuildHubRoom()
    {
        Vector2 size = HubLayout.RoomSize;
        Vector3 offset = EnterNewRoom(size, RoomType.Shop);
        shopOfferedThisStage = true;

        // The picture has its own floor and walls: hide the tiled ones (their colliders stay).
        foreach (Transform t in new[] { wallTop, wallBottom, wallLeft, wallRight, ground != null ? ground.transform : null })
            if (t != null) foreach (SpriteRenderer sr in t.GetComponentsInChildren<SpriteRenderer>()) sr.enabled = false;

        GameObject picture = new GameObject("HubRoom");
        picture.transform.position = offset;
        SpriteRenderer art = picture.AddComponent<SpriteRenderer>();
        art.sprite = hubRoomSprite;
        art.sortingOrder = -10;
        if (glowMaterial != null) art.sharedMaterial = glowMaterial;   // its own warm lighting, not the stage's
        currentRoomObjects.Add(picture);

        foreach (Vector4 block in HubLayout.Blocks)
        {
            Rect r = HubLayout.WorldRect(block, offset);
            GameObject wall = new GameObject("HubBlock");
            wall.transform.position = r.center;
            wall.AddComponent<BoxCollider2D>().size = r.size;
            currentRoomObjects.Add(wall);
            RoomArea.AddObstacle(r);
        }

        // REST or SHOP, not both (user 2026-12-14): resting closes the shop, buying anything puts the beds out.
        bool shopClosed = false;
        GameObject rest = HubStation("Rest", HubLayout.Rest, offset, 0.9f);
        Shrine beds = rest.AddComponent<Shrine>();
        beds.onUsed = () =>
        {
            shopClosed = true;
            PlayerHealth hero = FindAnyObjectByType<PlayerHealth>();
            if (hero != null) DamagePopup.ShowAbove(hero, "RESTED!  The shop is closed now", new Color(0.6f, 0.9f, 1f, 1f));
        };
        CreateWorldLabel(HubLayout.World(HubLayout.GateLabel, offset) + new Vector3(0f, -0.7f, 0f), "REST  or  SHOP  -  choose one", new Color(1f, 0.85f, 0.5f, 1f));

        // The crystal = the Stage Gate.
        HubStation("StageGate", HubLayout.Gate, offset, 0.8f).AddComponent<ShopCounter>().onPlayerArrived = player =>
            StageGateScreen.Open(this, roomIntro != null ? roomIntro.ribbonSprite : null, roomIntro != null ? roomIntro.paperSprite : null);
        CreateWorldLabel(HubLayout.World(HubLayout.GateLabel, offset), "STAGE GATE", new Color(0.7f, 0.9f, 1f, 1f));

        HubStation("Shop", HubLayout.Shop, offset, 0.9f).AddComponent<ShopCounter>().onPlayerArrived = player =>
        {
            if (shopClosed)
            {
                PlayerHealth hero = player.GetComponent<PlayerHealth>();
                if (hero != null) DamagePopup.ShowAbove(hero, "SHOP CLOSED - you rested", new Color(1f, 0.5f, 0.4f, 1f));
                GameAudio.Play(Sfx.Door, 0.6f, 0.8f, 1f);
                return;
            }
            OpenShop(player, beds);   // buying anything closes the beds (Shrine.Close)
        };

        HubStation("Storage", HubLayout.Storage, offset, 0.8f).AddComponent<ShopCounter>().onPlayerArrived = player =>
        {
            PlayerGear gear = player.GetComponent<PlayerGear>();
            if (gear != null) GearScreen.Open(gear);
        };

        HubStation("Enhance", HubLayout.Enhance, offset, 0.8f).AddComponent<ShopCounter>().onPlayerArrived = player =>
        {
            PlayerGear gear = player.GetComponent<PlayerGear>();
            if (gear != null) EnhanceScreen.Open(gear, roomIntro != null ? roomIntro.ribbonSprite : null, roomIntro != null ? roomIntro.paperSprite : null);
        };

        // The hub's own warm light (put back when you leave: MoveToNewRoom).
        if (globalLight != null) { globalLight.color = Color.white; globalLight.intensity = 1f; }
        hubLit = true;

        TeleportPlayer(HubLayout.World(HubLayout.Entry, offset));
        hubPortalSpots = new List<Vector3>();
        foreach (Vector2 p in HubLayout.Portals) hubPortalSpots.Add(HubLayout.World(p, offset));

        enemiesRemaining = 0;
        roomAlreadyCleared = true;
        OfferPortals();
    }

    private GameObject HubStation(string name, Vector2 px, Vector3 offset, float radius)
    {
        GameObject station = new GameObject("Hub_" + name);
        station.transform.position = HubLayout.World(px, offset);
        CircleCollider2D trigger = station.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = radius;
        currentRoomObjects.Add(station);
        return station;
    }

    // Monsters drop crystals (the saved currency, Items/CrystalBank).
    // A Hiyas gem (tier 1). proChance: how often it is one of this stage's PRO elements.
    public void DropGem(Vector3 position, float proChance)
    {
        Element[] pro = ProElements();
        Element element = pro.Length > 0 && Random.value < proChance ? pro[Random.Range(0, pro.Length)]
                        : GearForge.GemElements[Random.Range(0, GearForge.GemElements.Length)];
        position = RoomArea.SafeSpot(position + (Vector3)(Random.insideUnitCircle * 0.5f), 0.5f);
        GameObject gem = CreateItem("Gem_" + element, GearForge.Icon(element), position, 1.2f, 0.35f);
        GemPickup pickup = gem.AddComponent<GemPickup>();
        pickup.element = element;
        pickup.tier = 1;
    }

    public void DropCrystals(Vector3 position, int amount)
    {
        if (amount <= 0) return;
        GameObject crystal = CreateItem("Crystal", CrystalBank.Icon, position + (Vector3)(Random.insideUnitCircle * 0.4f), 1.4f, 0.35f);
        crystal.AddComponent<CrystalPickup>().value = amount;
    }

    private GameObject SpawnShopkeeper(Vector3 position, Shrine shrine)
    {
        Sprite first = drops.shopkeeperFrames != null && drops.shopkeeperFrames.Length > 0 ? drops.shopkeeperFrames[0] : shopIcon;
        GameObject keeper = CreateItem("Shopkeeper", first, position, 1.6f, 0.44f);

        SpriteFlipbook idle = keeper.AddComponent<SpriteFlipbook>();
        idle.frames = drops.shopkeeperFrames;
        idle.framesPerSecond = 8f;

        keeper.AddComponent<ShopCounter>().onPlayerArrived = player => OpenShop(player, shrine);
        return keeper;
    }

    private void OpenShop(GameObject player, Shrine shrine)
    {
        PlayerCurrency gold = player.GetComponent<PlayerCurrency>();
        if (gold == null || potionBar == null) return;

        PlayerHUD hud = FindAnyObjectByType<PlayerHUD>();
        string energyName = hud != null ? hud.energyLabel : "Energy";   // "Mana" for Babaylan

        // Everything the shop sells: a row per potion, a column per size. Bigger sizes are shown
        // but locked until their stage (PotionTiers.UnlockStage). Add new items here.
        int stage = CurrentDungeonNumber;
        List<ShopOffer> offers = new List<ShopOffer>();
        AddPotionRow(offers, 0, "HP", hpSlot, drops.healthPotionTiers, PotionTiers.Restore, PotionTiers.Price, " HP", stage);
        AddPotionRow(offers, 1, "SPIRIT", spiritSlot, drops.spiritPotionTiers, PotionTiers.Restore, PotionTiers.SpiritPrice, " " + energyName, stage);
        AddPotionRow(offers, 2, "LUNAS", lunasSlot, drops.lunasPotionTiers, PotionTiers.LunasRestore, PotionTiers.LunasPrice, " HP & " + energyName, stage);
        string[] speedText = new string[PotionTiers.Count];
        for (int t = 0; t < PotionTiers.Count; t++)
        {
            speedText[t] = Mathf.RoundToInt((PotionTiers.SpeedMultiplier[t] - 1f) * 100f) + "% faster, " + PotionTiers.SpeedSeconds[t] + "s";
        }
        AddPotionRow(offers, 3, "SPEED", speedSlot, drops.speedPotionTiers, null, PotionTiers.SpeedPrice, "", stage, speedText);

        // STATS tab: STR / INT / DEX potions for this run, paid with gold.
        PlayerStats stats = player.GetComponent<PlayerStats>();
        if (stats != null)
        {
            AddStatRow(offers, 0, PlayerStats.Stat.STR, "attack damage", drops.strPotionTiers, stats, player);
            AddStatRow(offers, 1, PlayerStats.Stat.INT, energyName.ToLower() + " + skill power", drops.intPotionTiers, stats, player);
            AddStatRow(offers, 2, PlayerStats.Stat.DEX, "faster attacks", drops.dexPotionTiers, stats, player);
        }
        AddCrystalRow(offers, player);

        ShopScreen.Open(offers, gold,
            roomIntro != null ? roomIntro.ribbonSprite : null,
            roomIntro != null ? roomIntro.paperSprite : null,
            treasureIcon, () => { if (shrine != null) shrine.Close(); });
    }

    // One shop row: the Mini, Greater, Large and Full size of a potion.
    private void AddPotionRow(List<ShopOffer> offers, int row, string label, PotionBar.Slot slot, Sprite[] icons,
                              int[] amounts, int[] prices, string what, int stage, string[] effects = null)
    {
        for (int tier = 0; tier < PotionTiers.Count; tier++)
        {
            int size = tier;
            bool locked = !PotionTiers.IsUnlocked(size, stage);
            string unlockText = "Unlocks at Stage " + PotionTiers.UnlockStage[size];
            offers.Add(new ShopOffer
            {
                row = row, column = size, rowLabel = label, locked = locked,
                name = PotionTiers.Names[size],
                effect = locked ? unlockText : effects != null ? effects[size] : PotionTiers.Label(amounts, size) + what,
                icon = icons != null && size < icons.Length ? icons[size] : null,
                price = prices[size],
                whyNot = () => locked ? unlockText : potionBar.IsMaxed(slot) ? "You can't carry any more" : null,
                give = () => potionBar.Add(slot, size),
                owned = () => "have " + slot.count + "/" + potionBar.maxPerSlot,
                columnTitle = PotionTiers.Names[size].ToUpper()
            });
        }
    }

    // One STATS row: Small / Medium / Large potion = +1 / +2 / +3 points of a stat for THIS RUN, paid with gold
    // (Items/PotionTiers.Stat*; every stat potion bought makes the next one StatPriceStep gold dearer).
    // Crystals no longer buy stats: they go into slot Enhance + Hiyas gems (Shrine).
    private int statPotionsBought;

    // STATS tab, 4th row (user 2026-12-14): the purple crystals that ENHANCE gear (+1..+10), bought with
    // gold. Bigger packs are cheaper per crystal; every 2 crystals bought this run add +1 gold per crystal in the pack.
    private static readonly int[] CrystalPack = { 1, 3, 6, 10 };
    private static readonly int[] CrystalPackPrice = { 10, 27, 50, 78 };
    private static readonly string[] CrystalPackName = { "Crystal", "Pouch", "Bundle", "Chest" };
    private int crystalsBought;

    private void AddCrystalRow(List<ShopOffer> offers, GameObject player)
    {
        PlayerHealth health = player.GetComponent<PlayerHealth>();
        for (int i = 0; i < CrystalPack.Length; i++)
        {
            int pack = i;
            offers.Add(new ShopOffer
            {
                page = 1, row = 3, column = pack, rowLabel = "CRYSTAL",
                name = CrystalPackName[pack] + " of crystals",
                effect = "+" + CrystalPack[pack] + " crystal" + (CrystalPack[pack] > 1 ? "s" : "") + " - enhance gear at the forge",
                icon = CrystalBank.Icon,
                price = CrystalPackPrice[pack],
                priceNow = () => CrystalPackPrice[pack] + crystalsBought * CrystalPack[pack] / 2,
                give = () =>
                {
                    CrystalBank.Add(CrystalPack[pack]);
                    crystalsBought += CrystalPack[pack];
                    if (health != null) DamagePopup.ShowAbove(health, "+" + CrystalPack[pack] + " CRYSTAL", new Color(0.8f, 0.55f, 1f, 1f));
                },
                owned = () => "have " + CrystalBank.Count
            });
        }
    }

    private void AddStatRow(List<ShopOffer> offers, int row, PlayerStats.Stat stat, string what, Sprite[] icons,
                            PlayerStats stats, GameObject player)
    {
        PlayerHealth health = player.GetComponent<PlayerHealth>();
        for (int size = 0; size < 3; size++)
        {
            int tier = size;
            int points = PotionTiers.StatPoints[tier];
            offers.Add(new ShopOffer
            {
                page = 1, row = row, column = tier, rowLabel = stat.ToString(),
                columnTitle = PotionTiers.StatNames[tier].ToUpper(),
                name = PotionTiers.StatNames[tier] + " " + stat + " potion",
                effect = "+" + points + " " + stat + " this run, " + what,
                icon = icons != null && tier < icons.Length ? icons[tier] : null,
                price = PotionTiers.StatPrice[tier],
                priceNow = () => PotionTiers.StatPrice[tier] + PotionTiers.StatPriceStep * statPotionsBought,
                give = () =>
                {
                    stats.Add(stat, points);
                    statPotionsBought++;
                    if (health != null) DamagePopup.ShowAbove(health, "+" + points + " " + stat, new Color(0.8f, 0.6f, 1f, 1f));
                },
                owned = () => "now " + stats.Base(stat)
            });
        }
    }

    // 3 free reward boxes in a row (a weapon if you're missing one, plus different buffs).
    // Taking one makes the others vanish, then onPicked runs.
    private void SpawnRewardChoice(Vector3 center, System.Action onPicked, int buffAmount = 1)
    {
        List<LootBox.Reward> rewards = new List<LootBox.Reward>();
        PlayerShooter shooter = FindAnyObjectByType<PlayerShooter>();
        bool weaponLeft = false;
        if (weaponBuffRewards && shooter != null && shooter.enabled && weaponRewards != null)
        {
            foreach (BulletPool w in weaponRewards) if (w != null && !shooter.HasWeapon(w)) weaponLeft = true;
        }
        if (weaponLeft) rewards.Add(LootBox.Reward.Weapon);

        List<LootBox.Reward> buffs = new List<LootBox.Reward>
        {
            LootBox.Reward.Speed, LootBox.Reward.EnergyRegen, LootBox.Reward.Relics
        };
        if (weaponBuffRewards)
        {
            buffs.Add(LootBox.Reward.Damage);
            buffs.Add(LootBox.Reward.AttackSpeed);
        }
        while (rewards.Count < 3 && buffs.Count > 0)
        {
            int pick = Random.Range(0, buffs.Count);
            rewards.Add(buffs[pick]);
            buffs.RemoveAt(pick);
        }

        List<GameObject> choiceObjects = new List<GameObject>();
        for (int i = 0; i < rewards.Count; i++)
        {
            Vector3 position = center + new Vector3((i - (rewards.Count - 1) / 2f) * 2.5f, 0f, 0f);
            LootBox box = SpawnLootBox(position, 0);
            if (box == null) continue;

            box.reward = rewards[i];
            box.amount = buffAmount;
            choiceObjects.Add(box.gameObject);
            string label = RewardLabel(rewards[i]);
            if (buffAmount > 1 && rewards[i] == LootBox.Reward.Relics) label = "+" + (15 * buffAmount) + " GOLD";
            else if (buffAmount > 1 && rewards[i] != LootBox.Reward.Weapon) label += " x" + buffAmount;
            choiceObjects.Add(CreateWorldLabel(position + new Vector3(0f, 1.1f, 0f), label, new Color(1f, 0.9f, 0.5f, 1f)));

            GameObject chosen = box.gameObject;
            box.onOpened = () =>
            {
                foreach (GameObject other in choiceObjects) if (other != null && other != chosen) Destroy(other);
                onPicked?.Invoke();
            };
        }

        // No loot box prefab: nothing to pick, open the way on at once.
        if (choiceObjects.Count == 0) onPicked?.Invoke();
    }

    // Treasure (rare side room): get past the traps from left to right, then pick 1 of 3
    // stronger rewards. The fight choice comes back after you take one.
    // The treasure room (2026-12-13, user's treasure-room sheet): a tall themed vault. You come in at the
    // bottom, climb past rows of traps, walk up the carpeted dais and step on the chest at the top.
    // The loot spills onto the steps and the portals open around the dais. Theme per stage: Room/StageTheme.
    private void BuildTreasureRoom()
    {
        DungeonConfig stage = CurrentStage;
        Vector2 size = treasureRoomSize;
        Vector3 offset = EnterNewRoom(size, RoomType.Treasure);
        treasureUsedThisStage = true;
        int number = CurrentDungeonNumber;

        SetGroundLook(stage, null, Color.white, false);
        float halfW = size.x / 2f, halfH = size.y / 2f;
        float top = offset.y + halfH, bottom = offset.y - halfH;
        Color glow = StageTheme.Glow(number), stone = StageTheme.Stone(number);
        DressTreasureVault(offset, size, number);

        // The dais + chest at the top.
        Vector3 daisFeet = new Vector3(offset.x, top - 4.4f, 0f);
        Vector3 chestFeet = daisFeet + new Vector3(0f, 2.1f, 0f);
        if (stageArt != null && stageArt.dais != null) StageTheme.Place("Dais", stageArt.dais, daisFeet, 4.4f, stone, -2, currentRoomObjects);
        GameObject chestObject = StageTheme.Place("TreasureChest", stageArt != null && stageArt.chest != null ? stageArt.chest : treasureIcon,
            chestFeet, 1.7f, Color.white, 1, currentRoomObjects);
        Bounds look = chestObject.GetComponent<SpriteRenderer>().bounds;
        LootChest chest = LootChest.Setup(chestObject, look);
        CreateWorldLabel(chestFeet + new Vector3(0f, 2.1f, 0f), StageTheme.Name(number).ToUpper(), new Color(1f, 0.85f, 0.3f, 1f));

        // Themed crystals, braziers and candles around the vault (like the sheet).
        if (stageArt != null)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                if (stageArt.brazier != null) StageTheme.Place("Brazier", stageArt.brazier, daisFeet + new Vector3(side * 3.1f, 0.4f, 0f), 1.1f, glow, 0, currentRoomObjects, glowMaterial);
                if (stageArt.crystal != null)
                {
                    StageTheme.Place("Crystal", stageArt.crystal, new Vector3(offset.x + side * (halfW - 1.2f), top - 1.6f, 0f), 1.2f, glow, 0, currentRoomObjects, glowMaterial);
                    StageTheme.Place("Crystal", stageArt.crystal, new Vector3(offset.x + side * (halfW - 1.0f), bottom + 2.2f, 0f), 1.0f, glow, 0, currentRoomObjects, glowMaterial);
                }
                if (stageArt.candles != null) StageTheme.Place("Candles", stageArt.candles, new Vector3(offset.x + side * 1.6f, bottom + 0.5f, 0f), 0.7f, Color.white, 0, currentRoomObjects, glowMaterial);
            }
        }

        // Rows of traps between the entrance and the dais.
        TreasureRoomBuilder.BuildRows(hazards, offset, size, bottom + 3f, daisFeet.y - 1.2f, number, currentRoomObjects);

        enemiesRemaining = 0;
        roomAlreadyCleared = true;

        chest.onOpened = spill =>
        {
            DropGear(spill, GearFactory.DropKind.Any, 0.3f);
            DropGem(spill + new Vector3(0f, -0.8f, 0f), 0.3f);
            int piles = Mathf.Max(treasureBuffAmount, TreasureGoldPiles);   // a LOT of gold
            for (int i = 0; i < piles; i++) DropGoldPile(spill + new Vector3((i % 4 - 1.5f) * 0.9f, -0.5f - 0.45f * (i / 4), 0f));
            DropCrystals(spill, 2);
            hubPortalSpots = new List<Vector3>
            {
                daisFeet + new Vector3(-3.2f, -0.9f, 0f),
                daisFeet + new Vector3(3.2f, -0.9f, 0f),
                daisFeet + new Vector3(0f, -1.6f, 0f)
            };
            OfferPortals();
        };
    }

    // Treasure vault look (user 2026-12-14: like the sprite camps): castle floor tile per stage theme, a
    // plaza under the dais, a royal runner from the door, the theme's wall panel on the back wall, a soft
    // gradient of the theme glow falling from the dais + a radial glow behind it, and castle props
    // (columns, knight statues, gem piles, shield displays, banners) along the walls, away from the traps.
    private void DressTreasureVault(Vector3 offset, Vector2 size, int number)
    {
        if (campTiles == null || campTiles.Length == 0) return;
        float halfW = size.x / 2f, halfH = size.y / 2f;
        float top = offset.y + halfH, bottom = offset.y - halfH;
        Rect inside = new Rect(offset.x - halfW, bottom, size.x, size.y);
        Color glow = StageTheme.Glow(number);
        StageTheme.Kind kind = StageTheme.Of(number);
        bool dark = number % 2 == 0;   // the 2nd stage of a pair is darker

        string floor, plaza, wall; Color floorTint, plazaTint, wallTint;
        switch (kind)
        {
            case StageTheme.Kind.Forest:
                floor = "Floor_CrackedStone"; plaza = "Floor_MarbleChecker"; wall = "Wall_Ashlar";
                floorTint = new Color(0.78f, 0.86f, 0.72f); plazaTint = new Color(0.85f, 0.9f, 0.78f); wallTint = new Color(0.72f, 0.8f, 0.66f); break;
            case StageTheme.Kind.Crypt:
                floor = "Floor_DungeonRough"; plaza = "Floor_CrackedStone"; wall = "Wall_DungeonStone";
                floorTint = new Color(0.7f, 0.74f, 0.7f); plazaTint = new Color(0.72f, 0.8f, 0.74f); wallTint = new Color(0.66f, 0.72f, 0.68f); break;
            case StageTheme.Kind.Volcano:
                floor = "Floor_CaveDirt"; plaza = "Floor_CrackedStone"; wall = "Wall_CaveRock";
                floorTint = new Color(0.85f, 0.62f, 0.52f); plazaTint = new Color(0.8f, 0.55f, 0.48f); wallTint = new Color(0.7f, 0.5f, 0.45f); break;
            case StageTheme.Kind.Ice:
                floor = "Floor_CrackedStone"; plaza = "Floor_MarbleChecker"; wall = "Wall_Ashlar";
                floorTint = new Color(0.78f, 0.88f, 1f); plazaTint = new Color(0.82f, 0.9f, 1f); wallTint = new Color(0.75f, 0.86f, 1f); break;
            default:   // Arcane (castle / curse)
                floor = "Floor_MarbleChecker"; plaza = "Floor_CrackedStone"; wall = "Wall_Ashlar";
                floorTint = new Color(0.62f, 0.52f, 0.7f); plazaTint = new Color(0.66f, 0.5f, 0.62f); wallTint = new Color(0.6f, 0.48f, 0.66f); break;
        }
        if (dark) { floorTint *= 0.85f; plazaTint *= 0.85f; wallTint *= 0.85f; floorTint.a = plazaTint.a = wallTint.a = 1f; }

        if (ground != null) foreach (SpriteRenderer sr in ground.GetComponentsInChildren<SpriteRenderer>()) sr.enabled = false;
        CampFloor(CampTile(floor), inside, -7, floorTint);
        CampFloor(CampTile(plaza), new Rect(offset.x - 4.6f, top - 7.2f, 9.2f, 6.6f), -6, plazaTint);   // under the dais

        wallFaceOverride = CampTile(wall);
        wallStyleOverride = kind;
        WallDressing.FaceTint = wallTint;

        // Gradient light falling from the vault down to the door + a radial glow behind the dais.
        GameObject fall = new GameObject("VaultGradient");
        SpriteRenderer fsr = fall.AddComponent<SpriteRenderer>();
        fsr.sprite = UIKit.Gradient(UIKit.Alpha(glow, 0.34f), UIKit.Alpha(glow, 0f), false, 1f);
        fsr.drawMode = SpriteDrawMode.Sliced;
        fsr.size = new Vector2(size.x, size.y * 0.75f);
        fsr.sortingOrder = -4;
        if (glowMaterial != null) fsr.sharedMaterial = glowMaterial;
        fall.transform.position = new Vector3(offset.x, top - size.y * 0.375f, 0f);
        currentRoomObjects.Add(fall);

        GameObject halo = new GameObject("VaultHalo");
        SpriteRenderer hsr = halo.AddComponent<SpriteRenderer>();
        hsr.sprite = HeroAura.GlowSprite;
        hsr.color = UIKit.Alpha(Color.Lerp(glow, new Color(1f, 0.85f, 0.4f), 0.5f), 0.55f);
        hsr.sortingOrder = -4;
        if (glowMaterial != null) hsr.sharedMaterial = glowMaterial;
        halo.transform.position = new Vector3(offset.x, top - 3.2f, 0f);
        halo.transform.localScale = new Vector3(9f, 6f, 1f);
        currentRoomObjects.Add(halo);

        // Flat decals: a royal runner from the door up to the plaza.
        VaultProp("Deco_DncastleThroneHallRugRoyalRunner01", new Vector3(offset.x, bottom + 2.2f, 0f), 1.8f, new Color(0.95f, 0.8f, 0.8f), false, true);

        // Along the walls (top half beside the dais, bottom corners by the door) - the trap rows stay clear.
        foreach (float side in new[] { -1f, 1f })
        {
            float wallX = offset.x + side * (halfW - 0.9f);
            VaultProp("Deco_DncastleThroneHallColumnStoneCarved01", new Vector3(wallX, top - 2.6f, 0f), 1.1f, StageTheme.Stone(number), false);
            VaultProp("Deco_DncastleThroneHallStatueKnightPlinth01", new Vector3(offset.x + side * 5.4f, top - 4.9f, 0f), 1.4f, Color.Lerp(StageTheme.Stone(number), Color.white, 0.3f), false, false, side > 0);
            VaultProp("Deco_DncastleVaultCavePileGemsMixed01", new Vector3(offset.x + side * 2.2f, top - 2.9f, 0f), 1.3f, Color.white, true);
            VaultProp("Deco_DncastleThroneHallShieldDisplayCrossedSwords01", new Vector3(offset.x + side * 4.6f, top - 0.6f, 0f), 1.2f, Color.white, false);
            VaultProp("Deco_DncastleThroneHallColumnStoneCarved01", new Vector3(wallX, bottom + 1.4f, 0f), 1.0f, StageTheme.Stone(number), false);
        }
    }

    // One castle prop from campKit in the treasure vault: feet on the spot (flat = centred), wrapped for depth.
    private void VaultProp(string prefabName, Vector3 spot, float width, Color tint, bool glow, bool flat = false, bool flip = false)
    {
        GameObject prefab = CampPrefab(prefabName);
        if (prefab == null) return;
        GameObject prop = Instantiate(prefab);
        prop.name = prefabName;
        Bounds b0 = DecorBounds(prop);
        float scale = width / Mathf.Max(0.01f, b0.size.x);
        prop.transform.localScale = Vector3.Scale(prop.transform.localScale, new Vector3(scale, scale, 1f));
        foreach (SpriteRenderer sr in prop.GetComponentsInChildren<SpriteRenderer>())
        {
            sr.color = tint;
            if (flip) sr.flipX = !sr.flipX;
            if (glow && glowMaterial != null) sr.sharedMaterial = glowMaterial;
            if (flat) sr.sortingOrder = -5;
        }
        Bounds b = DecorBounds(prop);
        Vector3 shift = flat ? spot - b.center : new Vector3(spot.x - b.center.x, spot.y - b.min.y, 0f);
        prop.transform.position += new Vector3(shift.x, shift.y, 0f);
        if (flat) { currentRoomObjects.Add(prop); return; }
        currentRoomObjects.Add(DepthSort.WrapProp(prop, DecorBounds(prop)));
    }

    private string RewardLabel(LootBox.Reward reward)
    {
        switch (reward)
        {
            case LootBox.Reward.Weapon: return "NEW WEAPON";
            case LootBox.Reward.Speed: return "+SPEED";
            case LootBox.Reward.MaxHealth: return "+MAX HP";
            case LootBox.Reward.Damage: return "WEAPON UP";
            case LootBox.Reward.Relics: return "+15 GOLD";
            case LootBox.Reward.AttackSpeed: return "+ATTACK SPEED";
            case LootBox.Reward.EnergyRegen: return "+MAX ENERGY";
            default: return "???";
        }
    }

    private void RefillEnergy(float percent)
    {
        PlayerEnergy energy = FindAnyObjectByType<PlayerEnergy>();
        if (energy != null && percent > 0f) energy.GainEnergy(energy.maxEnergy * percent);
    }

    private string RewardText()
    {
        PlayerHUD hud = FindAnyObjectByType<PlayerHUD>();
        string energyName = hud != null ? hud.energyLabel : "Energy";
        return "+" + Mathf.RoundToInt(bossHealPercent * 100f) + "% HP   +" + Mathf.RoundToInt(bigFightEnergyPercent * 100f) + "% " + energyName;
    }

    // A pile of gold on the floor (the same one a boss drops).
    private void DropGoldPile(Vector3 position)
    {
        DungeonConfig stage = CurrentStage;
        GameObject boss = stage.bossPrefab != null ? stage.bossPrefab : bossPrefab;
        EnemyHealth bossHealth = boss != null ? boss.GetComponent<EnemyHealth>() : null;
        if (bossHealth == null || bossHealth.relicDropPrefab == null) return;
        currentRoomObjects.Add(Instantiate(bossHealth.relicDropPrefab, RoomArea.SafeSpot(position), Quaternion.identity));
    }

    private float runStartTime;

    // Beating the last stage's boss: the CHAMPION card (UI/ChampionScreen). Old RunCompletePanel = fallback.
    private void ShowChampion()
    {
        StageRetry.DeleteDisk();   // the run is won: nothing left to CONTINUE
        CharacterSelectManager select = FindAnyObjectByType<CharacterSelectManager>();
        HeroHUD hud = FindAnyObjectByType<HeroHUD>();
        HeroInfo hero = hud != null && select != null ? hud.Info(select.HeroNumber) : null;
        PlayerCurrency purse = FindAnyObjectByType<PlayerCurrency>();
        DungeonConfig stage = CurrentStage;
        GameObject boss = stage.bossPrefab != null ? stage.bossPrefab : bossPrefab;
        EnemySpriteAnimator bossLook = boss != null ? boss.GetComponentInChildren<EnemySpriteAnimator>() : null;
        try
        {
            ChampionScreen.Show(new ChampionScreen.Look
            {
                heroName = hero != null && !string.IsNullOrEmpty(hero.heroName) ? hero.heroName : "Champion",
                portrait = hero != null ? hero.portrait : null,
                ribbon = stageClearRibbons != null && stageClearRibbons.Length > 0 ? stageClearRibbons[0] : null,
                coin = treasureIcon,
                boss = bossLook != null && bossLook.idleFrames != null && bossLook.idleFrames.Length > 0 ? bossLook.idleFrames[0] : null,
                bossName = boss == null ? "The last boss" : MonsterLore.Of(boss.name) != null ? MonsterLore.Of(boss.name).name : boss.name.Replace("Boss_", ""),
                gold = purse != null ? purse.relics : 0,
                runSeconds = Time.time - runStartTime,
                stages = dungeons.Length
            });
        }
        catch (System.Exception e)
        {
            Debug.LogException(e);
            if (runCompletePanel != null) runCompletePanel.SetActive(true);
        }
    }

    // The STAGE CLEAR banner, made from this stage's own ribbon, props and boss.
    private void ShowStageClear()
    {
        DungeonConfig stage = CurrentStage;
        int index = CurrentDungeonNumber - 1;
        if (stageClearRibbons == null || stageClearRibbons.Length == 0)
        {
            if (dungeonCompletePanel != null) dungeonCompletePanel.SetActive(true);   // old panel as a fallback
            return;
        }

        Color[] titleColors =
        {
            new Color(1f, 0.95f, 0.6f, 1f), new Color(0.7f, 0.95f, 1f, 1f), new Color(0.85f, 0.88f, 0.95f, 1f),
            new Color(0.95f, 0.8f, 1f, 1f), new Color(1f, 0.75f, 0.7f, 1f)
        };

        StageClearBanner.Look look = new StageClearBanner.Look
        {
            stageName = "Stage " + CurrentDungeonNumber + "  -  " + stage.dungeonName,
            ribbon = stageClearRibbons[index % stageClearRibbons.Length],
            titleColor = titleColors[index % titleColors.Length],
            coin = treasureIcon,
            rewardText = RewardText()
        };

        // Up to 4 different props from this stage's decorations.
        GameObject[] props = stage.decorationPrefabs != null && stage.decorationPrefabs.Length > 0 ? stage.decorationPrefabs : decorationPrefabs;
        if (props != null)
        {
            List<GameObject> shuffled = new List<GameObject>(props);
            for (int i = 0; i < shuffled.Count && look.props.Count < 4; i++)
            {
                int pick = Random.Range(i, shuffled.Count);
                (shuffled[i], shuffled[pick]) = (shuffled[pick], shuffled[i]);
                SpriteRenderer sr = shuffled[i] != null ? shuffled[i].GetComponentInChildren<SpriteRenderer>() : null;
                if (sr != null && sr.sprite != null && !look.props.Contains(sr.sprite)) look.props.Add(sr.sprite);
            }
        }

        GameObject boss = stage.bossPrefab != null ? stage.bossPrefab : bossPrefab;
        EnemySpriteAnimator bossLook = boss != null ? boss.GetComponentInChildren<EnemySpriteAnimator>() : null;
        if (bossLook != null && bossLook.idleFrames != null && bossLook.idleFrames.Length > 0) look.boss = bossLook.idleFrames[0];

        StageClearBanner.Show(look);
    }

    private void HealPlayer(float percent)
    {
        if (percent <= 0f) return;
        PlayerHealth health = FindAnyObjectByType<PlayerHealth>();
        if (health != null) health.Heal(Mathf.CeilToInt(health.maxHealth * percent));
    }

    // A floating world-space text that belongs to the current room.
    private GameObject CreateWorldLabel(Vector3 position, string content, Color color)
    {
        GameObject label = new GameObject("Label_" + content);
        label.transform.position = position;
        TextMeshPro text = label.AddComponent<TextMeshPro>();
        text.text = content;
        text.fontSize = 3f;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;
        text.outlineWidth = 0.25f;
        text.outlineColor = new Color32(0, 0, 0, 255);
        text.rectTransform.sizeDelta = new Vector2(5f, 1f);
        text.sortingOrder = 4;
        currentRoomObjects.Add(label);
        return label;
    }

    private void BuildBossRoom(DungeonConfig stage)
    {
        if (UsesBlueprints && RoomBlueprints.Boss(CurrentDungeonNumber) != null) { BuildBlueprintRoom(RoomType.Boss); return; }

        float size = 1f + (Mathf.Max(0.5f, stage.roomSizeMultiplier) - 1f) * 0.5f;
        Vector2 arena = bossRoomSize * size;
        Vector3 offset = EnterNewRoom(arena, RoomType.Boss);

        SetGroundLook(stage, bossRoomGroundSprite, bossRoomColor, false);
        SpawnDecorations(arena, offset, Mathf.RoundToInt(bossRoomDecorations * size * size));
        SpawnAmbient(stage, offset, arena, 1f);

        enemiesRemaining = 1;

        GameObject stageBoss = stage.bossPrefab != null ? stage.bossPrefab : bossPrefab;
        GameObject bossInstance = Instantiate(stageBoss, offset + bossSpawnOffset, Quaternion.identity);
        ApplyDifficulty(bossInstance, stage.enemyHealthMultiplier, stage.enemyDamageMultiplier);
        Balance.SetHealth(bossInstance, Balance.BossHP(CurrentDungeonNumber));
        Balance.BoostDamage(bossInstance, Balance.BossDamageBoost);
        BossTipsCard.ShowFor(bossInstance, CurrentDungeonNumber, roomIntro);   // how-to-beat-it card after the loading screen
    }

    // A hand-made room from Room/RoomBlueprints: fights in order (room 1, 2, 3...), then the boss clearing.
    // The stage's Elite (PathRules picks which fight) stands on the blueprint's elite mark; in the other
    // rooms a normal monster stands there.
    private void BuildBlueprintRoom(RoomType type)
    {
        DungeonConfig stage = CurrentStage;
        bool boss = type == RoomType.Boss;
        List<RoomBlueprint> fights = RoomBlueprints.Fights(CurrentDungeonNumber);
        RoomBlueprint bp = boss ? RoomBlueprints.Boss(CurrentDungeonNumber)
                                : fights[Mathf.Clamp(currentDepth - 1, 0, fights.Count - 1)];

        pendingBlueprint = bp;
        Vector3 offset = EnterNewRoom(bp.size, type);

        SetGroundLook(stage, bossRoomGroundSprite, bossRoomColor, false);
        if (ground != null) ground.sortingOrder = -5;     // under the painted dirt (-4) and water (-3)
        PressurePlate.DartSprite = hazards != null ? hazards.trapArrow : null;
        PressurePlate.DartMaterial = hazards != null ? hazards.glowMaterial : null;
        LightShaft.GlowMaterial = glowMaterial;
        if (hazards != null) { SpikeFloor.DownSprite = hazards.spikesDown; SpikeFloor.WarnSprite = hazards.spikesWarn; SpikeFloor.UpSprite = hazards.spikesUp; }
        BlueprintBuilder.Art = stageArt;
        BlueprintBuilder.Stage = CurrentDungeonNumber;
        BlueprintBuilder.Glow = glowMaterial;
        BlueprintBuilder.RoomWallThickness = wallThickness;
        BlueprintBuilder.BonusChests = type == RoomType.Combat || type == RoomType.Elite ? Random.Range(1, 3) : 0;   // 1-2 far-corner loot chests
        BlueprintBuilder.Build(bp, offset, stage.kit, stage.decorationTint, stage.waterTint, stage.bridgeSprite, currentRoomObjects);
        if (BlueprintBuilder.LandingTopCenter.HasValue) OpenTopWall(BlueprintBuilder.LandingTopCenter.Value);

        // Loot chests spill gear + gold.
        foreach (GameObject obj in currentRoomObjects)
        {
            LootChest chest = obj != null ? obj.GetComponent<LootChest>() : null;
            if (chest == null) continue;
            if (chest.goldOnly || chest.mimic) chest.onOpened = at => DropGoldPile(at);
            else chest.onOpened = ChestLoot;
        }

        foreach (GameObject obj in currentRoomObjects)
        {
            if (obj == null) continue;
            SpiderEggs eggs = obj.GetComponent<SpiderEggs>();
            if (eggs != null) eggs.onHatch = at => SpawnHatchlings(at, 2);
            Sarcophagus tomb = obj.GetComponent<Sarcophagus>();
            if (tomb != null) tomb.onOpen = at => SpawnHatchlings(at, 1);
            OpenGrave grave = obj.GetComponent<OpenGrave>();
            if (grave != null) grave.onRise = at => SpawnHatchlings(at, 1);
            FreshGrave fresh = obj.GetComponent<FreshGrave>();
            if (fresh != null) fresh.onDug = (at, ghoul) => { if (ghoul) SpawnHatchlings(at, 1, true); else DropGoldPile(at); };
            SummoningCircle circle = obj.GetComponent<SummoningCircle>();
            if (circle != null) circle.onSummon = at => SpawnHatchlings(at, 1);
            OreVein ore = obj.GetComponent<OreVein>();
            if (ore != null) ore.onMined = at => DropGoldPile(at);
            if (obj.GetComponent<AlchemistStall>() != null)
                obj.AddComponent<ShopCounter>().onPlayerArrived = player => OpenShop(player, null);
        }

        SpawnAmbient(stage, offset, bp.size, 1f);
        if (!boss && !secretFoundThisStage && !treasureUsedThisStage) SpawnSecret(bp.size, offset, stage);

        // Monsters on their marks, the stage's monster kinds taking turns.
        List<GameObject> mobs = new List<GameObject>();
        if (stage.enemyPrefab != null) mobs.Add(stage.enemyPrefab);
        else if (spawner != null && spawner.itemPrefab != null) mobs.Add(spawner.itemPrefab);
        if (stage.extraEnemyPrefabs != null) foreach (GameObject extra in stage.extraEnemyPrefabs) if (extra != null) mobs.Add(extra);
        // Boss / Elite room: their own helpers if the stage has some.
        GameObject[] helpers = boss ? stage.bossHelperPrefabs : type == RoomType.Elite ? stage.eliteHelperPrefabs : null;
        bool exactHelpers = helpers != null && System.Array.Exists(helpers, h => h != null);
        if (exactHelpers)
        {
            mobs.Clear();
            foreach (GameObject helper in helpers) if (helper != null) mobs.Add(helper);
        }

        List<Vector2> marks = new List<Vector2>(bp.mobs);
        if (!boss && type != RoomType.Elite && bp.elite.HasValue) marks.Add(bp.elite.Value);
        // No elite mark in this room but it's the Elite room: the Elite takes the first monster's mark.
        Vector2? eliteMark = bp.elite;
        if (type == RoomType.Elite && !eliteMark.HasValue && marks.Count > 0) { eliteMark = marks[0]; marks.RemoveAt(0); }
        bool anyWater = !bp.lava && !bp.poisonWater && (bp.ponds.Count > 0 || bp.rivers.Count > 0);
        enemiesRemaining = 0;
        // Every kind shows up about as often, but scattered at random over the marks.
        List<GameObject> order = new List<GameObject>();
        // Helper lists are exact (list a monster 3 times = 3 of it); the normal mix repeats to fill every mark.
        for (int i = 0; i < marks.Count && mobs.Count > 0 && (!exactHelpers || i < mobs.Count); i++) order.Add(mobs[i % mobs.Count]);
        for (int i = order.Count - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (order[i], order[j]) = (order[j], order[i]); }
        for (int i = 0; i < order.Count; i++)
        {
            GameObject enemy = Instantiate(order[i], DrySpot(bp.World(marks[i], offset)), Quaternion.identity);
            ApplyDifficulty(enemy, stage.enemyHealthMultiplier, stage.enemyDamageMultiplier);
            if (bp.springWater || (anyWater && PlantRegen.IsPlant(enemy))) enemy.AddComponent<PlantRegen>();
            if (bp.fog) enemy.AddComponent<GhostFog>();
            enemiesRemaining++;
        }

        // Bigger rooms, more monsters: normal fight rooms get a few more of the stage's own monsters.
        if (!boss && (type == RoomType.Combat || type == RoomType.Elite) && mobs.Count > 0)
        {
            Vector3 door = bp.World(bp.entry, offset);
            int extraCount = type == RoomType.Combat ? Balance.ExtraMobs(CurrentDungeonNumber) : Balance.ExtraEliteMobs(CurrentDungeonNumber);
            for (int i = 0; i < extraCount; i++)
            {
                GameObject enemy = Instantiate(mobs[Random.Range(0, mobs.Count)], ExtraSpot(door), Quaternion.identity);
                ApplyDifficulty(enemy, stage.enemyHealthMultiplier, stage.enemyDamageMultiplier);
                if (bp.springWater || (anyWater && PlantRegen.IsPlant(enemy))) enemy.AddComponent<PlantRegen>();
                if (bp.fog) enemy.AddComponent<GhostFog>();
                enemiesRemaining++;
            }
        }

        // Extra monsters on top of the marks (they never replace anyone).
        GameObject[] extras = boss ? stage.extraBossMonsters : type == RoomType.Elite ? stage.extraEliteMonsters : stage.extraFightMonsters;
        if (extras != null)
        {
            Vector3 entry = bp.World(bp.entry, offset);
            foreach (GameObject extra in extras)
            {
                if (extra == null) continue;
                Vector3 at = ExtraSpot(entry);
                GameObject enemy = Instantiate(extra, at, Quaternion.identity);
                ApplyDifficulty(enemy, stage.enemyHealthMultiplier, stage.enemyDamageMultiplier);
                if (bp.springWater || (anyWater && PlantRegen.IsPlant(enemy))) enemy.AddComponent<PlantRegen>();
                if (bp.fog) enemy.AddComponent<GhostFog>();
                enemiesRemaining++;
            }
        }

        if (type == RoomType.Elite && eliteMark.HasValue)
        {
            Vector3 at = DrySpot(bp.World(eliteMark.Value, offset));
            GameObject elite = SpawnEliteEnemy(stage, at, at);
            if (bp.fog && elite != null) elite.AddComponent<GhostFog>();
            enemiesRemaining++;
        }

        if (boss)
        {
            GameObject stageBoss = stage.bossPrefab != null ? stage.bossPrefab : bossPrefab;
            Vector3 at = DrySpot(bp.boss.HasValue ? bp.World(bp.boss.Value, offset) : offset);
            GameObject bossInstance = Instantiate(stageBoss, at, Quaternion.identity);
            ApplyDifficulty(bossInstance, stage.enemyHealthMultiplier, stage.enemyDamageMultiplier);
            Balance.SetHealth(bossInstance, Balance.BossHP(CurrentDungeonNumber));
            Balance.BoostDamage(bossInstance, Balance.BossDamageBoost);
            BossTipsCard.ShowFor(bossInstance, CurrentDungeonNumber, roomIntro);   // how-to-beat-it card after the loading screen
            if (bp.springWater) bossInstance.AddComponent<PlantRegen>();
            enemiesRemaining++;
        }

        // A room with nothing to fight (shop, shrine) is cleared at once.
        if (enemiesRemaining == 0)
        {
            roomAlreadyCleared = true;
            OfferPortals();
        }
    }

    // A monster mark that landed in water, lava, a pit or on a prop base (design sheets vs. wobbly pond edges)
    // moves to the nearest dry, open floor within 5u - monsters used to start inside the lava / pit.
    private static Vector3 DrySpot(Vector3 at)
    {
        bool Good(Vector2 p) => !RoomArea.InWater(p) && RoomArea.DeadlyAt(p) == RoomArea.Floor.Safe
                                && !RoomArea.Blocked(p + Vector2.down * 0.3f, 0.3f) && RoomArea.Inside.Contains(p);
        if (Good(at)) return at;
        for (float r = 0.4f; r <= 5f; r += 0.4f)
            for (int k = 0; k < 16; k++)
            {
                Vector2 q = (Vector2)at + new Vector2(Mathf.Cos(k * Mathf.PI / 8f), Mathf.Sin(k * Mathf.PI / 8f)) * r;
                if (Good(q)) return new Vector3(q.x, q.y, at.z);
            }
        return at;
    }

    // A random dry spot inside the room, away from the entrance (extra monsters).
    private Vector3 ExtraSpot(Vector3 entry)
    {
        Rect inside = RoomArea.Inside;
        Vector3 best = inside.center;
        for (int tries = 0; tries < 30; tries++)
        {
            Vector3 p = new Vector3(Random.Range(inside.xMin + 1f, inside.xMax - 1f), Random.Range(inside.yMin + 1f, inside.yMax - 1f), 0f);
            p = RoomArea.SafeSpot(p);
            best = p;
            if (Vector2.Distance(p, entry) >= entrySafeDistance + 1.5f && RoomArea.DeadlyAt(p) == RoomArea.Floor.Safe) return p;
        }
        return best;
    }

    // Spider eggs hatching: small, weak copies of the stage's normal monster (they count for the room clear).
    // A boss calls helpers (MonsterSkills Summon): small, weak copies of `prefab` that hold the room like any monster
    // and die with their master (Summoned). Returns how many came.
    // A curse's cure (Nuno sa Punso): a small glowing bush at `at` that heals the curse once, then withers.
    public void GrowCureSprout(Vector2 at)
    {
        RoomKit kit = dungeons != null && dungeons.Length > 0 ? dungeons[0].kit : null;
        GameObject[] pick = kit == null ? null
            : kit.berryBushes != null && kit.berryBushes.Length > 0 ? kit.berryBushes
            : kit.bushes != null && kit.bushes.Length > 0 ? kit.bushes : kit.lightTrees;
        if (pick == null || pick.Length == 0 || pick[0] == null) return;
        GameObject bush = Instantiate(pick[Random.Range(0, pick.Length)], new Vector3(at.x, at.y, 0f), Quaternion.identity);
        bush.name = "CureSprout";
        currentRoomObjects.Add(bush);
        Bounds b = new Bounds(bush.transform.position, Vector3.zero);
        bool first = true;
        foreach (SpriteRenderer r in bush.GetComponentsInChildren<SpriteRenderer>())
        {
            if (first) { b = r.bounds; first = false; } else b.Encapsulate(r.bounds);
        }
        // feet on the spot
        bush.transform.position += new Vector3(0f, at.y - b.min.y, 0f);
        b.center += new Vector3(0f, at.y - b.min.y, 0f);
        HealingHerb.Setup(bush, b);
        bush.GetComponent<HealingHerb>().sprout = true;
        if (WeaponSkill.Effects != null)
            EffectPlayer.Play(WeaponSkill.Effects.spiritRise, at, 0f, 1.2f, 14f, color: new Color(0.6f, 1f, 0.5f, 1f));
    }

    public int SpawnSummons(GameObject prefab, Vector3 at, int count, EnemyHealth master)
    {
        if (prefab == null || roomAlreadyCleared) return 0;
        DungeonConfig stage = CurrentStage;
        for (int i = 0; i < count; i++)
        {
            Vector2 spot = (Vector2)at + Random.insideUnitCircle.normalized * Random.Range(1.5f, 2.5f);
            Vector3 p = RoomArea.PushOut(RoomArea.SafeSpot(RoomArea.Clamp(spot)), -0.3f);
            GameObject ghost = Instantiate(prefab, p, Quaternion.identity);
            ghost.name = "Summon_" + prefab.name;
            ApplyDifficulty(ghost, stage.enemyHealthMultiplier * 0.35f, stage.enemyDamageMultiplier * 0.6f);
            EnemySpriteAnimator look = ghost.GetComponentInChildren<EnemySpriteAnimator>();
            if (look != null) look.visualScale *= 0.6f;
            EnemyChase chase = ghost.GetComponent<EnemyChase>();
            if (chase != null) chase.AlertGroup();
            MonsterSkills skills = ghost.GetComponent<MonsterSkills>();
            if (skills != null) skills.enabled = false;   // helpers don't cast (keeps the boss readable)
            ghost.AddComponent<Summoned>().master = master;
            enemiesRemaining++;
        }
        return count;
    }

    private void SpawnHatchlings(Vector3 at, int count, bool evenIfCleared = false)
    {
        if (roomAlreadyCleared && !evenIfCleared) return;
        bool counts = !roomAlreadyCleared;   // after the clear (a ghoul from a dug grave) it doesn't hold the room
        DungeonConfig stage = CurrentStage;
        GameObject prefab = stage.enemyPrefab != null ? stage.enemyPrefab : (spawner != null ? spawner.itemPrefab : null);
        if (prefab == null) return;
        for (int i = 0; i < count; i++)
        {
            Vector3 p = RoomArea.PushOut(RoomArea.Clamp((Vector2)at + Random.insideUnitCircle * 0.8f), -0.3f);
            GameObject baby = Instantiate(prefab, p, Quaternion.identity);
            baby.name = "Hatchling_" + prefab.name;
            ApplyDifficulty(baby, stage.enemyHealthMultiplier * 0.4f, stage.enemyDamageMultiplier * 0.6f);
            EnemySpriteAnimator look = baby.GetComponentInChildren<EnemySpriteAnimator>();
            if (look != null) look.visualScale *= 0.65f;
            if (currentBlueprint != null && currentBlueprint.fog) baby.AddComponent<GhostFog>();
            if (counts) enemiesRemaining++;
        }
    }

    // Creates the next room's walls/floor to the right of the current one and makes it current.
    private Vector3 EnterNewRoom(Vector2 size, RoomType type)
    {
        CurrentRoomType = type;

        Vector3 offset = MoveToNewRoom(size);
        roomAlreadyCleared = false;

        return offset;
    }

    // Deletes the room the player is leaving, builds a fresh closed room in the next free
    // spot and teleports the player to its left side.
    private Vector3 MoveToNewRoom(Vector2 size)
    {
        foreach (GameObject obj in currentRoomObjects)
        {
            if (obj != null) Destroy(obj);
        }
        currentRoomObjects.Clear();

        Vector3 offset = new Vector3(roomSlot * roomSpacing, 0f, 0f);
        roomSlot++;
        hubPortalSpots = null;
        combatOnStairs = false;
        if (hubLit) { hubLit = false; ApplyStageLighting(CurrentStage); }

        CreateRoomGeometry(size, offset);
        currentRoomOffset = offset;
        currentRoomSize = size;
        currentRiver = null;
        currentBlueprint = pendingBlueprint;
        pendingBlueprint = null;
        // Enemies stay inside the walls; no river yet (RoomArea).
        RoomArea.Reset(new Rect(offset.x - size.x / 2f + 0.6f, offset.y - size.y / 2f + 0.6f, size.x - 1.2f, size.y - 1.2f));

        TeleportPlayer(EntryPoint());
        return offset;
    }

    // Where the player appears in the current room: just inside the left wall.
    private Vector3 EntryPoint()
    {
        if (currentBlueprint != null) return currentBlueprint.World(currentBlueprint.entry, currentRoomOffset);
        if (CurrentRoomType == RoomType.Treasure) return currentRoomOffset + new Vector3(0f, -currentRoomSize.y / 2f + 1.4f, 0f);
        return currentRoomOffset + new Vector3(-currentRoomSize.x / 2f + 1.5f, 0f, 0f);
    }

    private void TeleportPlayer(Vector3 position)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        player.transform.position = position;

        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.position = position;
            body.linearVelocity = Vector2.zero;
        }

        // The pet comes along, right next to the player.
        foreach (PetBear pet in FindObjectsByType<PetBear>())
        {
            pet.transform.position = position + new Vector3(1f, 0.5f, 0f);
        }
        if (AnitoAlly.Current != null) AnitoAlly.Current.transform.position = position + new Vector3(1f, 0.5f, 0f);

        Camera cam = Camera.main;
        if (cam != null)
        {
            CameraFollow follow = cam.GetComponent<CameraFollow>();
            if (follow != null) follow.SnapToTarget();
            else cam.transform.position = new Vector3(position.x, position.y, cam.transform.position.z);
        }
    }

    private RoomConfig PickRoomConfig()
    {
        return roomConfigs[Random.Range(0, roomConfigs.Length)];
    }

    // cost < 0 = the loot box prefab's normal price; 0 = free (tinted gold).
    private LootBox SpawnLootBox(Vector3 position, int cost)
    {
        if (lootBoxPrefab == null) return null;

        GameObject boxObject = Instantiate(lootBoxPrefab, position, Quaternion.identity);
        currentRoomObjects.Add(boxObject);
        LootBox lootBox = boxObject.GetComponent<LootBox>();

        if (lootBox != null)
        {
            lootBox.weaponRewards = weaponRewards;
            if (cost >= 0) lootBox.cost = cost;
        }

        if (cost == 0)
        {
            foreach (SpriteRenderer sr in boxObject.GetComponentsInChildren<SpriteRenderer>())
            {
                sr.color = freeLootBoxTint;
            }
        }

        return lootBox;
    }

    private Shrine SpawnShrine(Vector3 position, float triggerRadius)
    {
        GameObject shrine = new GameObject("Shrine");
        currentRoomObjects.Add(shrine);
        shrine.transform.position = position;
        shrine.transform.localScale = Vector3.one * shrineScale;

        SpriteRenderer sr = shrine.AddComponent<SpriteRenderer>();
        sr.sprite = shrineSprite;

        CircleCollider2D trigger = shrine.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = triggerRadius / shrineScale;

        return shrine.AddComponent<Shrine>();
    }

    // ---------------------------------------------------------------- geometry & looks

    // Clones fresh walls/ground from the captured templates and sizes/positions them
    // at the given world offset. Every room is a closed box (4 walls).
    private void CreateRoomGeometry(Vector2 roomSize, Vector3 offset)
    {
        wallPieces.Clear();
        portalRoomRect = null;
        wallFaceOverride = null;
        wallStyleOverride = null;
        WallDressing.FaceTint = Color.white;
        wallTop = CloneTemplate(templateWallTop);
        wallBottom = CloneTemplate(templateWallBottom);
        wallLeft = CloneTemplate(templateWallLeft);
        wallRight = CloneTemplate(templateWallRight);

        ground = Instantiate(templateGround);
        ground.gameObject.SetActive(true);
        currentRoomObjects.Add(ground.gameObject);

        ApplyRoomShape(roomSize, offset);
        TintWalls(CurrentStage != null ? CurrentStage.wallTint : Color.white);
    }

    private readonly List<Transform> wallPieces = new List<Transform>();   // dressed by Room/WallDressing
    private Rect? portalRoomRect;   // set by OpenTopWall: the back wall stays low under it

    private Transform CloneTemplate(Transform template)
    {
        Transform clone = Instantiate(template);
        clone.gameObject.SetActive(true);
        currentRoomObjects.Add(clone.gameObject);
        if (template == templateWallTop || template == templateWallBottom || template == templateWallLeft || template == templateWallRight)
            wallPieces.Add(clone);
        return clone;
    }

    private void ApplyRoomShape(Vector2 roomSize, Vector3 offset)
    {
        float halfWidth = roomSize.x / 2f;
        float halfHeight = roomSize.y / 2f;
        float wallOffsetX = halfWidth + wallThickness / 2f;
        float wallOffsetY = halfHeight + wallThickness / 2f;
        float wallLength = roomSize.x + wallThickness * 2f;
        float wallHeight = roomSize.y + wallThickness * 2f;

        SetBlock(wallTop, offset + new Vector3(0f, wallOffsetY, 0f), new Vector2(wallLength, wallThickness));
        SetBlock(wallBottom, offset + new Vector3(0f, -wallOffsetY, 0f), new Vector2(wallLength, wallThickness));
        SetBlock(wallLeft, offset + new Vector3(-wallOffsetX, 0f, 0f), new Vector2(wallThickness, wallHeight));
        SetBlock(wallRight, offset + new Vector3(wallOffsetX, 0f, 0f), new Vector2(wallThickness, wallHeight));

        if (ground != null)
        {
            SetBlock(ground.transform, offset, roomSize);
        }
    }

    private void TintWalls(Color tint)
    {
        foreach (Transform wall in new[] { wallTop, wallBottom, wallLeft, wallRight })
        {
            if (wall == null) continue;
            SpriteRenderer sr = wall.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = tint;
        }
    }

    // Places and sizes a wall or floor. A plain sprite is stretched with its scale (the
    // old look); a sprite set to Draw Mode "Tiled" repeats its tile across the area
    // instead, so pixel-art tiles don't get smeared. The collider is resized to match.
    // The portal room above a hand-made room's top-wall exit (Room/PortalLanding): the top wall is cut in two
    // around the stairs, and the little room behind it gets its own walls (same look as the room's walls).
    private void OpenTopWall(Vector2 topCenter)
    {
        if (wallTop == null) return;
        float t = wallThickness;
        float inner = currentRoomOffset.y + currentRoomSize.y / 2f;
        float wallY = inner + t / 2f;
        float left = currentRoomOffset.x - currentRoomSize.x / 2f - t, right = currentRoomOffset.x + currentRoomSize.x / 2f + t;
        float gapL = topCenter.x - PortalLanding.StairsHalfWidth, gapR = topCenter.x + PortalLanding.StairsHalfWidth;
        Color tint = CurrentStage != null ? CurrentStage.wallTint : Color.white;

        SetBlock(wallTop, new Vector3((left + gapL) / 2f, wallY, 0f), new Vector2(gapL - left, t));
        WallPiece(templateWallTop, new Vector3((gapR + right) / 2f, wallY, 0f), new Vector2(right - gapR, t), tint);

        // The portal room's walls: left, right and back.
        float floor = inner + t, roomTop = floor + PortalLanding.Depth;
        float hw = PortalLanding.HalfWidth;
        portalRoomRect = new Rect(topCenter.x - hw - t, floor, (hw + t) * 2f, PortalLanding.Depth + t);
        WallPiece(templateWallLeft, new Vector3(topCenter.x - hw - t / 2f, (floor + roomTop + t) / 2f, 0f), new Vector2(t, PortalLanding.Depth + t), tint);
        WallPiece(templateWallRight, new Vector3(topCenter.x + hw + t / 2f, (floor + roomTop + t) / 2f, 0f), new Vector2(t, PortalLanding.Depth + t), tint);
        WallPiece(templateWallTop, new Vector3(topCenter.x, roomTop + t / 2f, 0f), new Vector2(hw * 2f + t * 2f, t), tint);
    }

    private void WallPiece(Transform template, Vector3 center, Vector2 size, Color tint, bool visible = true)
    {
        if (template == null || size.x <= 0f || size.y <= 0f) return;
        Transform piece = CloneTemplate(template);
        SetBlock(piece, center, size);
        foreach (SpriteRenderer sr in piece.GetComponentsInChildren<SpriteRenderer>())
        {
            sr.color = tint;
            if (!visible) sr.enabled = false;
        }
    }

    private void SetBlock(Transform block, Vector3 position, Vector2 size)
    {
        if (block == null) return;

        block.position = position;

        SpriteRenderer spriteRenderer = block.GetComponent<SpriteRenderer>();
        bool tiled = spriteRenderer != null && spriteRenderer.drawMode != SpriteDrawMode.Simple;

        if (tiled)
        {
            block.localScale = Vector3.one;
            spriteRenderer.size = size;

            BoxCollider2D box = block.GetComponent<BoxCollider2D>();
            if (box != null) box.size = size;
        }
        else
        {
            block.localScale = new Vector3(size.x, size.y, 1f);
        }
    }

    // The stage's own floor tile + tint wins. Without one, the room's fallback sprite/color
    // is used (the old per-room look). The very first base room keeps its own base look.
    private void SetGroundLook(DungeonConfig stage, Sprite fallbackSprite, Color fallbackColor, bool keepFallback)
    {
        if (ground == null) return;

        bool useStage = !keepFallback && stage != null && stage.groundSprite != null;
        Sprite sprite = useStage ? stage.groundSprite : fallbackSprite;
        Color color = useStage ? stage.groundTint : fallbackColor;

        // Boss rooms get an extra blood-red tint on top of the stage color.
        if (useStage && CurrentRoomType == RoomType.Boss)
        {
            color *= bossRoomColor;
            color.a = 1f;
        }

        if (sprite != null) ground.sprite = sprite;
        ground.color = color;
    }

    private void ApplyStageLighting(DungeonConfig stage)
    {
        if (stage == null) return;

        if (globalLight != null)
        {
            globalLight.color = stage.lightColor;
            globalLight.intensity = stage.lightIntensity;
        }

        Camera cam = Camera.main;
        if (cam != null) cam.backgroundColor = stage.cameraBackground;

        Light2D playerLantern = GetLantern();
        if (playerLantern != null)
        {
            playerLantern.enabled = stage.lanternRadius > 0f;
            playerLantern.pointLightOuterRadius = Mathf.Max(0.1f, stage.lanternRadius);
            playerLantern.pointLightInnerRadius = stage.lanternRadius * 0.35f;
            playerLantern.color = stage.lanternColor;
            playerLantern.intensity = stage.lanternIntensity;
        }
    }

    // A point light parented to the player, created the first time a stage is set up.
    private Light2D GetLantern()
    {
        if (lantern != null) return lantern;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return null;

        GameObject lanternObject = new GameObject("Lantern");
        lanternObject.transform.SetParent(player.transform, false);

        // The Player is stretched (non-uniform scale); undo it so the light stays round.
        Vector3 parentScale = player.transform.lossyScale;
        lanternObject.transform.localScale = new Vector3(1f / parentScale.x, 1f / parentScale.y, 1f);

        lantern = lanternObject.AddComponent<Light2D>();
        lantern.lightType = Light2D.LightType.Point;
        lantern.falloffIntensity = 0.6f;
        return lantern;
    }

    private int StageDecorationCount(DungeonConfig stage)
    {
        return stage != null ? stage.decorationsPerRoom : decorationsPerRoom;
    }

    // Places up to `count` props in the room.
    //   props:     which prefabs to use (null = this stage's list).
    //   area:      where props may go, in room-local coordinates (null = whole room).
    //   keepClear: room-local area that must stay empty (shrine, rewards...).
    //   stageTint: tint props with the stage's decoration color.
    private void SpawnDecorations(Vector2 roomSize, Vector3 offset, int count,
                                  GameObject[] props = null, Rect? area = null, Rect? keepClear = null, bool stageTint = true)
    {
        DungeonConfig stage = CurrentStage;
        if (props == null || props.Length == 0)
        {
            props = stage != null && stage.decorationPrefabs != null && stage.decorationPrefabs.Length > 0
                ? stage.decorationPrefabs
                : decorationPrefabs;
        }
        if (props == null || props.Length == 0 || count <= 0) return;

        Color tint = stageTint && stage != null ? stage.decorationTint : Color.white;

        // Usable area (room-local). The right side stays free so props never cover the portals.
        float halfWidth = Mathf.Max(0f, roomSize.x / 2f - decorationEdgeMargin);
        float halfHeight = Mathf.Max(0f, roomSize.y / 2f - decorationEdgeMargin);
        Rect room = new Rect(-halfWidth, -halfHeight, Mathf.Max(0.1f, halfWidth * 2f - 1.5f), halfHeight * 2f);
        Rect zone = area.HasValue ? Intersect(room, area.Value) : room;

        // Shuffled "bag" of prefabs: each one at most maxSameDecorationPerRoom times.
        List<GameObject> bag = new List<GameObject>();
        int maxSame = stage != null && stage.maxSameDecoration > 0 ? stage.maxSameDecoration : maxSameDecorationPerRoom;
        for (int copy = 0; copy < Mathf.Max(1, maxSame); copy++)
        {
            foreach (GameObject prefab in props) if (prefab != null) bag.Add(prefab);
        }
        for (int i = bag.Count - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (bag[i], bag[j]) = (bag[j], bag[i]); }

        // Arranged, not scattered: tree line, open trail, groves... (Room/DecorLayout).
        Rect? river = currentRiver.HasValue
            ? new Rect(currentRiver.Value.xMin - 0.5f, currentRiver.Value.yMin, currentRiver.Value.width + 1f, currentRiver.Value.height)
            : (Rect?)null;
        DecorLayout.Build(offset, zone, bag, count, keepClear, !area.HasValue, tint, currentRoomObjects, river);
    }

    private static Rect Intersect(Rect a, Rect b)
    {
        float xMin = Mathf.Max(a.xMin, b.xMin), yMin = Mathf.Max(a.yMin, b.yMin);
        float xMax = Mathf.Min(a.xMax, b.xMax), yMax = Mathf.Min(a.yMax, b.yMax);
        return Rect.MinMaxRect(xMin, yMin, Mathf.Max(xMin + 0.1f, xMax), Mathf.Max(yMin + 0.1f, yMax));
    }

    private static Bounds LocalRectToWorld(Rect r, Vector3 offset)
    {
        return new Bounds(offset + (Vector3)r.center, new Vector3(r.width, r.height, 1f));
    }

    // The prop's visible area, shrunk a little so neighbours may touch but not stack.
    private static Bounds PropBounds(GameObject prop)
    {
        SpriteRenderer[] renderers = prop.GetComponentsInChildren<SpriteRenderer>();
        if (renderers.Length == 0) return new Bounds(prop.transform.position, Vector3.one * 0.5f);

        Bounds b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
        b.size = new Vector3(b.size.x * 0.75f, b.size.y * 0.75f, 1f);
        return b;
    }

    private static bool Overlaps(Bounds a, Bounds b)
    {
        return a.min.x < b.max.x && a.max.x > b.min.x && a.min.y < b.max.y && a.max.y > b.min.y;
    }

    private static bool OverlapsAny(Bounds b, List<Bounds> others)
    {
        foreach (Bounds other in others) if (Overlaps(b, other)) return true;
        return false;
    }

    private void ApplyDifficulty(GameObject enemy, float healthMultiplier, float damageMultiplier)
    {
        EnemyHealth health = enemy.GetComponent<EnemyHealth>();

        if (health != null)
        {
            // (bosses and elites get their HP from Combat/Balance right after this)
            health.maxHealth = Mathf.RoundToInt(health.maxHealth * healthMultiplier * Balance.MonsterHPBoost * Balance.MonsterHPStage(CurrentDungeonNumber));
            health.currentHealth = health.maxHealth;
        }

        // Every monster hits harder each stage (Combat/Balance): contact damage, skills and auras.
        float stageHit = Balance.MonsterDamage(CurrentDungeonNumber);
        EnemyDamage damage = enemy.GetComponent<EnemyDamage>();

        if (damage != null)
        {
            damage.damage = Mathf.RoundToInt(damage.damage * damageMultiplier * stageHit);
        }

        MonsterSkills skills = enemy.GetComponent<MonsterSkills>();
        if (skills != null && stageHit > 1.001f)
        {
            if (skills.skills != null)
                foreach (MonsterSkill s in skills.skills)
                    if (s != null && s.damage > 0) s.damage = Mathf.Max(1, Mathf.RoundToInt(s.damage * stageHit));
            if (skills.auraDamage > 0) skills.auraDamage = Mathf.Max(1, Mathf.RoundToInt(skills.auraDamage * stageHit));
        }
    }
}
