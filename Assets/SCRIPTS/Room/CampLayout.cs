using UnityEngine;

// The Camp (each stage's safe start room) drawn as one of the user's 9 camp pictures
// (RoomManager.campSprites, sprite1/random Sprites/Camps/Camp_*.png, imported at 21.33 px per unit,
// so 1 picture pixel = 3 game pixels). Everything below is in the picture's own pixels
// (x right, y DOWN from the top-left corner):
//   gate     - the crystal / flame / throne / map table in the middle = the Stage Gate
//   portals  - where the battle portals open: in a row across the bottom stairs
//   storage  - where the storage chest stands (gear swap)
//   entry    - where you appear, in front of the gate (the portals are on the stairs)
//   blocks   - walls and furniture the hero can't walk through
// Stage -> picture: see ForStage (12 stages share 9 pictures).
public class CampLayout
{
    public const float PixelsPerUnit = 64f / 3f;

    public string name;
    public Vector2 size;
    public Vector2 gate, entry, storage;
    public Vector2[] portals;
    public Vector4[] blocks;   // x0, y0, x1, y1

    public Vector2 RoomSize => size / PixelsPerUnit;

    public Vector3 World(Vector2 px, Vector3 offset) =>
        offset + new Vector3((px.x - size.x / 2f) / PixelsPerUnit, (size.y / 2f - px.y) / PixelsPerUnit, 0f);

    public Rect WorldRect(Vector4 r, Vector3 offset)
    {
        Vector3 a = World(new Vector2(r.x, r.w), offset), b = World(new Vector2(r.z, r.y), offset);
        return new Rect(a.x, a.y, b.x - a.x, b.y - a.y);
    }

    // Index into RoomManager.campSprites (same order as All).
    public static int IndexForStage(int stage)
    {
        switch (stage)
        {
            case 1: return 0;            // Forest Edge      -> Forest Hut
            case 2: return 1;            // Enchanted Forest -> Enchanted Shrine
            case 3: return 2;            // Old Ruins        -> Old Ruins
            case 4: return 3;            // Cave Ruins       -> Cave Hideout
            case 5: return 4;            // Volcano Slopes   -> Volcano Lair
            case 6: return 5;            // Lava Core        -> Lava Fortress
            case 7: case 8: return 6;    // Graveyard, Catacombs -> Graveyard Crypt
            case 9: case 10: return 7;   // Snow Field, Frozen Cave -> Frozen Temple
            default: return 8;           // Curse Land, Dracula's Castle -> Dragon's Castle
        }
    }

    public static CampLayout ForStage(int stage) => All[IndexForStage(stage)];

    static Vector2 V(float x, float y) => new Vector2(x, y);
    static Vector4 B(float x0, float y0, float x1, float y1) => new Vector4(x0, y0, x1, y1);

    // Outer walls shared by every picture: top band, both sides, bottom band with the stairs gap.
    static Vector4[] Frame(float w, float h, float top, float side, float bottomY, float stairs0, float stairs1, params Vector4[] inside)
    {
        Vector4[] frame =
        {
            B(0, 0, w, top), B(0, 0, side, h), B(w - side, 0, w, h),
            B(0, bottomY, stairs0, h), B(stairs1, bottomY, w, h), B(stairs0, h - 6, stairs1, h)
        };
        Vector4[] all = new Vector4[frame.Length + inside.Length];
        frame.CopyTo(all, 0);
        inside.CopyTo(all, frame.Length);
        return all;
    }

