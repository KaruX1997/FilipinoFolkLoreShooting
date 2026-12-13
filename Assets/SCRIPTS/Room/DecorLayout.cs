using System.Collections.Generic;
using UnityEngine;

// Lays a room's props out like a small hand-made scene instead of a random scatter
// (RoomManager.SpawnDecorations calls Build).
//
//   1. Props are sorted by size: BIG (trees, houses), MEDIUM (bushes, rocks), SMALL (flowers,
//      tools, sheep), FLAT (bog / ponds, drawn on the ground) and OVERLAY (fog).
//   2. FRAME   - big props in a tree line along the top wall, mediums/smalls along the bottom wall.
//   3. TRAIL   - a band through the middle, from the entrance (left) to the portals (right), stays open.
//   4. One MOTIF per room, so rooms differ but always look arranged:
//        Groves   - 2-3 little scenes: a centrepiece with smaller props in a ring around it.
//        Lane     - props line both sides of the trail like a garden path, plus one grove.
//        Clearing - thick corners + one big centrepiece; the middle is a wide open field.
//   5. A light sprinkle of small props, 1-2 flat ground props, and fog only at the edges (see-through).
public static class DecorLayout
{
    private enum Size { Small, Medium, Big, Flat, Overlay }
    private enum Motif { Groves, Lane, Clearing }

    private class Piece
    {
        public GameObject prefab;
        public Size size;
        public Vector2 extent;   // visible width / height
    }

