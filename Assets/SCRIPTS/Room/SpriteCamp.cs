using System.Collections.Generic;
using UnityEngine;

// The stage camps rebuilt from the game's own sprites (2026-12-13, user: the painted camp pictures looked
// fake). Each camp copies the layout of its picture in sprite1/random Sprites/Camps/ but is made of real
// props (RoomManager.campKit, looked up by prefab name): floor tiles, a semi-high back wall in a pack
// texture (Room/WallDressing), furniture / crystals / trees that block and depth-sort like any prop, a
// centrepiece = the Stage Gate, a storage chest, lamp posts and stone stairs at the bottom where the 3
// portals open. Positions are world units from the room's centre (x right, y up; y = the prop's FEET,
// or the centre for Flat floor decals). Stages without a layout here still use the old picture camp.
public class SpriteCamp
{
    [System.Flags]
    public enum F { None = 0, Solid = 1, Flat = 2, Glow = 4, Top = 8, Flip = 16 }

    public class Piece
    {
        public string prefab;
        public Vector2 at;
        public float width;
        public F flags;
        public Color tint = Color.white;
    }

    public string name;
    public Vector2 size = new Vector2(22f, 12f);
    public string floor;                 // tile in RoomManager.campTiles (seamless, CampTiles/) (null = the stage's own ground sprite)
    public string patch;                 // a second floor in patchRect (e.g. a stone plaza on grass)
    public Rect patchRect;
    public string wallFace;              // back-wall panel in RoomManager.campTiles (null = WallDressing's own style)
    public StageTheme.Kind wallStyle;
    public Color floorTint = Color.white, patchTint = Color.white, wallTint = Color.white;

    // A lava channel: a wavy strip along 'path' (camp units), 'width' wide, solid.
    public class Channel { public Vector2[] path; public float width; }
    public List<Channel> lava = new List<Channel>();
    private SpriteCamp Lava(float width, params float[] xy)
    {
        Vector2[] path = new Vector2[xy.Length / 2];
        for (int i = 0; i < path.Length; i++) path[i] = new Vector2(xy[i * 2], xy[i * 2 + 1]);
        lava.Add(new Channel { path = path, width = width });
        return this;
    }
    public int gate;                     // index of the piece that is the Stage Gate
    public Vector2 storage, entry;
    // [1] = the Combat portal, on the stairs at the bottom (user: going down the stairs = back to the fight;
    // RoomManager.combatOnStairs). The Elite / Shrine portals stand up top, left and right of the middle, at
    // portalY. You arrive in the middle of the camp (entry), away from all of them.
    public float portalY = 3.3f;
    public Vector2[] portals => new[] { new Vector2(-2.7f, portalY), new Vector2(0f, -5.25f), new Vector2(2.7f, portalY) };
    public List<Piece> pieces = new List<Piece>();

    private SpriteCamp Add(string prefab, float x, float y, float width, F flags = F.None, Color? tint = null)
    {
        pieces.Add(new Piece { prefab = prefab, at = new Vector2(x, y), width = width, flags = flags, tint = tint ?? Color.white });
        return this;
    }

    // Lamp posts beside the stairs + the stairs themselves (every camp has them).
    private SpriteCamp Stairs(string lamp, Color? lampTint = null)
    {
        Add("Deco_DncastleArchitectureStairStraightStone01", 0f, -6.45f, 3.6f, F.Flat | F.Top);   // over the front wall
        Add(lamp, -2.6f, -5.4f, 0.9f, F.Solid | F.Glow, lampTint);
        Add(lamp, 2.6f, -5.4f, 0.9f, F.Solid | F.Glow | F.Flip, lampTint);
        return this;
    }

    public static SpriteCamp ForStage(int stage)
    {
        switch (stage)
        {
            case 1: return ForestHut();
            case 2: return EnchantedShrine();
            case 3: return OldRuins();
            case 4: return CaveHideout();
            case 5: return VolcanoLair();
            case 6: return LavaFortress();
            case 7: return GraveyardCrypt();
            case 8: return BoneCrypt();
            case 9: return FrozenTemple();
            case 10: return IceCavern();
            case 11: return DraculasHall();
            case 12: return CursedSanctum();
            default: return null;
        }
    }

    // ------------------------------------------------------------------ the camps

    const F S = F.Solid, G = F.Glow, Fl = F.Flat, T = F.Top, X = F.Flip;

