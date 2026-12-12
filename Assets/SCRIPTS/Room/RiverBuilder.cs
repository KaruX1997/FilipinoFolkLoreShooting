using System.Collections.Generic;
using UnityEngine;

// A river running top to bottom through a fight room, with a bridge where the trail crosses it.
// Wading is slow for everyone (RoomArea.WadeSpeed); the bridge is the quick way over.
// Art: Tools/river_art.py (flowing water frames, bank strip, joined bridges).
public static class RiverBuilder
{
    // Builds the river; returns its room-local rect (decorations and hazards keep out of it).
    public static Rect Build(Vector3 offset, Vector2 roomSize, Sprite[] waterFrames, Sprite bank, Sprite bridgeSprite,
                             Color tint, GameObject[] waterRocks, List<GameObject> objects)
    {
        float width = Random.Range(2.4f, 3.4f);
        float centerX = Random.Range(-roomSize.x * 0.12f, roomSize.x * 0.18f);
        float height = roomSize.y;   // the walls hide both ends
        Rect local = new Rect(centerX - width / 2f, -height / 2f, width, height);

        GameObject root = new GameObject("River");
        root.transform.position = offset;
        objects.Add(root);

        // Water (tiled, flowing). Sorted just above the ground, under everything standing.
        SpriteRenderer water = Tiled("Water", root.transform, waterFrames != null && waterFrames.Length > 0 ? waterFrames[0] : null,
                                     new Vector2(centerX, 0.02f), new Vector2(width, height), tint);
        if (waterFrames != null && waterFrames.Length > 1)
        {
            SpriteFlipbook flow = water.gameObject.AddComponent<SpriteFlipbook>();
            flow.frames = waterFrames;
            flow.framesPerSecond = 5f;
        }

        // Banks: a mud + foam strip on each side (the right one mirrored).
        if (bank != null)
        {
            float bankWidth = 0.3f;
            Tiled("BankLeft", root.transform, bank, new Vector2(local.xMin + bankWidth / 2f - 0.1f, 0f), new Vector2(bankWidth, height), Color.white);
            SpriteRenderer right = Tiled("BankRight", root.transform, bank, new Vector2(local.xMax - bankWidth / 2f + 0.1f, 0f),
                                         new Vector2(bankWidth, height), Color.white);
            right.flipX = true;
        }

        // Bridge across the middle (the trail), a little longer than the river is wide.
        Rect bridgeRect = new Rect(local.xMin - 0.8f, -0.75f, width + 1.6f, 1.5f);
        if (bridgeSprite != null)
        {
            GameObject bridge = new GameObject("Bridge");
            bridge.transform.SetParent(root.transform, false);
            bridge.transform.localPosition = new Vector3(centerX, -0.05f, 0f);
            SpriteRenderer sr = bridge.AddComponent<SpriteRenderer>();
            sr.sprite = bridgeSprite;
            sr.sortingOrder = -1;
            float scale = (width + 1.6f) / Mathf.Max(0.1f, bridgeSprite.bounds.size.x);
            bridge.transform.localScale = new Vector3(scale, scale, 1f);
            float deck = bridgeSprite.bounds.size.y * scale;
            bridgeRect = new Rect(local.xMin - 0.8f, -Mathf.Max(0.75f, deck * 0.45f), width + 1.6f, Mathf.Max(1.5f, deck * 0.9f));
        }

        // A couple of rocks in the current (animated pack props), away from the bridge.
        if (waterRocks != null)
        {
            int rocks = Random.Range(1, 3);
            for (int i = 0; i < rocks; i++)
            {
                GameObject prefab = waterRocks[Random.Range(0, waterRocks.Length)];
                if (prefab == null) continue;
                float y = Random.Range(1.6f, height / 2f - 1f) * (i % 2 == 0 ? 1f : -1f);
                GameObject rock = Object.Instantiate(prefab, offset + new Vector3(centerX + Random.Range(-width * 0.25f, width * 0.25f), y, 0f), Quaternion.identity);
                foreach (SpriteRenderer sr in rock.GetComponentsInChildren<SpriteRenderer>()) sr.sortingOrder = 0;   // sticks out of the water
                objects.Add(rock);
            }
        }

        // Slow water = the river minus the bridge.
        Vector2 o = offset;
        Rect inner = new Rect(local.xMin + 0.15f, local.yMin, width - 0.3f, height);
        RoomArea.AddWater(new Rect(o.x + inner.xMin, o.y + inner.yMin, inner.width, bridgeRect.yMin - inner.yMin));
        RoomArea.AddWater(new Rect(o.x + inner.xMin, o.y + bridgeRect.yMax, inner.width, inner.yMax - bridgeRect.yMax));

        return local;
    }

    private static SpriteRenderer Tiled(string name, Transform parent, Sprite sprite, Vector2 localPos, Vector2 size, Color tint)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.drawMode = SpriteDrawMode.Tiled;
        sr.size = size;
        sr.color = tint;
        sr.sortingOrder = -1;
        return sr;
    }
}