    // zone + keepClear are room-local rects; offset = room centre in the world.
    // trail: keep the middle band open (fight / boss rooms). Camps pass false.
    public static void Build(Vector3 offset, Rect zone, List<GameObject> bag, int count, Rect? keepClear,
                             bool trail, Color tint, List<GameObject> roomObjects, Rect? river = null)
    {
        if (bag.Count == 0 || count <= 0) return;

        // Measure every prefab once (instantiate, read its bounds, throw it away).
        Dictionary<GameObject, Piece> measured = new Dictionary<GameObject, Piece>();
        foreach (GameObject prefab in bag)
        {
            if (prefab == null || measured.ContainsKey(prefab)) continue;
            GameObject probe = Object.Instantiate(prefab, new Vector3(0f, -9999f, 0f), Quaternion.identity);
            Bounds b = VisibleBounds(probe);
            Piece piece = new Piece { prefab = prefab, extent = new Vector2(b.size.x, b.size.y), size = Classify(probe, b) };
            Object.DestroyImmediate(probe);
            measured[prefab] = piece;
        }

        Queue<Piece> big = new Queue<Piece>(), medium = new Queue<Piece>(), small = new Queue<Piece>(),
                     flat = new Queue<Piece>(), overlay = new Queue<Piece>();
        foreach (GameObject prefab in bag)
        {
            if (prefab == null) continue;
            Piece p = measured[prefab];
            switch (p.size)
            {
                case Size.Big: big.Enqueue(p); break;
                case Size.Medium: medium.Enqueue(p); break;
                case Size.Flat: flat.Enqueue(p); break;
                case Size.Overlay: overlay.Enqueue(p); break;
                default: small.Enqueue(p); break;
            }
        }

        Layout layout = new Layout
        {
            offset = offset, zone = zone, keepClear = keepClear, river = river, tint = tint, objects = roomObjects, budget = count,
        };
        float band = Mathf.Max(3f, zone.height * 0.22f);
        if (trail) layout.trail = new Rect(zone.xMin - 1f, zone.center.y - band / 2f, zone.width + 2f, band);

        Motif motif = (Motif)Random.Range(0, 3);
        bool camp = !trail;

        // ---- 2. Frame: the back line (top wall) and the front line (bottom wall).
        float topBudget = layout.budget * (camp ? 0.6f : motif == Motif.Clearing ? 0.35f : 0.28f);
        float x = zone.xMin + Random.Range(0f, 0.8f);
        int used = 0;
        while (x < zone.xMax && used < topBudget)
        {
            Piece p = Take(big, medium, small);
            if (p == null) break;
            float y = zone.yMax - p.extent.y * 0.35f - Random.Range(0f, camp ? 0.4f : 0.7f);
            if (layout.Place(p, new Vector2(x + p.extent.x / 2f, y))) used++;
            x += p.extent.x * Random.Range(0.85f, 1.15f) + Random.Range(0.2f, camp ? 0.6f : 1.4f);
        }

        if (!camp)
        {
            float bottomBudget = layout.budget * (motif == Motif.Clearing ? 0.25f : 0.18f);
            x = zone.xMin + Random.Range(0f, 1.5f);
            used = 0;
            while (x < zone.xMax && used < bottomBudget)
            {
                Piece p = Take(medium, small, big);
                if (p == null) break;
                float y = zone.yMin + p.extent.y * 0.2f + Random.Range(0f, 0.5f);
                if (layout.Place(p, new Vector2(x + p.extent.x / 2f, y))) used++;
                x += p.extent.x + Random.Range(0.8f, 2.4f);
            }
        }

        // ---- 4. The motif.
        float upperMid = trail ? (layout.trail.yMax + zone.yMax) / 2f - 0.6f : zone.center.y;
        float lowerMid = trail ? (layout.trail.yMin + zone.yMin) / 2f + 0.3f : zone.center.y;

        if (camp)
        {
            // Camp: a row of small life in front of the houses.
            Grove(layout, new Vector2(zone.center.x + Random.Range(-zone.width * 0.25f, zone.width * 0.25f), zone.yMin + 1.2f),
                  big, medium, small, 4);
        }
        else if (motif == Motif.Groves)
        {
            int groves = Random.Range(2, 4);
            for (int i = 0; i < groves; i++)
            {
                float gx = Mathf.Lerp(zone.xMin + 2.5f, zone.xMax - 2.5f, (i + 0.5f) / groves) + Random.Range(-1f, 1f);
                float gy = i % 2 == 0 ? upperMid : lowerMid;
                Grove(layout, new Vector2(gx, gy), big, medium, small, Random.Range(3, 6));
            }
        }
        else if (motif == Motif.Lane)
        {
            // Props along both edges of the trail, evenly spaced, small and medium alternating.
            float step = Random.Range(2.2f, 3.2f);
            for (float lx = zone.xMin + 2f; lx < zone.xMax - 2.5f; lx += step)
            {
                Piece up = (Mathf.RoundToInt(lx / step) % 2 == 0) ? Take(small, medium) : Take(medium, small);
                Piece down = (Mathf.RoundToInt(lx / step) % 2 == 0) ? Take(medium, small) : Take(small, medium);
                if (up != null) layout.Place(up, new Vector2(lx, layout.trail.yMax + up.extent.y * 0.25f + 0.2f));
                if (down != null) layout.Place(down, new Vector2(lx + step * 0.5f, layout.trail.yMin - down.extent.y * 0.3f - 0.2f));
            }
            Grove(layout, new Vector2(zone.center.x + Random.Range(-zone.width * 0.3f, zone.width * 0.3f),
                                      Random.value < 0.5f ? upperMid : lowerMid), big, medium, small, 4);
        }
        else // Clearing
        {
            // Thick corners (left side only: the right side is where the portals appear) + one big centrepiece.
            Grove(layout, new Vector2(zone.xMin + 2f, zone.yMax - 2f), big, medium, small, 4);
            Grove(layout, new Vector2(zone.xMin + 2f, zone.yMin + 1.5f), big, medium, small, 3);
            Grove(layout, new Vector2(zone.center.x + Random.Range(-2f, 2f), Random.value < 0.5f ? upperMid : lowerMid),
                  big, medium, small, 5);
        }

        // ---- 5. Sprinkle what's left of the small props (never on the trail), flat ground props, fog.
        int sprinkle = Mathf.Min(small.Count, Mathf.Max(1, layout.budget / 6));
        for (int i = 0; i < sprinkle && layout.placed < layout.budget; i++)
        {
            Piece p = small.Dequeue();
            layout.Place(p, new Vector2(Random.Range(zone.xMin + 1f, zone.xMax - 1f), Random.Range(zone.yMin + 0.5f, zone.yMax - 0.5f)), 8);
        }

        for (int i = 0; i < 2 && flat.Count > 0; i++)
        {
            Piece p = flat.Dequeue();
            layout.Place(p, new Vector2(Random.Range(zone.xMin + 2f, zone.xMax - 3f), i % 2 == 0 ? upperMid : lowerMid), 10);
        }

        for (int i = 0; i < 2 && overlay.Count > 0; i++)
        {
            Piece p = overlay.Dequeue();
            float y = i % 2 == 0 ? zone.yMax - 0.3f : zone.yMin + 0.3f;
            layout.Place(p, new Vector2(Random.Range(zone.xMin + 2f, zone.xMax - 3f), y), 6, ignoreOverlap: true);
        }
    }