    // Stage 1: a cosy hut - log walls, bed + shelves along the back, a fur rug, the lantern table = gate.
    static SpriteCamp ForestHut()
    {
        SpriteCamp c = new SpriteCamp { name = "Forest Hut", wallStyle = StageTheme.Kind.Forest, gate = 0,
                                        storage = new Vector2(7.6f, -3f), entry = new Vector2(0f, -1.7f) };
        c.Add("Deco_DncastleWizardAlchemyRuneTableCarved01", 4f, 0f, 2.6f, S)                 // 0 gate: lantern table
         .Add("Deco_DncastleWizardAlchemyCandleStackMeltedBooks01", 4f, 0.95f, 1.0f, G | T)
         .Add("Deco_DncastleFeastLivingRugFurRound01", -1.4f, -0.2f, 5.2f, Fl)
         .Add("Deco_DncastleThroneHallRugRoyalRunner01", 0f, -3.9f, 1.8f, Fl)
         .Add("Deco_DncastleFeastLivingBedFourPosterCurtains01", -8f, 3.4f, 3.4f, S)
         .Add("Deco_DncastleWizardAlchemyShelfIngredientJars01", -4.6f, 4.9f, 2.2f, S)
         .Add("Deco_DncastleFeastLivingCurtainWindowDrape01", 0f, 6.15f, 2.6f)
         .Add("Deco_DncastleWizardAlchemyCabinetScrollPigeonholes01", 4.6f, 4.9f, 2.3f, S)
         .Add("Deco_DncastleFeastLivingChestDrawersOrnate01", 8.2f, 4.7f, 2.1f, S)
         .Add("Deco_DncastleFeastLivingChairHighbackCarved01", 6.9f, 0.6f, 1.0f, S | X)
         .Add("Deco_DncastleFeastLivingCushionPileVelvet01", -7.6f, -0.8f, 1.8f, S)
         .Add("Deco_Willow1", -10.1f, -2.2f, 2.4f, S)
         .Add("Deco_BushRedFlowers1", -10.2f, 1.8f, 1.4f, S)
         .Add("Deco_Fern11", -10.3f, -5.4f, 1.3f)
         .Add("Deco_BushSimple11", 10.2f, 1.6f, 1.6f, S)
         .Add("Deco_BushPinkFlowers1", 10.2f, -1.4f, 1.3f)
         .Add("Deco_Chanterelles1", 10.1f, -5.1f, 1.3f, S)
         .Add("Deco_Fern11", -5.8f, -5.5f, 1.1f)
         .Add("Deco_BushPinkFlowers1", 5.8f, -5.5f, 1.1f)
         .Stairs("Deco_DncastleThroneHallCandleStandWroughtTall01");
        return c;
    }

    // Stage 2: a ruined shrine in the glowing forest - stone plaza + magic circle, the floating crystal = gate.
    static SpriteCamp EnchantedShrine()
    {
        SpriteCamp c = new SpriteCamp { name = "Enchanted Shrine", wallStyle = StageTheme.Kind.Crypt, wallFace = "Wall_DungeonStone",
                                        patch = "Floor_CrackedStone", patchRect = new Rect(-6.5f, -5f, 13f, 9f),
                                        gate = 0, storage = new Vector2(-7.4f, -3.2f), entry = new Vector2(0f, -1.7f) };
        c.Add("Deco_DncastleWizardAlchemyCrystalFloatingGlow01", 0f, 0.4f, 1.6f, S | G)        // 0 gate: the crystal
         .Add("Deco_DncastleWizardAlchemyCircleEnchantingGlowFloor01", 0f, 0.6f, 6.2f, Fl | G)
         .Add("Deco_BlueGrayRuins1", -8.6f, 4.6f, 3f, S)
         .Add("Deco_BlueGrayRuins2", 8.6f, 4.6f, 3f, S)
         .Add("Deco_DncastleThroneHallColumnStoneCarved01", -3.6f, 4.5f, 1.1f, S)
         .Add("Deco_DncastleThroneHallColumnStoneCarved01", 3.6f, 4.5f, 1.1f, S)
         .Add("Deco_VioletCrystal1", -5.8f, 4.9f, 1.2f, G)
         .Add("Deco_VioletCrystal1", 5.8f, 4.9f, 1.2f, G | X)
         .Add("Deco_DncastleWizardAlchemyPedestalCrystalBall01", -6.4f, 0.6f, 1.1f, S | G)
         .Add("Deco_DncastleWizardAlchemyPedestalCrystalBall01", 6.4f, 0.6f, 1.1f, S | G)
         .Add("Deco_BlueGrayRuins3", -4.8f, -2.8f, 1.3f, S)
         .Add("Deco_BlueGrayRuins4", 4.8f, -2.8f, 1.5f, S)
         .Add("Deco_LuminousTree1", -10f, 1.2f, 3f, S)
         .Add("Deco_LightBallsTree1", 10f, 1.2f, 3f, S)
         .Add("Deco_LightBallsTree1", -10f, -4.4f, 2.5f, S | X)
         .Add("Deco_LuminousTree1", 10f, -4.4f, 2.5f, S | X)
         .Add("Deco_PinkCrystal1", -8.1f, -1.6f, 1f, G)
         .Add("Deco_BlueCrystal1", 8.1f, -1.4f, 1f, G)
         .Add("Deco_VioletCrystal1", 7.6f, -5.1f, 0.9f, G)
         .Add("Deco_Fern11", -6.2f, 2.8f, 1.2f)
         .Add("Deco_BushSimple11", 6.2f, 2.8f, 1.3f)
         .Stairs("Deco_DncastleWizardAlchemyBrazierArcaneBlueFlame01");
        return c;
    }

