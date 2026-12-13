using System.Collections.Generic;
using UnityEngine;

// Which prefabs a stage's hand-made rooms use for each PieceKind (DungeonConfig.kit, wired in the scene).
[System.Serializable]
public class RoomKit
{
    public GameObject[] curvedTrees, willows, megaTrees, lightTrees, mushroomTrees, chanterelles;
    public GameObject[] bushes, berryBushes, ferns, spikyPlants, flowers;
    public GameObject[] rocks, pillars, dryBrush, roots, idol, chest, steppingStones;
    public GameObject[] crystals, smallCrystals, lanternPlants, redMushrooms, luminousTrees, pollenFlowers, pedestals;
    public GameObject[] statues, pressurePlates;
    public GameObject[] spiderEggs, oreVeins, mimics, stalls, props;
    public GameObject[] fireVents, fireTotems;
    public GameObject[] summonCircles, dragonBones;
    public GameObject[] lanterns, openGraves, freshGraves, altars, hands;
    public GameObject[] sarcophagi, bonePiles, coffins;
    public GameObject[] frostCrystals, snowRuins, braziers;
    public GameObject[] pylons, victims, gateShrines;
    public GameObject[] pustules, wombs;
    public GameObject[] thrones;

    public GameObject[] For(PieceKind kind)
    {
        switch (kind)
        {
            case PieceKind.CurvedTree: return curvedTrees;
            case PieceKind.Willow: return willows;
            case PieceKind.MegaTree: return megaTrees;
            case PieceKind.LightTree: return lightTrees;
            case PieceKind.MushroomTree: return mushroomTrees;
            case PieceKind.Chanterelle: return chanterelles;
            case PieceKind.Bush: return bushes;
            case PieceKind.BerryBush: return berryBushes;
            case PieceKind.Fern: return ferns;
            case PieceKind.SpikyPlant: return spikyPlants;
            case PieceKind.Flower: return flowers;
            case PieceKind.Herb: return megaTrees != null && megaTrees.Length > 0 ? megaTrees : lightTrees;
            case PieceKind.Rock: return rocks;
            case PieceKind.Pillar: return pillars;
            case PieceKind.DryBrush: return dryBrush;
            case PieceKind.Roots: return roots;
            case PieceKind.Idol: return idol;
            case PieceKind.Chest: return chest;
            case PieceKind.SteppingStone: return steppingStones;
            case PieceKind.Crystal: return crystals;
            case PieceKind.SmallCrystal: return smallCrystals;
            case PieceKind.LanternPlant: return lanternPlants;
            case PieceKind.RedMushroom: return redMushrooms;
            case PieceKind.LuminousTree: return luminousTrees;
            case PieceKind.PollenFlower: return pollenFlowers;
            case PieceKind.Pedestal: return pedestals;
            case PieceKind.Statue: return statues;
            case PieceKind.PressurePlate: return pressurePlates;
            case PieceKind.SpiderEggs: return spiderEggs;
            case PieceKind.OreVein: return oreVeins;
            case PieceKind.Mimic: return mimics;
            case PieceKind.Stall: return stalls;
            case PieceKind.Prop: return props;
            case PieceKind.FireVent: return fireVents;
            case PieceKind.FireTotem: return fireTotems;
            case PieceKind.SummonCircle: return summonCircles;
            case PieceKind.DragonBones: return dragonBones;
            case PieceKind.Lantern: return lanterns;
            case PieceKind.OpenGrave: return openGraves;
            case PieceKind.FreshGrave: return freshGraves;
            case PieceKind.Altar: return altars;
            case PieceKind.Hands: return hands;
            case PieceKind.Sarcophagus: return sarcophagi;
            case PieceKind.BonePile: return bonePiles;
            case PieceKind.Coffin: return coffins;
            case PieceKind.FrostCrystal: return frostCrystals;
            case PieceKind.SnowRuin: return snowRuins;
            case PieceKind.Brazier: return braziers;
            case PieceKind.Pylon: return pylons;
            case PieceKind.FrozenVictim: return victims;
            case PieceKind.GateShrine: return gateShrines;
            case PieceKind.PustulePod: return pustules;
            case PieceKind.Womb: return wombs;
            case PieceKind.VampireCoffin: return coffins;
            case PieceKind.Throne: return thrones;
        }
        return null;
    }

    // How tall each kind stands (world units). Cover / obstacles were made ~25% bigger on 2026-12-13 so you can
    // hide behind them (rooms grew from 26x12 to 30x15 at the same time).
    public static float Height(PieceKind kind)
    {
        switch (kind)
        {
            case PieceKind.CurvedTree: return 3.6f;
            case PieceKind.Willow: return 3.3f;
            case PieceKind.MegaTree: return 3.8f;
            case PieceKind.LightTree: return 3.5f;
            case PieceKind.MushroomTree: return 2.3f;
            case PieceKind.Chanterelle: return 0.75f;
            case PieceKind.Bush: return 1.4f;
            case PieceKind.BerryBush: return 1.5f;
            case PieceKind.Fern: return 0.95f;
            case PieceKind.SpikyPlant: return 1.55f;
            case PieceKind.Flower: return 0.55f;
            case PieceKind.Herb: return 3.2f;
            case PieceKind.Rock: return 2.6f;
            case PieceKind.Pillar: return 2.8f;
            case PieceKind.DryBrush: return 1.45f;
            case PieceKind.Roots: return 0.9f;
            case PieceKind.Idol: return 4.2f;
            case PieceKind.Chest: return 1.3f;
            case PieceKind.SteppingStone: return 0.55f;
            case PieceKind.Crystal: return 2.5f;
            case PieceKind.SmallCrystal: return 0.6f;
            case PieceKind.LanternPlant: return 2.1f;
            case PieceKind.RedMushroom: return 2.2f;
            case PieceKind.LuminousTree: return 3.4f;
            case PieceKind.PollenFlower: return 1.15f;
            case PieceKind.Pedestal: return 1.7f;
            case PieceKind.Statue: return 2.9f;
            case PieceKind.PressurePlate: return 0.75f;
            case PieceKind.SpiderEggs: return 1.6f;
            case PieceKind.OreVein: return 2.5f;
            case PieceKind.Mimic: return 1.3f;
            case PieceKind.Stall: return 1.7f;
            case PieceKind.Prop: return 1.7f;
            case PieceKind.FireVent: return 2.2f;
            case PieceKind.FireTotem: return 2.6f;
            case PieceKind.SummonCircle: return 1.5f;
            case PieceKind.DragonBones: return 1.9f;
            case PieceKind.Lantern: return 1.7f;
            case PieceKind.OpenGrave: return 1.1f;
            case PieceKind.FreshGrave: return 1.1f;
            case PieceKind.Altar: return 1.6f;
            case PieceKind.Hands: return 1.4f;
            case PieceKind.Sarcophagus: return 1.9f;
            case PieceKind.BonePile: return 1.6f;
            case PieceKind.Coffin: return 2.4f;
            case PieceKind.FrostCrystal: return 2.4f;
            case PieceKind.SnowRuin: return 2.9f;
            case PieceKind.Brazier: return 1.6f;
            case PieceKind.Pylon: return 2.4f;
            case PieceKind.FrozenVictim: return 0.8f;
            case PieceKind.GateShrine: return 3.6f;
            case PieceKind.PustulePod: return 1.4f;
            case PieceKind.Womb: return 2.2f;
            case PieceKind.VampireCoffin: return 2.4f;
            case PieceKind.Throne: return 2.6f;
        }
        return 1f;
    }
}

