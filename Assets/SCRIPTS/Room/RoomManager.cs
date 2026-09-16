using UnityEngine;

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
}

[System.Serializable]
public class DungeonConfig
{
    public string dungeonName = "Dungeon";
    public int roomCount = 2;
    public bool hasBossRoom = false;
    public float enemyHealthMultiplier = 1f;
    public float enemyDamageMultiplier = 1f;
}

// Rooms are real, separate physical spaces laid out left-to-right in world space, not one
// reused box. Clearing a room's enemies opens its right wall and immediately builds the
// next room touching it, so the whole dungeon is one continuous walkable corridor.
public class RoomManager : MonoBehaviour
{
    public RoomConfig[] roomConfigs;
    public DungeonConfig[] dungeons;

    public Spawner spawner;
    public SpriteRenderer ground;
    public GameObject roomClearedPanel;
    public GameObject lootBoxPrefab;

    public Transform wallTop;
    public Transform wallBottom;
    public Transform wallLeft;
    public Transform wallRight;
    public float wallThickness = 0.5f;

    // Extra horizontal gap between adjacent rooms (0 = rooms touch edge to edge).
    public float roomGap = 0f;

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

    // A small safe room shown before Dungeon 1 starts, so there's a moment to get
    // oriented (pick a weapon, check the HUD) before the first fight.
    public Vector2 baseRoomSize = new Vector2(7f, 6f);
    public Color baseRoomColor = new Color(0.35f, 0.25f, 0.15f, 1f);

    // Room number within the CURRENT dungeon (resets to 1 each time a new dungeon starts).
    public int CurrentRoomNumber { get; private set; }
    public int CurrentDungeonNumber { get; private set; } = 1;

    private int enemiesRemaining;
    private int roomsClearedInDungeon;
    private bool roomAlreadyCleared;

    // Center and size of the room currently being fought in, used to work out where the
    // next room's geometry and enemy/loot spawn positions should sit in world space.
    private Vector3 currentRoomOffset;
    private Vector2 currentRoomSize;

    // Captured once at Start() and cloned for every room built after that, so each room
    // gets its own independent walls/ground/door instead of sharing one reused set.
    private Transform templateWallTop;
    private Transform templateWallBottom;
    private Transform templateWallLeft;
    private Transform templateWallRight;
    private SpriteRenderer templateGround;
    private GameObject templateDoor;

    void Start()
    {
        templateWallTop = wallTop;
        templateWallBottom = wallBottom;
        templateWallLeft = wallLeft;
        templateWallRight = wallRight;
        templateGround = ground;
        templateDoor = door;

        if (templateWallTop != null) templateWallTop.gameObject.SetActive(false);
        if (templateWallBottom != null) templateWallBottom.gameObject.SetActive(false);
        if (templateWallLeft != null) templateWallLeft.gameObject.SetActive(false);
        if (templateWallRight != null) templateWallRight.gameObject.SetActive(false);
        if (templateGround != null) templateGround.gameObject.SetActive(false);
        if (templateDoor != null) templateDoor.SetActive(false);

        if (roomClearedPanel != null)
        {
            roomClearedPanel.SetActive(false);
        }

        if (dungeonCompletePanel != null)
        {
            dungeonCompletePanel.SetActive(false);
        }

        if (runCompletePanel != null)
        {
            runCompletePanel.SetActive(false);
        }
    }

    // Called by CharacterSelectManager once the player has picked a character.
    public void BeginRun()
    {
        currentRoomOffset = Vector3.zero;
        currentRoomSize = baseRoomSize;

        CreateRoomGeometry(baseRoomSize, currentRoomOffset, true);

        if (ground != null)
        {
            ground.color = baseRoomColor;
        }

        // No fight to clear in the base, so the door to Dungeon 1 opens immediately.
        ShowDoor(false);
        BuildNextRoom(false);
    }