    // Stage 3: an old stone hall - ashlar walls, fire braziers, a knight statue, the map table = gate.
    static SpriteCamp OldRuins()
    {
        SpriteCamp c = new SpriteCamp { portalY = 3.9f, name = "Old Ruins", wallStyle = StageTheme.Kind.Crypt, wallFace = "Wall_Ashlar",
                                        floor = "Floor_DungeonRough",
                                        gate = 0, storage = new Vector2(-5f, -1.8f), entry = new Vector2(0f, -1.7f) };
        c.Add("Deco_DncastleWizardAlchemyRuneTableCarved01", 0f, 0.2f, 2.9f, S)                // 0 gate: map table
         .Add("Deco_DncastleWizardAlchemyBookPileLeather01", -0.6f, 1.05f, 0.9f, T)
         .Add("Deco_DncastleWizardAlchemyCandleStackMeltedBooks01", 0.7f, 1.05f, 0.8f, G | T)
         .Add("Deco_DncastleThroneHallColumnStoneCarved01", -2.3f, 4.6f, 1.1f, S)
         .Add("Deco_DncastleThroneHallColumnStoneCarved01", 2.3f, 4.6f, 1.1f, S)
         .Add("Deco_BrownGrayRuins5", -5.2f, 4.1f, 1.2f, S)
         .Add("Deco_Fire", -5.2f, 4.5f, 0.9f, G | T)
         .Add("Deco_BrownGrayRuins5", 5.2f, 4.1f, 1.2f, S | X)
         .Add("Deco_Fire", 5.2f, 4.5f, 0.9f, G | T)
         .Add("Deco_DncastleThroneHallStatueKnightPlinth01", 8.6f, 2.8f, 2.0f, S)
         .Add("Deco_BrownRuins2", -9.4f, 3.6f, 2.6f, S)
         .Add("Deco_BushSimple11", -9.8f, 0.4f, 1.6f, S)
         .Add("Deco_GreenCrystal2", -9.7f, -1.6f, 1f, G)
         .Add("Deco_Rock1Shadow11", -7.4f, -0.4f, 1.2f, S)
         .Add("Deco_DncastleDungeonCellsTableGuardKeys01", -8.6f, -3.8f, 2f, S)
         .Add("Deco_DncastleDungeonCellsBucketWoodenCell01", -6.6f, -5.1f, 0.7f, S)
         .Add("Deco_BrownGrayRuins5", -4.2f, -4.6f, 0.9f, S)
         .Add("Deco_DncastleWizardAlchemyStaffRackWooden01", 8.8f, -0.6f, 1.6f, S)
         .Add("Deco_DncastleFeastLivingChairHighbackCarved01", 9.4f, -3.3f, 1.0f, S | X)
         .Add("Deco_WoodPile", 7.2f, -4.9f, 1.4f, S)
         .Add("Deco_BushSimple11", 10.1f, -5.3f, 1.6f)
         .Add("Deco_GreenCrystal2", 4.6f, -1.4f, 0.9f, G)
         .Add("Deco_Fern11", 5.8f, 2.2f, 1.1f)
         .Stairs("Deco_DncastleThroneHallCandleStandWroughtTall01");
        return c;
    }

    // Stage 4: a cave hideout - rock walls, crystals everywhere, a bedroll and mine cart, the campfire = gate.
    static SpriteCamp CaveHideout()
    {
        SpriteCamp c = new SpriteCamp { name = "Cave Hideout", wallStyle = StageTheme.Kind.Volcano, wallFace = "Wall_CaveRock",
                                        floor = "Floor_CaveDirt",
                                        gate = 0, storage = new Vector2(3.8f, -2.8f), entry = new Vector2(0f, -1.7f) };
        c.Add("Deco_BonefireLightShadow", 0f, 0.9f, 1.7f, S)                                   // 0 gate: the campfire
         .Add("Deco_Fire", 0f, 1.1f, 1.2f, G | T)
         .Add("Deco_DncastleThroneHallColumnStoneCarved01", -2.3f, 4.6f, 1.1f, S)
         .Add("Deco_DncastleThroneHallColumnStoneCarved01", 2.3f, 4.6f, 1.1f, S)
         .Add("Deco_VioletCrystal1", -8.6f, 4.3f, 1.6f, S | G)
         .Add("Deco_GreenCrystal2", -6.2f, 3.0f, 1.3f, S | G)
         .Add("Deco_BlueGreenCrystalLightShadow1", -9.8f, 0.2f, 1.4f, S | G)
         .Add("Deco_VioletCrystal1", -9.6f, -2.8f, 1.3f, S | G | X)
         .Add("Deco_DncastleWizardAlchemyCrystalClusterMana01", 8.5f, 4.3f, 1.6f, S | G)
         .Add("Deco_BlueCrystal1", 10f, 1f, 1.3f, S | G)
         .Add("Deco_GreenCrystal2", 9.6f, -4.7f, 1.2f, S | G | X)
         .Add("Deco_PinkCrystal1", -6f, -5.1f, 1f, G)
         .Add("Deco_WhiteCrystal1", 6.2f, -5.2f, 1f, G)
         .Add("Deco_DncastleVaultCaveStalagmiteGroup01", -10f, 4.5f, 1.8f, S)
         .Add("Deco_DncastleVaultCaveStalagmiteGroup01", 10.2f, -2.4f, 1.6f, S | X)
         .Add("Deco_BeigeRpckLightShadow1", 6.4f, 4.8f, 1.2f, S)
         .Add("Deco_DncastleDungeonCellsTableGuardKeys01", -3.8f, 0f, 2f, S)
         .Add("Deco_DncastleWizardAlchemyLecternSpellbookOpen01", -6.6f, 0.8f, 1.4f, S)
         .Add("Deco_DncastleDungeonCellsBunkStrawWooden01", 7f, 1.2f, 2.6f, S)
         .Add("Deco_WoodPile", 5f, -0.2f, 1.4f, S)
         .Add("Deco_DncastleVaultCaveMinecartWoodenOre01", 7f, -2.8f, 2f, S)
         .Add("Deco_DncastleVaultCavePileGemsMixed01", 9f, -1f, 1.1f, G)
         .Add("Deco_DncastleVaultCaveMushroomsGlowingCluster01", -7.8f, -4.3f, 1.4f, S | G)
         .Add("Deco_Mushroom1LightShadow1", -4.8f, 4.6f, 1f)
         .Stairs("Deco_DncastleThroneHallCandleStandWroughtTall01");
        return c;
    }

