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

    public static void Reset(Rect inside)
    {
        Inside = inside;
        water.Clear();
        obstacles.Clear();
    }

    public static void AddObstacle(Rect rect) => obstacles.Add(rect);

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

    public static void AddWater(Rect rect) => water.Add(rect);

    public static bool InWater(Vector2 point)
    {
        foreach (Rect r in water) if (r.Contains(point)) return true;
        return false;
    }

    // Speed factor for something standing at 'feet' (1 = normal, WadeSpeed in water).
    public static float SpeedAt(Vector2 feet) => InWater(feet) ? WadeSpeed : 1f;

    public static Vector2 Clamp(Vector2 point) =>
        new Vector2(Mathf.Clamp(point.x, Inside.xMin, Inside.xMax), Mathf.Clamp(point.y, Inside.yMin, Inside.yMax));
}