    public void EnemyDefeated()
    {
        enemiesRemaining--;

        // Guards against a straggler enemy (still alive when the room's kill count is
        // already hit) re-triggering the clear a second time.
        if (enemiesRemaining > 0 || roomAlreadyCleared) return;

        roomAlreadyCleared = true;
        roomsClearedInDungeon++;

        DungeonConfig dungeon = dungeons[CurrentDungeonNumber - 1];
        bool dungeonFinished = roomsClearedInDungeon >= dungeon.roomCount;

        if (dungeonFinished && CurrentDungeonNumber >= dungeons.Length)
        {
            // Final room of the final dungeon defeated: the run is over, no more doors.
            if (runCompletePanel != null)
            {
                runCompletePanel.SetActive(true);
            }

            return;
        }

        if (dungeonFinished)
        {
            if (dungeonCompletePanel != null)
            {
                dungeonCompletePanel.SetActive(true);
            }
        }
        else if (roomClearedPanel != null)
        {
            roomClearedPanel.SetActive(true);
        }

        ShowDoor(dungeonFinished);
        BuildNextRoom(dungeonFinished);
    }

    private void ShowDoor(bool asPortal)
    {
        if (door == null) return;

        door.SetActive(true);

        if (doorSprite != null)
        {
            doorSprite.color = asPortal ? portalColor : doorColor;
        }
    }

    // Called by Door when the player physically walks through it. The next room is
    // already built by this point (it opens the instant the previous one is cleared),
    // so this just clears the "cleared" banner as a visual acknowledgment.
    public void EnterDoor()
    {
        if (roomClearedPanel != null)
        {
            roomClearedPanel.SetActive(false);
        }

        if (dungeonCompletePanel != null)
        {
            dungeonCompletePanel.SetActive(false);
        }
    }

    private void BuildNextRoom(bool advancingDungeon)
    {
        // Open the wall of the room just cleared so the next one is walkable into.
        if (wallRight != null)
        {
            Destroy(wallRight.gameObject);
            wallRight = null;
        }

        if (advancingDungeon)
        {
            CurrentDungeonNumber++;
            roomsClearedInDungeon = 0;
        }

        DungeonConfig dungeon = dungeons[CurrentDungeonNumber - 1];
        bool nextRoomIsBoss = dungeon.hasBossRoom && roomsClearedInDungeon == dungeon.roomCount - 1;

        if (nextRoomIsBoss)
        {
            BuildBossRoom(dungeon);
        }
        else
        {
            BuildNormalRoom(dungeon);
        }
    }

    private void BuildNormalRoom(DungeonConfig dungeon)
    {
        if (roomConfigs.Length == 0) return;

        RoomConfig config = roomConfigs[Random.Range(0, roomConfigs.Length)];
        Vector3 offset = NextRoomOffset(config.roomSize.x);

        CreateRoomGeometry(config.roomSize, offset, false);
        currentRoomOffset = offset;
        currentRoomSize = config.roomSize;
        roomAlreadyCleared = false;

        CurrentRoomNumber = roomsClearedInDungeon + 1;
        enemiesRemaining = config.enemyCount;

        if (ground != null)
        {
            ground.color = config.groundColor;
        }

        Vector2 areaMin = config.spawnAreaMin + (Vector2)offset;
        Vector2 areaMax = config.spawnAreaMax + (Vector2)offset;

        if (spawner != null)
        {
            spawner.StartSpawning(config.enemyCount, areaMin, areaMax, dungeon.enemyHealthMultiplier, dungeon.enemyDamageMultiplier);
        }

        if (lootBoxPrefab != null)
        {
            Vector3 lootBoxPosition = new Vector3(
                Random.Range(areaMin.x, areaMax.x),
                Random.Range(areaMin.y, areaMax.y),
                0f
            );

            GameObject lootBoxInstance = Instantiate(lootBoxPrefab, lootBoxPosition, Quaternion.identity);
            LootBox lootBox = lootBoxInstance.GetComponent<LootBox>();

            if (lootBox != null)
            {
                lootBox.weaponRewards = weaponRewards;
            }
        }
    }

    private void BuildBossRoom(DungeonConfig dungeon)
    {
        Vector3 offset = NextRoomOffset(bossRoomSize.x);

        CreateRoomGeometry(bossRoomSize, offset, false);
        currentRoomOffset = offset;
        currentRoomSize = bossRoomSize;
        roomAlreadyCleared = false;

        CurrentRoomNumber = roomsClearedInDungeon + 1;
        enemiesRemaining = 1;

        if (ground != null)
        {
            ground.color = bossRoomColor;
        }

        if (spawner != null)
        {
            // No trash spawns while fighting the boss.
            spawner.StartSpawning(0, Vector2.zero, Vector2.zero);
        }

        GameObject bossInstance = Instantiate(bossPrefab, offset + bossSpawnOffset, Quaternion.identity);
        ApplyDifficulty(bossInstance, dungeon);
    }

