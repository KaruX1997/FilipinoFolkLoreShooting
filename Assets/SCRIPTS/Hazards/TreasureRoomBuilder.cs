using System.Collections.Generic;
using UnityEngine;

// The sprites/material the trap builder needs. Lives on RoomManager (Inspector: "Hazards").
[System.Serializable]
public class HazardSettings
{
    public Sprite spikesDown;
    public Sprite spikesWarn;
    public Sprite spikesUp;
    public Sprite arrowTrap;
    public Sprite trapArrow;
    public Sprite poisonSwamp;
    public Sprite thornBush;
    public Color thornTint = new Color(0.6f, 0.35f, 0.4f, 1f);
    public Material glowMaterial;
}

// Fills a Treasure room with a gauntlet of traps between the entrance (left) and the
// treasure (right). Later stages get more and faster traps.
public static class TreasureRoomBuilder
{
    private enum Segment { SpikeColumn, ArrowColumn, Swamp, ThornWall }

    // zoneStartX/zoneEndX: world x range the traps may use. Every object made is added
    // to roomObjects so the room can delete it later.
    public static void Build(HazardSettings s, Vector3 roomCenter, Vector2 roomSize, float zoneStartX, float zoneEndX,
                             int stageNumber, List<GameObject> roomObjects)
    {
        int segmentCount = Mathf.Clamp(3 + stageNumber / 2, 3, 6);
        float speedUp = 1f + 0.08f * (stageNumber - 1);   // traps get faster each stage
        float halfHeight = roomSize.y / 2f;
        float width = (zoneEndX - zoneStartX) / segmentCount;

        // Always one of each first (shuffled), then random extras.
        List<Segment> plan = new List<Segment> { Segment.SpikeColumn, Segment.ArrowColumn, Segment.Swamp, Segment.ThornWall };
        while (plan.Count < segmentCount) plan.Add((Segment)Random.Range(0, 4));
        for (int i = plan.Count - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (plan[i], plan[j]) = (plan[j], plan[i]); }
        if (plan.Count > segmentCount) plan.RemoveRange(segmentCount, plan.Count - segmentCount);

        for (int i = 0; i < plan.Count; i++)
        {
            float x = zoneStartX + width * (i + 0.5f);

            switch (plan[i])
            {
                case Segment.SpikeColumn: SpikeColumn(s, x, roomCenter.y, halfHeight, speedUp, roomObjects); break;
                case Segment.ArrowColumn: ArrowColumn(s, x, roomCenter.y, halfHeight, speedUp, roomObjects); break;
                case Segment.Swamp: Swamp(s, x, roomCenter.y, halfHeight, roomObjects); break;
                case Segment.ThornWall: ThornWall(s, x, roomCenter.y, halfHeight, roomObjects); break;
            }
        }
    }

    // The tall treasure room (2026-12-13): you enter at the BOTTOM and climb to the chest at the top,
    // through horizontal bands of traps between zoneBottomY and zoneTopY.
    public static void BuildRows(HazardSettings s, Vector3 roomCenter, Vector2 roomSize, float zoneBottomY, float zoneTopY,
                                 int stageNumber, List<GameObject> roomObjects)
    {
        int count = Mathf.Clamp(3 + stageNumber / 3, 3, 6);
        float speedUp = 1f + 0.08f * (stageNumber - 1);
        float halfWidth = roomSize.x / 2f;
        float height = (zoneTopY - zoneBottomY) / count;

        List<Segment> plan = new List<Segment> { Segment.SpikeColumn, Segment.ArrowColumn, Segment.Swamp, Segment.ThornWall };
        while (plan.Count < count) plan.Add((Segment)Random.Range(0, 4));
        for (int i = plan.Count - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (plan[i], plan[j]) = (plan[j], plan[i]); }
        if (plan.Count > count) plan.RemoveRange(count, plan.Count - count);

        for (int i = 0; i < plan.Count; i++)
        {
            float y = zoneBottomY + height * (i + 0.5f);
            switch (plan[i])
            {
                case Segment.SpikeColumn: SpikeRow(s, roomCenter.x, y, halfWidth, speedUp, roomObjects); break;
                case Segment.ArrowColumn: ArrowRow(s, roomCenter.x, y, halfWidth, speedUp, roomObjects); break;
                case Segment.Swamp: SwampSpot(s, roomCenter.x + Random.Range(-halfWidth + 2f, halfWidth - 2f), y, roomObjects); break;
                case Segment.ThornWall: ThornRow(s, roomCenter.x, y, halfWidth, roomObjects); break;
            }
        }
    }

