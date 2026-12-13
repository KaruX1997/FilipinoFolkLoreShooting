using UnityEngine;

// Castle-pack pieces used by the stairs (top-wall exits), the treasure rooms and the magic book map.
// Lives on RoomManager (Inspector: "Stage Art").
[System.Serializable]
public class StageArt
{
    public Sprite stairs;      // straight stone stairs (the way out of a fight room; portals open below)
    public Sprite arch;        // stone arch over the stairs
    public Sprite dais;        // carpeted dais steps (treasure rooms: the chest sits on top)
    public Sprite chest;       // overflowing gold chest
    public Sprite crystal;     // crystal cluster (tinted per theme)
    public Sprite brazier;     // brazier with a flame (flame tinted per theme)
    public Sprite candles;     // tall candle stand
}

// One look per stage theme (2 stages each), like the user's treasure room sheet:
// Forest (green), Crypt (ghost green), Volcano (orange), Ice (blue), Arcane (purple).
public static class StageTheme
{
    public enum Kind { Forest, Crypt, Volcano, Ice, Arcane }

    public static Kind Of(int stage)
    {
        switch (stage)
        {
            case 1: case 2: case 3: return Kind.Forest;          // Forest Edge, Enchanted Forest, Old Ruins
            case 4: case 7: case 8: return Kind.Crypt;           // Cave Ruins, Graveyard, Catacombs
            case 5: case 6: return Kind.Volcano;                 // Volcano Slopes, Lava Core
            case 9: case 10: return Kind.Ice;                    // Snow Field, Frozen Cave
            default: return Kind.Arcane;                         // Curse Land, Dracula's Castle
        }
    }

    public static string Name(int stage)
    {
        switch (Of(stage))
        {
            case Kind.Forest: return "Forest Treasure Room";
            case Kind.Crypt: return "Crypt Treasure Room";
            case Kind.Volcano: return "Volcano Treasure Room";
            case Kind.Ice: return "Ice Treasure Room";
            default: return "Arcane Treasure Room";
        }
    }

    // The glow colour of crystals and flames.
    public static Color Glow(int stage)
    {
        switch (Of(stage))
        {
            case Kind.Forest: return new Color(0.45f, 1f, 0.55f, 1f);
            case Kind.Crypt: return new Color(0.4f, 1f, 0.75f, 1f);
            case Kind.Volcano: return new Color(1f, 0.55f, 0.2f, 1f);
            case Kind.Ice: return new Color(0.55f, 0.85f, 1f, 1f);
            default: return new Color(0.8f, 0.45f, 1f, 1f);
        }
    }

    // The stone colour of stairs / dais.
    public static Color Stone(int stage)
    {
        switch (Of(stage))
        {
            case Kind.Forest: return new Color(0.85f, 0.95f, 0.8f, 1f);
            case Kind.Crypt: return new Color(0.75f, 0.82f, 0.8f, 1f);
            case Kind.Volcano: return new Color(0.75f, 0.55f, 0.5f, 1f);
            case Kind.Ice: return new Color(0.8f, 0.9f, 1f, 1f);
            default: return new Color(0.8f, 0.7f, 0.95f, 1f);
        }
    }

    // Places a sprite with its feet at `feet`, scaled to `width` units wide. Returns the object.
    public static GameObject Place(string name, Sprite sprite, Vector3 feet, float width, Color tint, int order,
                                   System.Collections.Generic.List<GameObject> objects, Material material = null)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = feet;
        SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = tint;
        sr.sortingOrder = order;
        if (material != null) sr.sharedMaterial = material;
        if (sprite != null && sprite.bounds.size.x > 0f) obj.transform.localScale = Vector3.one * (width / sprite.bounds.size.x);
        objects?.Add(obj);
        return obj;
    }
}