    static Color C(float r, float g, float b) => new Color(r, g, b, 1f);
    const string Brazier = "Deco_DncastleWizardAlchemyBrazierArcaneBlueFlame01";

    // Stage 5: a lair between two lava channels; a fire shrine in a rock arch = gate on a stone plaza.
    static SpriteCamp VolcanoLair()
    {
        SpriteCamp c = new SpriteCamp { portalY = 2.0f, name = "Volcano Lair", wallStyle = StageTheme.Kind.Volcano, wallFace = "Wall_DungeonStone", wallTint = C(0.62f, 0.5f, 0.48f),
                                        floor = "Floor_DungeonRough", floorTint = C(0.5f, 0.42f, 0.42f),
                                        patch = "Floor_CrackedStone", patchTint = C(0.72f, 0.62f, 0.58f), patchRect = new Rect(-4.5f, -3f, 9f, 7.4f),
                                        gate = 0, storage = new Vector2(3.6f, -2.0f), entry = new Vector2(0f, -1.7f) };
        c.Lava(2.1f, -9.6f, 5.6f, -9.6f, -3.4f, -7.2f, -3.4f)
         .Lava(2.1f, 9.6f, 5.6f, 9.6f, -3.4f, 7.2f, -3.4f);
        c.Add("Deco_GatesLightShadow1", 0f, 2.4f, 2.4f, S | G)                                  // 0 gate: the fire shrine
         .Add("Deco_DncastleThroneHallDaisStepsCarpet01", 0f, 0.7f, 2.8f, Fl)
         .Add("Deco_DncastleThroneHallTapestryWallBlank01", -2.8f, 5.3f, 1.2f)
         .Add("Deco_DncastleThroneHallTapestryWallBlank01", 2.8f, 5.3f, 1.2f, X)
         .Add("Deco_DncastleThroneHallColumnStoneCarved01", -5.6f, 4.6f, 1f, S, C(0.7f, 0.55f, 0.5f))
         .Add("Deco_DncastleThroneHallColumnStoneCarved01", 5.6f, 4.6f, 1f, S, C(0.7f, 0.55f, 0.5f))
         .Add("Deco_RedCrystal1", -6.2f, 1.6f, 1.1f, S | G)
         .Add("Deco_DarkRedCrystal1", 6.2f, 1.6f, 1.2f, S | G)
         .Add("Deco_RedCrystal2", -6.6f, -4.8f, 0.9f, G)
         .Add("Deco_DarkRedCrystal2", 6.4f, -4.9f, 0.9f, G)
         .Add("Deco_PileScullsShadow1", -5.4f, -1.4f, 1.3f, S)
         .Add("Deco_DinosaurSkeletonPart1LightShadow", 5.3f, -0.6f, 1.6f, S)
         .Add("Deco_Rock1Shadow11", 3.9f, 3.4f, 1.1f, S)
         .Add("Deco_Rock1Shadow12", -3.9f, 3.2f, 0.9f, S)
         .Add("Deco_DemonScullLightShadow", -3.2f, -0.2f, 1.0f)
         .Stairs(Brazier, C(1f, 0.55f, 0.35f));
        return c;
    }

