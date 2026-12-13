using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The Stage Gate pop-up (opened by walking into the gate in a start room). Lists every
// stage of the game plan. Built stages have four buttons:
//   START = the stage's safe start room, FIGHT / ELITE / BOSS = straight into that room,
// so you can look at a stage's map and monsters without playing from stage 1.
// Stages that aren't built yet are shown greyed out. The game pauses while it's open.
public class StageGateScreen : MonoBehaviour
{
    // The 12-stage plan (Docs/Stage_Design.md). Built stages show their own DungeonConfig name.
    public static readonly string[] PlannedStages =
    {
        "Forest Edge", "Enchanted Forest", "Old Ruins", "Cave Ruins",
        "Volcano Slopes", "Lava Core", "Graveyard", "Catacombs",
        "Snow Field", "Frozen Cave", "Aswang's Castle", "Curse Land"
    };

    private static readonly string[] ButtonNames = { "CAMP", "FIGHT", "ELITE", "BOSS" };
    private static readonly RoomType[] ButtonRooms = { RoomType.Start, RoomType.Combat, RoomType.Elite, RoomType.Boss };

    private RoomManager manager;
    private Sprite paper;
    private GameObject canvasObject;
    private Action pending;   // the jump, run after the window is gone (so the game unpauses first)

    public static bool IsOpen { get; private set; }