    private static void SpikeRow(HazardSettings s, float centerX, float y, float halfWidth, float speedUp, List<GameObject> objects)
    {
        int tiles = Mathf.FloorToInt(halfWidth * 2f);
        float left = centerX - tiles / 2f + 0.5f;
        bool wave = Random.value < 0.5f;
        for (int i = 0; i < tiles; i++)
        {
            GameObject tile = MakeSprite("SpikeTrap", s.spikesDown, new Vector3(left + i, y, 0f), -1, objects);
            BoxCollider2D box = tile.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(0.8f, 0.8f);
            SpikeTrap trap = tile.AddComponent<SpikeTrap>();
            trap.downSprite = s.spikesDown;
            trap.warnSprite = s.spikesWarn;
            trap.upSprite = s.spikesUp;
            trap.hiddenTime = 1.6f / speedUp;
            trap.warnTime = 0.6f;
            trap.upTime = 1.1f;
            trap.startDelay = wave ? i * 0.2f : 0f;
        }
    }

    // Turrets on the left and right walls shooting across the room, out of step.
    private static void ArrowRow(HazardSettings s, float centerX, float y, float halfWidth, float speedUp, List<GameObject> objects)
    {
        float range = halfWidth * 2f - 0.5f;
        MakeArrowTrap(s, new Vector3(centerX - halfWidth + 0.5f, y + 0.4f, 0f), 0f, 0f, range, speedUp, objects);
        MakeArrowTrap(s, new Vector3(centerX + halfWidth - 0.5f, y - 0.4f, 0f), 180f, 0.9f, range, speedUp, objects);
    }

    private static void SwampSpot(HazardSettings s, float x, float y, List<GameObject> objects)
    {
        GameObject swamp = MakeSprite("PoisonSwamp", s.poisonSwamp, new Vector3(x, y, 0f), -1, objects);
        swamp.transform.localScale = new Vector3(3.2f, 2.4f, 1f);
        CircleCollider2D area = swamp.AddComponent<CircleCollider2D>();
        area.isTrigger = true;
        area.radius = 0.42f;
        swamp.AddComponent<PoisonSwamp>();
    }

    private static void ThornRow(HazardSettings s, float centerX, float y, float halfWidth, List<GameObject> objects)
    {
        int count = Mathf.FloorToInt(halfWidth * 2f);
        float left = centerX - count / 2f + 0.5f;
        for (int i = 0; i < count; i++)
        {
            GameObject bush = MakeSprite("ThornBush", s.thornBush, new Vector3(left + i, y, 0f), 0, objects);
            FitToSize(bush, 1.2f);
            bush.GetComponent<SpriteRenderer>().color = s.thornTint;
            CircleCollider2D hitbox = bush.AddComponent<CircleCollider2D>();
            hitbox.isTrigger = true;
            hitbox.radius = 0.5f / bush.transform.localScale.x;
            bush.AddComponent<ThornBush>();
        }
    }