    // World-space center for the next room, placed immediately to the right of the
    // current one so their floors touch (or sit roomGap apart) with no gap to fall into.
    private Vector3 NextRoomOffset(float newRoomWidth)
    {
        return currentRoomOffset + new Vector3(currentRoomSize.x / 2f + roomGap + newRoomWidth / 2f, 0f, 0f);
    }

    // Clones fresh walls/ground/door from the captured templates and sizes/positions them
    // at the given world offset. includeLeftWall is only true for the very first room
    // (the base) — every later room connects directly to the one before it, so it has no
    // left wall at all rather than a redundant wall right at the doorway.
    private void CreateRoomGeometry(Vector2 roomSize, Vector3 offset, bool includeLeftWall)
    {
        wallTop = Instantiate(templateWallTop);
        wallTop.gameObject.SetActive(true);

        wallBottom = Instantiate(templateWallBottom);
        wallBottom.gameObject.SetActive(true);

        if (includeLeftWall)
        {
            wallLeft = Instantiate(templateWallLeft);
            wallLeft.gameObject.SetActive(true);
        }
        else
        {
            wallLeft = null;
        }

        wallRight = Instantiate(templateWallRight);
        wallRight.gameObject.SetActive(true);

        ground = Instantiate(templateGround);
        ground.gameObject.SetActive(true);

        GameObject newDoorObject = Instantiate(templateDoor);
        newDoorObject.SetActive(false);
        door = newDoorObject;
        doorSprite = newDoorObject.GetComponent<SpriteRenderer>();

        ApplyRoomShape(roomSize, offset);
    }

    private void ApplyRoomShape(Vector2 roomSize, Vector3 offset)
    {
        float halfWidth = roomSize.x / 2f;
        float halfHeight = roomSize.y / 2f;
        float wallOffsetX = halfWidth + wallThickness / 2f;
        float wallOffsetY = halfHeight + wallThickness / 2f;

        if (wallTop != null)
        {
            wallTop.position = offset + new Vector3(0f, wallOffsetY, 0f);
            wallTop.localScale = new Vector3(roomSize.x + wallThickness * 2f, wallThickness, 1f);
        }

        if (wallBottom != null)
        {
            wallBottom.position = offset + new Vector3(0f, -wallOffsetY, 0f);
            wallBottom.localScale = new Vector3(roomSize.x + wallThickness * 2f, wallThickness, 1f);
        }

        if (wallLeft != null)
        {
            wallLeft.position = offset + new Vector3(-wallOffsetX, 0f, 0f);
            wallLeft.localScale = new Vector3(wallThickness, roomSize.y + wallThickness * 2f, 1f);
        }

        if (wallRight != null)
        {
            wallRight.position = offset + new Vector3(wallOffsetX, 0f, 0f);
            wallRight.localScale = new Vector3(wallThickness, roomSize.y + wallThickness * 2f, 1f);
        }

        if (ground != null)
        {
            ground.transform.position = offset;
            ground.transform.localScale = new Vector3(roomSize.x, roomSize.y, 1f);
        }

        if (door != null)
        {
            door.transform.position = offset + new Vector3(halfWidth - 0.75f, 0f, 0f);
        }
    }

    private void ApplyDifficulty(GameObject enemy, DungeonConfig dungeon)
    {
        EnemyHealth health = enemy.GetComponent<EnemyHealth>();

        if (health != null)
        {
            health.maxHealth = Mathf.RoundToInt(health.maxHealth * dungeon.enemyHealthMultiplier);
            health.currentHealth = health.maxHealth;
        }

        EnemyDamage damage = enemy.GetComponent<EnemyDamage>();

        if (damage != null)
        {
            damage.damage = Mathf.RoundToInt(damage.damage * dungeon.enemyDamageMultiplier);
        }
    }
}