    // Stage 6: the fire lord's hall - lava falls in the back corners, a throne between red crystals = gate.
    static SpriteCamp LavaFortress()
    {
        SpriteCamp c = new SpriteCamp { portalY = 1.8f, name = "Lava Fortress", wallStyle = StageTheme.Kind.Volcano, wallFace = "Wall_Ashlar", wallTint = C(0.5f, 0.38f, 0.38f),
                                        floor = "Floor_DungeonRough", floorTint = C(0.42f, 0.36f, 0.4f),
                                        patch = "Floor_CrackedStone", patchTint = C(0.6f, 0.48f, 0.48f), patchRect = new Rect(-4.6f, 0.6f, 9.2f, 5.4f),
                                        gate = 0, storage = new Vector2(-6.6f, -1.4f), entry = new Vector2(0f, -1.7f) };
        c.Lava(2.4f, -9.4f, 5.8f, -9.4f, 2.8f)
         .Lava(2.4f, 9.4f, 5.8f, 9.4f, 2.8f)
         .Lava(1.9f, -9.9f, -1.6f, -9.9f, -4.8f, -7.2f, -4.8f)
         .Lava(1.9f, 9.9f, -1.6f, 9.9f, -4.8f, 7.2f, -4.8f);
        c.Add("Deco_DncastleThroneHallThroneKingGilded01", 0f, 3.4f, 1.6f, S, C(0.85f, 0.7f, 0.7f))   // 0 gate: the throne
         .Add("Deco_DncastleThroneHallRugRoyalRunner01", 0f, 0.6f, 1.5f, Fl)
         .Add("Deco_RedCrystal1", -1.9f, 3.5f, 1.0f, S | G)
         .Add("Deco_RedCrystal2", 1.9f, 3.5f, 1.0f, S | G | X)
         .Add("Deco_DarkRedCrystal1", -3.1f, 2.9f, 0.9f, S | G)
         .Add("Deco_DarkRedCrystal1", 3.1f, 2.9f, 0.9f, S | G | X)
         .Add("Deco_DncastleThroneHallColumnStoneCarved01", -5f, 4.8f, 1f, S, C(0.6f, 0.42f, 0.42f))
         .Add("Deco_DncastleThroneHallColumnStoneCarved01", 5f, 4.8f, 1f, S, C(0.6f, 0.42f, 0.42f))
         .Add("Deco_DncastleThroneHallHalberdRackRoyalGuard01", -6.6f, 4.4f, 1.6f, S)
         .Add("Deco_DncastleThroneHallShieldDisplayCrossedSwords01", 6.6f, 4.5f, 1.0f, S)
         .Add("Deco_DarkTotemDarkShadow2", -5.8f, 0.6f, 1.3f, S)
         .Add("Deco_DarkTotemDarkShadow3", 5.8f, 0.6f, 1.2f, S)
         .Add("Deco_DinosaurSkeletonPart2LightShadow", 6.4f, -2.2f, 1.4f, S)
         .Add("Deco_PileScullsShadow2", -3.6f, -1.0f, 1.1f, S)
         .Add("Deco_VioletCrystal1", -6.6f, -3.0f, 0.8f, S)
         .Add("Deco_VioletCrystal2", 6.6f, -3.6f, 0.8f, S)
         .Stairs(Brazier, C(1f, 0.5f, 0.3f));
        return c;
    }

    // Stage 7: a graveyard court - mausoleum door on the back wall, a candle altar tomb on the grass = gate,
    // gargoyles, gravestones and dead trees, green ghost-fire by the stairs.
    static SpriteCamp GraveyardCrypt()
    {
        SpriteCamp c = new SpriteCamp { name = "Graveyard Crypt", wallStyle = StageTheme.Kind.Crypt, wallFace = "Wall_DungeonStone", wallTint = C(0.6f, 0.72f, 0.7f),
                                        floor = "Floor_CrackedStone", floorTint = C(0.46f, 0.52f, 0.54f),
                                        patch = "Floor_DungeonRough", patchTint = C(0.32f, 0.48f, 0.38f), patchRect = new Rect(-4.2f, -2f, 8.4f, 5.6f),
                                        gate = 0, storage = new Vector2(8.4f, 0.4f), entry = new Vector2(0f, -1.7f) };
        c.Add("Deco_DncastleCryptGraveyardAltarTombCandles01", 0f, 0.6f, 2.4f, S | G)          // 0 gate: the candle tomb
         .Add("Deco_DncastleCryptGraveyardDoorMausoleumStone01", 0f, 4.7f, 2.0f, S)
         .Add("Deco_DncastleCryptGraveyardLanternGraveHanging01", -2.2f, 4.5f, 0.7f, S | G)
         .Add("Deco_DncastleCryptGraveyardLanternGraveHanging01", 2.2f, 4.5f, 0.7f, S | G | X)
         .Add("Deco_DncastleCryptGraveyardGravestoneRoundedMoss01", -5.8f, 4.6f, 1.1f, S)
         .Add("Deco_DncastleCryptGraveyardGravestoneCrossStone01", 5.8f, 4.6f, 0.8f, S)
         .Add("Deco_DncastleCryptGraveyardGravestoneCrossStone01", -6.4f, 1.6f, 0.75f, S)
         .Add("Deco_DncastleCryptGraveyardGravestoneRoundedMoss01", 6.4f, 1.6f, 1.0f, S | X)
         .Add("Deco_DncastleCryptGraveyardPlinthGargoyleStatue01", -6.0f, -2.0f, 1.3f, S)
         .Add("Deco_DncastleCryptGraveyardPlinthGargoyleStatue01", 6.0f, -2.0f, 1.3f, S | X)
         .Add("Deco_DncastleCryptGraveyardTreeDeadSmall01", -9.5f, 3.4f, 1.9f, S)
         .Add("Deco_DncastleCryptGraveyardTreeDeadSmall01", 9.5f, 3.4f, 1.9f, S | X)
         .Add("Deco_DeadTreeShadow11", -9.6f, -2.4f, 1.4f, S)
         .Add("Deco_DncastleCryptGraveyardStandWreathDried01", -3.6f, 3.2f, 0.9f, S)
         .Add("Deco_DncastleCryptGraveyardMoundDirtShovel01", 3.8f, 2.8f, 1.3f, S)
         .Add("Deco_DncastleCryptGraveyardUrnFuneralGroup01", -8.6f, -4.8f, 1.1f, S)
         .Add("Deco_GraveShadow18", 8.6f, -5.0f, 0.7f, S)
         .Add("Deco_GraveShadow19", 9.6f, -4.4f, 0.6f, S)
         .Stairs(Brazier, C(0.45f, 1f, 0.6f));
        return c;
    }