// Builds a RoomBlueprint: dirt, water, bridges, every prop with its mechanic, the top doorway.
public static class BlueprintBuilder
{
    public static void Build(RoomBlueprint bp, Vector3 offset, RoomKit kit, Color tint, Color waterTint,
                             Sprite bridgeSprite, List<GameObject> objects)
    {
        Rect inside = new Rect(offset.x - bp.size.x / 2f, offset.y - bp.size.y / 2f, bp.size.x, bp.size.y);

        // ---- dirt clearings
        if (bp.dirt.Count > 0)
        {
            WaterArt dirt = new WaterArt(inside);
            foreach (Vector4 d in bp.dirt) dirt.Ellipse(bp.World(new Vector2(d.x, d.y), offset), bp.WorldSize(new Vector2(d.z, d.w)), 0.05f);
            dirt.PaintDirt(objects, Color.white);
        }

        // ---- water: ponds, lakes, brooks; islands cut out; bridges + stepping stones walk fast
        WaterArt water = new WaterArt(inside);
        foreach (Vector4 p in bp.ponds) water.Ellipse(bp.World(new Vector2(p.x, p.y), offset), bp.WorldSize(new Vector2(p.z, p.w)));
        for (int i = 0; i < bp.rivers.Count; i++)
        {
            List<Vector2> points = new List<Vector2>();
            foreach (Vector2 px in bp.rivers[i]) points.Add(bp.World(px, offset));
            water.River(points, bp.WorldSize(new Vector2(bp.riverWidths[i], 0f)).x);
        }
        foreach (Vector4 h in bp.islands) water.Hole(bp.World(new Vector2(h.x, h.y), offset), bp.WorldSize(new Vector2(h.z, h.w)));

        foreach (Vector4 b in bp.bridges)
        {
            Vector3 center = bp.World(new Vector2(b.x, b.y), offset);
            bool upDown = b.w > 0.5f;
            float length = upDown ? bp.WorldSize(new Vector2(0f, b.z)).y : bp.WorldSize(new Vector2(b.z, 0f)).x;
            FitBridge(water, ref center, ref length, upDown);
            water.Carve(upDown ? new Rect(center.x - 0.75f, center.y - length / 2f, 1.5f, length)
                               : new Rect(center.x - length / 2f, center.y - 0.75f, length, 1.5f));
            MakeBridge(bridgeSprite, center, length, upDown, objects);
        }
        foreach (BlueprintPiece piece in bp.pieces)
        {
            if (piece.kind != PieceKind.SteppingStone) continue;
            Vector3 at = bp.World(piece.at, offset);
            water.Carve(new Rect(at.x - 0.5f, at.y - 0.35f, 1f, 0.9f));
        }
        IcePatch.LavaMode = bp.lava;
        if (bp.mire)
        {
            GraveMire.HandSprite = null;
            if (kit.hands != null && kit.hands.Length > 0 && kit.hands[0] != null)
            {
                SpriteRenderer handArt = kit.hands[0].GetComponentInChildren<SpriteRenderer>();
                if (handArt != null) GraveMire.HandSprite = handArt.sprite;
            }
        }
        IcePatch.NoFreeze = bp.pit;
        DeadlyFloor = bp.pit || bp.lava;
        GameObject pool = bp.pit ? water.PaintPit(objects, -3, bp.icePit) : bp.lava ? water.PaintLava(objects)
                        : water.PaintWater(objects, bp.mire ? waterTint * new Color(0.45f, 0.6f, 0.5f, 1f) : waterTint, bp.springWater, bp.poisonWater, -3, bp.ichor);
        if (pool != null && bp.mire) pool.AddComponent<GraveMire>().art = water;
        if (pool != null && bp.pit)
        {
            BottomlessPit pitFall = pool.AddComponent<BottomlessPit>();
            pitFall.art = water;
            pitFall.respawn = bp.World(bp.entry, offset);
        }
        foreach (Vector2 sp in bp.spikes) SpikeFloor.Create(bp.World(sp, offset), objects);
        if (pool != null && bp.icy) pool.AddComponent<ColdWater>();
        if (pool != null && bp.ichor) pool.AddComponent<IchorPool>().art = water;
        foreach (Vector2 f in bp.sporeFogs) SporeFog.Create(bp.World(f, offset), objects);
        foreach (Vector2 g in bp.stainedGlass) StainedGlass.Create(bp.World(g, offset), bp.World(new Vector2(g.x, 200f), offset).y, objects);
        foreach (Vector4 bl in bp.bloodPools)
        {
            Vector3 c = bp.World(new Vector2(bl.x, bl.y), offset);
            Vector3 corner = bp.World(new Vector2(bl.x + bl.z * 0.5f, bl.y + bl.w * 0.5f), offset);
            BloodPool.Create(c, new Vector2(Mathf.Abs(corner.x - c.x) * 2f, Mathf.Abs(corner.y - c.y) * 2f), objects);
        }
        foreach (Vector4 sh in bp.iceSheets)
        {
            Vector3 c = bp.World(new Vector2(sh.x, sh.y), offset);
            Vector3 corner = bp.World(new Vector2(sh.x + sh.z * 0.5f, sh.y + sh.w * 0.5f), offset);
            IceSheet.Create(c, new Vector2(Mathf.Abs(corner.x - c.x) * 2f, Mathf.Abs(corner.y - c.y) * 2f), objects);
        }
        if (pool != null && bp.poisonWater) pool.AddComponent<PoisonWater>().art = water;
        if (pool != null && bp.lava) pool.AddComponent<LavaPool>().art = water;
        // Monsters walk around floors that would hurt or kill them (EnemyChase), drops never land there.
        if (pool != null && (bp.pit || bp.lava || bp.poisonWater))
            RoomArea.AddDeadly(water, bp.pit ? RoomArea.Floor.Pit : bp.lava ? RoomArea.Floor.Lava : RoomArea.Floor.Poison);
        foreach (Vector2 g in bp.geysers) AshGeyser.Create(bp.World(g, offset), objects);

        foreach (Vector2 s in bp.lightShafts)
            LightShaft.Create(bp.World(s, offset), inside.yMax + 1f, objects);

        // ---- bonus loot chest (RoomManager sets BonusChest for fight rooms): in the room's far corner, away
        // from the entry and the exit, on dry floor. Added to the blueprint only while this room builds.
        List<BlueprintPiece> bonus = new List<BlueprintPiece>();
        if (BonusChests > 0 && !bp.isBoss && kit?.For(PieceKind.Chest) != null && kit.For(PieceKind.Chest).Length > 0)
        {
            List<Vector2> taken = new List<Vector2>();
            for (int i = 0; i < BonusChests; i++)
            {
                Vector2? spot = FarCorner(bp, offset, taken);
                if (!spot.HasValue) break;
                taken.Add(spot.Value);
                BlueprintPiece chest = new BlueprintPiece { kind = PieceKind.Chest, at = spot.Value };
                bonus.Add(chest);
                bp.pieces.Add(chest);
            }
        }
        try { BuildRest(bp, offset, kit, tint, inside, objects); }
        finally { foreach (BlueprintPiece b in bonus) bp.pieces.Remove(b); }
    }

    public static int BonusChests;   // set by RoomManager before Build: fight rooms get 1-2 far-corner chests

    // The dry corner (design px) farthest from where you come in, not next to the exit or another chest.
    private static Vector2? FarCorner(RoomBlueprint bp, Vector3 offset, List<Vector2> taken)
    {
        Vector2[] spots = { new Vector2(230, 380), new Vector2(1500, 380), new Vector2(230, 920), new Vector2(1500, 920),
                            new Vector2(865, 380), new Vector2(865, 920), new Vector2(480, 650), new Vector2(1250, 650) };
        Vector2? best = null;
        float bestScore = float.MinValue;
        foreach (Vector2 px in spots)
        {
            Vector2 w = bp.World(px, offset);
            if (RoomArea.NearWater(w, 1.2f) || RoomArea.DeadlyAt(w) != RoomArea.Floor.Safe) continue;
            float score = Vector2.Distance(px, bp.entry);
            if (Vector2.Distance(px, bp.exit) < 380f) score -= 2000f;
            foreach (Vector2 m in bp.mobs) if (Vector2.Distance(px, m) < 120f) score -= 300f;   // not on a monster mark
            bool used = false;
            foreach (Vector2 t in taken) if (Vector2.Distance(px, t) < 500f) used = true;
            if (used) continue;
            if (score > bestScore) { bestScore = score; best = px; }
        }
        return best;
    }