    public static void Open(RoomManager manager, Sprite ribbon, Sprite paper)
    {
        if (IsOpen || manager == null || ShopScreen.IsOpen) return;
        GameAudio.Play(Sfx.Door, 0.7f);

        StageGateScreen gate = new GameObject("StageGateScreen").AddComponent<StageGateScreen>();
        gate.manager = manager;
        gate.paper = paper;
        gate.Build(ribbon);

        IsOpen = true;
        Time.timeScale = 0f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) Destroy(gameObject);
    }

    void OnDestroy()
    {
        IsOpen = false;
        Time.timeScale = 1f;
        if (canvasObject != null) Destroy(canvasObject);
        pending?.Invoke();
    }

    private void Go(int stage, RoomType room)
    {
        pending = () => manager.JumpToStage(stage, room);
        Destroy(gameObject);
    }

    private void Build(Sprite ribbonSprite)
    {
        canvasObject = RoomIntro.NewScreenCanvas("StageGateCanvas", 80);
        canvasObject.AddComponent<GraphicRaycaster>();
        Transform root = canvasObject.transform;

        UIKit.Shade(root);
        UIKit.Panel(root, new Vector2(0f, -14f), new Vector2(1230f, 660f));
        UIKit.Title(root, "STAGE GATE", 306f, 380f);
        UIKit.Text(root, "Jump to any stage: its camp, a fight, the Elite or the Boss.", UIKit.Muted, 15f, new Vector2(0f, 258f), new Vector2(900f, 22f)).fontStyle = FontStyles.Italic;

        int built = manager.dungeons != null ? manager.dungeons.Length : 0;
        int total = Mathf.Max(PlannedStages.Length, built);
        int perColumn = (total + 1) / 2;
        int current = manager.CurrentDungeonNumber;

        for (int i = 0; i < total; i++)
        {
            int column = i < perColumn ? 0 : 1;
            int row = column == 0 ? i : i - perColumn;
            Vector2 at = new Vector2(column == 0 ? -298f : 298f, 205f - row * 82f);
            bool isBuilt = i < built;
            DungeonConfig stage = isBuilt ? manager.dungeons[i] : null;
            StageCard(root, i + 1, stage, at, i + 1 == current);
        }

        // ONE shrine (the Rest & Upgrade Hub of the stage you're on) - developer mode only (DevMode, K on
        // the hero select). Players find the shrine as a side portal between fight rooms.
        if (DevMode.On)
        {
            UIKit.Button(root, "SHRINE  (dev)", new Vector2(-290f, -300f), new Vector2(260f, 46f), UIKit.Purple,
                         () => Go(manager.CurrentDungeonNumber, RoomType.Shop), 17f);
            UIKit.Button(root, "MAX ALL  (dev)", new Vector2(0f, -300f), new Vector2(260f, 46f), new Color(0.75f, 0.55f, 0.15f, 1f),
                         () => manager.DevMaxAll(), 17f);
        }
        UIKit.Button(root, "CLOSE  (Esc)", new Vector2(DevMode.On ? 290f : 0f, -300f), new Vector2(DevMode.On ? 260f : 270f, 46f), UIKit.Stone, () => Destroy(gameObject), 17f);
    }

    private static readonly Color[] ButtonColours =
    {
        new Color(0.3f, 0.52f, 0.32f, 1f), new Color(0.45f, 0.4f, 0.36f, 1f), new Color(0.46f, 0.24f, 0.66f, 1f), new Color(0.66f, 0.16f, 0.12f, 1f)
    };

    // One stage: theme strip, number, its boss on a glow, name, WEAK / RESIST medallions, CAMP / FIGHT / ELITE / BOSS.
    private void StageCard(Transform root, int number, DungeonConfig stage, Vector2 at, bool here)
    {
        const float w = 572f, h = 76f;
        Color theme = StageTheme.Glow(number);
        Image back = UIKit.Slot(root, at, new Vector2(w, h), stage != null ? Color.Lerp(new Color(0.45f, 0.38f, 0.34f, 1f), theme, 0.12f) : new Color(0.3f, 0.27f, 0.25f, 1f));
        Transform t = back.transform;
        if (here) UIKit.Sliced("Rim", t, UIKit.Rim, Vector2.zero, new Vector2(w + 6f, h + 6f), UIKit.Gold);
        UIKit.Sliced("Strip", t, null, new Vector2(-w / 2f + 6f, 0f), new Vector2(5f, h - 12f), stage != null ? theme : UIKit.Stone);

        Image badge = UIKit.Sliced("Badge", t, UIKit.Pill, new Vector2(-w / 2f + 30f, 0f), new Vector2(32f, 30f), here ? UIKit.Red : new Color(0.3f, 0.22f, 0.16f, 1f));
        UIKit.Text(badge.transform, number.ToString(), UIKit.Gold, 16f, new Vector2(0f, 1f), new Vector2(30f, 26f));

        string name = stage != null ? stage.dungeonName : PlannedStages[number - 1];
        if (stage == null)
        {
            UIKit.Text(t, name, UIKit.Muted, 18f, new Vector2(-60f, 8f), new Vector2(300f, 24f)).alignment = TextAlignmentOptions.MidlineLeft;
            UIKit.Text(t, "coming soon", UIKit.Muted, 13f, new Vector2(-60f, -14f), new Vector2(300f, 18f)).alignment = TextAlignmentOptions.MidlineLeft;
            return;
        }

        // The stage's boss, small, on a glow in the theme colour.
        UIKit.Glow(t, new Vector2(-w / 2f + 82f, -2f), new Vector2(70f, 60f), new Color(theme.r, theme.g, theme.b, 0.45f));
        Image face = UIKit.Picture(t, BossSprite(stage.bossPrefab), new Vector2(-w / 2f + 82f, 0f), new Vector2(54f, 54f));
        face.color = BossTint(stage.bossPrefab);

        TextMeshProUGUI title = UIKit.Text(t, name, Color.Lerp(theme, Color.white, 0.45f), 18f, new Vector2(-w / 2f + 230f, 18f), new Vector2(240f, 24f));
        title.alignment = TextAlignmentOptions.MidlineLeft;
        if (here) UIKit.Chip(t, "YOU", new Vector2(w / 2f - 38f, -16f), new Vector2(60f, 18f), new Color(0.25f, 0.5f, 0.22f, 1f), 10f);

        // WEAK / RESIST medallions, top right.
        ElementMarks(t, "WEAK", ElementChart.WeakOf(number), new Vector2(w / 2f - 150f, 18f), UIKit.Red);
        ElementMarks(t, "RES", ElementChart.ResistOf(number), new Vector2(w / 2f - 56f, 18f), UIKit.Stone);

        for (int b = 0; b < ButtonNames.Length; b++)
        {
            int stageNumber = number;
            RoomType room = ButtonRooms[b];
            UIKit.Button(t, ButtonNames[b], new Vector2(-w / 2f + 172f + b * 92f, -16f), new Vector2(86f, 28f), ButtonColours[b],
                         () => Go(stageNumber, room), 13f);
        }
    }

    private void ElementMarks(Transform parent, string caption, Element[] elements, Vector2 at, Color colour)
    {
        UIKit.Chip(parent, caption, at + new Vector2(-34f, 0f), new Vector2(38f, 16f), colour, 9f);
        if (elements == null) return;
        for (int k = 0; k < elements.Length && k < 2; k++)
        {
            Sprite emblem = EmblemOf(elements[k]);
            UIKit.Picture(parent, emblem != null ? emblem : GearForge.Icon(elements[k]), at + new Vector2(-2f + k * 22f, 0f), new Vector2(20f, 20f));
        }
    }

    // The magic book's element medallions (RoomManager.bookSprites.emblems), same order as MagicBook.Emblem.
    private Sprite EmblemOf(Element element)
    {
        int index;
        switch (element)
        {
            case Element.Fire: index = 0; break;
            case Element.Water: index = 1; break;
            case Element.Earth: index = 2; break;
            case Element.Wind: index = 3; break;
            case Element.Ice: index = 8; break;
            case Element.Lightning: index = 9; break;
            case Element.Poison: index = 10; break;
            case Element.Light: index = 11; break;
            case Element.Dark: index = 12; break;
            case Element.Death: index = 13; break;
            case Element.Blood: index = 14; break;
            case Element.Spirit: index = 15; break;
            default: return null;
        }
        Sprite[] emblems = manager.bookSprites != null ? manager.bookSprites.emblems : null;
        return emblems != null && index < emblems.Length ? emblems[index] : null;
    }

    private static Sprite BossSprite(GameObject prefab)
    {
        if (prefab == null) return null;
        EnemySpriteAnimator animator = prefab.GetComponentInChildren<EnemySpriteAnimator>(true);
        if (animator != null && animator.idleFrames != null && animator.idleFrames.Length > 0) return animator.idleFrames[0];
        SpriteRenderer r = prefab.GetComponentInChildren<SpriteRenderer>(true);
        return r != null ? r.sprite : null;
    }

    private static Color BossTint(GameObject prefab)
    {
        EnemySpriteAnimator animator = prefab != null ? prefab.GetComponentInChildren<EnemySpriteAnimator>(true) : null;
        SpriteRenderer renderer = animator != null ? animator.GetComponent<SpriteRenderer>() : null;
        return renderer != null ? renderer.color : Color.white;
    }
}
