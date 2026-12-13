using System.Collections.Generic;
using UnityEngine;

// What the current room's floor is like, for things that move by script (enemies, the hero).
// RoomManager fills it whenever it builds a room.
//   Inside  - the walkable inside of the walls; enemies are kept inside it (they used to stroll out).
//   Water   - river water (RiverBuilder): wading through it is slow; bridges are left out of it.
//   Obstacles - the solid base of every tree, rock, house... (DecorLayout). The hero is stopped by their
//               BoxCollider2D like by a wall; monsters (moved by script) check Slide / PushOut here.
public static class RoomArea
{
    public static Rect Inside = new Rect(-10000f, -10000f, 20000f, 20000f);
    public const float WadeSpeed = 0.55f;

    private static readonly List<Rect> water = new List<Rect>();
    private static readonly List<Rect> obstacles = new List<Rect>();
    private static readonly List<WaterArt> painted = new List<WaterArt>();   // free-shaped ponds / brooks
    private static readonly List<Vector3> frozen = new List<Vector3>();      // ice patches: x, y, radius
    private static readonly List<GameObject> tracked = new List<GameObject>();  // runtime bits removed on Reset

    // Floors that hurt or kill a monster that walks in (lava, bottomless pits, poison water). Monsters walk
    // around them (EnemyChase) unless they float or are fireproof; drops never land on them (SafeSpot).
    public enum Floor { Safe, Pit, Lava, Poison }
    private static readonly List<WaterArt> deadlyArt = new List<WaterArt>();
    private static readonly List<Floor> deadlyKind = new List<Floor>();

    public static void AddDeadly(WaterArt art, Floor kind) { deadlyArt.Add(art); deadlyKind.Add(kind); Version++; }

    public static Floor DeadlyAt(Vector2 point)
    {
        if (deadlyArt.Count == 0 || FrozenAt(point)) return Floor.Safe;   // a crust of cooled lava is safe
        for (int i = 0; i < deadlyArt.Count; i++)
            if (deadlyArt[i] != null && deadlyArt[i].Slows(point)) return deadlyKind[i];
        return Floor.Safe;
    }

    // Nearest spot to 'wanted' where a dropped item is safe to pick up: inside the walls, dry (no water, lava,
    // pit or ichor near it), off every prop base and off traps. Searches outward in rings up to ~9 units.
    public static Vector3 SafeSpot(Vector3 wanted, float clearance = 0.55f)
    {
        Vector2 w = wanted;
        for (float r = 0f; r <= 9f; r += 0.35f)
        {
            int steps = r < 0.01f ? 1 : Mathf.Max(8, Mathf.RoundToInt(r * 10f));
            float turn = Random.value * Mathf.PI * 2f;
            for (int k = 0; k < steps; k++)
            {
                float a = turn + k * Mathf.PI * 2f / steps;
                Vector2 p = w + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                if (DropOk(p, clearance)) return new Vector3(p.x, p.y, wanted.z);
            }
        }
        return wanted;
    }

    private static readonly HashSet<string> TrapTypes = new HashSet<string> {
        "SpikeFloor", "FireVent", "AshGeyser", "PressurePlate", "SporeFog", "SnareRoots", "ThornBush", "SpikeTrap",
        "PoisonSwamp", "GraveMire", "BloodPool", "PustulePod", "PoisonCloud", "OpenGrave", "Portal", "PortalPad", "LavaPool", "BottomlessPit" };

    private static bool DropOk(Vector2 p, float clearance)
    {
        Rect safe = new Rect(Inside.xMin + 0.7f, Inside.yMin + 0.6f, Inside.width - 1.4f, Inside.height - 1.4f);
        if (Inside.width < 1000f && !safe.Contains(p)) return false;
        if (Blocked(p, 0.3f)) return false;
        for (int i = 0; i < 9; i++)
        {
            Vector2 q = i == 0 ? p : p + new Vector2(Mathf.Cos(i * 0.785f), Mathf.Sin(i * 0.785f)) * clearance;
            if (InWater(q) || DeadlyAt(q) != Floor.Safe) return false;
        }
        foreach (Collider2D col in Physics2D.OverlapCircleAll(p, clearance))
        {
            if (col == null || !col.isTrigger) continue;
            foreach (MonoBehaviour mb in col.GetComponents<MonoBehaviour>())
                if (mb != null && TrapTypes.Contains(mb.GetType().Name)) return false;
        }
        return true;
    }

    // Bumped whenever the room's floor or obstacles change, so RoomPaths rebuilds its grid.
    public static int Version { get; private set; }

    public static void Reset(Rect inside)
    {
        Version++;
        Inside = inside;
        deadlyArt.Clear();
        deadlyKind.Clear();
        water.Clear();
        obstacles.Clear();
        painted.Clear();
        frozen.Clear();
        waterCircles.Clear();
        IceSheet.Clear();
        foreach (GameObject go in tracked) if (go != null) Object.Destroy(go);
        tracked.Clear();
    }

    public static void AddObstacle(Rect rect) { obstacles.Add(rect); Version++; }
    public static List<Rect> Obstacles => new List<Rect>(obstacles);
    public static void RemoveObstacle(Rect rect) { obstacles.Remove(rect); Version++; }