    // A centrepiece (big if there is one, else medium) with smaller props in a ring around it.
    private static void Grove(Layout layout, Vector2 center, Queue<Piece> big, Queue<Piece> medium, Queue<Piece> small, int ring)
    {
        Piece heart = Take(big, medium);
        float radius = 1.2f;
        if (heart != null && layout.Place(heart, center, 6)) radius = Mathf.Max(1.1f, heart.extent.x * 0.6f);

        float start = Random.Range(0f, 360f);
        for (int i = 0; i < ring; i++)
        {
            Piece p = i % 3 == 2 ? Take(medium, small) : Take(small, medium);
            if (p == null) break;
            // Mostly in front (below) and to the sides of the centrepiece, like a real cluster.
            float angle = (start + i * (300f / ring)) * Mathf.Deg2Rad;
            Vector2 spot = center + new Vector2(Mathf.Cos(angle) * (radius + p.extent.x * 0.4f),
                                                Mathf.Sin(angle) * (radius * 0.7f) - 0.3f);
            layout.Place(p, spot, 4);
        }
    }

    private static Piece Take(params Queue<Piece>[] queues)
    {
        foreach (Queue<Piece> q in queues) if (q.Count > 0) return q.Dequeue();
        return null;
    }

    private class Layout
    {
        public Vector3 offset;
        public Rect zone;
        public Rect trail;
        public Rect? keepClear;
        public Rect? river;
        public Color tint;
        public List<GameObject> objects;
        public int budget, placed;
        private readonly List<Bounds> taken = new List<Bounds>();

        // Places one prop near 'local' (room-local), trying a few nearby spots. False if it doesn't fit.
        public bool Place(Piece piece, Vector2 local, int tries = 5, bool ignoreOverlap = false)
        {
            if (placed >= budget) return false;
            GameObject prop = Object.Instantiate(piece.prefab, offset, Quaternion.identity);
            if (Random.value < 0.5f) foreach (SpriteRenderer sr in prop.GetComponentsInChildren<SpriteRenderer>()) sr.flipX = !sr.flipX;

            for (int attempt = 0; attempt < tries; attempt++)
            {
                Vector2 spot = attempt == 0 ? local : local + Random.insideUnitCircle * (0.6f + attempt * 0.35f);
                spot.x = Mathf.Clamp(spot.x, zone.xMin, zone.xMax);
                spot.y = Mathf.Clamp(spot.y, zone.yMin, zone.yMax);

                // Put the prop so its visible middle is on the spot.
                prop.transform.position = offset + (Vector3)spot;
                Bounds visible = VisibleBounds(prop);
                prop.transform.position += (Vector3)((Vector2)(offset + (Vector3)spot) - (Vector2)visible.center);
                visible = VisibleBounds(prop);

                Bounds body = visible;
                body.size = new Vector3(body.size.x * 0.75f, body.size.y * 0.75f, 1f);
                if (!ignoreOverlap && Hits(body)) continue;

                Finish(prop, piece, visible);
                if (!ignoreOverlap) taken.Add(body);
                placed++;
                return true;
            }

            Object.Destroy(prop);
            return false;
        }