    // Stage 8: deep in the catacombs - a portcullis, bone niches, coffins, and a candlelit sarcophagus = gate.
    static SpriteCamp BoneCrypt()
    {
        SpriteCamp c = new SpriteCamp { name = "Bone Crypt", wallStyle = StageTheme.Kind.Crypt, wallFace = "Wall_DungeonStone", wallTint = C(0.62f, 0.58f, 0.52f),
                                        floor = "Floor_DungeonRough", floorTint = C(0.55f, 0.5f, 0.45f),
                                        gate = 0, storage = new Vector2(-8.4f, -3.2f), entry = new Vector2(0f, -1.7f) };
        c.Add("Deco_DncastleCryptGraveyardSarcophagusStoneCarved01", 0f, 1.0f, 2.4f, S)        // 0 gate: the sarcophagus
         .Add("Deco_DncastleCryptGraveyardClusterCandlesDripping01", -2.1f, 0.9f, 0.9f, S | G)
         .Add("Deco_DncastleCryptGraveyardClusterCandlesDripping01", 2.1f, 0.9f, 0.9f, S | G | X)
         .Add("Deco_DncastleTrapsMechanismsPortcullisIronGate01", 0f, 4.9f, 2.2f, S)
         .Add("Deco_DncastleCryptGraveyardNicheBonesArranged01", -3.6f, 4.8f, 1.3f, S)
         .Add("Deco_DncastleCryptGraveyardNicheBonesArranged01", 3.6f, 4.8f, 1.3f, S | X)
         .Add("Deco_DncastleDungeonCellsSconceIronDrippingCandle01", -5.6f, 6.3f, 0.9f, G)
         .Add("Deco_DncastleDungeonCellsSconceIronDrippingCandle01", 5.6f, 6.3f, 0.9f, G | X)
         .Add("Deco_DncastleCryptGraveyardCoffinWoodenClosed01", -8.9f, 4.4f, 0.8f, S)
         .Add("Deco_DncastleCryptGraveyardCoffinWoodenClosed01", -7.8f, 4.4f, 0.8f, S | X)
         .Add("Deco_DncastleDungeonCellsGibbetCageStanding01", 6.9f, 4.4f, 1.1f, S)
         .Add("Deco_DncastleDungeonCellsIronMaidenStanding01", 8.6f, 4.4f, 1.0f, S)
         .Add("Deco_DncastleCryptGraveyardBierFuneralCloth01", -6.2f, 1.4f, 1.8f, S)
         .Add("Deco_DncastleCryptGraveyardUrnFuneralGroup01", 7.0f, 1.2f, 1.2f, S)
         .Add("Deco_DncastleDungeonCellsSkeletonSprawledFloor01", -5.6f, -1.6f, 1.6f, Fl)
         .Add("Deco_DncastleCryptGraveyardPileBonesArranged01", 6.2f, -1.4f, 1.5f, S)
         .Add("Deco_DncastleCryptGraveyardObeliskSmallWeathered01", -9.6f, -0.6f, 0.7f, S)
         .Add("Deco_DncastleCryptGraveyardObeliskSmallWeathered01", 9.6f, -0.6f, 0.7f, S | X)
         .Add("Deco_PileScullsShadow2", 8.8f, -4.6f, 1.1f, S)
         .Stairs("Deco_DncastleThroneHallCandleStandWroughtTall01");
        return c;
    }

    // Stage 9: a frozen temple on the snow - a glowing crystal on its pedestal = gate, a rune circle in front,
    // frost-bitten statues on every side.
    static SpriteCamp FrozenTemple()
    {
        Color ice = C(0.62f, 0.78f, 1f);
        SpriteCamp c = new SpriteCamp { portalY = 1.4f, name = "Frozen Temple", wallStyle = StageTheme.Kind.Ice, wallFace = "Wall_Ashlar", wallTint = C(0.75f, 0.86f, 1f),
                                        patch = "Floor_CrackedStone", patchTint = C(0.72f, 0.82f, 0.95f), patchRect = new Rect(-3.6f, -3.2f, 7.2f, 8f),
                                        gate = 0, storage = new Vector2(-8.6f, -2.4f), entry = new Vector2(0f, -1.7f) };
        c.Add("Deco_DncastleWizardAlchemyCrystalFloatingGlow01", 0f, 3.2f, 1.4f, S | G, C(0.88f, 0.82f, 1f))  // 0 gate: the crystal
         .Add("Deco_DncastleTrapsMechanismsCircleTeleportGlow01", 0f, 0.4f, 2.6f, Fl | G)
         .Add("Deco_DncastleCryptGraveyardPlinthGargoyleStatue01", -5.8f, 4.4f, 1.5f, S, ice)
         .Add("Deco_DncastleCryptGraveyardPlinthGargoyleStatue01", 5.8f, 4.4f, 1.5f, S | X, ice)
         .Add("Deco_DncastleThroneHallStatueKnightPlinth01", -8.4f, 0.4f, 1.1f, S, ice)
         .Add("Deco_DncastleThroneHallStatueKnightPlinth01", 8.4f, 0.4f, 1.1f, S | X, ice)
         .Add("Deco_DncastleCryptGraveyardStatueMourningAngel01", -5.6f, -1.4f, 1.1f, S, ice)
         .Add("Deco_DncastleCryptGraveyardStatueMourningAngel01", 5.6f, -1.4f, 1.1f, S | X, ice)
         .Add("Deco_SnowRuins3", -9.3f, 4.2f, 1.8f, S)
         .Add("Deco_SnowRuins5", 9.3f, 4.2f, 1.6f, S | X)
         .Add("Deco_WhiteCrystal1", -7.4f, -4.0f, 0.8f, G)
         .Add("Deco_BlueCrystal3", 7.4f, -4.0f, 0.7f, G)
         .Add("Deco_CrystalBlueGreenVertical3", -3.2f, 4.4f, 0.7f, G)
         .Add("Deco_CrystalBlueGreenVertical3", 3.2f, 4.4f, 0.7f, G | X)
         .Add("Deco_SnowBush1", -9.6f, -4.8f, 1.0f)
         .Add("Deco_SnowBush2", 9.6f, -4.8f, 1.0f)
         .Stairs(Brazier);
        return c;
    }