    public static readonly CampLayout[] All =
    {
        new CampLayout   // 0 Forest Hut: the lantern table is the gate
        {
            name = "Forest Hut", size = V(442, 284),
            gate = V(297, 178), entry = V(245, 132), storage = V(352, 200),
            portals = new[] { V(220, 261), V(190, 261), V(250, 261) },
            blocks = Frame(442, 284, 100, 22, 238, 175, 265,
                B(45, 85, 112, 196),     // bed
                B(118, 30, 152, 192),    // shelf column
                B(368, 120, 402, 168),   // chair + plant
                B(265, 152, 330, 205),   // lantern table
                B(22, 205, 60, 245), B(380, 205, 420, 245)),   // corner pots
        },
        new CampLayout   // 1 Enchanted Shrine: the crystal
        {
            name = "Enchanted Shrine", size = V(468, 284),
            gate = V(237, 135), entry = V(237, 198), storage = V(100, 172),
            portals = new[] { V(235, 263), V(205, 263), V(265, 263) },
            blocks = Frame(468, 284, 92, 62, 242, 195, 275,
                B(200, 105, 275, 162),   // crystal dais
                B(122, 170, 152, 222), B(342, 170, 375, 222),   // pillars
                B(72, 195, 102, 230)),   // planter
        },
        new CampLayout   // 2 Old Ruins: the map table
        {
            name = "Old Ruins", size = V(439, 282),
            gate = V(227, 175), entry = V(227, 125), storage = V(118, 145),
            portals = new[] { V(226, 262), V(196, 262), V(256, 262) },
            blocks = Frame(439, 282, 108, 30, 242, 190, 262,
                B(335, 25, 398, 158),    // knight statue
                B(30, 110, 92, 200),     // plants + rubble
                B(30, 205, 95, 242),     // well table
                B(183, 150, 272, 202),   // map table
                B(352, 168, 410, 218),   // chairs
                B(125, 205, 150, 230), B(305, 205, 335, 230)),   // rock piles
        },
        new CampLayout   // 3 Cave Hideout: the campfire
        {
            name = "Cave Hideout", size = V(455, 270),
            gate = V(232, 105), entry = V(232, 192), storage = V(300, 178),
            portals = new[] { V(232, 260), V(202, 260), V(262, 260) },
            blocks = Frame(455, 270, 55, 55, 250, 200, 265,
                B(178, 0, 207, 72), B(252, 0, 282, 72),   // pillars
                B(55, 40, 165, 110),     // crystals + desk
                B(55, 125, 120, 215),    // crystals left
                B(212, 88, 252, 122),    // campfire
                B(203, 128, 260, 165),   // table
                B(308, 55, 400, 150),    // tent
                B(342, 168, 398, 212),   // crystal table
                B(285, 205, 360, 250), B(100, 210, 182, 250)),   // bottom clutter
        },
        new CampLayout   // 4 Volcano Lair: the fire on the dais
        {
            name = "Volcano Lair", size = V(461, 267),
            gate = V(232, 115), entry = V(232, 160), storage = V(178, 205),
            portals = new[] { V(235, 249), V(205, 249), V(265, 249) },
            blocks = Frame(461, 267, 70, 86, 232, 200, 270,
                B(205, 88, 262, 135),    // fire bowl
                B(152, 78, 182, 108), B(283, 78, 310, 108),
                B(152, 148, 182, 178), B(283, 148, 310, 178),   // dais corners
                B(98, 98, 128, 148), B(332, 98, 362, 148),       // crystal stands
                B(98, 168, 142, 202), B(328, 168, 372, 202)),    // rubble
        },
        new CampLayout   // 5 Lava Fortress: the throne
        {
            name = "Lava Fortress", size = V(440, 267),
            gate = V(222, 105), entry = V(222, 200), storage = V(132, 138),
            portals = new[] { V(220, 253), V(190, 253), V(250, 253) },
            blocks = Frame(440, 267, 80, 25, 240, 185, 255,
                B(188, 20, 258, 140),    // throne + steps
                B(145, 50, 178, 128), B(262, 50, 295, 128),   // red crystals
                B(68, 98, 108, 152), B(335, 98, 375, 152),    // chained braziers
                B(25, 152, 108, 240), B(332, 152, 420, 240),  // lava pools
                B(112, 178, 138, 212), B(302, 178, 328, 212)),
        },
        new CampLayout   // 6 Graveyard Crypt: the stone tomb
        {
            name = "Graveyard Crypt", size = V(444, 266),
            gate = V(220, 160), entry = V(222, 112), storage = V(170, 190),
            portals = new[] { V(226, 245), V(196, 245), V(256, 245) },
            blocks = Frame(444, 266, 88, 45, 225, 200, 252,
                B(72, 40, 112, 98), B(335, 40, 378, 98),       // big tombstones
                B(118, 48, 148, 98), B(298, 48, 328, 98),      // braziers
                B(72, 102, 108, 138), B(335, 102, 372, 138),   // small tombstones
                B(52, 142, 102, 208), B(335, 142, 392, 208),   // gargoyles
                B(192, 132, 248, 186),   // tomb
                B(122, 198, 152, 225), B(298, 198, 328, 225)), // green flames
        },
        new CampLayout   // 7 Frozen Temple: the crystal
        {
            name = "Frozen Temple", size = V(450, 264),
            gate = V(227, 85), entry = V(227, 145), storage = V(116, 150),
            portals = new[] { V(227, 244), V(197, 244), V(257, 244) },
            blocks = Frame(450, 264, 50, 25, 225, 195, 260,
                B(98, 12, 148, 98), B(298, 12, 348, 98),       // top statues
                B(202, 48, 252, 118),    // crystal
                B(48, 98, 98, 218), B(352, 98, 405, 218),      // side statues
                B(128, 168, 152, 212), B(298, 168, 322, 212),  // small statues
                B(162, 208, 196, 252), B(258, 208, 292, 252),  // crystal pillars
                B(68, 212, 128, 248), B(318, 212, 382, 248)),  // ice clusters
        },
        new CampLayout   // 8 Dragon's Castle: the throne under the banner
        {
            name = "Dragon's Castle", size = V(447, 266),
            gate = V(225, 85), entry = V(225, 150), storage = V(112, 178),
            portals = new[] { V(225, 249), V(195, 249), V(255, 249) },
            blocks = Frame(447, 266, 68, 25, 232, 188, 262,
                B(200, 60, 250, 108),    // throne
                B(42, 32, 108, 142), B(338, 32, 402, 142),     // dragon statues
                B(138, 58, 162, 108), B(283, 58, 308, 108),    // braziers top
                B(52, 142, 78, 192), B(368, 142, 393, 192),    // braziers side
                B(42, 202, 138, 242), B(308, 202, 398, 242),   // crystal pedestals
                B(148, 212, 188, 256), B(262, 212, 302, 256)), // fire stands
        },
    };
}
