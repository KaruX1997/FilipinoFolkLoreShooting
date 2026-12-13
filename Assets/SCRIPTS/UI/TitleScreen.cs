using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Title screen (user 2026-12-14): "Kris & Curse!!!" in a haunted castle hall, built in code from the
// project's own sprites - no scene wiring:
//   background  = the Dracula's Castle stage painting (RoomManager.stageMapSprites), slowly drifting,
//                 under a violet -> blood-red gradient and side vignettes
//   castle hall = ashlar wall band (campTiles), stained-glass windows, red tapestries, wall candles,
//                 carved columns, gargoyles, braziers, floating crystals (castle pack props in campKit)
//   folklore    = the Aswang and the Bakunawa (their boss idle frames) as dark shapes behind the columns,
//                 each on a stage-clear ribbon name plate; the gold-rimmed crimson title plate and a
//                 purple ribbon "MGA ALAMAT NG SUMPA"
//   heroes      = the 3 hero portraits on the floor, locked ones as dark shapes with "STAGE 5 / 8"
//   menu        = PLAY (Enter/Space), HOW TO PLAY, MUSIC / SOUND, QUIT
// Shown once per Play session by CharacterSelectManager.Start (not after a retry or NEW RUN reload).
// The game is paused while it is up; everything animates in real time.
public class TitleScreen : MonoBehaviour
{
    public static bool IsOpen { get; private set; }
    private static bool shownThisPlay;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() { IsOpen = false; shownThisPlay = false; }

    public static bool ShouldShow => !shownThisPlay && !StageRetry.Pending;

    // Pause menu MAIN MENU: show the title again after the reload.
    public static void ShowAgain() => shownThisPlay = false;

    private RoomManager rooms;
    private HeroHUD hud;
    private Transform root;
    private CanvasGroup group;
    private GameObject howTo;
    private RectTransform painting;
    private readonly List<RectTransform> bobbers = new List<RectTransform>();
    private readonly List<Image> flickers = new List<Image>();
    private readonly List<Mote> motes = new List<Mote>();
    private RectTransform titleBlock;
    private TextMeshProUGUI prompt;
    private bool closing;
    private float savedTimeScale = 1f;

    private class Mote { public RectTransform rt; public Image img; public float speed, sway, phase, x; }

    private static readonly Color Crimson = new Color(0.62f, 0.1f, 0.12f, 1f);
    private static readonly Color Violet = new Color(0.36f, 0.16f, 0.5f, 1f);

    public static void Show(RoomManager rooms, HeroHUD hud)
    {
        shownThisPlay = true;
        TitleScreen screen = new GameObject("TitleScreen").AddComponent<TitleScreen>();
        screen.rooms = rooms;
        screen.hud = hud;
        screen.Build();
    }

    // ------------------------------------------------------------------ build

    private void Build()
    {
        IsOpen = true;
        savedTimeScale = Time.timeScale > 0f ? Time.timeScale : 1f;
        Time.timeScale = 0f;

        GameObject canvas = RoomIntro.NewScreenCanvas("TitleCanvas", 80);
        canvas.transform.SetParent(transform, false);
        canvas.AddComponent<GraphicRaycaster>();
        group = canvas.AddComponent<CanvasGroup>();
        root = canvas.transform;

        Image black = RoomIntro.NewImage("Black", root, null);
        black.color = Color.black;
        black.raycastTarget = true;   // blocks the hero cards behind
        RoomIntro.Stretch(black.rectTransform);

        BuildBackground();
        BuildHall();
        BuildMonsters();
        BuildTitle();
        BuildMenu();
        BuildHeroes();
        BuildMotes();

        prompt = UIKit.Text(root, StageRetry.HasDiskSave && StageRetry.DiskStage > 0 ? "PRESS  ENTER  TO  CONTINUE" : "PRESS  ENTER  TO  PLAY", UIKit.Cream, 15f, new Vector2(-470f, -338f), new Vector2(300f, 22f));
        UIKit.Text(root, "Chapter 1  ·  12 Stages", UIKit.Muted, 13f, new Vector2(500f, -338f), new Vector2(240f, 20f));

        GameAudio.ForTitle();
        StartCoroutine(FadeIn());
    }

