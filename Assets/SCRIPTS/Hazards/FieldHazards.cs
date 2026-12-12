using System.Collections.Generic;
using UnityEngine;

// Hazards that lie around a stage's normal fight rooms (the Treasure room has its own
// gauntlet in TreasureRoomBuilder). Each stage picks its kinds in DungeonConfig.hazards.
public enum FieldHazard
{
    ThornPatch,   // a clump of thorn bushes: hurts + pushes, break it with 3 hits
    PoisonPond,   // poison puddle: damage over time + slow (Babaylan is immune)
    SpikeField,   // a small grid of floor spikes that pop up in turn
    ArrowTurret   // a dart trap on the top or bottom wall shooting across the room
}

public static class FieldHazards
{
    // position = world centre for the hazard; roomCenter/roomSize are needed for wall turrets.
    public static void Build(FieldHazard kind, HazardSettings s, Vector3 position, Vector3 roomCenter, Vector2 roomSize,
                             int stageNumber, Color tint, List<GameObject> objects)
    {
        float speedUp = 1f + 0.06f * (stageNumber - 1);

        switch (kind)
        {
            case FieldHazard.ThornPatch:
                int bushes = Random.Range(3, 6);
                for (int i = 0; i < bushes; i++)
                {
                    Vector3 p = position + (Vector3)(Random.insideUnitCircle * 0.9f);
                    GameObject bush = Sprite("ThornBush", s.thornBush, p, 0, objects);
                    Fit(bush, Random.Range(0.9f, 1.25f));
                    bush.GetComponent<SpriteRenderer>().color = s.thornTint * tint;
                    CircleCollider2D hit = bush.AddComponent<CircleCollider2D>();
                    hit.isTrigger = true;
                    hit.radius = 0.45f / bush.transform.localScale.x;
                    bush.AddComponent<ThornBush>();
                }
                break;

            case FieldHazard.PoisonPond:
                GameObject swamp = Sprite("PoisonSwamp", s.poisonSwamp, position, -1, objects);
                float size = Random.Range(2.2f, 3.4f);
                swamp.transform.localScale = new Vector3(size, size * 1.1f, 1f);
                swamp.GetComponent<SpriteRenderer>().color = tint;
                CircleCollider2D area = swamp.AddComponent<CircleCollider2D>();
                area.isTrigger = true;
                area.radius = 0.42f;
                swamp.AddComponent<PoisonSwamp>();
                break;

            case FieldHazard.SpikeField:
                int cols = Random.Range(2, 4), rows = Random.Range(2, 3);
                bool wave = Random.value < 0.5f;
                for (int x = 0; x < cols; x++)
                for (int y = 0; y < rows; y++)
                {
                    Vector3 p = position + new Vector3(x - (cols - 1) / 2f, y - (rows - 1) / 2f, 0f);
                    GameObject tile = Sprite("SpikeTrap", s.spikesDown, p, -1, objects);
                    tile.GetComponent<SpriteRenderer>().color = tint;
                    BoxCollider2D box = tile.AddComponent<BoxCollider2D>();
                    box.isTrigger = true;
                    box.size = new Vector2(0.8f, 0.8f);
                    SpikeTrap trap = tile.AddComponent<SpikeTrap>();
                    trap.downSprite = s.spikesDown;
                    trap.warnSprite = s.spikesWarn;
                    trap.upSprite = s.spikesUp;
                    trap.hiddenTime = Random.Range(1.6f, 2.4f) / speedUp;
                    trap.warnTime = 0.6f;
                    trap.upTime = 1f;
                    trap.startDelay = wave ? (x + y) * 0.3f : Random.Range(0f, 1.5f);
                }
                break;

            case FieldHazard.ArrowTurret:
                bool top = Random.value < 0.5f;
                float halfH = roomSize.y / 2f;
                Vector3 wallSpot = new Vector3(position.x, roomCenter.y + (top ? halfH - 0.5f : -halfH + 0.5f), 0f);
                GameObject turret = Sprite("ArrowTrap", s.arrowTrap, wallSpot, 1, objects);
                turret.transform.rotation = Quaternion.Euler(0f, 0f, top ? -90f : 90f);
                ArrowTrap arrows = turret.AddComponent<ArrowTrap>();
                arrows.arrowSprite = s.trapArrow;
                arrows.arrowMaterial = s.glowMaterial;
                arrows.fireInterval = Random.Range(2f, 2.8f) / speedUp;
                arrows.startDelay = Random.Range(0f, 1.5f);
                arrows.arrowRange = roomSize.y - 0.5f;
                arrows.arrowSpeed = 6.5f * speedUp;
                break;
        }
    }

    private static GameObject Sprite(string name, Sprite sprite, Vector3 position, int order, List<GameObject> objects)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = position;
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        objects.Add(obj);
        return obj;
    }

    private static void Fit(GameObject obj, float size)
    {
        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr == null || sr.sprite == null) return;
        float biggest = Mathf.Max(sr.sprite.bounds.size.x, sr.sprite.bounds.size.y);
        if (biggest > 0f) obj.transform.localScale = Vector3.one * (size / biggest);
    }
}
