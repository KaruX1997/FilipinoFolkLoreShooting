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
    public int startRoomDecorationCount = 3;
    public GameObject[] shopRoomDecorations;
    public int shopRoomDecorationCount = 4;
    public GameObject[] treasureRoomDecorations;
    public int treasureRoomDecorationCount = 4;

    // Enemies never spawn closer than this (sideways) to where the player arrives.
    public float entrySafeDistance = 3.5f;

    [Header("Room types")]
    [Range(0f, 1f)] public float combatLootBoxChance = 0.3f;
    public int shopLootBoxCount = 3;

    // Beating a boss heals this part of max HP (0.5 = half).
    [Range(0f, 1f)] public float bossHealPercent = 0.5f;
    public float eliteHealthMultiplier = 3f;
    public float eliteDamageMultiplier = 1.5f;
    public float eliteSizeMultiplier = 1.5f;
    public Color eliteTint = new Color(1f, 0.55f, 0.35f, 1f);
    public Color freeLootBoxTint = new Color(1f, 0.85f, 0.3f, 1f);
    public Sprite shrineSprite;
    public float shrineScale = 0.6f;

    [Header("Treasure room (rare, full of traps)")]
    public HazardSettings hazards = new HazardSettings();
    public Vector2 treasureRoomSize = new Vector2(26f, 9f);
    // Treasure rewards apply their buff this many times (better than a boss box).
    public int treasureBuffAmount = 2;

    [Header("Secret (one per stage, unlocks the Treasure room)")]
    public SecretSettings secrets = new SecretSettings();

    [Header("Portals")]
    public Sprite portalSprite;
    public float portalScale = 1.4f;
    // Sprite-Unlit-Default: portals and their icons glow even in dark stages.
    public Material glowMaterial;
    public Sprite combatIcon;
    public Sprite eliteIcon;
    public Sprite eventIcon;
    public Sprite lootIcon;
    public Sprite shopIcon;
    public Sprite shrineIcon;
    public Sprite bossIcon;
    public Sprite nextStageIcon;
    public Sprite treasureIcon;

    [Header("Stage lighting")]
    public Light2D globalLight;

    // Room number within the CURRENT stage = the depth (0 = start room).
    public int CurrentRoomNumber => currentDepth;
    public int CurrentDungeonNumber { get; private set; } = 1;
    public int CurrentDepth => currentDepth;
    public RoomType CurrentRoomType { get; private set; } = RoomType.Start;
    public int RoomsBeforeBoss => CurrentStage != null ? CurrentStage.roomsBeforeBoss : 0;
    public string CurrentStageName => CurrentStage != null ? CurrentStage.dungeonName : "";
    public string PathHistoryText => pathHistory.Count == 0 ? "(start)" : string.Join(" > ", pathHistory);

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
        CurrentDungeonNumber = 1;
        roomSlot = 0;
        StartStage(true);
    }

    // ---------------------------------------------------------------- stage flow

    private void StartStage(bool firstRoomOfRun)
    {
        DungeonConfig stage = CurrentStage;

        currentDepth = 0;
        shopOfferedThisStage = false;
        treasureUsedThisStage = false;
        secretFoundThisStage = false;
        pathRules.PlanStage(stage.roomsBeforeBoss);
        pathHistory.Clear();
        CurrentRoomType = RoomType.Start;
        ApplyStageLighting(stage);

        Vector3 offset = MoveToNewRoom(baseRoomSize);

        // The first room of the run: the player starts in the middle, not at the edge.
        if (firstRoomOfRun) TeleportPlayer(offset);

        SetGroundLook(stage, baseRoomGroundSprite, baseRoomColor, firstRoomOfRun);

        // A small camp along the top wall; the middle stays open for the portals.
        float halfW = baseRoomSize.x / 2f, halfH = baseRoomSize.y / 2f;
        SpawnDecorations(baseRoomSize, offset, startRoomDecorationCount, startRoomDecorations,
            new Rect(-halfW, halfH * 0.2f, baseRoomSize.x, halfH * 0.8f), null, false);

        enemiesRemaining = 0;
        roomAlreadyCleared = true;
        OfferPortals();
    }

    // Called by Portal when the player has stood in it long enough.
    public void ChoosePortal(Portal portal)
    {
        RoomType type = portal.roomType;
        ClearPortals();

        if (roomClearedPanel != null) roomClearedPanel.SetActive(false);
        if (dungeonCompletePanel != null) dungeonCompletePanel.SetActive(false);

        if (type == RoomType.NextStage)
        {
            CurrentDungeonNumber++;
            StartStage(false);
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

    public void EnemyDefeated()
    {
        enemiesRemaining--;

        // Guards against a straggler enemy (still alive when the room's kill count is
        // already hit) re-triggering the clear a second time.
        if (enemiesRemaining > 0 || roomAlreadyCleared) return;

        roomAlreadyCleared = true;

        if (CurrentRoomType == RoomType.Boss)
        {
            bool lastStage = CurrentDungeonNumber >= dungeons.Length;

            if (lastStage)
            {
                if (runCompletePanel != null) runCompletePanel.SetActive(true);
                return;
            }

            if (dungeonCompletePanel != null) dungeonCompletePanel.SetActive(true);
            HealPlayer(bossHealPercent);

            // The boss drops 3 reward boxes in the arena. Take one (the others vanish),
            // then the portal to the next stage opens in the middle of the arena.
            ClearPortals();
            SpawnRewardChoice(currentRoomOffset + new Vector3(0f, -1f, 0f), () =>
            {
                activePortals.Add(CreatePortal(RoomType.NextStage, currentRoomOffset + new Vector3(0f, 2.5f, 0f)));
            });
            return;
        }

        if (CurrentRoomType == RoomType.Elite)
        {
            SpawnLootBox(currentRoomOffset, 0);
        }

        if (showRoomClearedBanner && roomClearedPanel != null)
        {
            roomClearedPanel.SetActive(true);
        }

        OfferPortals();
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
        List<RoomType> offer = pathRules.GenerateOffer(currentDepth + 1, stage.roomsBeforeBoss, shopOfferedThisStage);

        // Found this stage's secret and haven't been to the treasure yet: offer it.
        if (secretFoundThisStage && !treasureUsedThisStage) offer.Add(RoomType.Treasure);

        SpawnPortals(offer);
    }

    private void SpawnPortals(List<RoomType> types)
    {
        ClearPortals();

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
            case RoomType.Shop: return shopIcon;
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
            default:
                return type.ToString().ToUpper();
        }
    }

    // ---------------------------------------------------------------- room builders

    private void BuildFightRoom(bool elite)
    {
        DungeonConfig stage = CurrentStage;
        RoomConfig config = PickRoomConfig();
        Vector3 offset = EnterNewRoom(config.roomSize, elite ? RoomType.Elite : RoomType.Combat);

        SetGroundLook(stage, config.groundSprite, config.groundColor, false);
        SpawnDecorations(config.roomSize, offset, StageDecorationCount(stage));

        Vector2 areaMin = config.spawnAreaMin + (Vector2)offset;
        Vector2 areaMax = config.spawnAreaMax + (Vector2)offset;

        // Keep enemies a few steps away from where the player arrives (left side).
        areaMin.x = Mathf.Min(areaMax.x, Mathf.Max(areaMin.x, EntryPoint().x + entrySafeDistance));

        // The stage's secret hides in every fight room until the player finds it.
        if (!secretFoundThisStage && !treasureUsedThisStage) SpawnSecret(config.roomSize, offset, stage);

        int normalEnemies = elite ? Mathf.Max(1, config.enemyCount - 2) : config.enemyCount;
        enemiesRemaining = normalEnemies;

        if (spawner != null)
        {
            spawner.StartSpawning(normalEnemies, areaMin, areaMax, stage.enemyHealthMultiplier, stage.enemyDamageMultiplier, stage.enemyPrefab);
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
    private void SpawnEliteEnemy(DungeonConfig stage, Vector2 areaMin, Vector2 areaMax)
    {
        GameObject prefab = stage.enemyPrefab != null ? stage.enemyPrefab : (spawner != null ? spawner.itemPrefab : null);
        if (prefab == null) return;

        Vector3 position = new Vector3((areaMin.x + areaMax.x) / 2f, (areaMin.y + areaMax.y) / 2f, 0f);
        GameObject elite = Instantiate(prefab, position, Quaternion.identity);
        elite.name = "Elite_" + prefab.name;

        ApplyDifficulty(elite, stage.enemyHealthMultiplier * eliteHealthMultiplier, stage.enemyDamageMultiplier * eliteDamageMultiplier);

        EnemySpriteAnimator look = elite.GetComponentInChildren<EnemySpriteAnimator>();
        if (look != null)
        {
            look.visualScale *= eliteSizeMultiplier;
            look.SetTint(eliteTint);
        }
    }

    // Shop (side room, once per stage): 3 loot boxes for sale + a healing shrine.
    // You choose ONE kind: heal at the shrine (the boxes vanish) or buy (the shrine closes).
    // Afterwards you get the same fight choice again (the shop doesn't count as a fight).
    private void BuildShopRoom()
    {
        DungeonConfig stage = CurrentStage;
        RoomConfig config = PickRoomConfig();
        Vector3 offset = EnterNewRoom(config.roomSize, RoomType.Shop);
        shopOfferedThisStage = true;

        SetGroundLook(stage, config.groundSprite, config.groundColor, false);
        // Market buildings around the edges; the shrine and boxes in the middle stay clear.
        SpawnDecorations(config.roomSize, offset, shopRoomDecorationCount, shopRoomDecorations,
            null, new Rect(-4.5f, -2f, 9.5f, 6.5f), false);

        // Up and to the left, so you don't heal by accident when you arrive.
        Shrine shrine = SpawnShrine(offset + new Vector3(-2.5f, 1.5f, 0f));
        CreateWorldLabel(shrine.transform.position + new Vector3(0f, 2.2f, 0f), "HEAL", new Color(0.5f, 0.9f, 1f, 1f));

        List<GameObject> boxes = new List<GameObject>();
        for (int i = 0; i < shopLootBoxCount; i++)
        {
            Vector3 position = offset + new Vector3(-0.5f + i * 1.8f, -0.5f, 0f);
            LootBox box = SpawnLootBox(position, -1);
            if (box == null) continue;
            boxes.Add(box.gameObject);
            box.onOpened = () => shrine.Close();
        }
        CreateWorldLabel(offset + new Vector3(-0.5f + (shopLootBoxCount - 1) * 0.9f, 0.8f, 0f), "BUY", new Color(0.4f, 1f, 0.5f, 1f));

        shrine.onUsed = () =>
        {
            foreach (GameObject b in boxes) if (b != null) Destroy(b);
        };

        enemiesRemaining = 0;
        roomAlreadyCleared = true;
        OfferPortals();
    }

    // 3 free reward boxes in a row (a weapon if you're missing one, plus different buffs).
    // Taking one makes the others vanish, then onPicked runs.
    private void SpawnRewardChoice(Vector3 center, System.Action onPicked, int buffAmount = 1)
    {
        List<LootBox.Reward> rewards = new List<LootBox.Reward>();
        PlayerShooter shooter = FindAnyObjectByType<PlayerShooter>();
        bool weaponLeft = false;
        if (shooter != null && shooter.enabled && weaponRewards != null)
        {
            foreach (BulletPool w in weaponRewards) if (w != null && !shooter.HasWeapon(w)) weaponLeft = true;
        }
        if (weaponLeft) rewards.Add(LootBox.Reward.Weapon);

        List<LootBox.Reward> buffs = new List<LootBox.Reward>
        {
            LootBox.Reward.Speed, LootBox.Reward.Damage, LootBox.Reward.EnergyRegen, LootBox.Reward.Relics, LootBox.Reward.AttackSpeed
        };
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
            if (buffAmount > 1 && rewards[i] == LootBox.Reward.Relics) label = "+" + (15 * buffAmount) + " RELICS";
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
    private void BuildTreasureRoom()
    {
        DungeonConfig stage = CurrentStage;
        Vector3 offset = EnterNewRoom(treasureRoomSize, RoomType.Treasure);
        treasureUsedThisStage = true;

        SetGroundLook(stage, null, Color.white, false);

        float halfWidth = treasureRoomSize.x / 2f;
        float zoneStart = offset.x - halfWidth + 3f;    // a safe spot to land in
        float zoneEnd = offset.x + halfWidth - 9.5f;    // the treasure area stays clear
        TreasureRoomBuilder.Build(hazards, offset, treasureRoomSize, zoneStart, zoneEnd, CurrentDungeonNumber, currentRoomObjects);

        // Glittering gold piles around the treasure (never on the trap path).
        SpawnDecorations(treasureRoomSize, offset, treasureRoomDecorationCount, treasureRoomDecorations,
            new Rect(halfWidth - 9.5f, -treasureRoomSize.y / 2f, 9.5f, treasureRoomSize.y),
            new Rect(halfWidth - 10f, -1.8f, 8f, 4.6f), false);

        CreateWorldLabel(new Vector3(offset.x + halfWidth - 6f, offset.y + 3f, 0f), "TREASURE", new Color(1f, 0.8f, 0.2f, 1f));

        enemiesRemaining = 0;
        roomAlreadyCleared = true;

        SpawnRewardChoice(new Vector3(offset.x + halfWidth - 6f, offset.y, 0f), OfferPortals, treasureBuffAmount);
    }

    private string RewardLabel(LootBox.Reward reward)
    {
        switch (reward)
        {
            case LootBox.Reward.Weapon: return "NEW WEAPON";
            case LootBox.Reward.Speed: return "+SPEED";
            case LootBox.Reward.MaxHealth: return "+MAX HP";
            case LootBox.Reward.Damage: return "WEAPON UP";
            case LootBox.Reward.Relics: return "+15 RELICS";
            case LootBox.Reward.AttackSpeed: return "+ATTACK SPEED";
            case LootBox.Reward.EnergyRegen: return "+ENERGY";
            default: return "???";
        }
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
        Vector3 offset = EnterNewRoom(bossRoomSize, RoomType.Boss);

        SetGroundLook(stage, bossRoomGroundSprite, bossRoomColor, false);
        SpawnDecorations(bossRoomSize, offset, bossRoomDecorations);

        enemiesRemaining = 1;

        GameObject stageBoss = stage.bossPrefab != null ? stage.bossPrefab : bossPrefab;
        GameObject bossInstance = Instantiate(stageBoss, offset + bossSpawnOffset, Quaternion.identity);
        ApplyDifficulty(bossInstance, stage.enemyHealthMultiplier, stage.enemyDamageMultiplier);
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

        CreateRoomGeometry(size, offset);
        currentRoomOffset = offset;
        currentRoomSize = size;

        TeleportPlayer(EntryPoint());
        return offset;
    }

    // Where the player appears in the current room: just inside the left wall.
    private Vector3 EntryPoint()
    {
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

    private Shrine SpawnShrine(Vector3 position)
    {
        GameObject shrine = new GameObject("Shrine");
        currentRoomObjects.Add(shrine);
        shrine.transform.position = position;
        shrine.transform.localScale = Vector3.one * shrineScale;

        SpriteRenderer sr = shrine.AddComponent<SpriteRenderer>();
        sr.sprite = shrineSprite;

        CircleCollider2D trigger = shrine.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        trigger.radius = 2f;

        return shrine.AddComponent<Shrine>();
    }

    // ---------------------------------------------------------------- geometry & looks

    // Clones fresh walls/ground from the captured templates and sizes/positions them
    // at the given world offset. Every room is a closed box (4 walls).
    private void CreateRoomGeometry(Vector2 roomSize, Vector3 offset)
    {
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

    private Transform CloneTemplate(Transform template)
    {
        Transform clone = Instantiate(template);
        clone.gameObject.SetActive(true);
        currentRoomObjects.Add(clone.gameObject);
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

    // Ways to lay props out, picked at random per room so no two rooms look the same.
    private enum DecorPattern { Scatter, Clusters, AlongWalls, OneSide }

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
        for (int copy = 0; copy < Mathf.Max(1, maxSameDecorationPerRoom); copy++)
        {
            foreach (GameObject prefab in props) if (prefab != null) bag.Add(prefab);
        }
        for (int i = bag.Count - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (bag[i], bag[j]) = (bag[j], bag[i]); }

        DecorPattern pattern = (DecorPattern)Random.Range(0, 4);
        List<Vector2> clusterCenters = new List<Vector2>();
        for (int i = 0; i < Random.Range(2, 4); i++) clusterCenters.Add(RandomPointIn(zone));
        bool topSide = Random.value < 0.5f;

        List<Bounds> placed = new List<Bounds>();
        int made = 0;

        foreach (GameObject prefab in bag)
        {
            if (made >= count) break;

            GameObject prop = Instantiate(prefab, offset, Quaternion.identity);
            bool fits = false;

            for (int attempt = 0; attempt < 12 && !fits; attempt++)
            {
                Vector2 local = PatternPoint(pattern, zone, clusterCenters, topSide);
                prop.transform.position = offset + (Vector3)local;
                Bounds bounds = PropBounds(prop);
                fits = !OverlapsAny(bounds, placed) && (!keepClear.HasValue || !Overlaps(bounds, LocalRectToWorld(keepClear.Value, offset)));
                if (fits) placed.Add(bounds);
            }

            if (!fits)
            {
                Destroy(prop);
                continue;
            }

            made++;
            currentRoomObjects.Add(prop);
            if (Random.value < 0.5f) foreach (SpriteRenderer sr in prop.GetComponentsInChildren<SpriteRenderer>()) sr.flipX = !sr.flipX;

            // Glowing props (unlit material, e.g. embers) keep their own color.
            foreach (SpriteRenderer sr in prop.GetComponentsInChildren<SpriteRenderer>())
            {
                if (sr.sharedMaterial != null && sr.sharedMaterial.name.Contains("Unlit")) continue;
                sr.color *= tint;
            }
        }
    }

    private static Vector2 PatternPoint(DecorPattern pattern, Rect zone, List<Vector2> clusterCenters, bool topSide)
    {
        switch (pattern)
        {
            case DecorPattern.Clusters:
                Vector2 center = clusterCenters[Random.Range(0, clusterCenters.Count)];
                return ClampTo(zone, center + Random.insideUnitCircle * 2.2f);
            case DecorPattern.AlongWalls:
                float y = Random.value < 0.5f ? zone.yMin + Random.Range(0f, 1f) : zone.yMax - Random.Range(0f, 1f);
                return new Vector2(Random.Range(zone.xMin, zone.xMax), y);
            case DecorPattern.OneSide:
                float mid = zone.center.y;
                return new Vector2(Random.Range(zone.xMin, zone.xMax),
                                   topSide ? Random.Range(mid, zone.yMax) : Random.Range(zone.yMin, mid));
            default:
                return RandomPointIn(zone);
        }
    }

    private static Vector2 RandomPointIn(Rect r) => new Vector2(Random.Range(r.xMin, r.xMax), Random.Range(r.yMin, r.yMax));

    private static Vector2 ClampTo(Rect r, Vector2 p) => new Vector2(Mathf.Clamp(p.x, r.xMin, r.xMax), Mathf.Clamp(p.y, r.yMin, r.yMax));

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
            health.maxHealth = Mathf.RoundToInt(health.maxHealth * healthMultiplier);
            health.currentHealth = health.maxHealth;
        }

        EnemyDamage damage = enemy.GetComponent<EnemyDamage>();

        if (damage != null)
        {
            damage.damage = Mathf.RoundToInt(damage.damage * damageMultiplier);
        }
    }
}