        private bool Hits(Bounds b)
        {
            Rect local = new Rect(b.min.x - offset.x, b.min.y - offset.y, b.size.x, b.size.y);
            if (trail.width > 0f && trail.Overlaps(local)) return true;
            if (keepClear.HasValue && keepClear.Value.Overlaps(local)) return true;
            if (river.HasValue && river.Value.Overlaps(local)) return true;
            foreach (Bounds other in taken)
                if (b.min.x < other.max.x && b.max.x > other.min.x && b.min.y < other.max.y && b.max.y > other.min.y) return true;
            return false;
        }

        private void Finish(GameObject prop, Piece piece, Bounds visible)
        {
            foreach (SpriteRenderer sr in prop.GetComponentsInChildren<SpriteRenderer>())
            {
                // Glowing props (unlit material, e.g. embers) keep their own colour.
                if (sr.sharedMaterial == null || !sr.sharedMaterial.name.Contains("Unlit")) sr.color *= tint;
                // Fog is see-through so it never hides a monster.
                if (piece.size == Size.Overlay) { Color c = sr.color; c.a *= 0.4f; sr.color = c; }
            }

            // Standing props sort by their base (monsters can walk behind a tree);
            // flat ground props and fog keep their own order.
            if (piece.size == Size.Flat || piece.size == Size.Overlay) objects.Add(prop);
            else
            {
                GameObject holder = DepthSort.WrapProp(prop, visible);
                Solid(holder, piece.size, visible);
                objects.Add(holder);
            }
        }
    }

    // Standing props are obstacles: a solid box at their base (trunk, rock foot, house wall), not the whole
    // picture, so you can still walk behind a tree's leaves. Tiny bits (flowers, pebbles) stay walk-through.
    private static void Solid(GameObject holder, Size size, Bounds visible)
    {
        Solid(holder, visible, size == Size.Big ? 0.5f : size == Size.Medium ? 0.6f : 0.65f);
    }

    // A solid block at the prop's base, 'widthShare' of its picture wide (also used by Room/BlueprintBuilder).
    public static void Solid(GameObject holder, Bounds visible, float widthShare)
    {
        if (visible.size.x < 0.4f || visible.size.y < 0.35f) return;
        float width = Mathf.Max(0.3f, visible.size.x * widthShare);
        float height = Mathf.Clamp(visible.size.y * 0.22f, 0.25f, 0.7f);
        Vector2 center = new Vector2(visible.center.x, visible.min.y + height * 0.5f + visible.size.y * 0.04f);

        BoxCollider2D box = holder.AddComponent<BoxCollider2D>();
        box.offset = (Vector2)holder.transform.InverseTransformPoint(center);
        box.size = new Vector2(width, height);
        RoomArea.AddObstacle(new Rect(center.x - width / 2f, center.y - height / 2f, width, height));
    }

    private static Size Classify(GameObject probe, Bounds b)
    {
        int lowest = int.MaxValue, highest = int.MinValue;
        foreach (SpriteRenderer sr in probe.GetComponentsInChildren<SpriteRenderer>())
        {
            lowest = Mathf.Min(lowest, sr.sortingOrder);
            highest = Mathf.Max(highest, sr.sortingOrder);
        }
        if (highest >= 5) return Size.Overlay;
        if (lowest <= -2) return Size.Flat;
        float area = b.size.x * b.size.y;
        if (b.size.y >= 2.2f || area >= 4f) return Size.Big;
        if (area >= 0.8f) return Size.Medium;
        return Size.Small;
    }

    private static Bounds VisibleBounds(GameObject obj)
    {
        SpriteRenderer[] renderers = obj.GetComponentsInChildren<SpriteRenderer>();
        if (renderers.Length == 0) return new Bounds(obj.transform.position, Vector3.one * 0.5f);
        Bounds b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
        return b;
    }
}