    private static void BuildRest(RoomBlueprint bp, Vector3 offset, RoomKit kit, Color tint, Rect inside, List<GameObject> objects)
    {
        // ---- props (each one remembered, so the organize pass can move it)
        List<Placed> placed = new List<Placed>();
        foreach (BlueprintPiece piece in bp.pieces)
        {
            if (piece.kind == PieceKind.MagicCircle) { MakeMagicCircle(bp.World(piece.at, offset), objects); continue; }
            GameObject[] options = kit?.For(piece.kind);
            if (options == null || options.Length == 0) continue;
            GameObject prefab = options[Mathf.Abs(piece.variant) % options.Length];
            if (prefab == null) continue;
            placed.Add(PlaceTracked(piece, prefab, bp.World(piece.at, offset), tint, objects, inside));
        }

        foreach (Vector4 g in bp.gazeLanes)
            GazeLane.Create(bp.World(new Vector2(g.x, g.y), offset), bp.World(new Vector2(g.z, g.w), offset), objects);

        bool landing = bp.exitOnTopWall && Art != null && Art.stairs != null;
        if (bp.exitOnTopWall && !landing) MakeDoorway(bp.World(new Vector2(bp.exit.x, RoomBlueprint.DesignTop), offset), objects);

        Organize(bp, offset, inside, tint, objects, placed);

        // Top-wall exit: the raised portal landing (Room/PortalLanding) with its 3 portal stones - the
        // only portal stones in the room. Anything standing where it goes is cleared away first.
        PortalPad.Current.Clear();
        LandingTopCenter = null;
        Vector3[] landingStones = null;
        if (landing)
        {
            Vector2 topCenter = bp.World(new Vector2(bp.exit.x, RoomBlueprint.DesignTop), offset);
            topCenter.x = Mathf.Clamp(topCenter.x, inside.xMin + PortalLanding.HalfWidth + 1.3f, inside.xMax - PortalLanding.HalfWidth - 1.3f);
            ClearForLanding(PortalLanding.Footprint(topCenter), objects, placed);
            landingStones = PortalLanding.Build(topCenter, RoomWallThickness, Stage, Art, Glow, objects);
            LandingTopCenter = topCenter;
        }

        EnsurePaths(bp, offset, inside);

        if (landingStones != null)
            foreach (Vector3 spot in landingStones) PortalPad.Create(spot, objects);
        else
            // The safe place for the portals: 3 stone pads on dry, clear, reachable floor near the exit.
            foreach (Vector3 spot in PortalSpots(bp.World(bp.entry, offset), bp.World(bp.exit, offset), 3, inside, false))
                PortalPad.Create(spot, objects);
    }

    // ---------------------------------------------------------------- organize pass
    // Rooms are typed in from drawings, so after building: (1) find the route the hero really walks - entry, past
    // every monster mark and every thing to touch, to the exit - with a corridor about 1.2 units wide;
    // (2) props standing in that corridor are moved aside (or, if there is no room, made walk-through);
    // (3) traps (spikes, pressure plates, fire vents, geysers, snare roots, spore fog) are moved onto the route,
    // spread out, so they actually catch you; (4) code-made floor pieces are kept inside the walls.
    private class Placed
    {
        public BlueprintPiece piece;
        public GameObject prefab;
        public Vector3 at;
        public List<GameObject> made = new List<GameObject>();
        public List<Rect> rects = new List<Rect>();
    }

    private const float Corridor = 0.6f;

    // Removes every prop, trap and small floor piece standing on the portal landing's footprint
    // (big painted water/ground pictures stay; the landing covers them and freezes the water under it).
    private static void ClearForLanding(Rect footprint, List<GameObject> objects, List<Placed> placed)
    {
        foreach (Placed p in placed)
        {
            bool hit = false;
            foreach (GameObject go in p.made) if (go != null && footprint.Contains(go.transform.position)) hit = true;
            foreach (Rect r in p.rects) if (r.Overlaps(footprint)) hit = true;
            if (hit) Unplace(p, objects);
        }
        foreach (GameObject go in new List<GameObject>(objects))
        {
            if (go == null || !footprint.Contains(go.transform.position)) continue;
            SpriteRenderer sr = go.GetComponentInChildren<SpriteRenderer>();
            if (sr != null && (sr.bounds.size.x > 6f || sr.bounds.size.y > 6f)) continue;
            objects.Remove(go);
            go.SetActive(false);
            Object.Destroy(go);
        }
        foreach (Rect r in RoomArea.Obstacles) if (r.Overlaps(footprint)) RoomArea.RemoveObstacle(r);
    }

    private static Placed PlaceTracked(BlueprintPiece piece, GameObject prefab, Vector3 at, Color tint, List<GameObject> objects, Rect inside)
    {
        Placed p = new Placed { piece = piece, prefab = prefab, at = at };
        int objStart = objects.Count;
        int obsStart = RoomArea.Obstacles.Count;
        Place(piece, prefab, at, tint, objects, inside);
        for (int i = objStart; i < objects.Count; i++) p.made.Add(objects[i]);
        List<Rect> obs = RoomArea.Obstacles;
        for (int i = obsStart; i < obs.Count; i++) p.rects.Add(obs[i]);
        return p;
    }

    private static void Unplace(Placed p, List<GameObject> objects)
    {
        foreach (GameObject go in p.made)
        {
            if (go == null) continue;
            objects.Remove(go);
            go.SetActive(false);
            Object.Destroy(go);
        }
        foreach (Rect r in p.rects) RoomArea.RemoveObstacle(r);
        p.made.Clear();
        p.rects.Clear();
    }

    private static bool IsTouchPiece(PieceKind k) =>
        k == PieceKind.Chest || k == PieceKind.Mimic || k == PieceKind.Pedestal || k == PieceKind.Altar || k == PieceKind.Idol
        || k == PieceKind.FreshGrave || k == PieceKind.OpenGrave || k == PieceKind.Lantern || k == PieceKind.OreVein
        || k == PieceKind.SpiderEggs || k == PieceKind.Brazier || k == PieceKind.GateShrine || k == PieceKind.Womb || k == PieceKind.Throne;

    private static bool IsTrapPiece(PieceKind k) => k == PieceKind.PressurePlate || k == PieceKind.FireVent || k == PieceKind.Roots;

    private static void Organize(RoomBlueprint bp, Vector3 offset, Rect inside, Color tint, List<GameObject> objects, List<Placed> placed)
    {
        int w = Mathf.CeilToInt(inside.width / PathCell), h = Mathf.CeilToInt(inside.height / PathCell);
        Vector2 entry = bp.World(bp.entry, offset), exit = bp.World(bp.exit, offset);

        // ---- 1. the route: entry -> nearest unvisited stop -> ... -> exit
        List<Vector2> stops = new List<Vector2>();
        foreach (Vector2 m in bp.mobs) stops.Add(bp.World(m, offset));
        if (bp.elite.HasValue) stops.Add(bp.World(bp.elite.Value, offset));
        if (bp.boss.HasValue) stops.Add(bp.World(bp.boss.Value, offset));
        foreach (BlueprintPiece piece in bp.pieces)
            if (IsTouchPiece(piece.kind)) stops.Add((Vector2)bp.World(piece.at, offset) + new Vector2(0f, -0.8f));
        List<Vector2> order = new List<Vector2> { entry };
        while (stops.Count > 0)
        {
            Vector2 last = order[order.Count - 1];
            stops.Sort((a, b) => Vector2.SqrMagnitude(a - last).CompareTo(Vector2.SqrMagnitude(b - last)));
            order.Add(stops[0]);
            stops.RemoveAt(0);
        }
        order.Add(exit);

        bool[] deadly = new bool[w * h], wet = new bool[w * h];
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            Vector2 c = CellCenter(inside, x, y);
            wet[y * w + x] = RoomArea.InWater(c);
            deadly[y * w + x] = DeadlyFloor && wet[y * w + x];
        }
        List<Rect> obstacles = RoomArea.Obstacles;
        int[] stepCost = new int[w * h];
        for (int i = 0; i < w * h; i++)
        {
            Vector2 c = CellCenter(inside, i % w, i / w);
            stepCost[i] = deadly[i] ? -1 : InAny(c, obstacles, Corridor) ? 30 : wet[i] ? 4 : 1;
        }
        List<int> route = new List<int>();
        for (int i = 0; i + 1 < order.Count; i++)
        {
            int a = CellOf(inside, w, h, order[i]), b = CellOf(inside, w, h, order[i + 1]);
            if (stepCost[a] < 0 || stepCost[b] < 0) continue;
            route.AddRange(RoutePath(w, h, stepCost, a, b));
        }
        if (route.Count == 0) return;
        HashSet<int> onRoute = new HashSet<int>(route);