    // Stage 10: an ice cavern - a crystal-vein wall behind a seeing-orb pedestal = gate, frozen stalagmites,
    // white trees and glowing crystals.
    static SpriteCamp IceCavern()
    {
        Color ice = C(0.7f, 0.85f, 1f);
        SpriteCamp c = new SpriteCamp { portalY = 4.0f, name = "Ice Cavern", wallStyle = StageTheme.Kind.Ice, wallFace = "Wall_CaveRock", wallTint = C(0.7f, 0.82f, 1f),
                                        floor = "Floor_CaveDirt", floorTint = C(0.6f, 0.7f, 0.85f),
                                        patch = "Floor_CrackedStone", patchTint = C(0.78f, 0.88f, 1f), patchRect = new Rect(-3f, -2.6f, 6f, 6.6f),
                                        gate = 0, storage = new Vector2(6.6f, 1.4f), entry = new Vector2(0f, -1.7f) };
        c.Add("Deco_DncastleWizardAlchemyPedestalCrystalBall01", 0f, 1.4f, 1.2f, S | G, C(0.8f, 0.95f, 1f))   // 0 gate: the seeing orb
         .Add("Deco_DncastleVaultCaveVeinCrystalWall01", 0f, 4.6f, 2.2f, S | G, C(0.7f, 0.95f, 1f))
         .Add("Deco_DncastleVaultCaveStalagmiteGroup01", -6.8f, 4.5f, 1.8f, S, ice)
         .Add("Deco_DncastleVaultCaveStalagmiteGroup01", 6.8f, 4.5f, 1.8f, S | X, ice)
         .Add("Deco_WhiteTree1", -9.3f, 1.0f, 2.0f, S)
         .Add("Deco_WhiteTree2", 9.4f, 3.4f, 1.6f, S)
         .Add("Deco_CrystalBlueGreenVertical3", -3.8f, 3.6f, 0.8f, S | G)
         .Add("Deco_BlueGreenCrystalLightShadow2", 3.8f, 3.4f, 0.9f, S | G)
         .Add("Deco_BlueCrystal3", -6.2f, -1.2f, 0.8f, S | G)
         .Add("Deco_WhiteCrystal1", 9.0f, -1.6f, 0.9f, S | G)
         .Add("Deco_SnowRuins1", -9.0f, -3.4f, 1.6f, S)
         .Add("Deco_SnowRuins4", 9.0f, -3.8f, 1.0f, S)
         .Add("Deco_DncastleVaultCaveMushroomsGlowingCluster01", -8.6f, -5.2f, 0.9f, G, C(0.6f, 0.9f, 1f))
         .Add("Deco_SnowBush3", 3.4f, -1.0f, 0.7f)
         .Stairs(Brazier);
        return c;
    }

