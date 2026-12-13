using System.Collections.Generic;
using UnityEngine;

// The Rest & Upgrade Hub (the SHRINE side room), drawn as one picture (RoomManager.hubRoomSprite,
// sprite1/random Sprites/Hub/Hub_Room.png, 1672 x 941 px at 64 px per unit = 26.1 x 14.7 units).
// Everything here is in the picture's pixels (x right, y DOWN from the top-left corner):
//   Blocks   - furniture and walls the hero can't walk through (solid colliders + RoomArea obstacles)
//   stations - where to stand to use Rest, the Stage Gate crystal, the Shop, Storage and the Enhance forge
//   portals  - where the room's portals open: on the bottom stairs (the way back out to battle)
// You arrive just above the stairs.
// The sofa, table and rug in the middle were painted out (2026-12-13, user: room to move freely).
public static class HubLayout
{
    public const float Width = 1672f, Height = 941f, PixelsPerUnit = 64f;

    public static Vector2 RoomSize => new Vector2(Width / PixelsPerUnit, Height / PixelsPerUnit);

    public static readonly Vector2 Entry = new Vector2(835f, 700f);   // just above the stairs (the portals stand on them)
    public static readonly Vector2 Rest = new Vector2(290f, 382f);
    public static readonly Vector2 Gate = new Vector2(840f, 372f);
    public static readonly Vector2 GateLabel = new Vector2(840f, 120f);
    public static readonly Vector2 Shop = new Vector2(1370f, 385f);
    public static readonly Vector2 Storage = new Vector2(1360f, 718f);
    public static readonly Vector2 Enhance = new Vector2(340f, 718f);
    // Battle portals stand on the bottom stairs (1st = middle of the stairs, then the landings either side).
    public static readonly Vector2[] Portals = { new Vector2(835f, 818f), new Vector2(690f, 715f), new Vector2(980f, 715f) };

    // x0, y0, x1, y1 (px)
    public static readonly Vector4[] Blocks =
    {
        new Vector4(0, 0, 1672, 200),       // back wall, banners, window stairs
        new Vector4(0, 0, 40, 941),         // left wall
        new Vector4(1632, 0, 1672, 941),    // right wall
        new Vector4(95, 200, 475, 350),     // beds + night stands
        new Vector4(40, 340, 100, 420),     // potted plant by the beds
        new Vector4(490, 150, 620, 285),    // fireplace
        new Vector4(735, 150, 945, 345),    // crystal platform
        new Vector4(670, 240, 725, 330),    // crystal pedestal left
        new Vector4(950, 240, 1005, 330),   // crystal pedestal right
        new Vector4(630, 305, 675, 395),    // candle pillar left
        new Vector4(1003, 305, 1048, 395),  // candle pillar right
        new Vector4(1105, 230, 1160, 300),  // plant by the shop
        new Vector4(1180, 90, 1560, 345),   // shop shelves + counter
        new Vector4(1515, 250, 1610, 335),  // barrels
        new Vector4(1570, 335, 1635, 410),  // plant right
        new Vector4(100, 430, 575, 520),    // forge back wall
        new Vector4(195, 470, 335, 640),    // furnace
        new Vector4(110, 595, 215, 700),    // purple crystals
        new Vector4(100, 550, 180, 620),    // crate
        new Vector4(375, 520, 565, 610),    // work tables
        new Vector4(355, 600, 425, 690),    // anvil
        new Vector4(505, 470, 590, 560),    // planter
        new Vector4(40, 430, 110, 770),     // left low wall
        new Vector4(585, 585, 640, 690),    // lantern post left
        new Vector4(1040, 585, 1095, 690),  // lantern post right
        new Vector4(1110, 430, 1585, 600),  // storage shelves
        new Vector4(1080, 515, 1165, 625),  // planter
        new Vector4(1300, 585, 1420, 690),  // storage chest
        new Vector4(1490, 590, 1585, 690),  // crates
        new Vector4(1585, 430, 1635, 770),  // right low wall
        new Vector4(0, 755, 765, 941),      // fence + bushes, left of the stairs
        new Vector4(905, 755, 1672, 941),   // fence + bushes, right of the stairs
        new Vector4(765, 905, 905, 941),    // below the stairs
    };

    public static Vector3 World(Vector2 px, Vector3 offset) =>
        offset + new Vector3((px.x - Width / 2f) / PixelsPerUnit, (Height / 2f - px.y) / PixelsPerUnit, 0f);

    public static Rect WorldRect(Vector4 r, Vector3 offset)
    {
        Vector3 a = World(new Vector2(r.x, r.w), offset), b = World(new Vector2(r.z, r.y), offset);
        return new Rect(a.x, a.y, b.x - a.x, b.y - a.y);
    }
}