        // ---- 2. props standing in the corridor: move them aside, or make them walk-through
        foreach (Placed p in placed)
        {
            if (p.rects.Count == 0 || IsTouchPiece(p.piece.kind) || IsTrapPiece(p.piece.kind)) continue;
            bool blocking = false;
            foreach (Rect r in p.rects) if (TouchesRoute(r, Corridor, inside, w, h, onRoute)) { blocking = true; break; }
            if (!blocking) continue;

            Vector2? move = null;
            List<Rect> others = RoomArea.Obstacles;
            foreach (Rect r in p.rects) others.Remove(r);
            for (float rad = 0.6f; rad <= 3.01f && !move.HasValue; rad += 0.3f)
            for (int k = 0; k < 16 && !move.HasValue; k++)
            {
                Vector2 d = new Vector2(Mathf.Cos(k * Mathf.PI / 8f), Mathf.Sin(k * Mathf.PI / 8f)) * rad;
                bool ok = !RoomArea.InWater((Vector2)p.at + d);
                foreach (Rect r in p.rects)
                {
                    if (!ok) break;
                    Rect n = new Rect(r.position + d, r.size);
                    if (n.xMin < inside.xMin + 0.2f || n.xMax > inside.xMax - 0.2f || n.yMin < inside.yMin + 0.2f || n.yMax > inside.yMax - 0.2f) ok = false;
                    else if (TouchesRoute(n, Corridor, inside, w, h, onRoute)) ok = false;
                    else foreach (Rect o in others) if (o.Overlaps(new Rect(n.x - 0.25f, n.y - 0.25f, n.width + 0.5f, n.height + 0.5f))) { ok = false; break; }
                }
                if (ok) move = d;
            }

            if (move.HasValue)
            {
                Vector3 newAt = p.at + (Vector3)move.Value;
                Unplace(p, objects);
                Placed again = PlaceTracked(p.piece, p.prefab, newAt, tint, objects, inside);
                p.at = again.at; p.made = again.made; p.rects = again.rects;
            }
            else
            {
                foreach (Rect r in p.rects) OpenObstacle(r);
                Debug.Log("[BlueprintBuilder] " + bp.name + ": no room to move a prop off the path - made it walk-through.");
            }
        }

        // ---- 3. traps onto the route, spread out (not at the door, not on water or a bridge's ends)
        List<Vector2> routePts = new List<Vector2>();
        for (int i = 0; i < route.Count; i += 2)
        {
            int c = route[i];
            if (wet[c]) continue;
            Vector2 pt = CellCenter(inside, c % w, c / w);
            if (Vector2.Distance(pt, entry) < 3f || Vector2.Distance(pt, exit) < 1.8f) continue;
            if (Blocked(pt, RoomArea.Obstacles, 0.45f)) continue;
            routePts.Add(pt);
        }
        if (routePts.Count == 0) return;
        List<Vector2> trapSpots = new List<Vector2>();
        System.Func<Vector2, Vector2?> spotFor = from =>
        {
            Vector2? best = null;
            float bestD = float.MaxValue;
            foreach (Vector2 pt in routePts)
            {
                if (!trapSpots.TrueForAll(t => Vector2.Distance(t, pt) >= 2.4f)) continue;
                float d = Vector2.SqrMagnitude(pt - from);
                if (d < bestD) { bestD = d; best = pt; }
            }
            if (best.HasValue) trapSpots.Add(best.Value);
            return best;
        };

        foreach (GameObject go in objects.ToArray())
        {
            if (go == null) continue;
            bool trap = go.GetComponent<SpikeFloor>() != null || go.GetComponent<AshGeyser>() != null || go.GetComponent<SporeFog>() != null;
            if (!trap) continue;
            Vector2? spot = spotFor(go.transform.position);
            if (spot.HasValue) go.transform.position = spot.Value;
        }
        foreach (Placed p in placed)
        {
            if (!IsTrapPiece(p.piece.kind)) continue;
            Vector2? spot = spotFor(p.at);
            if (!spot.HasValue) continue;
            Unplace(p, objects);
            Placed again = PlaceTracked(p.piece, p.prefab, (Vector3)spot.Value + new Vector3(0f, -0.35f, 0f), tint, objects, inside);
            p.at = again.at; p.made = again.made; p.rects = again.rects;
        }