    // Stage 11: Dracula's hall - checker marble, the throne under a red banner = gate, a royal runner down to
    // the stairs, stone dragons (gargoyles), braziers and violet crystals.
    static SpriteCamp DraculasHall()
    {
        Color stone = C(0.6f, 0.52f, 0.72f);
        SpriteCamp c = new SpriteCamp { portalY = 1.8f, name = "Dracula's Hall", wallStyle = StageTheme.Kind.Arcane, wallFace = "Wall_Ashlar", wallTint = C(0.55f, 0.45f, 0.66f),
                                        floor = "Floor_MarbleChecker", floorTint = C(0.55f, 0.46f, 0.6f),
                                        gate = 0, storage = new Vector2(-6.6f, -2.6f), entry = new Vector2(0f, -1.7f) };
        c.Add("Deco_DncastleThroneHallThroneKingGilded01", 0f, 3.6f, 1.6f, S, C(0.9f, 0.75f, 0.8f))   // 0 gate: the throne
         .Add("Deco_DncastleThroneHallTapestryWallBlank01", 0f, 6.25f, 1.5f)
         .Add("Deco_DncastleThroneHallRugRoyalRunner01", 0f, 1.4f, 1.5f, Fl)
         .Add("Deco_DncastleThroneHallRugRoyalRunner01", 0f, -1.9f, 1.5f, Fl)
         .Add("Deco_DncastleThroneHallWindowStainedGlassArch01", -3.6f, 6.25f, 1.1f)
         .Add("Deco_DncastleThroneHallWindowStainedGlassArch01", 3.6f, 6.25f, 1.1f, X)
         .Add("Deco_DncastleCryptGraveyardPlinthGargoyleStatue01", -6.4f, 3.8f, 1.8f, S, stone)
         .Add("Deco_DncastleCryptGraveyardPlinthGargoyleStatue01", 6.4f, 3.8f, 1.8f, S | X, stone)
         .Add(Brazier, -3.4f, 1.8f, 0.9f, S | G, C(1f, 0.55f, 0.3f))
         .Add(Brazier, 3.4f, 1.8f, 0.9f, S | G | X, C(1f, 0.55f, 0.3f))
         .Add(Brazier, -7.4f, -0.8f, 0.9f, S | G, C(1f, 0.55f, 0.3f))
         .Add(Brazier, 7.4f, -0.8f, 0.9f, S | G | X, C(1f, 0.55f, 0.3f))
         .Add("Deco_DncastleThroneHallColumnStoneCarved01", -9.4f, 4.4f, 0.9f, S, stone)
         .Add("Deco_DncastleThroneHallColumnStoneCarved01", 9.4f, 4.4f, 0.9f, S, stone)
         .Add("Deco_DncastleThroneHallStatueKnightPlinth01", -9.4f, 0.4f, 1.0f, S)
         .Add("Deco_DncastleThroneHallStatueKnightPlinth01", 9.4f, 0.4f, 1.0f, S | X)
         .Add("Deco_VioletCrystal1", -7.8f, -5.2f, 0.9f, G)
         .Add("Deco_VioletCrystal2", -9.6f, -4.8f, 0.8f, G)
         .Add("Deco_VioletCrystal1", 7.8f, -5.2f, 0.9f, G | X)
         .Add("Deco_BlackCrystal1", 9.6f, -4.6f, 0.7f)
         .Stairs("Deco_DncastleThroneHallCandleStandWroughtTall01");
        return c;
    }

    // Stage 12 (final): the cursed sanctum - a blood crystal over a summoning circle = gate, an empty queen's
    // throne behind it, flesh plants and eyes growing through the stone.
    static SpriteCamp CursedSanctum()
    {
        SpriteCamp c = new SpriteCamp { portalY = 4.0f, name = "Cursed Sanctum", wallStyle = StageTheme.Kind.Arcane, wallFace = "Wall_DungeonStone", wallTint = C(0.62f, 0.44f, 0.58f),
                                        floor = "Floor_CrackedStone", floorTint = C(0.52f, 0.4f, 0.48f),
                                        patch = "Floor_MarbleChecker", patchTint = C(0.5f, 0.36f, 0.46f), patchRect = new Rect(-4f, -2.6f, 8f, 7.2f),
                                        gate = 0, storage = new Vector2(-6.4f, 0.6f), entry = new Vector2(0f, -1.7f) };
        c.Add("Deco_DncastleWizardAlchemyCrystalFloatingGlow01", 0f, 1.6f, 1.2f, S | G, C(1f, 0.45f, 0.55f))  // 0 gate: the blood crystal
         .Add("Deco_MagicCircleLightShadow", 0f, 1.7f, 2.8f, Fl | G)
         .Add("Deco_DncastleThroneHallThroneQueenVelvet01", 0f, 4.8f, 1.3f, S, C(0.7f, 0.5f, 0.62f))
         .Add("Deco_DarkTotemDarkShadow2", -3.4f, 1.0f, 1.1f, S)
         .Add("Deco_DarkTotemDarkShadow3", 3.4f, 1.0f, 1.1f, S)
         .Add("Deco_TentaclePlantShadow11", -7.4f, 3.6f, 1.6f, S)
         .Add("Deco_ManyEyesPlantShadow11", 7.4f, 3.8f, 1.0f, S)
         .Add("Deco_EyePlantShadow11", -4.6f, 3.8f, 0.9f)
         .Add("Deco_MeatFlowerShadow11", 4.6f, 3.6f, 1.1f)
         .Add("Deco_JawsPlantShadow11", -8.8f, -1.2f, 1.4f, S)
         .Add("Deco_SpikePlantShadow11", 8.8f, -1.0f, 1.6f)
         .Add("Deco_PustulesShadow11", -6.6f, -3.8f, 0.8f, S)
         .Add("Deco_RockEyesShadow11", 6.6f, -3.4f, 1.0f, S)
         .Add("Deco_RuinsShadow13", 9.6f, 4.4f, 1.4f, S)
         .Add("Deco_DncastleDungeonCellsGibbetCageStanding01", -9.6f, 4.4f, 1.1f, S, C(0.75f, 0.6f, 0.7f))
         .Add("Deco_FetusShadow11", 9.7f, -4.6f, 0.9f)
         .Add("Deco_TubularPlantShadow11", -9.6f, -4.8f, 0.6f)
         .Stairs(Brazier, C(0.9f, 0.45f, 1f));
        return c;
    }
}
