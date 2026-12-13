using System.Collections.Generic;
using UnityEngine;

// Hand-made rooms, copied from the stage design sheets (OneDrive: sprites ALL in/Stage Environments/Rooms/).
// Positions are written in the DESIGN IMAGE's pixels (the 1728-wide room pictures) so a layout can be read
// straight off the picture: the room's inside runs from x 48 to 1680 and from y 250 (top wall) to 1005.
// Every position is the BASE (feet) of the thing. RoomManager builds them with Room/BlueprintBuilder.
//
// A stage with blueprints plays its fight rooms in order (no random Combat / Elite choice), then its boss room.

public enum PieceKind
{
    CurvedTree, Willow, MegaTree, LightTree, MushroomTree, Chanterelle, Bush, BerryBush, Fern, SpikyPlant, Flower,
    Rock, Pillar,              // cover: blocks bullets (yours and theirs)
    DryBrush,                  // burns with FIRE, spreads to nearby brush, burns plant monsters
    Roots,                     // snare roots: hold you in place, WIND cuts them
    Idol,                      // forest idol: buff shrine
    Chest,                     // loot chest (gear + gold)
    SteppingStone,             // dry footing in water
    // Stage 2 (Enchanted Forest)
    Crystal,                   // big crystal: cover, shatters after a few hits and cuts monsters with shards
    SmallCrystal, LanternPlant, RedMushroom,
    LuminousTree,              // shields monsters near it until a DARK / DEATH hit snuffs it
    PollenFlower,              // puffs a sleepy cloud when you walk close
    Pedestal,                  // relic pedestal: gold
    MagicCircle,               // glowing rune circle on the ground (drawn by code, no prefab)
    // Stage 3 (Old Ruins)
    Statue,                    // petrified victim: cover; pairs of them mark Medusa's gaze lanes (RoomBlueprint.Gaze)
    PressurePlate,             // step on it: darts fly from both side walls along its row
    // Stage 4 (Cave Ruins)
    SpiderEggs,                // hatch little monsters when hit; LIGHT scares the brood away
    OreVein,                   // hit it a few times for gold
    Mimic,                     // a chest that bites (then gives gold)
    Stall,                     // alchemist stall: opens the shop
    Prop,                      // plain furniture / decoration (kit.props, by variant)
    // Stage 5 (Volcano Slopes)
    FireVent,                  // rock alcove that erupts flames on a timer; WIND makes it bigger
    FireTotem,                 // demon totem that spits fireballs; WATER/ICE break it fast
    // Stage 6 (Lava Core)
    SummonCircle,              // floor circle that calls up small monsters during the fight; break it
    DragonBones,               // bones on the floor: EARTH raises them into a wall for a while
    // Stage 7 (Graveyard)
    Lantern,                   // grave lantern: light it (walk up / LIGHT / FIRE) to see ghosts in the fog
    OpenGrave,                 // the dead climb out until SPIRIT seals it
    FreshGrave,                // dig it (3 hits): gold or a ghoul
    Altar,                     // mausoleum altar: buff shrine (BuffIdol), kit.altars
    Hands,                     // dead hands reaching out of the ground (decor)
    // Stage 8 (Catacombs)
    Sarcophagus,               // cover; some burst open mid-fight and a skeleton climbs out
    BonePile,                  // cover; EARTH shatters it into shrapnel
    Coffin,                    // standing coffin (decor obstacle, kit.coffins)
    // Stage 9 (Snow Field)
    FrostCrystal,              // cover; LIGHTNING arcs between frost crystals
    SnowRuin,                  // snowy broken wall/arch (kit.snowRuins, obstacle)
    Brazier,                   // blue-flame brazier: warmth buff (BuffIdol, kit.braziers)
    // Stage 10 (Frozen Cave)
    Pylon,                     // crystal pylon: LIGHTNING chains through every pylon in the room (kit.pylons)
    FrozenVictim,              // body in ice: 3 hits shatter it into a BLOOD mist (kit.victims)
    GateShrine,                // frozen gate shrine: blessing (BuffIdol, kit.gateShrines)
    // Stage 12 (Curse Land, the final stage)
    PustulePod,                // pops into a poison cloud when hit or touched (kit.pustules)
    Womb,                      // cursed buff: lose 30% HP, +50% damage for 40 s (kit.wombs)
    // Stage 11 (Dracula's Castle)
    VampireCoffin,             // standing coffin that lets bats / vampires out in waves (kit.coffins)
    Throne,                    // Dracula's throne: a dark blessing (BuffIdol, kit.thrones)
    Herb                       // healing tree: walk up to it to cure poison + a little HP, recharges (kit.megaTrees)
}

public class BlueprintPiece
{
    public PieceKind kind;
    public Vector2 at;          // design pixels
    public int variant;         // which of the kit's prefabs for this kind
    public float scale = 1f;    // x the kind's usual size
}

public class RoomBlueprint
{
    public const float DesignLeft = 48f, DesignRight = 1680f, DesignTop = 250f, DesignBottom = 1005f;

    public string name;               // "Sunlit Clearing"
    public string tag;                // "COMBAT", "HAZARD · BRIDGES" ...
    public string hint;               // one line for the loading card
    public bool isBoss;
    public Vector2 size = new Vector2(30f, 15f);   // world units, inside the walls (was 26x12: too narrow, 2026-12-13)

    public Vector2 entry;             // design px: where you arrive
    public Vector2 exit;              // design px: where the portals open
    public bool exitOnTopWall;        // draws a dark doorway in the top wall above the exit
    public bool springWater;          // bright spirit-spring water that heals EVERY monster near it (not just plants)
    public bool poisonWater;          // green poison pools: hurt the hero (not Babaylan) and the monsters
    public bool lava;                 // the "water" is lava: burns everyone; WATER/ICE cool it into a crust path
    public bool mire;                 // dark grave mire: slows, dead hands grab the hero now and then
    public bool fog;                  // graveyard fog: monsters hard to see unless near you or a lit lantern
    public bool pit;                  // the "water" is a bottomless pit: fall = damage + back at the door
    public bool icePit;               // pit drawn as a deep blue ice chasm (Stage 10)
    public bool ichor;                // crimson ichor pools: slow + damage over time (Stage 12)
    public readonly List<Vector2> sporeFogs = new List<Vector2>();      // spore fog clouds (WIND clears)
    public RoomBlueprint Fog(float x, float y) { sporeFogs.Add(new Vector2(x, y)); return this; }
    public readonly List<Vector2> stainedGlass = new List<Vector2>();   // LIGHT shatters it: a sunbeam
    public RoomBlueprint Glass(float x, float y) { stainedGlass.Add(new Vector2(x, y)); return this; }
    public readonly List<Vector4> bloodPools = new List<Vector4>();     // heals vampires, WATER washes away
    public RoomBlueprint Blood(float x, float y, float w, float h) { bloodPools.Add(new Vector4(x, y, w, h)); return this; }
    public bool icy;                  // freezing lake water: hurts while wading (Stage 9)
    public readonly List<Vector4> iceSheets = new List<Vector4>();      // slippery ice ovals (x, y, w, h)
    public RoomBlueprint IceSheet(float x, float y, float w, float h) { iceSheets.Add(new Vector4(x, y, w, h)); return this; }

    public readonly List<BlueprintPiece> pieces = new List<BlueprintPiece>();
    public readonly List<Vector4> ponds = new List<Vector4>();          // centre x, y, width, height (px)
    public readonly List<Vector4> islands = new List<Vector4>();        // dry holes in the water
    public readonly List<List<Vector2>> rivers = new List<List<Vector2>>();
    public readonly List<float> riverWidths = new List<float>();
    public readonly List<Vector4> bridges = new List<Vector4>();        // centre x, y, length (px), 1 = runs up-down
    public readonly List<Vector4> dirt = new List<Vector4>();           // dirt clearings
    public readonly List<Vector4> gazeLanes = new List<Vector4>();      // from x, y to x, y (px): Medusa's gaze
    public readonly List<Vector2> lightShafts = new List<Vector2>();    // daylight spots that burn cave monsters
    public readonly List<Vector2> geysers = new List<Vector2>();        // ash geysers (volcano)
    public readonly List<Vector2> mobs = new List<Vector2>();
    public Vector2? elite;
    public Vector2? boss;

    // ---- design px -> world
    public Vector3 World(Vector2 px, Vector3 offset)
    {
        float u = (px.x - DesignLeft) / (DesignRight - DesignLeft);
        float v = (px.y - DesignTop) / (DesignBottom - DesignTop);
        return offset + new Vector3((u - 0.5f) * size.x, (0.5f - v) * size.y, 0f);
    }

    public Vector2 WorldSize(Vector2 px) =>
        new Vector2(px.x / (DesignRight - DesignLeft) * size.x, px.y / (DesignBottom - DesignTop) * size.y);

    // ---- building helpers (keep the data below short)
    public RoomBlueprint P(PieceKind kind, float x, float y, int variant = 0, float scale = 1f)
    {
        pieces.Add(new BlueprintPiece { kind = kind, at = new Vector2(x, y), variant = variant, scale = scale });
        return this;
    }
    public RoomBlueprint Pond(float x, float y, float w, float h) { ponds.Add(new Vector4(x, y, w, h)); return this; }
    public RoomBlueprint Island(float x, float y, float w, float h) { islands.Add(new Vector4(x, y, w, h)); return this; }
    public RoomBlueprint Dirt(float x, float y, float w, float h) { dirt.Add(new Vector4(x, y, w, h)); return this; }
    public RoomBlueprint Bridge(float x, float y, float length) { bridges.Add(new Vector4(x, y, length, 0f)); return this; }
    public RoomBlueprint BridgeUp(float x, float y, float length) { bridges.Add(new Vector4(x, y, length, 1f)); return this; }
    public RoomBlueprint Mob(float x, float y) { mobs.Add(new Vector2(x, y)); return this; }
    public RoomBlueprint Gaze(float x1, float y1, float x2, float y2) { gazeLanes.Add(new Vector4(x1, y1, x2, y2)); return this; }
    public RoomBlueprint Shaft(float x, float y) { lightShafts.Add(new Vector2(x, y)); return this; }
    public RoomBlueprint Geyser(float x, float y) { geysers.Add(new Vector2(x, y)); return this; }
    public readonly List<Vector2> spikes = new List<Vector2>();         // spike floor plates
    public RoomBlueprint Spikes(float x, float y) { spikes.Add(new Vector2(x, y)); return this; }
    public bool HasFight => mobs.Count > 0 || elite.HasValue || isBoss;
    public RoomBlueprint River(float width, params float[] xy)
    {
        List<Vector2> points = new List<Vector2>();
        for (int i = 0; i + 1 < xy.Length; i += 2) points.Add(new Vector2(xy[i], xy[i + 1]));
        rivers.Add(points);
        riverWidths.Add(width);
        return this;
    }
}

public static class RoomBlueprints
{
    // The fight rooms of a stage, in order (empty = this stage still uses random rooms).
    public static List<RoomBlueprint> Fights(int stage)
    {
        switch (stage)
        {
            case 1: return new List<RoomBlueprint> { SunlitClearing(), BrookCrossing(), LilyPondHollow() };
            case 2: return new List<RoomBlueprint> { IdolSpring(), MoonlitStreams(), FireflyGlade() };
            case 3: return new List<RoomBlueprint> { ColonnadeOfStatues(), TempleCanal(), SunkenShrine() };
            case 4: return new List<RoomBlueprint> { PoisonGauntlet(), CollapsedTunnel(), MinersAlchemist() };
            case 5: return new List<RoomBlueprint> { LavaRuns(), FissureSlope(), MagmaPool() };
            case 6: return new List<RoomBlueprint> { ObsidianAltar(), MoltenCauseway(), CoreFracture() };
            case 7: return new List<RoomBlueprint> { RowsOfTheDead(), MirePaths(), GravekeepersStall() };
            case 8: return new List<RoomBlueprint> { SarcophagusHall(), PitBridges(), OssuaryChasm() };
            case 9: return new List<RoomBlueprint> { FrozenLake(), ThawRiver(), SnowboundRuins() };
            case 10: return new List<RoomBlueprint> { GlacierCrack(), CrystalShrine(), CrystalPillars() };
            case 11: return new List<RoomBlueprint> { GrandHall(), AbyssGallery(), CountsLibrary() };   // swapped 2026-12-13: Curse Land is the final stage
            case 12: return new List<RoomBlueprint> { IchorChannels(), WeepingPool(), FleshGarden() };
            default: return new List<RoomBlueprint>();
        }
    }

    public static RoomBlueprint Boss(int stage)
    {
        switch (stage)
        {
            case 1: return OrcWarlordClearing();
            case 2: return JinnMoonGlade();
            case 3: return MedusaSanctum();
            case 4: return OrcChieftainCavern();
            case 5: return YoungDrakesCrater();
            case 6: return DragonsCrucible();
            case 7: return WeepingBridesGrave();
            case 8: return ThroneOfTheBoneKing();
            case 9: return JarlOfTheWhiteField();
            case 10: return FrostWyrmsHollow();
            case 11: return DraculasThroneRoom();
            case 12: return DemonsWound();
            default: return null;
        }
    }

    public static bool Has(int stage) => Fights(stage).Count > 0;

    // ================================================================ STAGE 1 · FOREST EDGE

    // A shared tree line along the top wall (the sheets reuse it).
    private static void ForestTopLine(RoomBlueprint r, bool leftWillow)
    {
        r.P(PieceKind.LightTree, 110, 360, 0).P(PieceKind.LightTree, 400, 275, 1).P(PieceKind.SpikyPlant, 525, 280)
         .P(PieceKind.Bush, 285, 295).P(leftWillow ? PieceKind.Willow : PieceKind.CurvedTree, 640, 255, 2)
         .P(PieceKind.MegaTree, 1100, 255).P(PieceKind.Bush, 1200, 295, 1).P(PieceKind.LightTree, 1330, 255, 2)
         .P(PieceKind.BerryBush, 1435, 290).P(PieceKind.CurvedTree, 1560, 255, 1);
    }