    private void BuildBackground()
    {
        Sprite map = Pick(rooms != null ? rooms.stageMapSprites : null, 10);
        if (map != null)
        {
            Image img = RoomIntro.NewImage("Painting", root, map);
            img.color = new Color(0.5f, 0.42f, 0.56f, 1f);
            float aspect = map.rect.width / map.rect.height;
            float h = 800f, w = Mathf.Max(1400f, h * aspect);
            RoomIntro.Place(img.rectTransform, Vector2.zero, new Vector2(w, w / aspect));
            painting = img.rectTransform;
        }

        // Violet sky -> blood-red floor, then dark sides.
        Full(UIKit.Gradient(new Color(0.16f, 0.05f, 0.26f, 0.72f), new Color(0.2f, 0.02f, 0.05f, 0.9f), false, 1f));
        Side(-1); Side(1);
    }

    private void BuildHall()
    {
        // Ashlar wall band along the top.
        Sprite wall = rooms != null ? rooms.CampTile("Wall_Ashlar") : null;
        if (wall != null)
        {
            float h = 200f, w = h * wall.rect.width / wall.rect.height;
            for (float x = -700f; x < 700f + w; x += w - 1f)
            {
                Image tile = RoomIntro.NewImage("Wall", root, wall);
                tile.color = new Color(0.42f, 0.34f, 0.5f, 1f);
                RoomIntro.Place(tile.rectTransform, new Vector2(x, 262f), new Vector2(w, h));
            }
        }
        UIKit.GradientBox(root, new Vector2(0f, 120f), new Vector2(1400f, 100f), new Color(0f, 0f, 0f, 0.65f), new Color(0f, 0f, 0f, 0f), false, 1f);
        UIKit.GradientBox(root, new Vector2(0f, 162f), new Vector2(1300f, 6f), UIKit.Alpha(UIKit.Gold, 0.15f), UIKit.Alpha(UIKit.Gold, 0.15f), true, 1f);

        // Stained-glass windows with coloured light.
        foreach (float x in new[] { -440f, 440f })
        {
            UIKit.Glow(root, new Vector2(x, 262f), new Vector2(230f, 270f), new Color(0.55f, 0.35f, 1f, 0.35f));
            Prop("Deco_DncastleThroneHallWindowStainedGlassArch01", new Vector2(x, 268f), 118f, Color.white);
        }
        // Red tapestries.
        foreach (float x in new[] { -190f, 190f })
            Prop("Deco_DncastleThroneHallTapestryWallBlank01", new Vector2(x, 262f), 110f, new Color(0.85f, 0.3f, 0.32f, 1f));
        // Wall candles that flicker.
        foreach (float x in new[] { -540f, -300f, 300f, 540f })
        {
            flickers.Add(UIKit.Glow(root, new Vector2(x, 238f), new Vector2(120f, 120f), new Color(1f, 0.62f, 0.25f, 0.5f)));
            Prop("Deco_DncastleDungeonCellsSconceIronDrippingCandle01", new Vector2(x, 232f), 46f, Color.white);
        }

        // Castle floor at the bottom.
        Sprite floor = rooms != null ? rooms.CampTile("Floor_MarbleChecker") : null;
        if (floor != null)
        {
            float s = 96f;
            for (float x = -700f; x < 700f; x += s)
                for (float y = -312f; y > -420f; y -= s)
                {
                    Image tile = RoomIntro.NewImage("Floor", root, floor);
                    tile.color = new Color(0.36f, 0.27f, 0.36f, 1f);
                    RoomIntro.Place(tile.rectTransform, new Vector2(x, y), new Vector2(s, s));
                }
        }
        UIKit.GradientBox(root, new Vector2(0f, -250f), new Vector2(1400f, 90f), new Color(0.1f, 0.02f, 0.06f, 0f), new Color(0.1f, 0.02f, 0.06f, 0.85f), false, 1f);
        // A royal runner leading to the title.
        Prop("Deco_DncastleThroneHallRugRoyalRunner01", new Vector2(0f, -330f), 150f, new Color(0.9f, 0.7f, 0.7f, 1f));

        // Carved columns + gargoyles + braziers.
        foreach (float side in new[] { -1f, 1f })
        {
            Prop("Deco_DncastleThroneHallColumnStoneCarved01", new Vector2(side * 600f, -60f), 120f, new Color(0.62f, 0.55f, 0.68f, 1f), 560f);
            Image g = Prop("Deco_DncastleCryptGraveyardPlinthGargoyleStatue01", new Vector2(side * 478f, -218f), 150f, new Color(0.7f, 0.64f, 0.75f, 1f));
            if (g != null && side > 0) g.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
            flickers.Add(UIKit.Glow(root, new Vector2(side * 350f, -230f), new Vector2(170f, 170f), new Color(0.4f, 0.6f, 1f, 0.45f)));
            Prop("Deco_DncastleWizardAlchemyBrazierArcaneBlueFlame01", new Vector2(side * 350f, -250f), 70f, Color.white);
        }
    }