    // Is a foot of this radius standing on an obstacle's base?
    public static bool Blocked(Vector2 feet, float radius)
    {
        foreach (Rect r in obstacles)
            if (feet.x > r.xMin - radius && feet.x < r.xMax + radius && feet.y > r.yMin - radius && feet.y < r.yMax + radius) return true;
        return false;
    }

    // Moves a body from 'from' to 'to' (its feet are feetOffset below its position) without walking into an
    // obstacle: slides along it on one axis, or steps sideways around it, else stays put.
    public static Vector2 Slide(Vector2 from, Vector2 to, float feetOffset, float radius = 0.22f)
    {
        Vector2 f = new Vector2(0f, feetOffset);
        if (!Blocked(to + f, radius)) return to;
        Vector2 xOnly = new Vector2(to.x, from.y);
        Vector2 yOnly = new Vector2(from.x, to.y);
        float dx = Mathf.Abs(to.x - from.x), dy = Mathf.Abs(to.y - from.y);
        // Try the bigger part of the step first, so a monster keeps heading the right way.
        if (dx >= dy) { if (!Blocked(xOnly + f, radius)) return xOnly; if (!Blocked(yOnly + f, radius)) return yOnly; }
        else { if (!Blocked(yOnly + f, radius)) return yOnly; if (!Blocked(xOnly + f, radius)) return xOnly; }
        // Head-on into a trunk: side-step around it.
        Vector2 step = to - from;
        Vector2 side = new Vector2(-step.y, step.x);
        if (!Blocked(from + side + f, radius)) return from + side;
        if (!Blocked(from - side + f, radius)) return from - side;
        return from;
    }

    // If a body ended up on an obstacle's base (spawned there, knocked into it), moves it to the nearest free edge.
    public static Vector2 PushOut(Vector2 position, float feetOffset, float radius = 0.22f)
    {
        Vector2 feet = position + new Vector2(0f, feetOffset);
        foreach (Rect r in obstacles)
        {
            if (!(feet.x > r.xMin - radius && feet.x < r.xMax + radius && feet.y > r.yMin - radius && feet.y < r.yMax + radius)) continue;
            float left = feet.x - (r.xMin - radius), right = (r.xMax + radius) - feet.x;
            float down = feet.y - (r.yMin - radius), up = (r.yMax + radius) - feet.y;
            float best = Mathf.Min(Mathf.Min(left, right), Mathf.Min(down, up));
            if (best <= left && best <= right && best <= down && best <= up && left == best) position.x -= left + 0.02f;
            else if (right == best) position.x += right + 0.02f;
            else if (down == best) position.y -= down + 0.02f;
            else position.y += up + 0.02f;
            feet = position + new Vector2(0f, feetOffset);
        }
        return position;
    }

    // Burnt brush stops blocking: drop the obstacle rect at that spot.
    public static void RemoveObstacleNear(Vector2 point, float range)
    {
        obstacles.RemoveAll(r => Vector2.Distance(r.center, point) < range);
        Version++;
    }

    public static void AddWater(Rect rect) => water.Add(rect);
    public static void AddWater(WaterArt art) => painted.Add(art);

    public static void AddFrozen(Vector2 point, float radius) { frozen.Add(new Vector3(point.x, point.y, radius)); Version++; }
    public static void RemoveFrozen(Vector2 point, float radius) { frozen.Remove(new Vector3(point.x, point.y, radius)); Version++; }
    public static void Track(GameObject go) => tracked.Add(go);
    // Holes melted into an ice sheet (Stage 9): small round patches of open water.
    private static readonly List<Vector3> waterCircles = new List<Vector3>();
    public static void AddWaterCircle(Vector2 point, float radius) => waterCircles.Add(new Vector3(point.x, point.y, radius));
    public static void RemoveWaterCircle(Vector2 point, float radius) => waterCircles.Remove(new Vector3(point.x, point.y, radius));

    public static bool FrozenAt(Vector2 point)
    {
        foreach (Vector3 f in frozen) if (Vector2.Distance(point, f) < f.z * 0.8f) return true;
        return false;
    }

    public static bool InWater(Vector2 point)
    {
        if (FrozenAt(point)) return false;
        foreach (Rect r in water) if (r.Contains(point)) return true;
        foreach (WaterArt art in painted) if (art.Slows(point)) return true;
        foreach (Vector3 c in waterCircles) if (Vector2.Distance(point, c) < c.z) return true;
        return false;
    }

    // Any water (bridges included) within 'radius' of this point? Plant monsters heal there.
    public static bool NearWater(Vector2 point, float radius)
    {
        for (int i = 0; i < 9; i++)
        {
            Vector2 p = i == 0 ? point : point + new Vector2(Mathf.Cos(i * 0.785f), Mathf.Sin(i * 0.785f)) * radius;
            foreach (Rect r in water) if (r.Contains(p)) return true;
            foreach (WaterArt art in painted) if (art.Has(p)) return true;
        }
        return false;
    }

    // Speed factor for something standing at 'feet' (1 = normal, WadeSpeed in water).
    public static float SpeedAt(Vector2 feet) => InWater(feet) ? WadeSpeed : 1f;

    public static Vector2 Clamp(Vector2 point) =>
        new Vector2(Mathf.Clamp(point.x, Inside.xMin, Inside.xMax), Mathf.Clamp(point.y, Inside.yMin, Inside.yMax));
}