    // A full-height column of spikes that rise as a wave from bottom to top.
    private static void SpikeColumn(HazardSettings s, float x, float centerY, float halfHeight, float speedUp, List<GameObject> objects)
    {
        int tiles = Mathf.FloorToInt(halfHeight * 2f);
        float bottom = centerY - tiles / 2f + 0.5f;
        bool wave = Random.value < 0.5f;

        for (int i = 0; i < tiles; i++)
        {
            GameObject tile = MakeSprite("SpikeTrap", s.spikesDown, new Vector3(x, bottom + i, 0f), -1, objects);
            BoxCollider2D box = tile.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(0.8f, 0.8f);

            SpikeTrap trap = tile.AddComponent<SpikeTrap>();
            trap.downSprite = s.spikesDown;
            trap.warnSprite = s.spikesWarn;
            trap.upSprite = s.spikesUp;
            trap.hiddenTime = 1.6f / speedUp;
            trap.warnTime = 0.6f;
            trap.upTime = 1.1f;
            trap.startDelay = wave ? i * 0.25f : 0f;
        }
    }

    // Turrets on the top and bottom walls shooting across the path, out of step.
    private static void ArrowColumn(HazardSettings s, float x, float centerY, float halfHeight, float speedUp, List<GameObject> objects)
    {
        float range = halfHeight * 2f - 0.5f;
        MakeArrowTrap(s, new Vector3(x - 0.5f, centerY + halfHeight - 0.5f, 0f), -90f, 0f, range, speedUp, objects);
        MakeArrowTrap(s, new Vector3(x + 0.5f, centerY - halfHeight + 0.5f, 0f), 90f, 0.9f, range, speedUp, objects);
    }

    private static void MakeArrowTrap(HazardSettings s, Vector3 position, float angle, float delay, float range, float speedUp, List<GameObject> objects)
    {
        GameObject trapObject = MakeSprite("ArrowTrap", s.arrowTrap, position, 1, objects);
        trapObject.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        ArrowTrap trap = trapObject.AddComponent<ArrowTrap>();
        trap.arrowSprite = s.trapArrow;
        trap.arrowMaterial = s.glowMaterial;
        trap.fireInterval = 1.8f / speedUp;
        trap.startDelay = delay;
        trap.arrowRange = range;
        trap.arrowSpeed = 7f * speedUp;
    }

    // A poison puddle somewhere in this strip.
    private static void Swamp(HazardSettings s, float x, float centerY, float halfHeight, List<GameObject> objects)
    {
        float y = centerY + Random.Range(-halfHeight + 1.8f, halfHeight - 1.8f);
        GameObject swamp = MakeSprite("PoisonSwamp", s.poisonSwamp, new Vector3(x, y, 0f), -1, objects);
        swamp.transform.localScale = new Vector3(2.6f, 3f, 1f);

        CircleCollider2D area = swamp.AddComponent<CircleCollider2D>();
        area.isTrigger = true;
        area.radius = 0.42f;

        swamp.AddComponent<PoisonSwamp>();
    }

    // A wall of thorn bushes from top to bottom: shoot (or slash) a gap through it.
    private static void ThornWall(HazardSettings s, float x, float centerY, float halfHeight, List<GameObject> objects)
    {
        int count = Mathf.FloorToInt(halfHeight * 2f);
        float bottom = centerY - count / 2f + 0.5f;

        for (int i = 0; i < count; i++)
        {
            GameObject bush = MakeSprite("ThornBush", s.thornBush, new Vector3(x, bottom + i, 0f), 0, objects);
            FitToSize(bush, 1.2f);
            bush.GetComponent<SpriteRenderer>().color = s.thornTint;

            CircleCollider2D hitbox = bush.AddComponent<CircleCollider2D>();
            hitbox.isTrigger = true;
            hitbox.radius = 0.5f / bush.transform.localScale.x;

            bush.AddComponent<ThornBush>();
        }
    }

    private static GameObject MakeSprite(string name, Sprite sprite, Vector3 position, int sortingOrder, List<GameObject> objects)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = position;
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = sortingOrder;
        objects.Add(obj);
        return obj;
    }

    // Scales an object so its sprite is about `size` units across.
    private static void FitToSize(GameObject obj, float size)
    {
        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr == null || sr.sprite == null) return;
        float biggest = Mathf.Max(sr.sprite.bounds.size.x, sr.sprite.bounds.size.y);
        if (biggest > 0f) obj.transform.localScale = Vector3.one * (size / biggest);
    }
}