    // The Aswang and the Bakunawa watching from the dark, each with a ribbon name plate.
    private void BuildMonsters()
    {
        Monster("Dracula", -1f, "ASWANG", Pick(rooms != null ? rooms.stageClearRibbons : null, 2));
        Monster("RedDragon", 1f, "BAKUNAWA", Pick(rooms != null ? rooms.stageClearRibbons : null, 4));
    }

    private void Monster(string key, float side, string label, Sprite ribbon)
    {
        Sprite frame = BossFrame(key);
        Vector2 at = new Vector2(side * 410f, 20f);
        UIKit.Glow(root, at, new Vector2(420f, 420f), new Color(0.5f, 0.05f, 0.12f, 0.35f));
        if (frame != null)
        {
            Image img = UIKit.Picture(root, frame, at, new Vector2(330f, 330f));
            img.color = new Color(0.22f, 0.08f, 0.26f, 0.92f);
            if (side > 0) img.rectTransform.localScale = new Vector3(-1f, 1f, 1f);
            bobbers.Add(img.rectTransform);
        }
        if (ribbon != null)
        {
            Image plate = UIKit.Picture(root, ribbon, at + new Vector2(0f, -150f), new Vector2(230f, 70f));
            plate.preserveAspect = false;
            plate.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -side * 4f);
            TextMeshProUGUI t = UIKit.Text(plate.transform, label, Color.white, 22f, new Vector2(0f, 4f), new Vector2(200f, 34f));
            t.outlineWidth = 0.2f; t.outlineColor = new Color32(30, 10, 20, 255);
        }
    }

    private void BuildTitle()
    {
        GameObject block = new GameObject("TitleBlock", typeof(RectTransform));
        block.transform.SetParent(root, false);
        titleBlock = (RectTransform)block.transform;
        RoomIntro.Place(titleBlock, new Vector2(0f, 168f), new Vector2(760f, 240f));
        Transform t = titleBlock;

        UIKit.Glow(t, new Vector2(0f, 10f), new Vector2(980f, 420f), new Color(0.85f, 0.15f, 0.2f, 0.4f));

        UIKit.GradientBox(t, new Vector2(0f, 30f), new Vector2(720f, 128f), Crimson, new Color(0.16f, 0.02f, 0.06f, 1f), false, 20f);
        UIKit.GradientBox(t, new Vector2(0f, 78f), new Vector2(704f, 30f), new Color(1f, 1f, 1f, 0.22f), new Color(1f, 1f, 1f, 0f), false, 14f);
        UIKit.Sliced("TitleRim", t, UIKit.Rim, new Vector2(0f, 30f), new Vector2(730f, 138f), UIKit.Gold);
        UIKit.GradientBox(t, new Vector2(-250f, 30f), new Vector2(200f, 4f), UIKit.Alpha(UIKit.Gold, 0f), UIKit.Gold, true, 1f);

        TextMeshProUGUI title = UIKit.Text(t, "KRIS & CURSE!!!", Color.white, 84f, new Vector2(0f, 34f), new Vector2(690f, 110f));
        title.enableVertexGradient = true;
        title.colorGradient = new VertexGradient(new Color(1f, 0.95f, 0.7f), new Color(1f, 0.95f, 0.7f), new Color(0.95f, 0.6f, 0.2f), new Color(0.95f, 0.6f, 0.2f));
        title.outlineWidth = 0.22f;
        title.outlineColor = new Color32(45, 8, 12, 255);
        title.characterSpacing = 4f;

        Sprite ribbon = Pick(rooms != null ? rooms.stageClearRibbons : null, 3);
        if (ribbon != null)
        {
            Image r = UIKit.Picture(t, ribbon, new Vector2(0f, -60f), new Vector2(560f, 82f));
            r.preserveAspect = false;
        }
        else UIKit.GradientBox(t, new Vector2(0f, -60f), new Vector2(520f, 56f), Violet, UIKit.Dim(Violet, 0.4f), true, 12f);
        TextMeshProUGUI sub = UIKit.Text(t, "MGA ALAMAT NG SUMPA", Color.white, 26f, new Vector2(0f, -56f), new Vector2(440f, 36f));
        sub.characterSpacing = 6f;
        sub.outlineWidth = 0.2f; sub.outlineColor = new Color32(30, 8, 40, 255);
        UIKit.Text(t, "A Filipino Folklore Bullet-Hell Roguelike", UIKit.Cream, 17f, new Vector2(0f, -110f), new Vector2(560f, 24f));

        // Floating crystals beside the title.
        foreach (float side in new[] { -1f, 1f })
        {
            Vector2 at = new Vector2(side * 440f, -50f);
            UIKit.Glow(t, at, new Vector2(150f, 150f), new Color(0.9f, 0.3f, 0.5f, 0.5f));
            Image c = Prop("Deco_DncastleWizardAlchemyCrystalFloatingGlow01", at, 64f, new Color(1f, 0.55f, 0.7f, 1f), 0f, t);
            if (c != null) bobbers.Add(c.rectTransform);
        }
    }

    private void BuildMenu()
    {
        bool saved = StageRetry.HasDiskSave && StageRetry.DiskStage > 0;
        // With a saved run the column gets one more button, so everything is a bit tighter.
        Vector2 big = new Vector2(340f, saved ? 50f : 56f), size = new Vector2(320f, saved ? 42f : 46f);
        float y = saved ? -10f : -32f, gap = saved ? 50f : 54f;
        UIKit.Glow(root, new Vector2(0f, y), new Vector2(480f, 130f), new Color(1f, 0.4f, 0.3f, 0.35f));
        if (saved)
        {
            // CONTINUE (a saved run, Room/StageRetry): back to the camp of the stage you saved at.
            string who = HeroUnlocks.Name(StageRetry.DiskHero).ToUpper();
            UIKit.Button(root, "CONTINUE  ·  STAGE " + StageRetry.DiskStage + "  ·  " + who, new Vector2(0f, y), big,
                         new Color(0.2f, 0.55f, 0.3f, 1f), Continue, 20f);
            y -= 56f;
            UIKit.Button(root, "NEW GAME", new Vector2(0f, y), size, new Color(0.72f, 0.16f, 0.14f, 1f), Play, 20f); y -= gap;
        }
        else
        {
            UIKit.Button(root, "PLAY", new Vector2(0f, y), big, new Color(0.72f, 0.16f, 0.14f, 1f), Play, 26f); y -= 62f;
        }
        UIKit.Button(root, "HOW TO PLAY", new Vector2(0f, y), size, UIKit.Purple, OpenHowTo, 19f); y -= gap;
        Vector2 half = new Vector2(size.x / 2f - 5f, size.y);
        TextMeshProUGUI music = null, sound = null;
        music = UIKit.Button(root, MusicText(), new Vector2(-size.x / 4f - 2.5f, y), half, UIKit.Blue,
            () => { GameAudio.MusicOn = !GameAudio.MusicOn; GameAudio.ApplySettings(); music.text = MusicText(); }, 16f);
        sound = UIKit.Button(root, SoundText(), new Vector2(size.x / 4f + 2.5f, y), half, UIKit.Blue,
            () => { GameAudio.SoundOn = !GameAudio.SoundOn; sound.text = SoundText(); }, 16f);
        y -= gap;
        UIKit.Button(root, "QUIT", new Vector2(0f, y), size, UIKit.Stone, Quit, 19f);
    }

    // The 3 heroes on the floor; locked ones are dark shapes.
    private void BuildHeroes()
    {
        int[] order = { 1, 2, 3 };
        float[] xs = { -170f, 0f, 170f };
        for (int i = 0; i < order.Length; i++)
        {
            int hero = order[i];
            bool open = HeroUnlocks.IsUnlocked(hero);
            Vector2 at = new Vector2(xs[i], -292f);
            Color ring = open ? UIKit.Gold : new Color(0.4f, 0.32f, 0.42f, 1f);
            if (open) UIKit.Glow(root, at, new Vector2(120f, 120f), UIKit.Alpha(UIKit.Gold, 0.45f));
            UIKit.GradientBox(root, at, new Vector2(68f, 68f), open ? new Color(0.3f, 0.2f, 0.12f, 1f) : new Color(0.12f, 0.08f, 0.14f, 1f), new Color(0.06f, 0.03f, 0.05f, 1f), false, 10f);
            UIKit.Sliced("Ring", root, UIKit.Rim, at, new Vector2(74f, 74f), ring);
            Sprite face = hud != null && hud.heroes != null && hero - 1 < hud.heroes.Length && hud.heroes[hero - 1] != null ? hud.heroes[hero - 1].portrait : null;
            Image pic = UIKit.Picture(root, face, at, new Vector2(62f, 62f));
            if (!open) pic.color = new Color(0.05f, 0.03f, 0.07f, 0.95f);
            string name = HeroUnlocks.Name(hero).ToUpper();
            UIKit.Chip(root, open ? name : "STAGE " + HeroUnlocks.StageFor(hero), at + new Vector2(0f, -46f), new Vector2(96f, 20f),
                       open ? new Color(0.55f, 0.36f, 0.1f, 1f) : new Color(0.3f, 0.1f, 0.14f, 1f), 11f);
            if (!open) UIKit.Text(root, "?", new Color(0.8f, 0.7f, 0.9f, 0.8f), 30f, at, new Vector2(60f, 60f));
        }
    }

    private void BuildMotes()
    {
        Color[] colours = { new Color(1f, 0.55f, 0.2f, 0.8f), new Color(0.75f, 0.45f, 1f, 0.7f), new Color(0.5f, 0.9f, 1f, 0.6f), new Color(1f, 0.3f, 0.35f, 0.7f) };
        for (int i = 0; i < 34; i++)
        {
            float s = Random.Range(8f, 20f);
            Image img = UIKit.Glow(root, Vector2.zero, new Vector2(s, s), colours[i % colours.Length]);
            Mote m = new Mote { rt = img.rectTransform, img = img, speed = Random.Range(18f, 46f), sway = Random.Range(8f, 26f),
                                phase = Random.Range(0f, 6.28f), x = Random.Range(-660f, 660f) };
            m.rt.anchoredPosition = new Vector2(m.x, Random.Range(-380f, 380f));
            motes.Add(m);
        }
    }

    // ------------------------------------------------------------------ how to play

    private void OpenHowTo()
    {
        if (howTo != null) return;
        howTo = new GameObject("HowTo", typeof(RectTransform));
        howTo.transform.SetParent(root, false);
        RoomIntro.Stretch((RectTransform)howTo.transform);
        Transform t = howTo.transform;
        Image dim = UIKit.Shade(t, 0.75f);
        dim.raycastTarget = true;

        UIKit.Glow(t, Vector2.zero, new Vector2(900f, 640f), new Color(0.6f, 0.2f, 0.5f, 0.3f));
        UIKit.Panel(t, new Vector2(0f, -6f), new Vector2(820f, 600f));
        UIKit.GradientBox(t, new Vector2(0f, 262f), new Vector2(380f, 54f), Crimson, UIKit.Dim(Crimson, 0.35f), false, 12f);
        UIKit.Sliced("Rim", t, UIKit.Rim, new Vector2(0f, 262f), new Vector2(388f, 62f), UIKit.Gold);
        UIKit.Text(t, "HOW TO PLAY", Color.white, 30f, new Vector2(0f, 264f), new Vector2(360f, 44f));

        UIKit.Body(t,
            "<color=#F2C75C><b>THE GOAL</b></color>\n" +
            "Fight through 12 stages of Filipino folklore. Each stage: a Camp, fight rooms, one Elite and a Boss. " +
            "Beat all 12 bosses to become the Champion of Legends.\n\n" +
            "<color=#F2C75C><b>HEROES</b></color>\n" +
            "Start as <b>Pintados</b> the archer. Reach <b>Stage 5</b> to unlock <b>Bagani</b> the warrior, " +
            "and <b>Stage 8</b> to unlock <b>Babaylan</b> the healer-mage.\n\n" +
            "<color=#F2C75C><b>CONTROLS</b></color>\n" +
            "<b>WASD</b> walk   <b>SPACE</b> attack   <b>Q</b> / <b>E</b> skills   <b>1-4</b> potions\n" +
            "<b>I</b> gear   <b>B</b> magic book   <b>Esc</b> pause\n\n" +
            "<color=#F2C75C><b>TIPS</b></color>\n" +
            "Skills cost energy/mana: monsters drop energy bolts, belts and amulets refill it. " +
            "Gear comes from Elites, Bosses and chests; match its element to what the stage is weak to. " +
            "Died? Retry - you keep your gold and gear.",
            UIKit.Cream, 17f, new Vector2(0f, -10f), new Vector2(740f, 440f));

        UIKit.Button(t, "BACK  (Esc)", new Vector2(0f, -262f), new Vector2(240f, 44f), UIKit.Stone, CloseHowTo, 18f);
    }

    private void CloseHowTo()
    {
        if (howTo != null) Destroy(howTo);
        howTo = null;
    }

    // ------------------------------------------------------------------ run

    void Update()
    {
        float t = Time.unscaledTime;
        if (painting != null)
        {
            painting.anchoredPosition = new Vector2(Mathf.Sin(t * 0.07f) * 40f, Mathf.Sin(t * 0.05f) * 14f);
            painting.localScale = Vector3.one * (1.06f + Mathf.Sin(t * 0.09f) * 0.03f);
        }
        for (int i = 0; i < bobbers.Count; i++)
            if (bobbers[i] != null)
            {
                Vector3 s = bobbers[i].localScale;
                bobbers[i].localScale = new Vector3(Mathf.Sign(s.x) * (1f + Mathf.Sin(t * 1.3f + i) * 0.025f), 1f + Mathf.Sin(t * 1.3f + i) * 0.025f, 1f);
            }
        for (int i = 0; i < flickers.Count; i++)
            if (flickers[i] != null)
            {
                Color c = flickers[i].color;
                c.a = 0.32f + Mathf.PerlinNoise(t * 3f, i * 7.3f) * 0.3f;
                flickers[i].color = c;
            }
        foreach (Mote m in motes)
        {
            Vector2 p = m.rt.anchoredPosition;
            p.y += m.speed * Time.unscaledDeltaTime;
            if (p.y > 390f) { p.y = -390f; m.x = Random.Range(-660f, 660f); }
            p.x = m.x + Mathf.Sin(t * 0.8f + m.phase) * m.sway;
            m.rt.anchoredPosition = p;
            Color c = m.img.color; c.a = 0.35f + 0.35f * Mathf.Sin(t * 2f + m.phase); m.img.color = c;
        }
        if (titleBlock != null) titleBlock.localScale = Vector3.one * (1f + Mathf.Sin(t * 1.6f) * 0.012f);
        if (prompt != null) prompt.alpha = 0.45f + 0.55f * Mathf.Abs(Mathf.Sin(t * 2.2f));

        if (closing) return;
        if (howTo != null)
        {
            if (Input.GetKeyDown(KeyCode.Escape)) CloseHowTo();
            return;
        }
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
        {
            if (StageRetry.HasDiskSave && StageRetry.DiskStage > 0) Continue(); else Play();
        }
    }

    private void Continue()
    {
        if (closing || !StageRetry.LoadDisk()) return;
        StageRetry.Pending = true;   // CharacterSelectManager picks the saved hero, BeginRun goes to the camp
        Play();
    }

    private void Play()
    {
        if (closing) return;
        closing = true;
        GameAudio.Play(Sfx.Teleport, 0.7f, 1.1f, 0f);
        StartCoroutine(FadeOut());
    }

    private static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator FadeIn()
    {
        for (float k = 0f; k < 1f; k += Time.unscaledDeltaTime / 0.6f) { group.alpha = k; yield return null; }
        group.alpha = 1f;
    }

    private IEnumerator FadeOut()
    {
        for (float k = 1f; k > 0f; k -= Time.unscaledDeltaTime / 0.5f) { group.alpha = k; yield return null; }
        IsOpen = false;
        Time.timeScale = savedTimeScale;
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (IsOpen) { IsOpen = false; Time.timeScale = savedTimeScale; }
    }

    // ------------------------------------------------------------------ helpers

    private void Full(Sprite sprite)
    {
        Image img = RoomIntro.NewImage("Shade", root, sprite);
        img.type = Image.Type.Sliced;
        RoomIntro.Stretch(img.rectTransform);
    }

    private void Side(int side)
    {
        Color dark = new Color(0f, 0f, 0f, 0.85f), clear = new Color(0f, 0f, 0f, 0f);
        UIKit.GradientBox(root, new Vector2(side * 580f, 0f), new Vector2(300f, 900f), side < 0 ? dark : clear, side < 0 ? clear : dark, true, 1f);
    }

    // A castle prop picture from RoomManager.campKit, by prefab name. height 0 = from the width.
    private Image Prop(string prefabName, Vector2 at, float width, Color tint, float height = 0f, Transform parent = null)
    {
        GameObject prefab = rooms != null ? rooms.CampPrefab(prefabName) : null;
        SpriteRenderer sr = prefab != null ? prefab.GetComponentInChildren<SpriteRenderer>(true) : null;
        if (sr == null || sr.sprite == null) return null;
        Sprite s = sr.sprite;
        float h = height > 0f ? height : width * s.rect.height / s.rect.width;
        float w = height > 0f ? h * s.rect.width / s.rect.height : width;
        Image img = UIKit.Picture(parent != null ? parent : root, s, at, new Vector2(w, h));
        img.color = tint;
        return img;
    }

    private Sprite BossFrame(string key)
    {
        if (rooms == null || rooms.dungeons == null) return null;
        foreach (DungeonConfig d in rooms.dungeons)
        {
            if (d == null || d.bossPrefab == null || !d.bossPrefab.name.Contains(key)) continue;
            EnemySpriteAnimator look = d.bossPrefab.GetComponentInChildren<EnemySpriteAnimator>(true);
            if (look != null && look.idleFrames != null && look.idleFrames.Length > 0) return look.idleFrames[0];
            SpriteRenderer sr = d.bossPrefab.GetComponentInChildren<SpriteRenderer>(true);
            return sr != null ? sr.sprite : null;
        }
        return null;
    }

    private static Sprite Pick(Sprite[] list, int index) => list != null && index < list.Length ? list[index] : null;

    private static string MusicText() => "MUSIC: " + (GameAudio.MusicOn ? "ON" : "OFF");
    private static string SoundText() => "SOUND: " + (GameAudio.SoundOn ? "ON" : "OFF");
}