    // Room 1 · COMBAT. Rocks for cover, two ponds, dry brush along the bottom. You come in from the bottom.
    private static RoomBlueprint SunlitClearing()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Sunlit Clearing", tag = "COMBAT",
            hint = "Hide behind rocks - they stop bullets. FIRE burns the dry brush.",
            entry = new Vector2(865, 960), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        ForestTopLine(r, true);
        r.P(PieceKind.Rock, 455, 475).P(PieceKind.Bush, 380, 515).P(PieceKind.Bush, 535, 525, 1).P(PieceKind.Bush, 110, 485, 2)
         .P(PieceKind.Flower, 400, 315).P(PieceKind.Flower, 190, 485, 1).P(PieceKind.Fern, 735, 395)
         .P(PieceKind.Pillar, 1270, 445).P(PieceKind.SpikyPlant, 1195, 510).P(PieceKind.BerryBush, 1340, 515, 1)
         .P(PieceKind.Flower, 1615, 485).P(PieceKind.Bush, 1570, 355).P(PieceKind.Chanterelle, 1610, 385, 1)
         .Pond(262, 645, 240, 150).Pond(1465, 648, 240, 150)
         .P(PieceKind.BerryBush, 110, 695).P(PieceKind.Chanterelle, 1615, 745)
         .P(PieceKind.Rock, 450, 825, 1).P(PieceKind.Bush, 385, 865).P(PieceKind.Fern, 525, 845, 1)
         .P(PieceKind.DryBrush, 527, 935).P(PieceKind.DryBrush, 670, 965, 1).P(PieceKind.DryBrush, 1050, 965)
         .P(PieceKind.DryBrush, 1195, 930, 1).P(PieceKind.DryBrush, 1610, 720, 1)
         .P(PieceKind.MegaTree, 100, 835, 1).P(PieceKind.Willow, 150, 1000).P(PieceKind.BerryBush, 330, 1000)
         .P(PieceKind.MushroomTree, 1270, 825).P(PieceKind.BerryBush, 1200, 865, 1).P(PieceKind.CurvedTree, 1400, 990)
         .P(PieceKind.Willow, 1610, 965, 1).P(PieceKind.Fern, 1560, 1000).P(PieceKind.Flower, 1200, 1000, 2);
        r.Mob(670, 495).Mob(860, 445).Mob(1050, 495).Mob(580, 695).Mob(1150, 695);
        r.elite = new Vector2(865, 595);
        return r;
    }

    // Room 2 · HAZARD · BRIDGES. A brook from top to bottom, two bridges and stepping stones. In from the left.
    private static RoomBlueprint BrookCrossing()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Brook Crossing", tag = "HAZARD · BRIDGES",
            hint = "Wading is slow - use the bridges or the stepping stones. Plant monsters heal near water.",
            entry = new Vector2(150, 640), exit = new Vector2(1620, 640)
        };
        r.River(280, 850, 230, 870, 380, 845, 500, 845, 620, 880, 720, 905, 850, 880, 1030)
         .Bridge(880, 445, 380).Bridge(890, 825, 380)
         .P(PieceKind.SteppingStone, 830, 590).P(PieceKind.SteppingStone, 905, 580, 1);
        r.P(PieceKind.Willow, 110, 365).P(PieceKind.Willow, 400, 235, 1).P(PieceKind.LightTree, 360, 475)
         .P(PieceKind.SpikyPlant, 290, 255).P(PieceKind.Bush, 530, 265).P(PieceKind.CurvedTree, 620, 245, 2).P(PieceKind.Bush, 660, 305, 1)
         .P(PieceKind.BerryBush, 1195, 285).P(PieceKind.Willow, 1310, 255, 2).P(PieceKind.Fern, 1440, 265).P(PieceKind.MegaTree, 1610, 375)
         .P(PieceKind.Bush, 1085, 305, 2).P(PieceKind.Chanterelle, 1155, 350)
         .P(PieceKind.BerryBush, 110, 465, 1).P(PieceKind.SpikyPlant, 190, 445).P(PieceKind.Bush, 230, 525)
         .P(PieceKind.BerryBush, 490, 525).P(PieceKind.Bush, 650, 525, 1).P(PieceKind.SpikyPlant, 655, 625)
         .P(PieceKind.Fern, 420, 565, 1).P(PieceKind.Chanterelle, 535, 605, 1).P(PieceKind.Bush, 650, 705)
         .P(PieceKind.DryBrush, 240, 665)
         .P(PieceKind.Rock, 385, 815).P(PieceKind.Fern, 110, 715).P(PieceKind.MegaTree, 140, 995, 1).P(PieceKind.MegaTree, 520, 995)
         .P(PieceKind.Fern, 330, 995, 1)
         .P(PieceKind.Pillar, 1345, 455, 1).P(PieceKind.Chanterelle, 1615, 485).P(PieceKind.Fern, 1460, 495)
         .P(PieceKind.Bush, 1110, 515).P(PieceKind.BerryBush, 1110, 615, 1).P(PieceKind.Fern, 1110, 705)
         .P(PieceKind.Willow, 1370, 725).P(PieceKind.DryBrush, 1490, 655, 1)
         .P(PieceKind.BerryBush, 1240, 835).P(PieceKind.LightTree, 1400, 965, 1).P(PieceKind.MegaTree, 1620, 835)
         .P(PieceKind.Flower, 1190, 925).P(PieceKind.Chanterelle, 1200, 1000, 1).P(PieceKind.Bush, 1150, 895, 2);
        r.Mob(1070, 445).Mob(1245, 545).Mob(1440, 625).Mob(1245, 725);
        r.elite = new Vector2(1365, 615);
        return r;
    }

    // Room 3 · HAZARD · LOOT. A pond, a big lake with an island chest, a bridge, snare roots. In from the left.
    private static RoomBlueprint LilyPondHollow()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Lily Pond Hollow", tag = "HAZARD · LOOT",
            hint = "A chest waits on the island. Snare roots hold you - WIND cuts them.",
            entry = new Vector2(170, 640), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        ForestTopLine(r, false);
        r.Pond(310, 420, 370, 215)
         .Pond(1320, 770, 1000, 640).Island(1335, 830, 330, 230)
         .Bridge(1045, 822, 380)
         .P(PieceKind.SteppingStone, 1175, 560).P(PieceKind.SteppingStone, 1285, 545, 1).P(PieceKind.SteppingStone, 1395, 510)
         .P(PieceKind.Chest, 1320, 805);
        r.P(PieceKind.Willow, 620, 445, 1, 1.15f).P(PieceKind.Bush, 110, 475).P(PieceKind.BerryBush, 495, 475)
         .P(PieceKind.Bush, 560, 525, 1).P(PieceKind.Flower, 680, 525).P(PieceKind.Fern, 745, 475).P(PieceKind.Flower, 450, 555, 1)
         .P(PieceKind.Bush, 1240, 460, 2).P(PieceKind.Flower, 1460, 325).P(PieceKind.BerryBush, 1345, 360, 1)
         .P(PieceKind.Rock, 840, 565)
         .P(PieceKind.DryBrush, 528, 725).P(PieceKind.DryBrush, 640, 765, 1)
         .P(PieceKind.Roots, 480, 960).P(PieceKind.Roots, 330, 585).P(PieceKind.Roots, 700, 860)
         .P(PieceKind.BerryBush, 110, 705).P(PieceKind.CurvedTree, 335, 855).P(PieceKind.MegaTree, 100, 925)
         .P(PieceKind.SpikyPlant, 220, 885).P(PieceKind.Bush, 270, 935).P(PieceKind.BerryBush, 395, 945, 1)
         .P(PieceKind.Bush, 460, 885, 1).P(PieceKind.Chanterelle, 550, 885).P(PieceKind.Flower, 515, 980).P(PieceKind.Fern, 455, 795);
        r.Mob(960, 465).Mob(715, 635).Mob(1005, 675).Mob(800, 905);
        r.elite = new Vector2(1032, 505);
        return r;
    }

    // Room 4 · BOSS. A dirt clearing ringed by rocks and pillars, the forest idol (buff shrine) at the top.
    private static RoomBlueprint OrcWarlordClearing()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Warlord's Clearing", tag = "BOSS", isBoss = true,
            hint = "Touch the forest idol for a blessing. Three glowing trees grow in the clearing - remember them.",
            entry = new Vector2(865, 915), exit = new Vector2(1415, 935)
        };
        r.Dirt(865, 650, 1320, 620)
         .P(PieceKind.Idol, 865, 335)
         .P(PieceKind.Rock, 520, 425).P(PieceKind.Rock, 310, 705, 1).P(PieceKind.Rock, 1200, 415, 1).P(PieceKind.Rock, 1410, 705)
         .P(PieceKind.Pillar, 310, 525).P(PieceKind.Pillar, 1410, 525, 1).P(PieceKind.Pillar, 1200, 845)
         .P(PieceKind.DryBrush, 440, 405).P(PieceKind.DryBrush, 1295, 400, 1).P(PieceKind.MushroomTree, 530, 855)
         .P(PieceKind.LightTree, 130, 255).P(PieceKind.SpikyPlant, 290, 285).P(PieceKind.Willow, 400, 255)
         .P(PieceKind.Bush, 530, 285).P(PieceKind.CurvedTree, 640, 255, 2).P(PieceKind.Willow, 1310, 255, 1)
         .P(PieceKind.BerryBush, 1195, 285).P(PieceKind.Fern, 1440, 285).P(PieceKind.CurvedTree, 1560, 245, 1)
         .P(PieceKind.Chanterelle, 1100, 265)
         .P(PieceKind.Willow, 150, 795, 2).P(PieceKind.CurvedTree, 140, 1000).P(PieceKind.Willow, 1585, 795)
         .P(PieceKind.CurvedTree, 1580, 1000, 2);
        // 3 glowing healing trees against the Duwende's endless poison (its ultimate): walk up to one to cure it.
        // far apart at the edges (~10u from the Duwende): every cure is a run across the clearing
        r.P(PieceKind.Herb, 190, 620).P(PieceKind.Herb, 1540, 620, 1).P(PieceKind.Herb, 560, 330);
        r.boss = new Vector2(865, 690);
        r.Mob(620, 585).Mob(1100, 585);
        return r;
    }

    // ================================================================ STAGE 2 · ENCHANTED FOREST
    // Kit variants used below: Willow = luminous light trees, CurvedTree = swirling red trees,
    // MegaTree = blue ball trees, Bush = blue flower bushes, Idol 0 = living gazebo, Idol 1 = tree spirit (Ent).

    private static void EnchantedTopLine(RoomBlueprint r)
    {
        r.P(PieceKind.Willow, 160, 255).P(PieceKind.MushroomTree, 290, 262).P(PieceKind.MegaTree, 410, 255)
         .P(PieceKind.Bush, 525, 262).P(PieceKind.CurvedTree, 640, 255)
         .P(PieceKind.CurvedTree, 1090, 255, 1).P(PieceKind.RedMushroom, 1190, 262).P(PieceKind.Willow, 1325, 255, 1)
         .P(PieceKind.SpikyPlant, 1440, 265).P(PieceKind.MegaTree, 1555, 255);
    }

    // Room 1 · LOOT · SHRINE. A ring of spirit-spring water around an island: idol + two relic pedestals.
    private static RoomBlueprint IdolSpring()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Idol Spring", tag = "LOOT · SHRINE", springWater = true,
            hint = "The spring heals the forest spirits - fight them away from the water. Touch the idol for a blessing.",
            entry = new Vector2(865, 975), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.Pond(860, 650, 1180, 690).Island(865, 655, 690, 410)
         .BridgeUp(865, 390, 190).BridgeUp(865, 915, 190).Bridge(410, 650, 260).Bridge(1315, 650, 260);
        r.P(PieceKind.Idol, 865, 600).P(PieceKind.MagicCircle, 865, 750)
         .P(PieceKind.Pedestal, 720, 715).P(PieceKind.Pedestal, 1005, 715)
         .P(PieceKind.MushroomTree, 640, 610).P(PieceKind.MushroomTree, 1085, 610);
        r.P(PieceKind.Willow, 175, 300).P(PieceKind.RedMushroom, 315, 255).P(PieceKind.CurvedTree, 420, 255)
         .P(PieceKind.SpikyPlant, 525, 270).P(PieceKind.Willow, 615, 255, 1)
         .P(PieceKind.MegaTree, 1095, 255).P(PieceKind.LanternPlant, 1190, 275).P(PieceKind.CurvedTree, 1300, 255, 1)
         .P(PieceKind.Fern, 1430, 255).P(PieceKind.MegaTree, 1555, 300)
         .P(PieceKind.Bush, 85, 410).P(PieceKind.MushroomTree, 150, 470).P(PieceKind.RedMushroom, 335, 400)
         .P(PieceKind.SpikyPlant, 270, 470).P(PieceKind.SmallCrystal, 45, 490)
         .P(PieceKind.RedMushroom, 1385, 400).P(PieceKind.Bush, 1450, 450).P(PieceKind.MushroomTree, 1335, 490)
         .P(PieceKind.LanternPlant, 1560, 470).P(PieceKind.SmallCrystal, 1665, 495, 1)
         .P(PieceKind.LanternPlant, 195, 905).P(PieceKind.Bush, 285, 975).P(PieceKind.RedMushroom, 440, 975)
         .P(PieceKind.SpikyPlant, 575, 990)
         .P(PieceKind.SpikyPlant, 1150, 990).P(PieceKind.LanternPlant, 1290, 990).P(PieceKind.Fern, 1440, 975)
         .P(PieceKind.CurvedTree, 1555, 900, 1);
        r.Mob(335, 760).Mob(1390, 770)
         .Mob(690, 520).Mob(1040, 520).Mob(150, 640).Mob(1580, 640);   // more guards (user, 2026-12-13: room 1 was too empty)
        return r;
    }

    // Room 2 · HAZARD · BRIDGES. Two glowing streams cross the room; three rope bridges; crystals and
    // pollen flowers on the strip between them, a luminous tree in the middle. In from the bottom.
    private static RoomBlueprint MoonlitStreams()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Moonlit Streams", tag = "HAZARD · BRIDGES", springWater = true,
            hint = "DARK or DEATH snuffs the luminous tree and its shield. Crystals shatter into shards. Pollen makes you sleepy.",
            entry = new Vector2(865, 970), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.River(165, 0, 470, 300, 460, 700, 478, 1000, 465, 1300, 472, 1730, 465)
         .River(155, 0, 812, 350, 820, 750, 808, 1100, 818, 1450, 810, 1730, 815)
         .BridgeUp(385, 472, 230).BridgeUp(1345, 472, 230).BridgeUp(865, 815, 220);
        EnchantedTopLine(r);
        r.P(PieceKind.Crystal, 575, 625).P(PieceKind.Crystal, 1145, 620, 1)
         .P(PieceKind.LuminousTree, 865, 650)
         .P(PieceKind.PollenFlower, 690, 665).P(PieceKind.PollenFlower, 1030, 665, 1)
         .P(PieceKind.MegaTree, 140, 650).P(PieceKind.MegaTree, 1585, 650).P(PieceKind.Bush, 265, 680, 2)
         .P(PieceKind.SmallCrystal, 625, 795, 2).P(PieceKind.SmallCrystal, 1105, 780, 2)
         .P(PieceKind.RedMushroom, 145, 975).P(PieceKind.RedMushroom, 300, 975, 1)
         .P(PieceKind.LanternPlant, 500, 980).P(PieceKind.Fern, 680, 960).P(PieceKind.LanternPlant, 1045, 980, 1)
         .P(PieceKind.Fern, 1230, 955).P(PieceKind.MushroomTree, 1405, 975).P(PieceKind.SmallCrystal, 1495, 950)
         .P(PieceKind.Bush, 1580, 980, 1);
        r.Mob(285, 330).Mob(680, 330).Mob(1050, 335).Mob(480, 640).Mob(1245, 630);
        r.elite = new Vector2(865, 330);
        return r;
    }

    // Room 3 · COMBAT. An open glade with two spring pools, big crystals and a ruin arch for cover,
    // luminous trees along the bottom. In from the bottom.
    private static RoomBlueprint FireflyGlade()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Firefly Glade", tag = "COMBAT", springWater = true,
            hint = "Hide behind crystals and the ruin. Snuff the luminous trees with DARK or DEATH.",
            entry = new Vector2(865, 950), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.Pond(265, 645, 245, 165).Pond(1460, 640, 245, 155);
        EnchantedTopLine(r);
        r.P(PieceKind.Crystal, 465, 445, 1).P(PieceKind.Crystal, 1270, 450)
         .P(PieceKind.Pillar, 455, 760)
         .P(PieceKind.LuminousTree, 528, 960).P(PieceKind.LuminousTree, 1380, 960, 1)
         .P(PieceKind.Willow, 670, 960, 1).P(PieceKind.Willow, 1050, 960).P(PieceKind.Willow, 1195, 935, 1)
         .P(PieceKind.MegaTree, 110, 300).P(PieceKind.RedMushroom, 110, 465).P(PieceKind.MushroomTree, 380, 500)
         .P(PieceKind.RedMushroom, 545, 470, 1).P(PieceKind.SmallCrystal, 100, 700)
         .P(PieceKind.LanternPlant, 115, 830).P(PieceKind.LanternPlant, 150, 975, 1).P(PieceKind.RedMushroom, 375, 840)
         .P(PieceKind.RedMushroom, 320, 990, 1).P(PieceKind.Bush, 655, 820, 2)
         .P(PieceKind.RedMushroom, 1440, 335).P(PieceKind.Willow, 1610, 365).P(PieceKind.Fern, 1610, 470)
         .P(PieceKind.SpikyPlant, 1345, 500).P(PieceKind.Bush, 1195, 500).P(PieceKind.SmallCrystal, 1550, 450, 1)
         .P(PieceKind.MushroomTree, 1615, 720).P(PieceKind.LanternPlant, 1610, 900).P(PieceKind.Bush, 1590, 990, 1)
         .P(PieceKind.SmallCrystal, 1265, 800, 2).P(PieceKind.Fern, 1195, 990).P(PieceKind.SmallCrystal, 1500, 755)
         .P(PieceKind.SmallCrystal, 1280, 985, 1);
        r.Mob(865, 420).Mob(670, 480).Mob(1055, 485).Mob(575, 680).Mob(1150, 690).Mob(1000, 800);
        r.elite = new Vector2(865, 585);
        return r;
    }

    // Room 4 · BOSS. The spirit lake fills the room; the fight is on the dark island in the middle.
    // Idol at the top, crystals ring the island. In over the rope bridge at the bottom.
    private static RoomBlueprint JinnMoonGlade()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Kapre's Moon Glade", tag = "BOSS", isBoss = true, springWater = true,
            hint = "Keep the fight on the island - the lake heals spirits. Touch the idol for a blessing.",
            entry = new Vector2(865, 900), exit = new Vector2(1415, 905)
        };
        r.Pond(865, 630, 2700, 1350).Island(862, 610, 1460, 640).BridgeUp(865, 965, 110);
        r.P(PieceKind.Idol, 865, 345, 1)
         .P(PieceKind.Pillar, 500, 380, 1).P(PieceKind.LuminousTree, 430, 345)
         .P(PieceKind.Crystal, 320, 525).P(PieceKind.Crystal, 320, 700, 1).P(PieceKind.Crystal, 1195, 405, 1)
         .P(PieceKind.Crystal, 1405, 525).P(PieceKind.Crystal, 1405, 700, 1).P(PieceKind.Crystal, 1195, 845)
         .P(PieceKind.SmallCrystal, 530, 845, 2)
         .P(PieceKind.LanternPlant, 165, 255).P(PieceKind.Bush, 290, 262).P(PieceKind.LanternPlant, 410, 255, 1)
         .P(PieceKind.RedMushroom, 530, 255).P(PieceKind.Willow, 1100, 255).P(PieceKind.SpikyPlant, 1200, 268)
         .P(PieceKind.LanternPlant, 1315, 255).P(PieceKind.LanternPlant, 1430, 270, 1).P(PieceKind.Willow, 1550, 255, 1);
        r.boss = new Vector2(865, 630);
        r.Mob(625, 575).Mob(1100, 575).Mob(865, 450);   // 3 Vine Weep helpers (stage 1's boss) with the Minotaur
        return r;
    }

    // ================================================================ STAGE 3 · OLD RUINS
    // Kit variants: MegaTree = big overgrown blue-grey statue, Willow = round ruined tower, CurvedTree = overgrown
    // yellow ruin, LightTree = stone-circle rubble, MushroomTree = sand arch, RedMushroom = vine-wrapped statue,
    // BerryBush / SpikyPlant = broken white walls, Flower = small rubble, Rock = boulder, Pillar = carved column,
    // Statue = petrified victim (knight / angel), Idol = gargoyle serpent shrine.

    private static void RuinsTopLine(RoomBlueprint r)
    {
        r.P(PieceKind.MegaTree, 150, 330).P(PieceKind.Willow, 400, 262).P(PieceKind.Fern, 530, 272)
         .P(PieceKind.Willow, 640, 258, 1).P(PieceKind.Bush, 1100, 282).P(PieceKind.Flower, 1170, 268)
         .P(PieceKind.LightTree, 1290, 262).P(PieceKind.Bush, 1440, 282).P(PieceKind.MegaTree, 1570, 330);
    }

    // Room 1 · COMBAT · TRAPS. Columns, boulders and broken walls for cover; a dirt path with pressure plates;
    // two petrified statues mark Medusa's gaze lane across the path; a small canal at the bottom. In from the left.
    private static RoomBlueprint ColonnadeOfStatues()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Colonnade of Statues", tag = "COMBAT · TRAPS",
            hint = "Pressure plates fire darts from the walls. When the line between the statues glows, step out of it!",
            entry = new Vector2(250, 650), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.Dirt(865, 655, 820, 230).Pond(865, 968, 340, 100);
        RuinsTopLine(r);
        r.P(PieceKind.Pillar, 335, 495).P(PieceKind.Pillar, 1390, 480).P(PieceKind.Pillar, 1100, 830)
         .P(PieceKind.Rock, 620, 480).P(PieceKind.Rock, 335, 810, 1).P(PieceKind.Rock, 1390, 810)
         .P(PieceKind.BerryBush, 1100, 455).P(PieceKind.BerryBush, 625, 795, 1)
         .P(PieceKind.Statue, 150, 655).P(PieceKind.Statue, 1570, 655)
         .P(PieceKind.PressurePlate, 480, 680).P(PieceKind.PressurePlate, 865, 495).P(PieceKind.PressurePlate, 1245, 680)
         .P(PieceKind.Flower, 440, 955).P(PieceKind.SpikyPlant, 520, 960).P(PieceKind.Flower, 1210, 955, 1)
         .P(PieceKind.SpikyPlant, 1280, 960, 1)
         .P(PieceKind.Willow, 150, 930).P(PieceKind.Willow, 1570, 930, 1);
        r.Gaze(205, 625, 1515, 625);
        r.Mob(770, 360).Mob(480, 615).Mob(865, 610).Mob(1245, 615).Mob(960, 890);
        r.elite = new Vector2(1440, 600);
        return r;
    }

    // Room 2 · HAZARD · BRIDGES. A canal winds from the top doorway to the bottom; two white-stone bridges,
    // sunken pillar tops; ruins everywhere. ICE freezes the canal into a walkway. In from the left.
    private static RoomBlueprint TempleCanal()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Temple Canal", tag = "HAZARD · BRIDGES",
            hint = "ICE freezes the canal into a walkway. Watch the statues' gaze lane.",
            entry = new Vector2(385, 645), exit = new Vector2(1090, 330), exitOnTopWall = false
        };
        r.River(250, 850, 230, 840, 330, 880, 420, 870, 520, 815, 600, 830, 700, 890, 790, 900, 870, 880, 1030)
         .Bridge(880, 448, 390).Bridge(890, 832, 390)
         .P(PieceKind.SteppingStone, 902, 552).P(PieceKind.SteppingStone, 835, 610, 1);
        r.P(PieceKind.MushroomTree, 110, 310).P(PieceKind.Pillar, 290, 300).P(PieceKind.Flower, 420, 290)
         .P(PieceKind.Pillar, 570, 270).P(PieceKind.RedMushroom, 650, 285).P(PieceKind.RedMushroom, 1090, 275, 1)
         .P(PieceKind.Bush, 1200, 262).P(PieceKind.CurvedTree, 1300, 258).P(PieceKind.CurvedTree, 1450, 265, 1)
         .P(PieceKind.MegaTree, 1600, 258)
         .P(PieceKind.Willow, 360, 400).P(PieceKind.Bush, 110, 460).P(PieceKind.Pillar, 280, 455)
         .P(PieceKind.MushroomTree, 430, 505, 1).P(PieceKind.Fern, 300, 545).P(PieceKind.Statue, 235, 610)
         .P(PieceKind.MushroomTree, 110, 660).P(PieceKind.Fern, 190, 680).P(PieceKind.Pillar, 385, 775)
         .P(PieceKind.Flower, 445, 795, 1).P(PieceKind.CurvedTree, 95, 870).P(PieceKind.RedMushroom, 265, 850)
         .P(PieceKind.MushroomTree, 330, 940).P(PieceKind.Rock, 525, 890)
         .P(PieceKind.RedMushroom, 645, 470).P(PieceKind.Fern, 650, 585).P(PieceKind.Pillar, 700, 640).P(PieceKind.Flower, 630, 700)
         .P(PieceKind.Rock, 1335, 430, 1).P(PieceKind.RedMushroom, 1620, 420).P(PieceKind.Flower, 1150, 465)
         .P(PieceKind.Statue, 1495, 615, 1).P(PieceKind.MushroomTree, 1110, 660).P(PieceKind.Fern, 1610, 705)
         .P(PieceKind.Pillar, 1260, 810).P(PieceKind.Willow, 1385, 940).P(PieceKind.RedMushroom, 1210, 945, 1)
         .P(PieceKind.CurvedTree, 1600, 870).P(PieceKind.Pillar, 1540, 920).P(PieceKind.Flower, 740, 915, 1);
        r.Gaze(290, 595, 1440, 595);
        r.Mob(1080, 420).Mob(1250, 520).Mob(1245, 700).Mob(1000, 640);
        r.elite = new Vector2(1370, 600);
        return r;
    }

    // Room 3 · LOOT · SHRINE. A ring canal around the serpent shrine island: gargoyle buff altar,
    // two treasure chests, four white-stone bridges. In from the bottom bridge.
    private static RoomBlueprint SunkenShrine()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Sunken Shrine", tag = "LOOT · SHRINE",
            hint = "Temple treasure on the island. Touch the serpent shrine for a blessing. ICE freezes the canal.",
            entry = new Vector2(865, 980), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.Pond(865, 650, 1150, 660).Island(865, 640, 690, 390)
         .BridgeUp(865, 385, 190).BridgeUp(865, 915, 190).Bridge(410, 650, 250).Bridge(1315, 650, 250);
        r.P(PieceKind.Idol, 865, 610).P(PieceKind.MagicCircle, 865, 740)
         .P(PieceKind.Chest, 720, 705).P(PieceKind.Pedestal, 1005, 705)
         .P(PieceKind.RedMushroom, 630, 595).P(PieceKind.RedMushroom, 1095, 595, 1);
        r.P(PieceKind.Willow, 150, 262).P(PieceKind.MegaTree, 210, 345).P(PieceKind.Pillar, 330, 270)
         .P(PieceKind.Flower, 380, 305).P(PieceKind.Bush, 530, 268)
         .P(PieceKind.MushroomTree, 1190, 275).P(PieceKind.CurvedTree, 1330, 258).P(PieceKind.Pillar, 1340, 345)
         .P(PieceKind.Willow, 1530, 300, 1).P(PieceKind.Flower, 1380, 405, 1).P(PieceKind.Fern, 1440, 440)
         .P(PieceKind.MushroomTree, 1570, 430, 1)
         .P(PieceKind.RedMushroom, 150, 450).P(PieceKind.Bush, 275, 455).P(PieceKind.Flower, 390, 475).P(PieceKind.Fern, 80, 390)
         .P(PieceKind.MushroomTree, 190, 860).P(PieceKind.Flower, 420, 955).P(PieceKind.Pillar, 475, 910)
         .P(PieceKind.Fern, 290, 965).P(PieceKind.Bush, 575, 975)
         .P(PieceKind.MushroomTree, 1290, 930, 1).P(PieceKind.CurvedTree, 1450, 890).P(PieceKind.CurvedTree, 1565, 810, 1)
         .P(PieceKind.Bush, 1150, 975);
        r.Mob(335, 775).Mob(1390, 775).Mob(690, 530).Mob(1040, 530).Mob(150, 650).Mob(1580, 640); // more monsters (user, 2026-12-13)
        return r;
    }

    // Room 4 · BOSS. A cracked-dirt arena ringed by columns, boulders and broken walls; the gargoyle shrine at the
    // top; two statues mark a gaze lane across the top of the arena. Exit bottom-right.
    private static RoomBlueprint MedusaSanctum()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Sanctum of Zuma's Daughter", tag = "BOSS", isBoss = true,
            hint = "Petrified statues and boulders fill the sanctum - remember where they stand. Keep out of the gaze lane.",
            entry = new Vector2(865, 885), exit = new Vector2(1415, 930)
        };
        r.Dirt(865, 655, 1270, 620);
        r.P(PieceKind.Idol, 865, 330).P(PieceKind.Rock, 865, 370, 1)
         .P(PieceKind.Statue, 455, 345).P(PieceKind.Statue, 1270, 335, 1)
         .P(PieceKind.Pillar, 520, 410).P(PieceKind.Pillar, 1410, 510).P(PieceKind.Pillar, 1410, 680).P(PieceKind.Pillar, 520, 850)
         .P(PieceKind.BerryBush, 310, 510).P(PieceKind.BerryBush, 1190, 385, 1)
         .P(PieceKind.Rock, 310, 680).P(PieceKind.Rock, 1200, 820, 1)
         .P(PieceKind.MegaTree, 170, 900).P(PieceKind.MegaTree, 1560, 900)
         .P(PieceKind.CurvedTree, 150, 255).P(PieceKind.Fern, 290, 265).P(PieceKind.MushroomTree, 400, 258)
         .P(PieceKind.Flower, 560, 270).P(PieceKind.Pillar, 640, 262).P(PieceKind.CurvedTree, 1100, 258, 1)
         .P(PieceKind.Bush, 1200, 265).P(PieceKind.CurvedTree, 1400, 258).P(PieceKind.MegaTree, 1585, 262);
        // Hiding spots for her ultimate (Matang Gorgona: only Cover saves you): 2 petrified statues and a boulder
        // in the inner ring, ~3-4u from her, so there's always one between you and her eyes.
        r.P(PieceKind.Statue, 650, 690).P(PieceKind.Statue, 1080, 690, 1).P(PieceKind.Rock, 865, 455);
        r.Gaze(500, 355, 1225, 355);
        r.boss = new Vector2(865, 610);
        r.Mob(620, 570).Mob(1100, 570).Mob(620, 740).Mob(1100, 740);   // 2 Minotaurs + 2 Vine Weeps with Medusa
        return r;
    }

    // ================================================================ STAGE 4 · CAVE RUINS
    // Kit variants: MegaTree = blue cave mushroom, Willow = purple coral tree, CurvedTree = ruined wall with vines,
    // LightTree = old-one statue, MushroomTree = purple mushroom, Bush = glowing mushrooms, BerryBush = green crystal,
    // Fern = small stalagmite, SpikyPlant = tall rock pillar, Flower = small crystal, Rock 0 = stalagmite group,
    // Rock 1 = dark crystals, Pillar = ruined column with vines, SpiderEggs 0 = egg sacs / 1 = cocoon web,
    // Prop = alembic, telescope, orrery, hourglass, books, rune table, mortar, candles, staff rack, brazier, bonfire.

    // Room 1 · HAZARD · TRAPS. A dirt path between two poison pools; rope bridges cross to the top doorway
    // and the bottom; light shafts burn the cave monsters; spider eggs at both ends. In from the left.
    private static RoomBlueprint PoisonGauntlet()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Poison Gauntlet", tag = "HAZARD · TRAPS", poisonWater = true,
            hint = "Poison pools hurt everyone but Babaylan - lure monsters in. Light shafts burn cave monsters.",
            entry = new Vector2(120, 650), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.River(215, 0, 395, 1730, 395).River(205, 0, 908, 1730, 908)
         .BridgeUp(865, 395, 220).BridgeUp(865, 908, 210)
         .Shaft(865, 650).Shaft(335, 655);
        r.P(PieceKind.SpikyPlant, 430, 325).P(PieceKind.SpikyPlant, 1295, 315, 1)
         .P(PieceKind.SpikyPlant, 430, 890).P(PieceKind.SpikyPlant, 1295, 900, 1)
         .P(PieceKind.SpiderEggs, 190, 545).P(PieceKind.SpiderEggs, 1535, 745)
         .P(PieceKind.Rock, 480, 545).P(PieceKind.Rock, 490, 760, 1).P(PieceKind.Rock, 1245, 770)
         .P(PieceKind.Pillar, 1245, 520).P(PieceKind.Pillar, 865, 760)
         .P(PieceKind.Fern, 620, 655).P(PieceKind.Fern, 1100, 655).P(PieceKind.Flower, 1390, 650);
        r.Mob(770, 620).Mob(1005, 625).Mob(1245, 660).Mob(1475, 570);
        r.elite = new Vector2(1585, 610);
        return r;
    }

    // Room 2 · HAZARD · BRIDGES. A poison stream runs corner to corner; one rope bridge; ruins, crystals and
    // cocoons on the banks; a light shaft through the middle. In from the bottom left.
    private static RoomBlueprint CollapsedTunnel()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Collapsed Tunnel", tag = "HAZARD · BRIDGES", poisonWater = true,
            hint = "Cross the poison stream on the rope bridge. Hit cocoons and they hatch - LIGHT scares the brood.",
            entry = new Vector2(385, 930), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.River(240, 0, 345, 400, 455, 800, 590, 1200, 765, 1730, 935)
         .BridgeUp(865, 620, 300)   // crosses the stream (was a side bridge lying along it - 2026-12-13 audit)
         .Shaft(860, 545).Shaft(690, 880);
        r.P(PieceKind.LightTree, 185, 265).P(PieceKind.MegaTree, 470, 262).P(PieceKind.CurvedTree, 1240, 262)
         .P(PieceKind.Rock, 1525, 270)
         .P(PieceKind.SpikyPlant, 430, 430).P(PieceKind.SpikyPlant, 495, 445, 1)
         .P(PieceKind.SpikyPlant, 1255, 770).P(PieceKind.SpikyPlant, 1325, 790, 1)
         .P(PieceKind.Rock, 1100, 425).P(PieceKind.Rock, 1290, 410, 1).P(PieceKind.Pillar, 1480, 400).P(PieceKind.Flower, 1610, 410)
         .P(PieceKind.SpiderEggs, 1600, 600, 1).P(PieceKind.SpiderEggs, 1500, 600)
         .P(PieceKind.MegaTree, 330, 720).P(PieceKind.Flower, 200, 720, 1).P(PieceKind.BerryBush, 210, 840)
         .P(PieceKind.Rock, 275, 880, 1).P(PieceKind.Pillar, 390, 810).P(PieceKind.CurvedTree, 470, 820, 1)
         .P(PieceKind.Fern, 515, 905).P(PieceKind.Fern, 705, 925).P(PieceKind.BerryBush, 1140, 925).P(PieceKind.Flower, 160, 915);
        r.Mob(1055, 515).Mob(1245, 555).Mob(670, 815).Mob(1440, 870);
        r.elite = new Vector2(1370, 590);
        return r;
    }

    // Room 3 · FIGHT · LOOT. Cave orcs guard the alchemist's empty stall, the ore vein (hit it for gold) and
    // two chests - one is a mimic! Exit portal bottom right.
    private static RoomBlueprint MinersAlchemist()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Miner's Alchemist", tag = "FIGHT · LOOT",
            hint = "Orcs looted the alchemist's camp. Clear them, mine the ore vein for gold. One chest bites...",
            entry = new Vector2(865, 935), exit = new Vector2(1490, 940)
        };
        r.Shaft(865, 640);
        r.P(PieceKind.Stall, 500, 470)
         .P(PieceKind.Prop, 630, 470).P(PieceKind.Prop, 455, 580, 1).P(PieceKind.Prop, 455, 700, 2).P(PieceKind.Prop, 455, 815, 8)
         .P(PieceKind.Prop, 1090, 470, 3).P(PieceKind.Prop, 1230, 465, 4).P(PieceKind.Prop, 1265, 590, 5)
         .P(PieceKind.Prop, 1265, 705, 6).P(PieceKind.Prop, 1265, 820, 7)
         .P(PieceKind.OreVein, 865, 575).P(PieceKind.MagicCircle, 865, 665)
         .P(PieceKind.Prop, 670, 770, 9).P(PieceKind.Prop, 1055, 770, 9)
         .P(PieceKind.Mimic, 730, 875).P(PieceKind.Chest, 995, 875);
        r.P(PieceKind.MegaTree, 100, 350).P(PieceKind.MegaTree, 470, 262).P(PieceKind.Willow, 1610, 330)
         .P(PieceKind.Willow, 525, 1000, 1).P(PieceKind.BerryBush, 110, 470).P(PieceKind.Rock, 230, 640)
         .P(PieceKind.Rock, 1480, 640).P(PieceKind.MushroomTree, 1610, 720).P(PieceKind.Pillar, 110, 800)
         .P(PieceKind.CurvedTree, 130, 960).P(PieceKind.CurvedTree, 1240, 262, 1).P(PieceKind.CurvedTree, 1610, 920)
         .P(PieceKind.SpikyPlant, 1610, 470).P(PieceKind.SpikyPlant, 1190, 990).P(PieceKind.LightTree, 1395, 960)
         .P(PieceKind.Rock, 1585, 960, 1).P(PieceKind.Flower, 330, 995);
        // Guards (2026-12-13, user: "room 3 no monsters" - the shop moved to the SHRINE room, so the loot is guarded now).
        r.Mob(640, 625).Mob(1090, 625).Mob(865, 790).Mob(1400, 820);
        return r;
    }

    // Room 4 · BOSS. A stone cavern floor; the ore vein + old-one statue at the top; spider eggs, ruined columns,
    // dark crystals and stalagmites around it; bonfires in the bottom corners; a light shaft in the middle.
    private static RoomBlueprint OrcChieftainCavern()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "The Witch's Cavern", tag = "BOSS", isBoss = true,
            hint = "Fight in the light shaft - it burns cave monsters. Don't hit the eggs unless you want company.",
            entry = new Vector2(865, 880), exit = new Vector2(1415, 935)
        };
        r.Dirt(865, 650, 1260, 620).Shaft(865, 640);
        r.P(PieceKind.OreVein, 865, 345).P(PieceKind.LightTree, 865, 265, 1)
         .P(PieceKind.SpiderEggs, 455, 400).P(PieceKind.SpiderEggs, 1290, 400)
         .P(PieceKind.Rock, 525, 410).P(PieceKind.Pillar, 320, 545).P(PieceKind.Pillar, 1200, 410)
         .P(PieceKind.Rock, 320, 700, 1).P(PieceKind.Rock, 1190, 840, 1)
         .P(PieceKind.Rock, 520, 860).P(PieceKind.Rock, 1420, 545).P(PieceKind.Rock, 1420, 720)
         .P(PieceKind.CurvedTree, 140, 790).P(PieceKind.CurvedTree, 1580, 790, 1).P(PieceKind.CurvedTree, 480, 262)
         .P(PieceKind.Prop, 150, 990, 10).P(PieceKind.Prop, 1575, 990, 10)
         .P(PieceKind.MegaTree, 190, 262).P(PieceKind.Willow, 1530, 262).P(PieceKind.BerryBush, 1220, 268);
        r.boss = new Vector2(865, 615);
        r.Mob(620, 575).Mob(1100, 585);
        return r;
    }

    // ================================================================ STAGE 5 · VOLCANO SLOPES
    // Kit variants: CurvedTree = ruined wall with vines, LightTree = demon gate (just decor), Bush = red spiky plant,
    // BerryBush = red crystals, Flower = small red crystal, SpikyPlant = tall stalagmite, Fern = small stalagmite,
    // Rock 0/1 = basalt boulders, Rock 2 = small cooling rock (islets in the lava), Pillar = ruined column,
    // Prop 0 = skull pile, 1 = demon skull, 2 = drake skeleton; FireVent = fire alcove; FireTotem = demon totem;
    // Chest = treasure nest. Ash geysers and the lava itself are drawn by code.

    // Room 1 · HAZARD · BRIDGES. Two lava runs cross the room; slate bridges; fire vent in the middle,
    // basalt boulders for cover. In from the bottom, out through the top doorway.
    private static RoomBlueprint LavaRuns()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Lava Runs", tag = "HAZARD · BRIDGES", lava = true,
            hint = "Lava burns. WATER or ICE hits cool it into a crust path. WIND fans the fire vents.",
            entry = new Vector2(865, 960), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.River(165, 0, 465, 1730, 465).River(170, 0, 825, 1730, 825)
         .BridgeUp(385, 470, 215).BridgeUp(1345, 470, 215).BridgeUp(865, 825, 210)
         .Geyser(1105, 660).Geyser(495, 950).Geyser(1055, 950);
        r.P(PieceKind.FireVent, 165, 255).P(PieceKind.LightTree, 615, 255).P(PieceKind.Bush, 1090, 250)
         .P(PieceKind.CurvedTree, 1300, 262).P(PieceKind.SpikyPlant, 1440, 290).P(PieceKind.Bush, 1560, 260, 1)
         .P(PieceKind.BerryBush, 525, 285).P(PieceKind.Prop, 565, 320)
         .P(PieceKind.FireVent, 865, 640).P(PieceKind.Rock, 575, 625).P(PieceKind.Rock, 1155, 625, 1)
         .P(PieceKind.BerryBush, 700, 655).P(PieceKind.BerryBush, 1030, 665, 1).P(PieceKind.Flower, 1300, 380)
         .P(PieceKind.Fern, 140, 655).P(PieceKind.Fern, 1580, 655).P(PieceKind.Flower, 1395, 690)
         .P(PieceKind.Rock, 625, 795, 2).P(PieceKind.Rock, 1105, 790, 2).P(PieceKind.Rock, 1035, 885, 2)
         .P(PieceKind.SpikyPlant, 320, 960).P(PieceKind.Bush, 145, 960).P(PieceKind.Bush, 1580, 960, 1)
         .P(PieceKind.BerryBush, 1405, 960).P(PieceKind.Fern, 670, 965).P(PieceKind.Fern, 1230, 965);
        r.Mob(290, 300).Mob(665, 310).Mob(1070, 330).Mob(470, 605).Mob(1255, 610);
        r.elite = new Vector2(865, 320);
        return r;
    }

    // Room 2 · HAZARD · BRIDGES. One wide lava fissure runs corner to corner; a slate bridge crosses it;
    // cooling rock islets; two fire vents on the right. In from the bottom left.
    private static RoomBlueprint FissureSlope()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Fissure Slope", tag = "HAZARD · BRIDGES", lava = true,
            hint = "Cross the fissure on the slate bridge - or cool your own path with WATER or ICE.",
            entry = new Vector2(385, 935), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.River(210, 0, 335, 500, 455, 865, 600, 1250, 750, 1730, 935)
         .BridgeUp(865, 600, 300)
         .Geyser(600, 940).Geyser(215, 660);
        r.P(PieceKind.FireVent, 165, 255).P(PieceKind.LightTree, 615, 255).P(PieceKind.Bush, 1090, 250)
         .P(PieceKind.CurvedTree, 1300, 262).P(PieceKind.SpikyPlant, 1440, 290).P(PieceKind.BerryBush, 525, 285)
         .P(PieceKind.Rock, 1105, 375).P(PieceKind.SpikyPlant, 1295, 395).P(PieceKind.Pillar, 1460, 400)
         .P(PieceKind.SpikyPlant, 1600, 370).P(PieceKind.Fern, 1000, 410).P(PieceKind.Flower, 1290, 460)
         .P(PieceKind.Rock, 430, 410, 2).P(PieceKind.Rock, 500, 440, 2)
         .P(PieceKind.Rock, 1255, 765, 2).P(PieceKind.Rock, 1325, 795, 2)
         .P(PieceKind.FireVent, 1510, 555).P(PieceKind.FireVent, 1590, 690).P(PieceKind.Prop, 1610, 495).P(PieceKind.Prop, 1505, 745)
         .P(PieceKind.Bush, 210, 835).P(PieceKind.BerryBush, 270, 875).P(PieceKind.SpikyPlant, 460, 810)
         .P(PieceKind.Fern, 160, 905).P(PieceKind.Fern, 515, 890).P(PieceKind.BerryBush, 1055, 930, 1);
        r.Mob(1055, 495).Mob(1245, 540).Mob(670, 805).Mob(1440, 845);
        r.elite = new Vector2(1365, 590);
        return r;
    }

    // Room 3 · HAZARD · LOOT. A small magma pool on the left, a big magma lake on the right with the
    // treasure nest on an island (slate bridge to it), fire vents and ash geysers. In from the left.
    private static RoomBlueprint MagmaPool()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Magma Pool", tag = "HAZARD · LOOT", lava = true,
            hint = "The treasure nest sits on the magma island - take the slate bridge. Cooling rocks block shots.",
            entry = new Vector2(170, 620), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.Pond(295, 425, 360, 220).Pond(1300, 745, 900, 540).Island(1345, 815, 330, 230)
         .Bridge(1045, 825, 380)
         .Geyser(745, 470).Geyser(110, 835).Geyser(480, 955);
        r.P(PieceKind.FireVent, 165, 255).P(PieceKind.LightTree, 615, 255).P(PieceKind.Bush, 1090, 250)
         .P(PieceKind.CurvedTree, 1300, 262).P(PieceKind.SpikyPlant, 1440, 290).P(PieceKind.Flower, 1600, 300)
         .P(PieceKind.BerryBush, 625, 400).P(PieceKind.SpikyPlant, 500, 440).P(PieceKind.Bush, 110, 470)
         .P(PieceKind.Prop, 450, 530).P(PieceKind.Bush, 565, 520, 1).P(PieceKind.Rock, 845, 530)
         .P(PieceKind.Prop, 1575, 415).P(PieceKind.Rock, 1240, 330, 1).P(PieceKind.Fern, 1455, 360)
         .P(PieceKind.Rock, 1175, 565, 2).P(PieceKind.Rock, 1285, 530, 2).P(PieceKind.Rock, 1395, 510, 2)
         .P(PieceKind.FireVent, 520, 705).P(PieceKind.FireVent, 645, 730).P(PieceKind.Fern, 275, 660)
         .P(PieceKind.SpikyPlant, 110, 690).P(PieceKind.BerryBush, 545, 795).P(PieceKind.Bush, 330, 830)
         .P(PieceKind.SpikyPlant, 390, 900).P(PieceKind.BerryBush, 210, 885).P(PieceKind.Bush, 460, 890, 1)
         .P(PieceKind.Prop, 510, 960).P(PieceKind.Flower, 160, 965)
         .P(PieceKind.Chest, 1320, 805).P(PieceKind.Prop, 1345, 880);
        r.Mob(960, 450).Mob(720, 600).Mob(1010, 645).Mob(795, 885);
        r.elite = new Vector2(1030, 490);
        return r;
    }

    // Room 4 · BOSS. A crater floor ringed by lava; the fire totem at the top spits fireballs; fire vents,
    // basalt boulders and stalagmites around the edge. In over the slate bridge at the bottom.
    private static RoomBlueprint YoungDrakesCrater()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Young Drake's Crater", tag = "BOSS", isBoss = true, lava = true,
            hint = "Break the fire totem (WATER / ICE hits count triple). Hide behind boulders from its fireballs.",
            entry = new Vector2(865, 880), exit = new Vector2(1380, 895)
        };
        r.Pond(865, 630, 1800, 900).Island(865, 665, 1450, 690).BridgeUp(865, 985, 90);
        r.P(PieceKind.CurvedTree, 175, 262).P(PieceKind.BerryBush, 410, 262).P(PieceKind.FireVent, 620, 255)
         .P(PieceKind.SpikyPlant, 1100, 262).P(PieceKind.LightTree, 1330, 262).P(PieceKind.Bush, 1560, 262, 1)
         .P(PieceKind.FireTotem, 865, 345)
         .P(PieceKind.FireVent, 450, 390).P(PieceKind.Rock, 525, 410).P(PieceKind.FireVent, 1270, 390).P(PieceKind.Pillar, 1195, 410)
         .P(PieceKind.Pillar, 320, 510).P(PieceKind.SpikyPlant, 315, 680)
         .P(PieceKind.Rock, 1415, 500).P(PieceKind.Rock, 1415, 665, 1)
         .P(PieceKind.Rock, 525, 820, 1).P(PieceKind.SpikyPlant, 1200, 815);
        r.boss = new Vector2(865, 600);
        r.Mob(620, 555).Mob(1110, 560);
        return r;
    }

    // ================================================================ STAGE 6 · LAVA CORE
    // Same kit words as Stage 5, plus: LightTree 0 = demon gate, 1 = green-eyed demon shrine; SummonCircle = pentagram;
    // DragonBones = drake skeleton lying on the floor (EARTH raises it into a wall). In the lava, ICE freezes a
    // platform, WATER cools a crust and EARTH raises a stone pillar top (IcePatch).

    // Room 1 · LOOT · SHRINE. A ring of lava around the obsidian altar island: four slate causeways lead in;
    // the summoning circle and two treasure nests on the island. In from the bottom causeway.
    private static RoomBlueprint ObsidianAltar()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Obsidian Altar", tag = "LOOT · SHRINE", lava = true,
            hint = "Break the summoning circle before it calls more monsters. Two treasure nests on the altar.",
            entry = new Vector2(865, 965), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.Pond(865, 650, 1150, 680).Island(862, 640, 665, 400)
         .BridgeUp(865, 375, 160).BridgeUp(865, 905, 160).Bridge(410, 655, 250).Bridge(1315, 655, 250)
         .Geyser(1195, 275).Geyser(1565, 470).Geyser(1290, 975);
        r.P(PieceKind.SummonCircle, 865, 580).P(PieceKind.Chest, 720, 715).P(PieceKind.Chest, 1010, 705)
         .P(PieceKind.MagicCircle, 865, 750);
        r.P(PieceKind.LightTree, 155, 262).P(PieceKind.Bush, 290, 270).P(PieceKind.Prop, 620, 262, 1)
         .P(PieceKind.BerryBush, 1095, 262).P(PieceKind.LightTree, 1330, 262).P(PieceKind.Prop, 1560, 262, 2)
         .P(PieceKind.BerryBush, 220, 360).P(PieceKind.SpikyPlant, 270, 450).P(PieceKind.Bush, 345, 420, 1)
         .P(PieceKind.Flower, 90, 410).P(PieceKind.Flower, 45, 490).P(PieceKind.Prop, 395, 490)
         .P(PieceKind.Bush, 1500, 345).P(PieceKind.Bush, 1385, 405, 1).P(PieceKind.Flower, 1445, 455)
         .P(PieceKind.SpikyPlant, 1635, 380).P(PieceKind.Rock, 1680, 480, 2)
         .P(PieceKind.DragonBones, 190, 860).P(PieceKind.DragonBones, 1545, 820)
         .P(PieceKind.SpikyPlant, 575, 945).P(PieceKind.SpikyPlant, 1150, 945)
         .P(PieceKind.BerryBush, 290, 975).P(PieceKind.Bush, 435, 975).P(PieceKind.Flower, 1440, 975);
        r.Mob(235, 640).Mob(1500, 640).Mob(640, 960).Mob(700, 540).Mob(1030, 540).Mob(1150, 975); // more monsters (user, 2026-12-13)
        return r;
    }

    // Room 2 · HAZARD · TRAPS. A dark causeway between two lava lakes: fire vents at both ends, ash geysers,
    // basalt boulders, dragon bones. In from the left, out by the top bridge.
    private static RoomBlueprint MoltenCauseway()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Molten Causeway", tag = "HAZARD · TRAPS", lava = true,
            hint = "EARTH raises the dragon bones into a wall - and stone pillars in the lava. WIND fans the vents.",
            entry = new Vector2(125, 640), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.River(250, 0, 375, 1730, 375).River(210, 0, 905, 1730, 905)
         .BridgeUp(865, 380, 260).BridgeUp(865, 905, 210)
         .Geyser(335, 655).Geyser(1100, 655);
        r.P(PieceKind.FireVent, 190, 535).P(PieceKind.Rock, 480, 535)
         .P(PieceKind.Rock, 430, 335, 2).P(PieceKind.Rock, 1295, 325, 2).P(PieceKind.Rock, 430, 895, 2).P(PieceKind.Rock, 1295, 905, 2)
         .P(PieceKind.SpikyPlant, 480, 760).P(PieceKind.Pillar, 1245, 525).P(PieceKind.Pillar, 865, 755)
         .P(PieceKind.Rock, 1245, 760, 1).P(PieceKind.DragonBones, 1530, 600).P(PieceKind.FireVent, 1540, 745)
         .P(PieceKind.Fern, 625, 655).P(PieceKind.Fern, 1390, 655);
        r.Mob(765, 615).Mob(1005, 615).Mob(1400, 560).Mob(560, 700).Mob(1200, 560).Mob(900, 760); // more monsters (user, 2026-12-13)
        r.elite = new Vector2(1500, 650);
        return r;
    }

    // Room 3 · HAZARD · BRIDGES. The core fractures corner to corner: one slate causeway over it, cooling rock
    // islets, fire vents and demon skulls on the right bank. In from the bottom left.
    private static RoomBlueprint CoreFracture()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Core Fracture", tag = "HAZARD · BRIDGES", lava = true,
            hint = "Cross on the causeway - or freeze / raise your own path. Dragon bones become walls with EARTH.",
            entry = new Vector2(385, 935), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.River(210, 0, 335, 500, 455, 865, 600, 1250, 750, 1730, 935)
         .BridgeUp(865, 600, 300)
         .Geyser(600, 940).Geyser(215, 660);
        r.P(PieceKind.Prop, 165, 262, 1).P(PieceKind.Bush, 415, 262).P(PieceKind.BerryBush, 525, 285)
         .P(PieceKind.LightTree, 615, 262).P(PieceKind.DragonBones, 1090, 275).P(PieceKind.Prop, 1320, 262, 1)
         .P(PieceKind.SpikyPlant, 1440, 290).P(PieceKind.BerryBush, 1550, 262)
         .P(PieceKind.Rock, 1105, 375).P(PieceKind.SpikyPlant, 1295, 395).P(PieceKind.Pillar, 1460, 400)
         .P(PieceKind.SpikyPlant, 1610, 380).P(PieceKind.Prop, 1420, 470)
         .P(PieceKind.FireVent, 1525, 560).P(PieceKind.FireVent, 1590, 695)
         .P(PieceKind.Rock, 430, 410, 2).P(PieceKind.Rock, 500, 440, 2).P(PieceKind.Rock, 1255, 765, 2).P(PieceKind.Rock, 1325, 795, 2)
         .P(PieceKind.Bush, 340, 745).P(PieceKind.Bush, 210, 830, 1).P(PieceKind.BerryBush, 270, 875)
         .P(PieceKind.SpikyPlant, 460, 805).P(PieceKind.Fern, 505, 745).P(PieceKind.Fern, 515, 890).P(PieceKind.Fern, 160, 900)
         .P(PieceKind.Prop, 710, 890);
        r.Mob(1055, 495).Mob(670, 800).Mob(1440, 850).Mob(330, 720).Mob(1250, 520).Mob(950, 820); // more monsters (user, 2026-12-13)
        r.elite = new Vector2(1365, 590);
        return r;
    }

    // Room 4 · BOSS. The dragon's crucible: a dark crater ringed by lava, a summoning circle at the top calls
    // help during the fight, fire vents, dragon bones, boulders. In over the bottom causeway.
    private static RoomBlueprint DragonsCrucible()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "The Bakunawa's Crucible", tag = "BOSS", isBoss = true, lava = true,
            hint = "Break the summoning circle at the top first. EARTH raises the bones into cover.",
            entry = new Vector2(865, 880), exit = new Vector2(1380, 895)
        };
        r.Pond(865, 630, 1800, 900).Island(865, 660, 1450, 690).BridgeUp(865, 985, 90);
        r.P(PieceKind.BerryBush, 285, 262).P(PieceKind.DragonBones, 380, 275).P(PieceKind.LightTree, 620, 262, 1)
         .P(PieceKind.SpikyPlant, 865, 262).P(PieceKind.LightTree, 1100, 262).P(PieceKind.DragonBones, 1300, 275)
         .P(PieceKind.Bush, 1550, 262)
         .P(PieceKind.SummonCircle, 865, 345)
         .P(PieceKind.FireVent, 450, 390).P(PieceKind.Rock, 525, 410).P(PieceKind.FireVent, 1270, 390).P(PieceKind.Pillar, 1195, 410)
         .P(PieceKind.Pillar, 320, 510).P(PieceKind.SpikyPlant, 315, 680)
         .P(PieceKind.Rock, 1415, 500).P(PieceKind.Rock, 1415, 665, 1)
         .P(PieceKind.Rock, 525, 820, 1).P(PieceKind.SpikyPlant, 1200, 815).P(PieceKind.MagicCircle, 865, 665);
        r.boss = new Vector2(865, 580);
        r.Mob(1100, 560);
        return r;
    }

    // ================================================================ STAGE 7 · GRAVEYARD
    // Kit variants: CurvedTree = pale dead tree, MegaTree = dark dead tree, LightTree = big black ruins,
    // Willow = small ruin pile, Bush = thorn bush, BerryBush = golden dead shrub, Flower = small tombstone,
    // Rock 0 = sarcophagus, Rock 1 = pale boulder, Pillar = obelisk, Statue = mourning angel, Hands = dead hands,
    // Prop 0 skull pile, 1 urns, 2 rounded gravestone, 3 cross gravestone, 4 books, 5 orrery, 6 telescope,
    // 7 alembic, 8 rune table, 9 mortar, 10 blue brazier, 11 hourglass; Altar 0 = tomb altar, 1 = mausoleum.

    // The graveyard wall along the top, the same in the three fight rooms.
    private static void GraveyardWall(RoomBlueprint r)
    {
        r.P(PieceKind.CurvedTree, 175, 255).P(PieceKind.Prop, 285, 268, 3).P(PieceKind.LightTree, 420, 262)
         .P(PieceKind.Prop, 525, 268, 2).P(PieceKind.Prop, 625, 262).P(PieceKind.Statue, 1100, 262)
         .P(PieceKind.Flower, 1195, 270).P(PieceKind.Bush, 1310, 258).P(PieceKind.Flower, 1440, 270);
    }

    // Room 1 · COMBAT. Rows of graves in the fog, two grave mires, sarcophagi and an obelisk for cover,
    // grave lanterns near the entrance. In from the bottom, out through the top doorway.
    private static RoomBlueprint RowsOfTheDead()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Rows of the Dead", tag = "COMBAT", mire = true, fog = true,
            hint = "Ghosts hide in the fog: light the grave lanterns (walk up, or LIGHT / FIRE). The mire grabs.",
            entry = new Vector2(865, 935), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.Pond(265, 645, 240, 150).Pond(1465, 645, 240, 150);
        GraveyardWall(r);
        r.P(PieceKind.LightTree, 110, 345).P(PieceKind.MegaTree, 1610, 335).P(PieceKind.Prop, 1130, 320)
         .P(PieceKind.Rock, 455, 445).P(PieceKind.Prop, 385, 475, 3).P(PieceKind.Flower, 110, 470).P(PieceKind.Flower, 175, 470)
         .P(PieceKind.Flower, 530, 500).P(PieceKind.Prop, 1200, 475, 2).P(PieceKind.Willow, 1275, 420)
         .P(PieceKind.Flower, 1345, 505).P(PieceKind.Flower, 1615, 450)
         .P(PieceKind.Hands, 115, 790).P(PieceKind.Hands, 530, 790).P(PieceKind.Pillar, 455, 780)
         .P(PieceKind.CurvedTree, 120, 905).P(PieceKind.BerryBush, 525, 930)
         .P(PieceKind.Lantern, 660, 940).P(PieceKind.Lantern, 1060, 940).P(PieceKind.Lantern, 1205, 905)
         .P(PieceKind.Rock, 1270, 785).P(PieceKind.Prop, 1615, 695, 3).P(PieceKind.Prop, 1615, 805, 2)
         .P(PieceKind.Prop, 1430, 835).P(PieceKind.Bush, 1610, 905).P(PieceKind.Prop, 1585, 965, 2)
         .P(PieceKind.Flower, 385, 850).P(PieceKind.Flower, 620, 870).P(PieceKind.Flower, 335, 990).P(PieceKind.Flower, 1340, 830);
        r.Mob(580, 660).Mob(670, 465).Mob(860, 400).Mob(1050, 460).Mob(1150, 655);
        r.elite = new Vector2(865, 565);
        return r;
    }

    // Room 2 · HAZARD · BRIDGES. Two grave-mire channels across the room with plank walkways; an open grave
    // that keeps spitting out the dead; one lantern in the middle. In from the bottom.
    private static RoomBlueprint MirePaths()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Mire Paths", tag = "HAZARD · BRIDGES", mire = true, fog = true,
            hint = "Keep to the plank walkways - hands grab from the mire. SPIRIT seals the open grave.",
            entry = new Vector2(865, 960), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.River(150, 0, 465, 1730, 465).River(150, 0, 825, 1730, 825)
         .BridgeUp(385, 465, 195).BridgeUp(1345, 465, 195).BridgeUp(865, 825, 195);
        GraveyardWall(r);
        r.P(PieceKind.Flower, 150, 330).P(PieceKind.Prop, 1175, 350)
         .P(PieceKind.Willow, 140, 615).P(PieceKind.Willow, 1580, 615)
         .P(PieceKind.Rock, 575, 610).P(PieceKind.Prop, 690, 645, 2).P(PieceKind.Lantern, 860, 625)
         .P(PieceKind.Prop, 1030, 645, 2).P(PieceKind.Rock, 1150, 605).P(PieceKind.OpenGrave, 1105, 680)
         .P(PieceKind.Rock, 625, 785, 1).P(PieceKind.Rock, 1105, 775, 1)
         .P(PieceKind.Hands, 500, 885).P(PieceKind.Hands, 1045, 885)
         .P(PieceKind.Flower, 150, 955).P(PieceKind.Flower, 315, 960).P(PieceKind.Flower, 665, 940).P(PieceKind.Flower, 1235, 940)
         .P(PieceKind.Prop, 1410, 930, 3).P(PieceKind.Prop, 1585, 940, 2).P(PieceKind.Prop, 1550, 880);
        r.Mob(285, 305).Mob(670, 315).Mob(1055, 320).Mob(475, 605).Mob(1245, 605);
        r.elite = new Vector2(865, 325);
        return r;
    }

    // Room 3 · FIGHT · BUFFS. The dead guard the gravekeeper's empty stall, the tomb altar (buff shrine) on a
    // glowing circle and two fresh graves to dig (gold... or a ghoul). Exit portal bottom right.
    private static RoomBlueprint GravekeepersStall()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Gravekeeper's Stall", tag = "FIGHT · BUFFS",
            hint = "Touch the tomb altar for a blessing. Dig the fresh graves - carefully.",
            entry = new Vector2(865, 930), exit = new Vector2(1490, 935)
        };
        GraveyardWall(r);
        r.P(PieceKind.Altar, 865, 565).P(PieceKind.MagicCircle, 865, 650)
         .P(PieceKind.Stall, 630, 465).P(PieceKind.Prop, 500, 460, 4).P(PieceKind.Prop, 460, 560, 11)
         .P(PieceKind.Prop, 455, 670, 8).P(PieceKind.Prop, 455, 805, 9)
         .P(PieceKind.Prop, 1095, 460, 6).P(PieceKind.Prop, 1230, 465, 5).P(PieceKind.Prop, 1270, 575, 7)
         .P(PieceKind.Prop, 1265, 680, 11).P(PieceKind.Prop, 1265, 800, 1)
         .P(PieceKind.Prop, 670, 765, 10).P(PieceKind.Prop, 1055, 765, 10)
         .P(PieceKind.FreshGrave, 730, 860).P(PieceKind.FreshGrave, 995, 860)
         .P(PieceKind.Statue, 240, 610).P(PieceKind.Statue, 1485, 610)
         .P(PieceKind.LightTree, 110, 345).P(PieceKind.MegaTree, 1610, 335)
         .P(PieceKind.Hands, 110, 780).P(PieceKind.CurvedTree, 120, 905).P(PieceKind.MegaTree, 525, 925)
         .P(PieceKind.Prop, 1615, 695, 3).P(PieceKind.Prop, 1615, 805, 2).P(PieceKind.Prop, 1585, 965, 2)
         .P(PieceKind.Bush, 1385, 950).P(PieceKind.Flower, 110, 470).P(PieceKind.Flower, 1615, 450)
         .P(PieceKind.Flower, 335, 995).P(PieceKind.Flower, 1200, 975);
        // Guards (2026-12-13, user: "room 3 no monsters" - the shop moved to the SHRINE room, so the loot is guarded now).
        r.Mob(640, 625).Mob(1090, 625).Mob(865, 790).Mob(1400, 820);
        return r;
    }

    // Room 4 · BOSS. The Weeping Bride's grave: a bare earth clearing in the fog, the mausoleum (buff shrine)
    // at the top, sarcophagi and obelisks for cover, two grave lanterns. In from the bottom.
    private static RoomBlueprint WeepingBridesGrave()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "The Taga-sundo's Yard", tag = "BOSS", isBoss = true, fog = true,
            hint = "Light both lanterns to see his helpers. The mausoleum blesses you once.",
            entry = new Vector2(865, 880), exit = new Vector2(1415, 935)
        };
        r.Dirt(865, 640, 1300, 640);
        r.P(PieceKind.LightTree, 160, 258).P(PieceKind.Prop, 285, 268, 2).P(PieceKind.Bush, 410, 258)
         .P(PieceKind.Flower, 530, 275).P(PieceKind.MegaTree, 620, 262).P(PieceKind.MegaTree, 1100, 262)
         .P(PieceKind.Flower, 1200, 275).P(PieceKind.CurvedTree, 1330, 262).P(PieceKind.Hands, 1440, 268)
         .P(PieceKind.Bush, 1545, 258)
         .P(PieceKind.Altar, 865, 350, 1).P(PieceKind.Lantern, 440, 350).P(PieceKind.Lantern, 1275, 370)
         .P(PieceKind.Rock, 520, 395).P(PieceKind.Pillar, 1200, 390).P(PieceKind.Pillar, 315, 515)
         .P(PieceKind.Willow, 315, 675).P(PieceKind.Rock, 1410, 525).P(PieceKind.Rock, 1410, 695)
         .P(PieceKind.Rock, 520, 825).P(PieceKind.Willow, 1200, 805)
         .P(PieceKind.CurvedTree, 150, 905).P(PieceKind.CurvedTree, 1575, 905);
        r.boss = new Vector2(865, 600);
        r.Mob(620, 565).Mob(1100, 565);
        return r;
    }

    // ================================================================ STAGE 8 · CATACOMBS
    // Kit variants: LightTree = the crowned lich (throne set-piece), Pillar = carved stone column, Coffin = standing
    // coffin, Sarcophagus = stone sarcophagus, BonePile = heap of bones, Rock 0/1 = broken pillar stumps,
    // Prop 0 = bone niche, 1 = urns, 2 = candles, 3 = iron maiden, 4 = gibbet cage, 5 = sprawled skeleton,
    // 6 = skull pile, 7 = candle sconce. Spike floor plates and the pits are drawn by code.

    // The catacomb wall: bone niches, candles, urns, an iron maiden and a gibbet along the top.
    private static void CatacombWall(RoomBlueprint r)
    {
        r.P(PieceKind.Prop, 165, 255).P(PieceKind.Coffin, 230, 262).P(PieceKind.Prop, 335, 268, 2)
         .P(PieceKind.Prop, 480, 272, 1).P(PieceKind.Prop, 670, 255).P(PieceKind.Prop, 1050, 268, 2)
         .P(PieceKind.Prop, 1245, 262, 3).P(PieceKind.Prop, 1390, 255).P(PieceKind.Prop, 1530, 262, 4);
    }

    // Room 1 · COMBAT · TRAPS. A pillared hall of sarcophagi and coffins; spike floor plates; bone heaps at
    // both ends. In from the left, out through the top doorway.
    private static RoomBlueprint SarcophagusHall()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Sarcophagus Hall", tag = "COMBAT · TRAPS",
            hint = "Some sarcophagi burst open mid-fight. EARTH shatters bone heaps into shrapnel. FIRE jams the spikes.",
            entry = new Vector2(155, 615), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.Spikes(480, 675).Spikes(1250, 670).Spikes(865, 495).Spikes(865, 840);
        CatacombWall(r);
        r.P(PieceKind.Coffin, 150, 345).P(PieceKind.Coffin, 1575, 345)
         .P(PieceKind.Sarcophagus, 335, 450).P(PieceKind.Pillar, 620, 430).P(PieceKind.Coffin, 1100, 440)
         .P(PieceKind.Sarcophagus, 1390, 450)
         .P(PieceKind.BonePile, 155, 660).P(PieceKind.BonePile, 1570, 660)
         .P(PieceKind.Pillar, 335, 790).P(PieceKind.Coffin, 620, 800).P(PieceKind.Sarcophagus, 1100, 790)
         .P(PieceKind.Pillar, 1390, 790)
         .P(PieceKind.Prop, 150, 920, 1).P(PieceKind.Prop, 1570, 920, 1)
         .P(PieceKind.Prop, 480, 950, 5).P(PieceKind.Prop, 1250, 950, 5);
        r.Mob(765, 355).Mob(480, 610).Mob(865, 600).Mob(1250, 610).Mob(960, 895);
        r.elite = new Vector2(1440, 610);
        return r;
    }

    // Room 2 · HAZARD · TRAPS. A walkway between two bottomless pits; stone causeways over them; spike plates
    // along the walkway. In from the left.
    private static RoomBlueprint PitBridges()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Pit Bridges", tag = "HAZARD · TRAPS", pit = true,
            hint = "Fall in a pit and you're back at the door (and hurt). Monsters that stumble in are gone for good.",
            entry = new Vector2(120, 620), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.River(210, 0, 395, 1730, 395).River(195, 0, 910, 1730, 910)
         .BridgeUp(865, 400, 220).BridgeUp(865, 910, 205)
         .Spikes(335, 655).Spikes(625, 650).Spikes(1105, 655).Spikes(1390, 650);
        r.P(PieceKind.Rock, 430, 335).P(PieceKind.Rock, 1295, 325, 1).P(PieceKind.Rock, 430, 890, 1).P(PieceKind.Rock, 1295, 905)
         .P(PieceKind.BonePile, 190, 535).P(PieceKind.Sarcophagus, 480, 505).P(PieceKind.Coffin, 1245, 505)
         .P(PieceKind.Pillar, 480, 735).P(PieceKind.Coffin, 860, 745).P(PieceKind.Sarcophagus, 1245, 740)
         .P(PieceKind.BonePile, 1535, 745);
        r.Mob(770, 615).Mob(1010, 620).Mob(1255, 655).Mob(1485, 560);
        r.elite = new Vector2(1590, 615);
        return r;
    }

    // Room 3 · HAZARD · BRIDGES. The ossuary floor split by a chasm corner to corner; one stone causeway;
    // bone heaps, sarcophagus and coffins on the far side. In from the bottom left.
    private static RoomBlueprint OssuaryChasm()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Ossuary Chasm", tag = "HAZARD · BRIDGES", pit = true,
            hint = "Cross the chasm on the causeway. Lure monsters to the edge - they fall.",
            entry = new Vector2(385, 935), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.River(210, 0, 335, 500, 455, 865, 600, 1250, 750, 1730, 935)
         .BridgeUp(865, 600, 300)
         .Spikes(600, 940);
        CatacombWall(r);
        r.P(PieceKind.Rock, 430, 410).P(PieceKind.Rock, 500, 440, 1).P(PieceKind.Rock, 1255, 765).P(PieceKind.Rock, 1325, 795, 1)
         .P(PieceKind.Sarcophagus, 1100, 400).P(PieceKind.Pillar, 1295, 400).P(PieceKind.Coffin, 1490, 400)
         .P(PieceKind.Prop, 1490, 470, 6).P(PieceKind.BonePile, 1510, 585).P(PieceKind.BonePile, 1585, 700)
         .P(PieceKind.Prop, 180, 695, 6).P(PieceKind.Prop, 210, 815, 5).P(PieceKind.BonePile, 270, 880)
         .P(PieceKind.Prop, 330, 800, 1).P(PieceKind.Prop, 160, 905, 6);
        r.Mob(1055, 500).Mob(1245, 545).Mob(670, 810).Mob(1440, 860);
        r.elite = new Vector2(1365, 595);
        return r;
    }

    // Room 4 · BOSS. The Bone King's throne room: a floor island over the bottomless dark, the crowned lich
    // looming over the top wall, sarcophagi and columns around the edge. In over the bottom causeway.
    private static RoomBlueprint ThroneOfTheBoneKing()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Throne of Kamatayan", tag = "BOSS", isBoss = true, pit = true,
            hint = "Mind the edge - the dark is bottomless. Pillars and tombs stand on the island for a reason.",
            entry = new Vector2(865, 880), exit = new Vector2(1415, 935)
        };
        r.Pond(865, 630, 1800, 900).Island(865, 660, 1450, 690).BridgeUp(865, 985, 90);
        // Cover against his Hook ultimate: two pillars and a sarcophagus in the middle of the island.
        r.P(PieceKind.Pillar, 680, 700).P(PieceKind.Pillar, 1050, 700).P(PieceKind.Sarcophagus, 865, 450);
        r.P(PieceKind.LightTree, 865, 268).P(PieceKind.Prop, 190, 268, 1).P(PieceKind.Prop, 480, 262, 3)
         .P(PieceKind.Prop, 1230, 262, 4).P(PieceKind.Pillar, 1535, 262)
         .P(PieceKind.BonePile, 440, 395).P(PieceKind.Sarcophagus, 525, 385).P(PieceKind.Coffin, 1200, 390)
         .P(PieceKind.BonePile, 1285, 395)
         .P(PieceKind.Coffin, 310, 500).P(PieceKind.Pillar, 315, 680)
         .P(PieceKind.Sarcophagus, 1410, 525).P(PieceKind.Sarcophagus, 1410, 695)
         .P(PieceKind.Sarcophagus, 525, 830).P(PieceKind.Pillar, 1200, 810);
        r.boss = new Vector2(865, 600);
        r.Mob(620, 560).Mob(1100, 565);
        return r;
    }

    // ================================================================ STAGE 9 · SNOW FIELD
    // Kit variants: CurvedTree = bare white tree (0/1), MegaTree = dead dark tree, Bush = snowy bush (0-2),
    // Rock = grey snow boulder (0) / small snow stone (1), SnowRuin 0-4 = snowy broken walls and arches,
    // FrostCrystal 0/1 = blue ice crystal (big/small), Prop 0/1 = white ice star (big/small), 2 = stump,
    // Brazier = blue-flame brazier, Chest = frozen chest. The lakes are freezing water, the pale ovals ice sheets.

    // The snowy wall along the top: ruins, bare trees, bushes.
    private static void SnowWall(RoomBlueprint r, bool rightRock)
    {
        r.P(PieceKind.CurvedTree, 165, 245).P(PieceKind.SnowRuin, 100, 330, 0).P(PieceKind.SnowRuin, 420, 255, 1)
         .P(PieceKind.Bush, 285, 255, 2).P(PieceKind.MegaTree, 640, 255).P(PieceKind.SnowRuin, 1300, 245, 3)
         .P(PieceKind.Bush, 1435, 268, 1).P(PieceKind.CurvedTree, 1565, 245, 1);
        if (rightRock) r.P(PieceKind.Rock, 1100, 255);
    }

    // Room 1 · HAZARD · LOOT. A field with a small lake on the left and a big curved lake on the right; the frozen
    // chest sits on a snow island reached over an ice-stone bridge. Frost crystals in the middle.
    private static RoomBlueprint FrozenLake()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Frozen Lake", tag = "HAZARD · LOOT", icy = true,
            hint = "The lake water is freezing - get out fast. Ice sheets are slippery; FIRE melts holes in them. LIGHTNING arcs between frost crystals.",
            entry = new Vector2(170, 615), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.Pond(310, 420, 390, 210).Pond(1290, 780, 820, 440).Pond(1560, 600, 300, 300)
         .Island(1330, 820, 300, 230).Bridge(1045, 830, 360)
         .IceSheet(480, 900, 300, 130).IceSheet(1500, 380, 260, 120);
        SnowWall(r, true);
        r.P(PieceKind.FrostCrystal, 630, 400).P(PieceKind.FrostCrystal, 750, 470, 1).P(PieceKind.Prop, 760, 520, 2)
         .P(PieceKind.Rock, 840, 590).P(PieceKind.FrostCrystal, 530, 720).P(PieceKind.FrostCrystal, 650, 760)
         .P(PieceKind.Rock, 1285, 535, 1).P(PieceKind.Bush, 500, 475).P(PieceKind.Prop, 105, 460, 1)
         .P(PieceKind.Prop, 560, 515, 1).P(PieceKind.CurvedTree, 330, 790).P(PieceKind.CurvedTree, 100, 920, 1)
         .P(PieceKind.SnowRuin, 200, 840, 2).P(PieceKind.Bush, 270, 930).P(PieceKind.Bush, 110, 725, 1)
         .P(PieceKind.Rock, 630, 890, 1).P(PieceKind.Chest, 1320, 815);
        r.Mob(720, 620).Mob(1005, 655).Mob(795, 900).Mob(450, 620).Mob(900, 420).Mob(1150, 420); // more monsters (user, 2026-12-13)
        r.elite = new Vector2(1030, 490);
        return r;
    }

    // Room 2 · HAZARD · BRIDGES. A thaw river runs top to bottom through the middle with two ice-stone bridges
    // and an ice floe in the middle. Ruins and crystals on both banks.
    private static RoomBlueprint ThawRiver()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Thaw River", tag = "HAZARD · BRIDGES", icy = true,
            hint = "Cross on the bridges - the river is freezing. LIGHTNING arcs between frost crystals.",
            entry = new Vector2(385, 615), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.River(250, 830, 240, 880, 500, 900, 750, 880, 1005)
         .Bridge(880, 460, 360).Bridge(890, 830, 360)
         .IceSheet(1180, 940, 220, 100);
        SnowWall(r, false);
        r.P(PieceKind.FrostCrystal, 420, 245).P(PieceKind.FrostCrystal, 110, 360).P(PieceKind.Prop, 1095, 230)
         .P(PieceKind.SnowRuin, 360, 450, 0).P(PieceKind.SnowRuin, 270, 560, 2).P(PieceKind.FrostCrystal, 245, 640)
         .P(PieceKind.SnowRuin, 640, 610, 2).P(PieceKind.Rock, 880, 590, 1).P(PieceKind.Rock, 385, 830)
         .P(PieceKind.Rock, 140, 960).P(PieceKind.SnowRuin, 100, 880, 4).P(PieceKind.CurvedTree, 525, 990, 1)
         .P(PieceKind.Bush, 655, 300).P(PieceKind.Bush, 110, 470, 1).P(PieceKind.Prop, 650, 710, 1)
         .P(PieceKind.Bush, 1080, 290, 1).P(PieceKind.Bush, 1615, 455).P(PieceKind.SnowRuin, 1350, 455, 3)
         .P(PieceKind.FrostCrystal, 1480, 630).P(PieceKind.FrostCrystal, 1110, 690, 1).P(PieceKind.FrostCrystal, 1360, 780)
         .P(PieceKind.SnowRuin, 1620, 700, 2).P(PieceKind.Prop, 1610, 920).P(PieceKind.FrostCrystal, 1390, 950)
         .P(PieceKind.Prop, 1420, 880, 2).P(PieceKind.Bush, 1200, 970).P(PieceKind.Prop, 1110, 510, 1);
        r.Mob(1075, 410).Mob(1245, 520).Mob(1245, 715).Mob(560, 400).Mob(600, 820).Mob(1450, 420); // more monsters (user, 2026-12-13)
        r.elite = new Vector2(1365, 600);
        return r;
    }

    // Room 3 · COMBAT. Snowbound ruins round an open middle lane; two freezing ponds left and right, crystals
    // and boulders as cover. In from the bottom middle.
    private static RoomBlueprint SnowboundRuins()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Snowbound Ruins", tag = "COMBAT", icy = true,
            hint = "Boulders and crystals block shots. LIGHTNING arcs between frost crystals; FIRE melts ice sheets.",
            entry = new Vector2(865, 915), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.Pond(265, 640, 250, 160).Pond(1465, 645, 240, 150).IceSheet(865, 640, 260, 420);
        SnowWall(r, true);
        r.P(PieceKind.Rock, 455, 440).P(PieceKind.Bush, 380, 470).P(PieceKind.Prop, 105, 460, 1)
         .P(PieceKind.Bush, 210, 470, 1).P(PieceKind.Rock, 380, 730, 1).P(PieceKind.Bush, 110, 720)
         .P(PieceKind.FrostCrystal, 460, 790, 1).P(PieceKind.Prop, 530, 940).P(PieceKind.FrostCrystal, 680, 910)
         .P(PieceKind.FrostCrystal, 150, 950).P(PieceKind.CurvedTree, 80, 900, 1).P(PieceKind.Rock, 315, 895, 1)
         .P(PieceKind.Bush, 335, 990, 2).P(PieceKind.Prop, 380, 840, 1)
         .P(PieceKind.Rock, 1010, 390, 1).P(PieceKind.SnowRuin, 1230, 440, 2).P(PieceKind.Bush, 1340, 490)
         .P(PieceKind.Prop, 1610, 330).P(PieceKind.Prop, 1610, 445, 2).P(PieceKind.Prop, 1510, 365, 1)
         .P(PieceKind.Rock, 1270, 760).P(PieceKind.Prop, 1335, 830, 2).P(PieceKind.SnowRuin, 1620, 740, 2)
         .P(PieceKind.FrostCrystal, 1050, 920).P(PieceKind.FrostCrystal, 1190, 880).P(PieceKind.Prop, 1195, 975, 2)
         .P(PieceKind.SnowRuin, 1390, 930, 4).P(PieceKind.SnowRuin, 1610, 900, 3);
        r.Mob(865, 395).Mob(670, 460).Mob(575, 655).Mob(1150, 655).Mob(1050, 470);
        r.elite = new Vector2(865, 560);
        return r;
    }

    // Room 4 · BOSS. The Jarl's field: one great ice sheet in the middle, boulders and crystals around the edge,
    // the blue-flame brazier under the ruined arch at the top. In from the bottom.
    private static RoomBlueprint JarlOfTheWhiteField()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Bungisngis' White Field", tag = "BOSS", isBoss = true, icy = true,
            hint = "The whole floor is an ice sheet - you slide! FIRE melts holes. Warm up at the blue brazier.",
            entry = new Vector2(865, 880), exit = new Vector2(1415, 935)
        };
        r.IceSheet(865, 660, 1260, 620);
        r.P(PieceKind.FrostCrystal, 420, 255).P(PieceKind.CurvedTree, 620, 245).P(PieceKind.SnowRuin, 865, 300, 0)
         .P(PieceKind.Prop, 1100, 230).P(PieceKind.MegaTree, 1300, 255).P(PieceKind.SnowRuin, 1550, 250, 3)
         .P(PieceKind.SnowRuin, 120, 250, 1).P(PieceKind.Bush, 1190, 275, 1).P(PieceKind.Brazier, 865, 380)
         .P(PieceKind.FrostCrystal, 440, 380).P(PieceKind.Rock, 530, 420).P(PieceKind.FrostCrystal, 1250, 390)
         .P(PieceKind.Rock, 320, 560, 1).P(PieceKind.SnowRuin, 310, 700, 2).P(PieceKind.Rock, 1410, 540)
         .P(PieceKind.Rock, 1410, 700).P(PieceKind.Rock, 525, 840).P(PieceKind.SnowRuin, 1200, 840, 2)
         .P(PieceKind.FrostCrystal, 150, 790).P(PieceKind.FrostCrystal, 1575, 790)
         .P(PieceKind.CurvedTree, 150, 950).P(PieceKind.CurvedTree, 1580, 955, 1);
        r.boss = new Vector2(865, 640);
        r.Mob(620, 570).Mob(1100, 570);
        return r;
    }

    // ================================================================ STAGE 10 · FROZEN CAVE
    // Kit variants: Pylon = glowing cyan crystal with stones, Crystal 0/1 = blue crystal (big/small),
    // Prop 0/1 = white ice star (big/small), 2 = stalagmites, 3 = little frozen bones, SnowRuin = snowy rock arch,
    // FrozenVictim = body in ice, GateShrine = frozen gate shrine, Chest = gem cache, MagicCircle drawn by code.
    // The chasms are deep blue bottomless pits.

    // Glowing crystals along the cave wall.
    private static void CaveWall(RoomBlueprint r)
    {
        r.P(PieceKind.Pylon, 190, 270).P(PieceKind.Crystal, 335, 220, 1).P(PieceKind.Prop, 480, 270)
         .P(PieceKind.Crystal, 670, 215, 1).P(PieceKind.Crystal, 1240, 270).P(PieceKind.Prop, 1530, 290, 2);
    }

    // Room 1 · HAZARD · BRIDGES. An ice chasm runs corner to corner; one ice bridge over it. Pylons on the far
    // side, frozen victims to shatter.
    private static RoomBlueprint GlacierCrack()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Glacier Crack", tag = "HAZARD · BRIDGES", pit = true, icePit = true,
            hint = "Don't fall in the chasm. LIGHTNING chains through every crystal pylon. Shatter frozen victims for a BLOOD mist.",
            entry = new Vector2(385, 930), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.River(200, 0, 360, 500, 400, 865, 640, 1250, 760, 1730, 925)
         .BridgeUp(865, 660, 290);
        CaveWall(r);
        r.P(PieceKind.Prop, 450, 420, 1).P(PieceKind.Prop, 1290, 790, 1).P(PieceKind.Prop, 1100, 380)
         .P(PieceKind.Crystal, 1290, 410, 1).P(PieceKind.Prop, 1490, 400, 2).P(PieceKind.Prop, 1600, 400, 3)
         .P(PieceKind.Pylon, 1510, 580).P(PieceKind.Pylon, 1580, 700).P(PieceKind.Pylon, 1495, 730)
         .P(PieceKind.Pylon, 170, 760).P(PieceKind.SnowRuin, 380, 830).P(PieceKind.Pylon, 340, 770)
         .P(PieceKind.Crystal, 210, 840, 1).P(PieceKind.Prop, 270, 880, 1).P(PieceKind.Prop, 120, 400, 3)
         .P(PieceKind.Crystal, 160, 910, 1).P(PieceKind.FrozenVictim, 600, 945).P(PieceKind.FrozenVictim, 210, 665);
        r.Mob(1055, 500).Mob(1245, 545).Mob(670, 810).Mob(1440, 860);
        r.elite = new Vector2(1365, 595);
        return r;
    }

    // Room 2 · LOOT · SHRINE. A ring-shaped chasm round an island: the frozen gate shrine at the top, two gem
    // caches and a magic circle. Ice bridges from the left, right and bottom.
    private static RoomBlueprint CrystalShrine()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Crystal Shrine", tag = "LOOT · SHRINE", pit = true, icePit = true,
            hint = "Touch the frozen gate shrine for a blessing. Two gem caches on the island.",
            entry = new Vector2(865, 975), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.Pond(865, 645, 1160, 660).Island(865, 655, 680, 400)
         .Bridge(410, 665, 240).Bridge(1315, 665, 240).BridgeUp(865, 925, 160).BridgeUp(865, 355, 120);
        CaveWall(r);
        r.P(PieceKind.GateShrine, 865, 610).P(PieceKind.Chest, 720, 710).P(PieceKind.Chest, 1010, 710)
         .P(PieceKind.MagicCircle, 865, 740).P(PieceKind.Pylon, 640, 615).P(PieceKind.Pylon, 1085, 615)
         .P(PieceKind.Pylon, 215, 360).P(PieceKind.Crystal, 340, 420, 1).P(PieceKind.Prop, 90, 400, 1)
         .P(PieceKind.Pylon, 150, 470).P(PieceKind.Pylon, 40, 480).P(PieceKind.Prop, 270, 465, 3)
         .P(PieceKind.Crystal, 195, 900).P(PieceKind.Crystal, 430, 975, 1).P(PieceKind.Prop, 285, 975, 1)
         .P(PieceKind.Prop, 570, 995, 3).P(PieceKind.Prop, 1160, 995, 3)
         .P(PieceKind.Crystal, 1380, 410, 1).P(PieceKind.SnowRuin, 1580, 430).P(PieceKind.Prop, 1450, 455, 1)
         .P(PieceKind.Pylon, 1520, 300).P(PieceKind.SnowRuin, 1300, 950).P(PieceKind.Prop, 1550, 900, 2);
        r.Mob(330, 760).Mob(1390, 755).Mob(700, 535).Mob(1030, 535).Mob(130, 680).Mob(1600, 660); // more monsters (user, 2026-12-13)
        return r;
    }

    // Room 3 · COMBAT · TRAPS. An open crystal hall: pylons down both side walls, ice stars, stalagmites and blue
    // crystals as cover, spike plates in the middle. In from the left.
    private static RoomBlueprint CrystalPillars()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Crystal Pillars", tag = "COMBAT · TRAPS",
            hint = "LIGHTNING on one pylon chains through all of them. Shatter frozen victims for a BLOOD mist. Mind the spikes.",
            entry = new Vector2(190, 615), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.Spikes(865, 490).Spikes(865, 860);
        CaveWall(r);
        r.P(PieceKind.Pylon, 150, 360).P(PieceKind.Pylon, 1575, 360).P(PieceKind.Pylon, 1575, 625)
         .P(PieceKind.Pylon, 150, 900).P(PieceKind.Pylon, 1565, 900)
         .P(PieceKind.Prop, 340, 460).P(PieceKind.Crystal, 625, 470).P(PieceKind.Prop, 1105, 480, 2)
         .P(PieceKind.Prop, 1390, 460).P(PieceKind.Crystal, 335, 810).P(PieceKind.Prop, 620, 830, 2)
         .P(PieceKind.Prop, 1100, 810).P(PieceKind.Crystal, 1385, 810).P(PieceKind.Crystal, 480, 975, 1)
         .P(PieceKind.Crystal, 1245, 975, 1).P(PieceKind.Prop, 620, 290, 3).P(PieceKind.Prop, 1110, 290, 3)
         .P(PieceKind.FrozenVictim, 480, 680).P(PieceKind.FrozenVictim, 1245, 680);
        r.Mob(765, 360).Mob(480, 615).Mob(865, 600).Mob(1245, 610).Mob(960, 895);
        r.elite = new Vector2(1440, 610);
        return r;
    }

    // Room 4 · BOSS. The Frost Wyrm's hollow: a cave floor island over the chasm, the frozen gate shrine at the
    // top, ice stars and pylons round the edge. In over the bottom bridge.
    private static RoomBlueprint FrostWyrmsHollow()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "The Albularyo's Hollow", tag = "BOSS", isBoss = true, pit = true, icePit = true,
            hint = "Mind the chasm. LIGHTNING chains through the pylons; the frozen gate shrine blesses you once.",
            entry = new Vector2(865, 880), exit = new Vector2(1415, 935)
        };
        r.Pond(865, 630, 1800, 900).Island(865, 660, 1450, 690).BridgeUp(865, 985, 90);
        r.P(PieceKind.Crystal, 190, 255).P(PieceKind.Crystal, 485, 245).P(PieceKind.GateShrine, 865, 360)
         .P(PieceKind.Prop, 1230, 300, 2).P(PieceKind.Pylon, 1530, 280)
         .P(PieceKind.Pylon, 445, 400).P(PieceKind.Prop, 525, 405).P(PieceKind.Pylon, 1280, 400)
         .P(PieceKind.Prop, 1200, 420, 2).P(PieceKind.Prop, 315, 560, 2).P(PieceKind.Crystal, 315, 715, 1)
         .P(PieceKind.Prop, 1405, 530).P(PieceKind.Prop, 1405, 700).P(PieceKind.Prop, 525, 840)
         .P(PieceKind.Crystal, 1200, 860, 1);
        r.boss = new Vector2(865, 640);
        r.Mob(620, 560).Mob(1100, 565);
        return r;
    }

    // ================================================================ STAGE 12 · CURSE LAND (final stage; was 11)
    // Kit variants: Rock 0/1 = flesh rocks (cover), PustulePod 0/1 = pustules (big/small), Womb = the cursed womb,
    // Mimic = hungry chest, Prop 0 = meat flower, 1 = jaws plant, 2 = tentacle plant, 3 = many-eyes tree,
    // 4 = eye stalk, 5 = tube coral, 6 = eyed flesh lumps, 7 = calcified lump, 8 = bone spikes, 9 = bones.
    // The pools are crimson ichor; spore fog clouds are drawn by code.

    // The rotting wall along the top: jaws, eyes, tentacles, flesh lumps.
    private static void CurseWall(RoomBlueprint r)
    {
        r.P(PieceKind.Prop, 395, 230, 3).P(PieceKind.Prop, 610, 235, 1).P(PieceKind.Prop, 525, 270, 5)
         .P(PieceKind.Prop, 1085, 255, 4).P(PieceKind.Prop, 1320, 230, 6).P(PieceKind.Prop, 1560, 235, 6)
         .P(PieceKind.Prop, 1200, 270, 7).P(PieceKind.Prop, 1440, 285, 9);
    }

    // Room 1 · HAZARD · BRIDGES. Two ichor channels run across the room; bone-plank bridges over them.
    // In from the bottom middle, out through the top doorway.
    private static RoomBlueprint IchorChannels()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Ichor Channels", tag = "HAZARD · BRIDGES", ichor = true,
            hint = "Ichor slows and burns - use the bridges. Pop pustules next to monsters. WIND blows spore fog away.",
            entry = new Vector2(865, 960), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.River(165, 0, 470, 1730, 470).River(160, 0, 820, 1730, 820)
         .BridgeUp(385, 475, 230).BridgeUp(1345, 475, 230).BridgeUp(865, 820, 220)
         .Fog(1100, 640).Fog(330, 900);
        CurseWall(r);
        r.P(PieceKind.PustulePod, 285, 260).P(PieceKind.PustulePod, 285, 330, 1).P(PieceKind.Prop, 380, 330, 5)
         .P(PieceKind.Rock, 1060, 330, 1).P(PieceKind.PustulePod, 1205, 320, 1).P(PieceKind.Prop, 1545, 360, 7)
         .P(PieceKind.Prop, 145, 640, 3).P(PieceKind.Rock, 475, 620, 1).P(PieceKind.Rock, 575, 610)
         .P(PieceKind.Prop, 695, 670, 5).P(PieceKind.PustulePod, 860, 640).P(PieceKind.Prop, 1030, 670, 5)
         .P(PieceKind.Rock, 1150, 610).P(PieceKind.Rock, 1250, 630, 1).P(PieceKind.Prop, 1590, 640, 3)
         .P(PieceKind.Prop, 1600, 720, 7)
         .P(PieceKind.Prop, 145, 950, 6).P(PieceKind.Prop, 320, 950, 9).P(PieceKind.Rock, 495, 960, 1)
         .P(PieceKind.Rock, 670, 930).P(PieceKind.Rock, 1050, 960, 1).P(PieceKind.Rock, 1230, 930)
         .P(PieceKind.Prop, 1405, 955, 4).P(PieceKind.PustulePod, 1585, 950);
        r.Mob(670, 320).Mob(475, 610).Mob(1250, 610).Mob(1050, 300);
        r.elite = new Vector2(865, 340);
        return r;
    }

    // Room 2 · HAZARD · LOOT. A small ichor pool top left, a big one bottom right with the hungry chest on a
    // flesh island over a bone-plank bridge. Pustules and fog on the dry side.
    private static RoomBlueprint WeepingPool()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "The Weeping Pool", tag = "HAZARD · LOOT", ichor = true,
            hint = "The chest on the island is hungry - careful. Ichor slows and burns. WIND blows spore fog away.",
            entry = new Vector2(170, 610), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.Pond(310, 420, 390, 210).Pond(1290, 760, 820, 470).Pond(1560, 600, 260, 260)
         .Island(1340, 810, 300, 210).Bridge(1045, 830, 360)
         .Fog(480, 950).Fog(260, 760);
        CurseWall(r);
        r.P(PieceKind.Prop, 100, 260, 3).P(PieceKind.PustulePod, 285, 260)
         .P(PieceKind.Prop, 620, 420).P(PieceKind.Rock, 680, 500, 1).P(PieceKind.Rock, 840, 560)
         .P(PieceKind.Prop, 480, 450, 9).P(PieceKind.Prop, 560, 510, 7).P(PieceKind.Prop, 1330, 360, 9)
         .P(PieceKind.Prop, 1180, 570, 7).P(PieceKind.Prop, 1285, 555, 7).P(PieceKind.Prop, 1390, 520, 7)
         .P(PieceKind.PustulePod, 525, 715).P(PieceKind.PustulePod, 640, 730).P(PieceKind.PustulePod, 205, 690, 1)
         .P(PieceKind.Prop, 110, 720, 8).P(PieceKind.Prop, 340, 820, 4).P(PieceKind.Prop, 95, 900, 6)
         .P(PieceKind.Prop, 200, 870, 5).P(PieceKind.PustulePod, 270, 920).P(PieceKind.Prop, 395, 925, 8)
         .P(PieceKind.Prop, 460, 870, 7).P(PieceKind.Mimic, 1320, 800);
        r.Mob(720, 610).Mob(1005, 655).Mob(795, 880).Mob(960, 440);
        r.elite = new Vector2(1030, 480);
        return r;
    }

    // Room 3 · COMBAT. A flesh garden: two ichor pools left and right, flesh rocks and pustule pods all around
    // an open middle. In from the bottom middle.
    private static RoomBlueprint FleshGarden()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Flesh Garden", tag = "COMBAT", ichor = true,
            hint = "Hide behind flesh rocks. Pop pustules when monsters crowd round them.",
            entry = new Vector2(865, 915), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.Pond(265, 640, 250, 160).Pond(1465, 645, 240, 150);
        CurseWall(r);
        r.P(PieceKind.Prop, 100, 260, 3).P(PieceKind.PustulePod, 285, 260).P(PieceKind.Prop, 105, 455, 6)
         .P(PieceKind.Rock, 455, 430).P(PieceKind.PustulePod, 380, 490).P(PieceKind.Prop, 525, 480, 6)
         .P(PieceKind.Rock, 1265, 420, 1).P(PieceKind.Prop, 1200, 470, 5).P(PieceKind.Prop, 1350, 485, 8)
         .P(PieceKind.Prop, 1615, 420, 2).P(PieceKind.Prop, 1445, 390, 9)
         .P(PieceKind.Prop, 100, 720, 8).P(PieceKind.Rock, 460, 790).P(PieceKind.Prop, 380, 830, 6)
         .P(PieceKind.Prop, 145, 960).P(PieceKind.Prop, 320, 980, 8).P(PieceKind.PustulePod, 525, 930, 0)
         .P(PieceKind.Prop, 525, 990, 2).P(PieceKind.PustulePod, 670, 950).P(PieceKind.Prop, 240, 830, 5)
         .P(PieceKind.Rock, 1270, 790).P(PieceKind.Prop, 1200, 840, 8).P(PieceKind.Prop, 1610, 690, 4)
         .P(PieceKind.PustulePod, 1055, 950).P(PieceKind.Rock, 1200, 960, 1).P(PieceKind.Prop, 1390, 950, 8)
         .P(PieceKind.Prop, 1620, 870, 3).P(PieceKind.PustulePod, 1590, 980).P(PieceKind.Prop, 1470, 785, 7);
        r.Mob(865, 400).Mob(670, 460).Mob(1055, 465).Mob(575, 655).Mob(1150, 655);
        r.elite = new Vector2(865, 560);
        return r;
    }

    // Room 4 · BOSS. The Demon's Wound: a flesh island in an ichor lake, the cursed Womb at the top, flesh rocks
    // and bone spikes round the edge. In over the bottom bone-plank bridge.
    private static RoomBlueprint DemonsWound()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Sitan's Wound", tag = "BOSS", isBoss = true, ichor = true,
            hint = "The Womb gives big power for some of your HP. Stay out of the ichor. Pustules hurt his helpers.",
            entry = new Vector2(865, 880), exit = new Vector2(1415, 935)
        };
        r.Pond(865, 630, 1800, 900).Island(865, 660, 1450, 690).BridgeUp(865, 985, 90);
        r.P(PieceKind.Prop, 160, 250, 4).P(PieceKind.Prop, 400, 240).P(PieceKind.Prop, 610, 230, 2)
         .P(PieceKind.Prop, 1100, 240, 2).P(PieceKind.Prop, 1330, 240).P(PieceKind.Prop, 1560, 240, 8)
         .P(PieceKind.Womb, 865, 360)
         .P(PieceKind.PustulePod, 440, 400).P(PieceKind.Rock, 520, 400).P(PieceKind.Rock, 1200, 400, 1)
         .P(PieceKind.PustulePod, 1290, 380).P(PieceKind.Rock, 315, 540).P(PieceKind.Prop, 315, 690, 8)
         .P(PieceKind.Rock, 1410, 530).P(PieceKind.Rock, 1410, 700, 1).P(PieceKind.Rock, 520, 840, 1)
         .P(PieceKind.Prop, 1200, 840, 8);
        r.boss = new Vector2(865, 640);
        r.Mob(620, 560).Mob(1100, 565);
        return r;
    }

    // ================================================================ STAGE 11 · DRACULA'S CASTLE (was 12)
    // Kit variants: Pillar = carved stone column, Statue = knight on a plinth (both cover), VampireCoffin = coffin
    // that lets bats out, Throne = Dracula's throne (blessing), Chest = royal treasury, MagicCircle drawn by code.
    // Prop 0 = halberd rack, 1 = side table, 2 = portrait frame, 3 = shield display, 4 = banner stand,
    // 5 = candle stand, 6 = crown pedestal, 7 = velvet cushion, 8 = harp, 9 = wardrobe, 10 = dressing table,
    // 11 = high-back chair, 12 = footstool, 13 = ingredient shelf, 14 = cauldron, 15 = lectern, 16 = rune table,
    // 17 = hourglass, 18 = book pile, 19 = mortar, 20 = candle stack, 21 = alembic, 22 = scroll cabinet,
    // 23 = stained-glass window. Stained-glass floor marks, blood pools and the abyss are drawn by code.

    // The castle wall: windows, candles, banners, wardrobe, harp.
    private static void CastleWall(RoomBlueprint r)
    {
        r.P(PieceKind.Prop, 165, 230, 23).P(PieceKind.Prop, 335, 240, 5).P(PieceKind.Prop, 480, 275, 0)
         .P(PieceKind.Prop, 670, 230, 2).P(PieceKind.Prop, 625, 285, 1).P(PieceKind.Prop, 1050, 235, 3)
         .P(PieceKind.Prop, 1100, 285, 1).P(PieceKind.Prop, 1245, 280, 9).P(PieceKind.Prop, 1390, 230, 23)
         .P(PieceKind.Prop, 1540, 270, 8);
    }

    // Room 1 · COMBAT · TRAPS. The checkered grand hall: columns and knights, coffins that let bats out,
    // stained-glass marks, and a blood pool at the foot of the red carpet. In from the left.
    private static RoomBlueprint GrandHall()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Grand Hall", tag = "COMBAT · TRAPS",
            hint = "Coffins let bats out until you break them (LIGHT x3). LIGHT shatters stained glass: a sunbeam burns vampires. WATER washes the blood away.",
            entry = new Vector2(190, 620), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.Glass(480, 670).Glass(1250, 670).Glass(865, 490).Blood(865, 960, 340, 90);
        CastleWall(r);
        r.P(PieceKind.VampireCoffin, 150, 340).P(PieceKind.Pillar, 335, 430).P(PieceKind.Statue, 620, 440)
         .P(PieceKind.VampireCoffin, 1100, 440).P(PieceKind.Pillar, 1390, 430).P(PieceKind.VampireCoffin, 1575, 340)
         .P(PieceKind.Statue, 335, 790).P(PieceKind.VampireCoffin, 620, 790).P(PieceKind.Pillar, 1100, 790)
         .P(PieceKind.Statue, 1390, 790).P(PieceKind.Prop, 150, 900, 0).P(PieceKind.Prop, 1575, 900, 0)
         .P(PieceKind.Prop, 480, 960, 11).P(PieceKind.Prop, 1245, 960, 11);
        r.Mob(765, 355).Mob(480, 610).Mob(865, 600).Mob(1250, 610).Mob(960, 885);
        r.elite = new Vector2(1440, 610);
        return r;
    }

    // Room 2 · HAZARD · TRAPS. A gallery walkway between two stretches of broken floor (the abyss); a terracotta
    // bridge up and down through the middle. In from the left.
    private static RoomBlueprint AbyssGallery()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Abyss Gallery", tag = "HAZARD · TRAPS", pit = true,
            hint = "The broken floor is a bottomless abyss. Coffins let bats out. LIGHT shatters stained glass into a sunbeam.",
            entry = new Vector2(120, 620), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        r.River(210, 0, 395, 1730, 395).River(195, 0, 910, 1730, 910)
         .BridgeUp(865, 400, 220).BridgeUp(865, 910, 205)
         .Glass(335, 655).Glass(1105, 655);
        r.P(PieceKind.Prop, 430, 350, 7).P(PieceKind.Prop, 1295, 340, 7).P(PieceKind.Prop, 430, 910, 7).P(PieceKind.Prop, 1295, 915, 7)
         .P(PieceKind.VampireCoffin, 190, 545).P(PieceKind.Pillar, 480, 540).P(PieceKind.VampireCoffin, 1245, 545)
         .P(PieceKind.Statue, 480, 760).P(PieceKind.VampireCoffin, 860, 765).P(PieceKind.Pillar, 1245, 760)
         .P(PieceKind.VampireCoffin, 1535, 760);
        r.Mob(770, 615).Mob(1010, 620).Mob(1255, 660).Mob(1485, 560);
        r.elite = new Vector2(1590, 615);
        return r;
    }

    // Room 3 · LOOT · BUFFS. The Count's library: shelves, cauldron, lectern, harps; Dracula's throne (a dark
    // blessing) on the red carpet, a magic circle and two treasury chests, guarded by the Count's servants.
    private static RoomBlueprint CountsLibrary()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "Count's Library", tag = "FIGHT · LOOT",
            hint = "Sit on the Aswang's throne for a blessing. Two treasury chests.",
            entry = new Vector2(865, 920), exit = new Vector2(865, 300), exitOnTopWall = true
        };
        CastleWall(r);
        r.P(PieceKind.Coffin, 190, 290).P(PieceKind.Prop, 110, 380, 0).P(PieceKind.Prop, 110, 490, 11)
         .P(PieceKind.Prop, 505, 480, 13).P(PieceKind.Prop, 630, 470, 16).P(PieceKind.Prop, 460, 590, 22)
         .P(PieceKind.Prop, 235, 655, 8).P(PieceKind.Prop, 460, 700, 14).P(PieceKind.Prop, 105, 730, 1)
         .P(PieceKind.Prop, 460, 820, 15).P(PieceKind.Prop, 110, 850, 12).P(PieceKind.Prop, 140, 1000, 9)
         .P(PieceKind.Prop, 335, 990, 1).P(PieceKind.Prop, 525, 1000, 10)
         .P(PieceKind.Throne, 865, 580).P(PieceKind.MagicCircle, 865, 640)
         .P(PieceKind.Chest, 730, 860).P(PieceKind.Chest, 995, 860)
         .P(PieceKind.Prop, 1090, 470, 19).P(PieceKind.Prop, 1225, 470, 20).P(PieceKind.Prop, 1260, 590, 21)
         .P(PieceKind.Prop, 1265, 700, 17).P(PieceKind.Prop, 1265, 820, 18).P(PieceKind.Prop, 1615, 380, 10)
         .P(PieceKind.Prop, 1615, 470, 6).P(PieceKind.Prop, 1490, 650, 8).P(PieceKind.Prop, 1615, 730, 5)
         .P(PieceKind.Prop, 1200, 1000, 6).P(PieceKind.Coffin, 1390, 1000).P(PieceKind.Prop, 1615, 960, 9)
         .P(PieceKind.Prop, 1585, 1010, 12);
        // Guards (2026-12-13, user: "room 3 no monsters" - the shop moved to the SHRINE room, so the loot is guarded now).
        r.Mob(640, 625).Mob(1090, 625).Mob(865, 790).Mob(1400, 820);
        return r;
    }

    // Room 4 · BOSS. Dracula's throne room: a checkered floor island over the abyss, the throne at the top on the
    // carpet, columns, knights and coffins round the edge. In over the bottom terracotta bridge.
    private static RoomBlueprint DraculasThroneRoom()
    {
        RoomBlueprint r = new RoomBlueprint
        {
            name = "The Aswang's Throne Room", tag = "BOSS", isBoss = true, pit = true,
            hint = "Mind the abyss. Break the coffins before the bats swarm. LIGHT on the stained glass: sunbeams burn him.",
            entry = new Vector2(865, 880), exit = new Vector2(1415, 935)
        };
        r.Pond(865, 630, 1800, 900).Island(865, 660, 1450, 690).BridgeUp(865, 985, 90)
         .Glass(520, 600).Glass(1210, 600);
        r.P(PieceKind.Prop, 165, 230, 23).P(PieceKind.Prop, 190, 285, 0).P(PieceKind.Prop, 475, 270, 9)
         .P(PieceKind.Prop, 335, 240, 5).P(PieceKind.Prop, 1050, 235, 3).P(PieceKind.Prop, 1245, 270, 8)
         .P(PieceKind.Prop, 1390, 230, 23).P(PieceKind.Prop, 1535, 285, 10)
         .P(PieceKind.Throne, 865, 370)
         .P(PieceKind.VampireCoffin, 455, 410).P(PieceKind.Pillar, 525, 420).P(PieceKind.VampireCoffin, 1200, 410)
         .P(PieceKind.VampireCoffin, 1270, 400).P(PieceKind.VampireCoffin, 310, 525).P(PieceKind.Statue, 315, 720)
         .P(PieceKind.Pillar, 1410, 550).P(PieceKind.Pillar, 1410, 720).P(PieceKind.Pillar, 525, 860)
         .P(PieceKind.Statue, 1200, 860);
        r.boss = new Vector2(865, 640);
        r.Mob(620, 560).Mob(1100, 565);
        return r;
    }
}