        // ---- 4. floor pieces made by code stay inside the walls
        foreach (GameObject go in objects)
        {
            if (go == null) continue;
            if (go.GetComponent<StainedGlass>() == null && go.GetComponent<BloodPool>() == null && go.GetComponent<SpikeFloor>() == null
                && go.GetComponent<SporeFog>() == null && go.GetComponent<AshGeyser>() == null) continue;
            Vector3 pos = go.transform.position;
            pos.x = Mathf.Clamp(pos.x, inside.xMin + 0.9f, inside.xMax - 0.9f);
            pos.y = Mathf.Clamp(pos.y, inside.yMin + 0.7f, inside.yMax - 0.7f);
            go.transform.position = pos;
        }
    }

    private static bool InAny(Vector2 c, List<Rect> rects, float pad)
    {
        foreach (Rect r in rects)
            if (c.x > r.xMin - pad && c.x < r.xMax + pad && c.y > r.yMin - pad && c.y < r.yMax + pad) return true;
        return false;
    }

    private static bool Blocked(Vector2 c, List<Rect> rects, float pad) => InAny(c, rects, pad);

    private static bool TouchesRoute(Rect r, float pad, Rect inside, int w, int h, HashSet<int> onRoute)
    {
        int x0 = Mathf.Max(0, Mathf.FloorToInt((r.xMin - pad - inside.xMin) / PathCell));
        int x1 = Mathf.Min(w - 1, Mathf.FloorToInt((r.xMax + pad - inside.xMin) / PathCell));
        int y0 = Mathf.Max(0, Mathf.FloorToInt((r.yMin - pad - inside.yMin) / PathCell));
        int y1 = Mathf.Min(h - 1, Mathf.FloorToInt((r.yMax + pad - inside.yMin) / PathCell));
        for (int y = y0; y <= y1; y++)
        for (int x = x0; x <= x1; x++)
            if (onRoute.Contains(y * w + x)) return true;
        return false;
    }

    // Cheapest 8-way walk between two cells (cost < 0 = can't step there). Returns the cells on the way.
    private static List<int> RoutePath(int w, int h, int[] stepCost, int from, int goal)
    {
        int n = w * h;
        float[] cost = new float[n];
        int[] prev = new int[n];
        for (int i = 0; i < n; i++) { cost[i] = float.MaxValue; prev[i] = -1; }
        SortedSet<(float, int)> open = new SortedSet<(float, int)>();
        cost[from] = 0f;
        open.Add((0f, from));
        while (open.Count > 0)
        {
            (float c, int cell) = open.Min;
            open.Remove(open.Min);
            if (cell == goal) break;
            if (c > cost[cell]) continue;
            int x = cell % w, y = cell / w;
            for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                if (dx == 0 && dy == 0) continue;
                int nx = x + dx, ny = y + dy;
                if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                int nc = ny * w + nx;
                if (stepCost[nc] < 0) continue;
                float step = stepCost[nc] * (dx != 0 && dy != 0 ? 1.414f : 1f);
                if (cost[cell] + step < cost[nc])
                {
                    open.Remove((cost[nc], nc));
                    cost[nc] = cost[cell] + step;
                    prev[nc] = cell;
                    open.Add((cost[nc], nc));
                }
            }
        }
        List<int> path = new List<int>();
        if (prev[goal] < 0 && goal != from) return path;
        for (int c = goal; c >= 0; c = prev[c]) path.Add(c);
        path.Reverse();
        return path;
    }

    // ---------------------------------------------------------------- path check
    // Props are typed in from drawings, so sometimes two of them close a gap the hero can't squeeze through.
    // After building, walk a grid from the entry to the exit, every monster mark and every thing you must touch.
    // If one can't be reached, the cheapest obstacle base on the way is made walk-through (the prop stays drawn).
    private const float PathCell = 0.25f;
    private const float HeroRadius = 0.42f;   // a little wider than the hero, so gaps are easy to walk through

    private static void EnsurePaths(RoomBlueprint bp, Vector3 offset, Rect inside)
    {
        Physics2D.SyncTransforms();
        Vector2 start = bp.World(bp.entry, offset);
        List<Vector2> targets = new List<Vector2> { bp.World(bp.exit, offset) };
        foreach (Vector2 m in bp.mobs) targets.Add(bp.World(m, offset));
        if (bp.elite.HasValue) targets.Add(bp.World(bp.elite.Value, offset));
        if (bp.boss.HasValue) targets.Add(bp.World(bp.boss.Value, offset));
        foreach (BlueprintPiece piece in bp.pieces)
        {
            switch (piece.kind)
            {
                case PieceKind.Chest: case PieceKind.Mimic: case PieceKind.Pedestal: case PieceKind.Altar:
                case PieceKind.Idol: case PieceKind.FreshGrave: case PieceKind.OpenGrave: case PieceKind.Lantern:
                case PieceKind.OreVein: case PieceKind.SpiderEggs: case PieceKind.Brazier: case PieceKind.GateShrine: case PieceKind.Womb: case PieceKind.Throne:
                    targets.Add((Vector2)bp.World(piece.at, offset) + new Vector2(0f, -0.7f));
                    break;
            }
        }

        int w = Mathf.CeilToInt(inside.width / PathCell), h = Mathf.CeilToInt(inside.height / PathCell);
        for (int guard = 0; guard < 16; guard++)
        {
            List<Rect> obstacles = RoomArea.Obstacles;
            bool[] blocked = new bool[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                blocked[y * w + x] = BlockedAt(CellCenter(inside, x, y), obstacles);

            int from = NearestFree(inside, w, h, blocked, start);
            if (from < 0) return;
            bool[] reach = Flood(w, h, blocked, from);

            Vector2? missing = null;
            foreach (Vector2 t in targets)
            {
                int cell = NearestFree(inside, w, h, blocked, t);
                if (cell >= 0 && !reach[cell]) { missing = t; break; }
            }
            if (!missing.HasValue) return;

            // Cheapest way through: free cells cost 1, cells on an obstacle base cost 40.
            int goal = CellOf(inside, w, h, missing.Value);
            List<int> path = CheapestPath(w, h, blocked, from, goal);
            Rect? opened = null;
            foreach (int cell in path)
            {
                if (!blocked[cell]) continue;
                Vector2 c = CellCenter(inside, cell % w, cell / w);
                foreach (Rect r in obstacles)
                {
                    if (c.x > r.xMin - HeroRadius && c.x < r.xMax + HeroRadius && c.y > r.yMin - HeroRadius && c.y < r.yMax + HeroRadius)
                    { opened = r; break; }
                }
                if (opened.HasValue) break;
            }
            if (!opened.HasValue) return;
            OpenObstacle(opened.Value);
            Debug.Log("[BlueprintBuilder] " + bp.name + ": made a prop walk-through at " + opened.Value.center + " so every spot can be reached.");
        }
    }

    // ---------------------------------------------------------------- portal spots
    // Where the room's portals may open: on dry floor (never in water, a pit, lava or ichor), clear of every prop
    // base, inside the walls, apart from each other, and on ground the hero can walk to from the entry
    // (deadly floors - pits, lava - count as walls for that walk). Tries a neat row at the design's exit first,
    // then the closest good spots around it.
    public static bool DeadlyFloor;   // set in Build: pit or lava room

    public static List<Vector3> PortalSpots(Vector2 entry, Vector2 wanted, int count, Rect inside, bool padsTaken = true)
    {
        Physics2D.SyncTransforms();
        const float clearance = 0.75f, spacing = 2.4f, rowGap = 2.6f;
        Rect area = new Rect(inside.xMin + 0.9f, inside.yMin + 0.7f, inside.width - 1.8f, inside.height - 1.9f);
        int w = Mathf.CeilToInt(inside.width / PathCell), h = Mathf.CeilToInt(inside.height / PathCell);
        List<Rect> obstacles = RoomArea.Obstacles;

        bool[] walkBlocked = new bool[w * h];
        bool[] dry = new bool[w * h];
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            Vector2 c = CellCenter(inside, x, y);
            bool wet = RoomArea.InWater(c);
            walkBlocked[y * w + x] = BlockedAt(c, obstacles) || (DeadlyFloor && wet);
            dry[y * w + x] = !wet;
        }
        int from = NearestFree(inside, w, h, walkBlocked, entry);
        bool[] reach = from >= 0 ? Flood(w, h, walkBlocked, from) : null;

        System.Func<Vector2, bool> good = p =>
        {
            if (!area.Contains(p)) return false;
            if (reach != null && !reach[CellOf(inside, w, h, p)]) return false;
            for (int i = 0; i < 9; i++)
            {
                Vector2 q = i == 0 ? p : p + new Vector2(Mathf.Cos(i * 0.785f), Mathf.Sin(i * 0.785f) * 0.8f) * clearance;
                int cell = CellOf(inside, w, h, q);
                if (!dry[cell] || BlockedAt(q, obstacles)) return false;
            }
            if (Vector2.Distance(p, entry) <= 1.6f) return false;
            // No trap, pod, fog, glass or other room piece on the spot (their colliders are triggers).
            foreach (Collider2D col in Physics2D.OverlapCircleAll(p, clearance))
            {
                if (col == null || col.CompareTag("Player") || col.CompareTag("Enemy")) continue;
                if (col.bounds.size.x > 8f && col.bounds.size.y > 4f) continue;   // the room's floor itself
                if (col.GetComponentInParent<PortalPad>() != null) { if (padsTaken) return false; continue; }
                return false;
            }
            return true;
        };

        // 1) the row the design asks for (kept inside the walls), each portal nudged a little if needed.
        List<Vector3> spots = new List<Vector3>();
        float half = (count - 1) * rowGap / 2f;
        float cx = Mathf.Clamp(wanted.x, area.xMin + half, area.xMax - half);
        if (area.width < 2f * half) cx = area.center.x;
        float cy = Mathf.Clamp(wanted.y, area.yMin, area.yMax);
        for (int i = 0; i < count; i++)
        {
            Vector2 at = new Vector2(cx - half + i * rowGap, cy);
            Vector2? ok = null;
            for (int r = 0; r <= 4 && !ok.HasValue; r++)
            for (int k = 0; k < (r == 0 ? 1 : 8) && !ok.HasValue; k++)
            {
                Vector2 p = at + (r == 0 ? Vector2.zero : new Vector2(Mathf.Cos(k * 0.785f), Mathf.Sin(k * 0.785f)) * r * 0.35f);
                if (good(p) && spots.TrueForAll(s => Vector2.Distance(s, p) >= spacing)) ok = p;
            }
            if (!ok.HasValue) { spots.Clear(); break; }
            spots.Add(ok.Value);
        }
        if (spots.Count == count) return spots;

        // 2) the closest good spots to the exit, anywhere in the room.
        List<Vector2> candidates = new List<Vector2>();
        for (float y = area.yMin; y <= area.yMax; y += 0.5f)
        for (float x = area.xMin; x <= area.xMax; x += 0.5f)
            if (good(new Vector2(x, y))) candidates.Add(new Vector2(x, y));
        candidates.Sort((a, b) => Vector2.SqrMagnitude(a - wanted).CompareTo(Vector2.SqrMagnitude(b - wanted)));
        foreach (Vector2 c in candidates)
        {
            if (spots.Count >= count) break;
            if (spots.TrueForAll(s => Vector2.Distance(s, c) >= spacing)) spots.Add(c);
        }
        // 3) nothing good at all (should not happen): fall back to the row so the run never gets stuck.
        for (int i = spots.Count; i < count; i++) spots.Add(new Vector3(cx - half + i * rowGap, cy, 0f));
        Debug.Log("[BlueprintBuilder] portals placed by search (design exit spot was blocked or wet).");
        return spots;
    }

    private static Vector2 CellCenter(Rect inside, int x, int y) =>
        new Vector2(inside.xMin + (x + 0.5f) * PathCell, inside.yMin + (y + 0.5f) * PathCell);

    private static int CellOf(Rect inside, int w, int h, Vector2 p)
    {
        int x = Mathf.Clamp(Mathf.FloorToInt((p.x - inside.xMin) / PathCell), 0, w - 1);
        int y = Mathf.Clamp(Mathf.FloorToInt((p.y - inside.yMin) / PathCell), 0, h - 1);
        return y * w + x;
    }

    private static bool BlockedAt(Vector2 c, List<Rect> obstacles)
    {
        foreach (Rect r in obstacles)
            if (c.x > r.xMin - HeroRadius && c.x < r.xMax + HeroRadius && c.y > r.yMin - HeroRadius && c.y < r.yMax + HeroRadius) return true;
        return false;
    }

    // The free cell closest to a point (within ~1.2 units), or -1.
    private static int NearestFree(Rect inside, int w, int h, bool[] blocked, Vector2 p)
    {
        int center = CellOf(inside, w, h, p);
        int cx = center % w, cy = center / w, best = -1;
        float bestD = float.MaxValue;
        for (int dy = -5; dy <= 5; dy++)
        for (int dx = -5; dx <= 5; dx++)
        {
            int x = cx + dx, y = cy + dy;
            if (x < 0 || y < 0 || x >= w || y >= h || blocked[y * w + x]) continue;
            float d = dx * dx + dy * dy;
            if (d < bestD) { bestD = d; best = y * w + x; }
        }
        return best;
    }

    private static bool[] Flood(int w, int h, bool[] blocked, int from)
    {
        bool[] seen = new bool[w * h];
        Queue<int> queue = new Queue<int>();
        seen[from] = true;
        queue.Enqueue(from);
        while (queue.Count > 0)
        {
            int c = queue.Dequeue();
            int x = c % w, y = c / w;
            if (x > 0) Visit(c - 1);
            if (x < w - 1) Visit(c + 1);
            if (y > 0) Visit(c - w);
            if (y < h - 1) Visit(c + w);
        }
        return seen;

        void Visit(int n)
        {
            if (seen[n] || blocked[n]) return;
            seen[n] = true;
            queue.Enqueue(n);
        }
    }

    // Simple Dijkstra with a bucket queue (costs are 1 or 40).
    private static List<int> CheapestPath(int w, int h, bool[] blocked, int from, int goal)
    {
        int n = w * h;
        int[] cost = new int[n], prev = new int[n];
        for (int i = 0; i < n; i++) { cost[i] = int.MaxValue; prev[i] = -1; }
        SortedDictionary<int, Queue<int>> open = new SortedDictionary<int, Queue<int>>();
        cost[from] = 0;
        Push(0, from);
        while (open.Count > 0)
        {
            int key = 0;
            foreach (int k in open.Keys) { key = k; break; }
            Queue<int> bucket = open[key];
            int c = bucket.Dequeue();
            if (bucket.Count == 0) open.Remove(key);
            if (key > cost[c]) continue;
            if (c == goal) break;
            int x = c % w, y = c / w;
            if (x > 0) Relax(c, c - 1);
            if (x < w - 1) Relax(c, c + 1);
            if (y > 0) Relax(c, c - w);
            if (y < h - 1) Relax(c, c + w);
        }
        List<int> path = new List<int>();
        for (int c = goal; c >= 0; c = prev[c]) path.Add(c);
        path.Reverse();
        return path;

        void Push(int k, int cell)
        {
            if (!open.TryGetValue(k, out Queue<int> q)) { q = new Queue<int>(); open[k] = q; }
            q.Enqueue(cell);
        }
        void Relax(int a, int b)
        {
            int step = blocked[b] ? 40 : 1;
            if (cost[a] + step >= cost[b]) return;
            cost[b] = cost[a] + step;
            prev[b] = a;
            Push(cost[b], b);
        }
    }

    // Takes an obstacle base out: the hero's physics box and the monsters' rect.
    private static void OpenObstacle(Rect rect)
    {
        RoomArea.RemoveObstacle(rect);
        foreach (Collider2D col in Physics2D.OverlapPointAll(rect.center))
        {
            if (col.isTrigger || !(col is BoxCollider2D)) continue;
            Bounds bb = col.bounds;
            if (Mathf.Abs(bb.size.x - rect.width) < 0.15f && Mathf.Abs(bb.size.y - rect.height) < 0.15f) col.enabled = false;
        }
    }

    private static void Place(BlueprintPiece piece, GameObject prefab, Vector3 basePoint, Color tint, List<GameObject> objects, Rect inside)
    {
        GameObject prop = Object.Instantiate(prefab, basePoint, Quaternion.identity);
        prop.name = prefab.name;

        // Size it like the design, then stand its picture's bottom on the point.
        Bounds b = Visible(prop);
        float k = b.size.y > 0.01f ? RoomKit.Height(piece.kind) * piece.scale / b.size.y : 1f;
        prop.transform.localScale = Vector3.Scale(prop.transform.localScale, new Vector3(k, k, 1f));
        if (Random.value < 0.5f && piece.kind != PieceKind.Chest && piece.kind != PieceKind.Idol && piece.kind != PieceKind.Altar)
        {
            Vector3 s = prop.transform.localScale;
            prop.transform.localScale = new Vector3(-s.x, s.y, s.z);
        }
        b = Visible(prop);
        prop.transform.position += new Vector3(basePoint.x - b.center.x, basePoint.y - b.min.y, 0f);
        b = Visible(prop);
        KeepInside(prop, ref b, inside);

        foreach (SpriteRenderer sr in prop.GetComponentsInChildren<SpriteRenderer>())
            if (sr.sharedMaterial == null || !sr.sharedMaterial.name.Contains("Unlit")) sr.color *= tint;

        // Pressure plates lie flat on the ground and fire darts from the side walls.
        if (piece.kind == PieceKind.PressurePlate)
        {
            foreach (SpriteRenderer sr in prop.GetComponentsInChildren<SpriteRenderer>()) sr.sortingOrder = -1;
            BoxCollider2D pad = prop.AddComponent<BoxCollider2D>();
            pad.isTrigger = true;
            pad.offset = (Vector2)prop.transform.InverseTransformPoint(b.center);
            pad.size = new Vector2(b.size.x * 0.8f / Mathf.Abs(prop.transform.lossyScale.x), b.size.y * 0.8f / Mathf.Abs(prop.transform.lossyScale.y));
            PressurePlate plate = prop.AddComponent<PressurePlate>();
            plate.leftWall = inside.xMin + 0.1f;
            plate.rightWall = inside.xMax - 0.1f;
            objects.Add(prop);
            return;
        }

        // Graves are holes in the ground: flat.
        if (piece.kind == PieceKind.OpenGrave || piece.kind == PieceKind.FreshGrave)
        {
            foreach (SpriteRenderer sr in prop.GetComponentsInChildren<SpriteRenderer>()) sr.sortingOrder = -1;
            if (piece.kind == PieceKind.OpenGrave) OpenGrave.Setup(prop, b); else FreshGrave.Setup(prop, b);
            objects.Add(prop);
            return;
        }

        // Pustule pods: soft, you walk into them (and they pop).
        if (piece.kind == PieceKind.PustulePod)
        {
            PustulePod.Setup(prop, b);
            objects.Add(prop);
            return;
        }

        // Frozen victims lie on the floor in their ice: walk over them, hit them to shatter.
        if (piece.kind == PieceKind.FrozenVictim)
        {
            foreach (SpriteRenderer sr in prop.GetComponentsInChildren<SpriteRenderer>()) sr.sortingOrder = -1;
            FrozenVictim.Setup(prop, b);
            objects.Add(prop);
            return;
        }

        // Summoning circles are painted on the floor.
        if (piece.kind == PieceKind.SummonCircle)
        {
            foreach (SpriteRenderer sr in prop.GetComponentsInChildren<SpriteRenderer>()) sr.sortingOrder = -1;
            SummoningCircle.Setup(prop, b);
            objects.Add(prop);
            return;
        }

        // Stepping stones lie flat in the water: you walk over them.
        if (piece.kind == PieceKind.SteppingStone)
        {
            foreach (SpriteRenderer sr in prop.GetComponentsInChildren<SpriteRenderer>()) sr.sortingOrder = -1;
            objects.Add(prop);
            return;
        }

        GameObject holder = DepthSort.WrapProp(prop, b);
        objects.Add(holder);

        switch (piece.kind)
        {
            case PieceKind.Roots:
                SnareRoots.Setup(holder, b);
                return;                                   // walk-in trap, not an obstacle
            case PieceKind.DragonBones:
                DragonBones.Setup(holder, b);
                return;                                   // flat until EARTH raises them
            case PieceKind.Hands:
                return;                                   // decor: walk through
            case PieceKind.Lantern:
                GraveLantern.Setup(holder, b);
                return;                                   // thin post: walk past it
            case PieceKind.Herb:
                HealingHerb.Setup(holder, b);
                return;                                   // walk on it
            case PieceKind.Flower:
            case PieceKind.Chanterelle:
            case PieceKind.Fern:
            case PieceKind.SmallCrystal:
                return;                                   // small ground plants: walk through
        }

        float widthShare = piece.kind == PieceKind.Rock || piece.kind == PieceKind.Chest || piece.kind == PieceKind.Crystal
                           || piece.kind == PieceKind.Sarcophagus || piece.kind == PieceKind.BonePile || piece.kind == PieceKind.FrostCrystal || piece.kind == PieceKind.Pylon
                           || piece.kind == PieceKind.Mimic || piece.kind == PieceKind.SpiderEggs || piece.kind == PieceKind.OreVein ? 0.75f
                         : piece.kind == PieceKind.Prop || piece.kind == PieceKind.Stall ? 0.65f
                         : piece.kind == PieceKind.Pillar || piece.kind == PieceKind.Idol || piece.kind == PieceKind.Pedestal
                           || piece.kind == PieceKind.Statue ? 0.6f
                         : piece.kind == PieceKind.PollenFlower ? 0.7f
                         : piece.kind == PieceKind.DryBrush || piece.kind == PieceKind.Bush || piece.kind == PieceKind.BerryBush
                           || piece.kind == PieceKind.SpikyPlant ? 0.7f : 0.35f;   // trees: just the trunk
        DecorLayout.Solid(holder, b, widthShare);

        switch (piece.kind)
        {
            case PieceKind.Rock:
            case PieceKind.Pillar:
            case PieceKind.Statue:
                Cover.Setup(holder, b);
                break;
            case PieceKind.DryBrush:
                DryBrush.Setup(holder, b);
                break;
            case PieceKind.Chest:
                LootChest.Setup(holder, b);
                break;
            case PieceKind.Pedestal:
                LootChest.Setup(holder, b).goldOnly = true;
                break;
            case PieceKind.Mimic:
                LootChest.Setup(holder, b).mimic = true;
                break;
            case PieceKind.SpiderEggs:
                SpiderEggs.Setup(holder, b);
                break;
            case PieceKind.OreVein:
                OreVein.Setup(holder, b);
                break;
            case PieceKind.FireVent:
                FireVent.Setup(holder, b);
                break;
            case PieceKind.Altar:
                BuffIdol.Setup(holder, b);
                break;
            case PieceKind.FrostCrystal:
                Cover.Setup(holder, b);
                FrostCrystal.Setup(holder, b);
                break;
            case PieceKind.Brazier:
            case PieceKind.GateShrine:
                BuffIdol.Setup(holder, b);
                break;
            case PieceKind.Womb:
                CursedWomb.Setup(holder, b);
                break;
            case PieceKind.Throne:
                BuffIdol.Setup(holder, b);
                break;
            case PieceKind.VampireCoffin:
                OpenGrave.Setup(holder, b);
                OpenGrave nest = holder.GetComponent<OpenGrave>();
                nest.interval = 10f;
                nest.maxRisen = 3;
                break;
            case PieceKind.Pylon:
                Cover.Setup(holder, b);
                FrostCrystal.Setup(holder, b);
                holder.GetComponent<FrostCrystal>().reach = 40f;   // every pylon in the room
                break;
            case PieceKind.Sarcophagus:
                Cover.Setup(holder, b);
                Sarcophagus.Setup(holder, b);
                break;
            case PieceKind.BonePile:
                Cover.Setup(holder, b);
                BonePile.Setup(holder, b);
                break;
            case PieceKind.FireTotem:
                FireTotem.Setup(holder, b);
                Cover.Setup(holder, b);
                break;
            case PieceKind.Stall:
                break;   // furniture only: the shop lives in the SHRINE side room (user's call, 2026-12-12)
            case PieceKind.Crystal:
                Cover.Setup(holder, b);
                CrystalCover.Setup(holder, b);
                break;
            case PieceKind.LuminousTree:
                LuminousTree.Setup(holder, b);
                break;
            case PieceKind.PollenFlower:
                PollenFlower.Setup(holder, b);
                break;
            case PieceKind.Idol:
                BuffIdol.Setup(holder, b);
                break;
        }
    }

    // Props never poke out through the walls: the picture stays between the side walls, above the bottom wall
    // and (2026-12-13, user: "obstacles outside the map") at most a hair over the top wall's face.
    // Too big to fit -> shrink a little (down to 75%) first, then slide in.
    private const float WallThickness = 0.3f;   // how far a top-row picture may overlap the top wall
    private const float Gap = 0.15f;

    private static void KeepInside(GameObject prop, ref Bounds b, Rect inside)
    {
        float maxWidth = inside.width - Gap * 2f;
        float maxHeight = inside.height + WallThickness - Gap * 2f;
        float topLimit = inside.yMax + WallThickness - Gap;

        // How much smaller it must be to fit where it stands (base kept where the design put it).
        float baseY = Mathf.Max(b.min.y, inside.yMin + Gap);
        float fit = 1f;
        if (b.size.y > 0.01f) fit = Mathf.Min(fit, (topLimit - baseY) / b.size.y);
        if (b.size.x > 0.01f) fit = Mathf.Min(fit, maxWidth / b.size.x);
        if (b.size.y > 0.01f) fit = Mathf.Min(fit, maxHeight / b.size.y);
        // Props standing right under the top wall (the tree line) may shrink more, so they don't get pushed
        // deep into the room.
        float minFit = baseY > inside.yMax - 1.5f ? 0.5f : 0.75f;
        fit = Mathf.Clamp(fit, minFit, 1f);
        if (fit < 0.999f)
        {
            Vector3 anchor = new Vector3(b.center.x, b.min.y, 0f);
            prop.transform.localScale = Vector3.Scale(prop.transform.localScale, new Vector3(fit, fit, 1f));
            b = Visible(prop);
            prop.transform.position += anchor - new Vector3(b.center.x, b.min.y, 0f);
            b = Visible(prop);
        }

        Vector3 shift = Vector3.zero;
        if (b.min.x < inside.xMin + Gap) shift.x = inside.xMin + Gap - b.min.x;
        else if (b.max.x > inside.xMax - Gap) shift.x = inside.xMax - Gap - b.max.x;
        if (b.min.y < inside.yMin + Gap) shift.y = inside.yMin + Gap - b.min.y;
        else if (b.max.y > topLimit) shift.y = topLimit - b.max.y;
        if (shift != Vector3.zero)
        {
            prop.transform.position += shift;
            b = Visible(prop);
        }
    }

    // A bridge typed in from the design sheet can stop short of the bank (or sit off-centre), leaving water,
    // a pit or lava at its ends: nobody could step off it. Grow each end until it rests on dry ground
    // (+0.35u onto the bank), up to 5u per end; the centre moves so both ends land.
    private static void FitBridge(WaterArt water, ref Vector3 center, ref float length, bool upDown)
    {
        Vector2 axis = upDown ? Vector2.up : Vector2.right;
        Vector2 side = upDown ? Vector2.right : Vector2.up;
        Vector2 c = center;
        float half = length / 2f;
        bool Wet(Vector2 p) => water.Has(p) || water.Has(p + side * 0.55f) || water.Has(p - side * 0.55f);
        float End(float sign)
        {
            float t = half;
            // Already resting on land? Trim nothing; else walk out until dry.
            float limit = half + 5f;
            while (t < limit && Wet(c + axis * sign * t)) t += 0.1f;
            return Mathf.Min(limit, t + (t > half ? 0.35f : 0f));
        }
        float plus = End(1f), minus = End(-1f);
        if (Mathf.Approximately(plus + minus, length)) return;
        length = plus + minus;
        c += axis * (plus - minus) / 2f;
        center = new Vector3(c.x, c.y, center.z);
        if (plus >= half + 5f && minus >= half + 5f) Debug.Log("[BlueprintBuilder] bridge at " + center + " never reached a bank");
    }

    private static void MakeBridge(Sprite sprite, Vector3 center, float length, bool upDown, List<GameObject> objects)
    {
        if (sprite == null) return;
        GameObject bridge = new GameObject("Bridge");
        bridge.transform.position = center;
        if (upDown) bridge.transform.rotation = Quaternion.Euler(0f, 0f, 90f);   // planks run up the screen
        SpriteRenderer sr = bridge.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = -2;          // over the water (-3), under everything standing
        Vector2 size = sprite.bounds.size;
        float sx = size.x > 0f ? length / size.x : 1f;
        float sy = size.y > 0f ? 1.6f / size.y : 1f;
        bridge.transform.localScale = new Vector3(sx, sy, 1f);
        objects.Add(bridge);
    }

    // A glowing rune ring on the ground (idol circles). Drawn here so no demon-skull circle art is needed.
    private static void MakeMagicCircle(Vector3 center, List<GameObject> objects)
    {
        const int size = 48;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        Color clear = new Color(0f, 0f, 0f, 0f), line = new Color(0.55f, 0.95f, 1f, 0.9f), soft = new Color(0.35f, 0.8f, 0.95f, 0.35f);
        float c = (size - 1) / 2f;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx = x - c, dy = y - c, r = Mathf.Sqrt(dx * dx + dy * dy);
            float a = Mathf.Atan2(dy, dx);
            Color col = clear;
            if (Mathf.Abs(r - 22f) < 0.8f || Mathf.Abs(r - 15f) < 0.7f) col = line;            // two rings
            else if (r < 22f && r > 15f && Mathf.Abs(Mathf.Sin(a * 6f)) < 0.12f) col = line;   // rune ticks
            else if (r < 15f && Mathf.Abs(Mathf.Sin(a * 3f)) < 0.05f) col = soft;               // star lines
            else if (r < 22f) col = new Color(0.3f, 0.75f, 0.9f, 0.08f);
            texture.SetPixel(x, y, col);
        }
        texture.Apply();
        GameObject circle = new GameObject("MagicCircle");
        circle.transform.position = center;
        circle.transform.localScale = new Vector3(1f, 0.55f, 1f);       // lying flat
        SpriteRenderer sr = circle.AddComponent<SpriteRenderer>();
        sr.sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 16f);
        sr.sortingOrder = -1;
        circle.AddComponent<SpinSlowly>();
        objects.Add(circle);
    }

    // Set by RoomManager: the castle stairs etc. and the stage number (theme colours).
    public static StageArt Art;
    public static float RoomWallThickness = 1f;      // RoomManager.wallThickness
    public static Vector2? LandingTopCenter;         // set when the room got a portal room (RoomManager opens the top wall there)
    public static int Stage = 1;
    public static Material Glow;

    // The way out: stone stairs climbing up through the top wall under an arch, a themed crystal on each
    // side. The room's portal pads sit at the foot of the stairs (PortalSpots starts at the exit).
    // Without the castle art it falls back to the old dark opening.
    private static void MakeDoorway(Vector3 bottomCenter, List<GameObject> objects)
    {
        if (Art != null && Art.stairs != null)
        {
            Color stone = StageTheme.Stone(Stage), glow = StageTheme.Glow(Stage);
            Vector3 foot = bottomCenter + new Vector3(0f, -0.35f, 0f);
            if (Art.arch != null) StageTheme.Place("StairsArch", Art.arch, foot + new Vector3(0f, 1.1f, 0f), 3.3f, stone * 0.85f, 1, objects);
            StageTheme.Place("Stairs", Art.stairs, foot, 2.6f, stone, 2, objects);
            if (Art.crystal != null)
            {
                StageTheme.Place("StairsCrystalL", Art.crystal, foot + new Vector3(-1.9f, 0.2f, 0f), 0.9f, glow, 2, objects, Glow);
                StageTheme.Place("StairsCrystalR", Art.crystal, foot + new Vector3(1.9f, 0.2f, 0f), 0.9f, glow, 2, objects, Glow);
            }
            return;
        }

        const int w = 16, h = 16;
        Texture2D texture = new Texture2D(w, h, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            float t = y / (float)(h - 1);            // 0 bottom .. 1 top
            Color c = Color.Lerp(new Color(0.42f, 0.3f, 0.18f, 1f), new Color(0.02f, 0.02f, 0.03f, 1f), Mathf.Clamp01(t * 1.6f));
            texture.SetPixel(x, y, c);
        }
        texture.Apply();
        GameObject door = new GameObject("Doorway");
        door.transform.position = bottomCenter;
        SpriteRenderer sr = door.AddComponent<SpriteRenderer>();
        sr.sprite = Sprite.Create(texture, new Rect(0, 0, w, h), new Vector2(0.5f, 0f), 16f);
        sr.sortingOrder = 1;
        door.transform.localScale = new Vector3(3f, 2.2f, 1f);
        objects.Add(door);
    }

    private static Bounds Visible(GameObject obj)
    {
        SpriteRenderer[] renderers = obj.GetComponentsInChildren<SpriteRenderer>();
        if (renderers.Length == 0) return new Bounds(obj.transform.position, Vector3.one * 0.5f);
        Bounds b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
        return b;
    }
}

// Turns the magic circle very slowly and makes it breathe.
public class SpinSlowly : MonoBehaviour
{
    private SpriteRenderer sr;
    void Start() { sr = GetComponent<SpriteRenderer>(); }
    void Update()
    {
        if (sr != null) sr.color = new Color(1f, 1f, 1f, 0.65f + 0.35f * Mathf.Sin(Time.time * 2f));
    }
}

// Marks an alchemist stall; RoomManager turns it into a shop counter.
public class AlchemistStall : MonoBehaviour { }
