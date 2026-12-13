using System.Collections.Generic;
using UnityEngine;

// Simple path finding for monsters: a grid over the current room (0.5u cells). A cell is walkable when it's
// off every prop base and not a deadly floor (pit / lava / poison water; lava is fine for fireproof monsters).
// A breadth-first "flow field" from the target's cell tells every monster which neighbour cell brings it
// closer - so monsters find bridges, stepping stones and gaps instead of pacing at a pit's edge.
// Rebuilt when the room changes (RoomArea.Version) or the target moves to another cell.
public static class RoomPaths
{
    public const float Cell = 0.5f;

    private class Field
    {
        public bool fireproof;
        public bool[] open;
        public int[] dist;
        public int targetCell = -1;
        public float builtAt = -10f;
    }

    private static readonly Field[] fields = { new Field { fireproof = false }, new Field { fireproof = true } };
    private static int width, height, version = -1;
    private static Rect area;

    // The point a monster at 'from' should walk to next to reach 'goal', or null when the straight line is fine
    // (or no path is known: then the old straight walk + side-steps take over).
    public static Vector2? Next(Vector2 from, Vector2 goal, float feetOffset, bool fireproof)
    {
        if (RoomArea.Inside.width > 500f) return null;   // no room set up
        if (StraightIsClear(from, goal, feetOffset, fireproof)) return null;

        Field f = Get(fireproof);
        int goalCell = CellOf(goal);
        if (goalCell < 0) return null;
        if (goalCell != f.targetCell || Time.time - f.builtAt > 0.6f) Flood(f, goalCell);

        int here = CellOf(from + new Vector2(0f, feetOffset));
        if (here < 0) return null;
        int best = -1, bestDist = here < f.dist.Length && f.dist[here] >= 0 ? f.dist[here] : int.MaxValue;
        int hx = here % width, hy = here / width;
        for (int dy = -1; dy <= 1; dy++)
        for (int dx = -1; dx <= 1; dx++)
        {
            if (dx == 0 && dy == 0) continue;
            int x = hx + dx, y = hy + dy;
            if (x < 0 || y < 0 || x >= width || y >= height) continue;
            int c = y * width + x;
            if (f.dist[c] < 0 || f.dist[c] >= bestDist) continue;
            if (dx != 0 && dy != 0 && (!f.open[hy * width + x] || !f.open[y * width + hx])) continue;   // no corner cutting
            best = c; bestDist = f.dist[c];
        }
        if (best < 0) return null;
        Vector2 centre = CentreOf(best);
        return centre - new Vector2(0f, feetOffset);   // the cell is where the FEET go
    }

    // Walking straight there never touches a deadly floor or a prop base?
    private static bool StraightIsClear(Vector2 from, Vector2 goal, float feetOffset, bool fireproof)
    {
        Vector2 f = new Vector2(0f, feetOffset);
        float length = Vector2.Distance(from, goal);
        int steps = Mathf.Clamp(Mathf.CeilToInt(length / 0.4f), 1, 60);
        for (int i = 1; i <= steps; i++)
        {
            Vector2 p = Vector2.Lerp(from, goal, i / (float)steps);
            if (!Walkable(p + f, fireproof)) return false;
        }
        return true;
    }

    private static bool Walkable(Vector2 feet, bool fireproof)
    {
        RoomArea.Floor floor = RoomArea.DeadlyAt(feet);
        if (floor != RoomArea.Floor.Safe && !(fireproof && floor == RoomArea.Floor.Lava)) return false;
        return !RoomArea.Blocked(feet, 0.2f);
    }

    private static Field Get(bool fireproof)
    {
        if (version != RoomArea.Version || area != RoomArea.Inside) BuildGrid();
        return fields[fireproof ? 1 : 0];
    }

    private static void BuildGrid()
    {
        version = RoomArea.Version;
        area = RoomArea.Inside;
        width = Mathf.Max(1, Mathf.CeilToInt(area.width / Cell));
        height = Mathf.Max(1, Mathf.CeilToInt(area.height / Cell));
        foreach (Field f in fields)
        {
            f.open = new bool[width * height];
            f.dist = new int[width * height];
            f.targetCell = -1;
            for (int i = 0; i < f.open.Length; i++) f.open[i] = Walkable(CentreOf(i), f.fireproof);
        }
    }

    private static readonly Queue<int> queue = new Queue<int>();

    private static void Flood(Field f, int goal)
    {
        f.targetCell = goal;
        f.builtAt = Time.time;
        for (int i = 0; i < f.dist.Length; i++) f.dist[i] = -1;
        queue.Clear();
        f.dist[goal] = 0;
        queue.Enqueue(goal);
        while (queue.Count > 0)
        {
            int c = queue.Dequeue();
            int cx = c % width, cy = c / width;
            for (int k = 0; k < 4; k++)
            {
                int x = cx + (k == 0 ? 1 : k == 1 ? -1 : 0), y = cy + (k == 2 ? 1 : k == 3 ? -1 : 0);
                if (x < 0 || y < 0 || x >= width || y >= height) continue;
                int n = y * width + x;
                if (f.dist[n] >= 0 || !f.open[n]) continue;
                f.dist[n] = f.dist[c] + 1;
                queue.Enqueue(n);
            }
        }
    }

    private static int CellOf(Vector2 p)
    {
        int x = Mathf.FloorToInt((p.x - area.xMin) / Cell), y = Mathf.FloorToInt((p.y - area.yMin) / Cell);
        if (width == 0 || x < 0 || y < 0 || x >= width || y >= height) return -1;
        return y * width + x;
    }

    private static Vector2 CentreOf(int c) =>
        new Vector2(area.xMin + (c % width + 0.5f) * Cell, area.yMin + (c / width + 0.5f) * Cell);
}
