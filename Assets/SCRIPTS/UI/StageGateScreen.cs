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
        "Snow Field", "Frozen Cave", "Curse Land", "Dracula's Castle"
    };

    private static readonly Color Ink = new Color(0.25f, 0.14f, 0.1f, 1f);
    private static readonly Color Faded = new Color(0.45f, 0.4f, 0.36f, 1f);

    private static readonly string[] ButtonNames = { "START", "FIGHT", "ELITE", "BOSS" };
    private static readonly RoomType[] ButtonRooms = { RoomType.Start, RoomType.Combat, RoomType.Elite, RoomType.Boss };

    private RoomManager manager;
    private Sprite paper;
    private GameObject canvasObject;
    private Action pending;   // the jump, run after the window is gone (so the game unpauses first)

    public static bool IsOpen { get; private set; }

    public static void Open(RoomManager manager, Sprite ribbon, Sprite paper)
    {
        if (IsOpen || manager == null || ShopScreen.IsOpen) return;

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

        Image shade = RoomIntro.NewImage("Shade", root, null);
        RoomIntro.Stretch(shade.rectTransform);
        shade.color = new Color(0f, 0f, 0f, 0.65f);

        Box("Board", root, paper, 0f, -20f, 1220f, 640f);
        Image ribbon = Box("Ribbon", root, ribbonSprite, 0f, 300f, 600f, 115f);
        ribbon.pixelsPerUnitMultiplier = 1.4f;
        Text("Title", root, "STAGE GATE", Color.white, 46f, 0f, 302f, 420f, 64f);
        Text("Hint", root, "Visit any stage to look at its map and monsters", Ink, 22f, 0f, 232f, 900f, 30f);

        int built = manager.dungeons != null ? manager.dungeons.Length : 0;
        int total = Mathf.Max(PlannedStages.Length, built);

        for (int i = 0; i < total; i++)
        {
            int column = i < (total + 1) / 2 ? 0 : 1;
            int row = column == 0 ? i : i - (total + 1) / 2;
            float x = column == 0 ? -300f : 300f;
            float y = 185f - row * 76f;

            bool isBuilt = i < built;
            string name = isBuilt ? manager.dungeons[i].dungeonName : PlannedStages[i];
            if (isBuilt)
            {
                // Built: name on the left half of the line, weak/resist chart on the right half.
                Text("Stage" + (i + 1), root, (i + 1) + ". " + name, Ink, 22f, x - 150f, y + 16f, 220f, 28f).alignment = TextAlignmentOptions.Left;
            }
            else Text("Stage" + (i + 1), root, (i + 1) + ". " + name, Faded, 22f, x, y + 16f, 520f, 28f);

            if (!isBuilt)
            {
                Text("Soon" + (i + 1), root, "coming soon", Faded, 18f, x, y - 14f, 520f, 26f);
                continue;
            }

            // Weak / resist elements, on the right of the stage name, so you can pick your gear first.
            {
                TextMeshProUGUI chart = Text("Elements" + (i + 1), root, ElementChart.Describe(i + 1), Ink, 15f, x + 110f, y + 16f, 300f, 26f);
                chart.alignment = TextAlignmentOptions.Right;
            }

            for (int b = 0; b < ButtonNames.Length; b++)
            {
                int stageNumber = i + 1;
                RoomType room = ButtonRooms[b];
                Image button = Box(ButtonNames[b], root, paper, x - 186f + b * 124f, y - 16f, 114f, 32f);
                button.pixelsPerUnitMultiplier = 3f;
                button.color = b == 3 ? new Color(1f, 0.75f, 0.7f, 1f) : b == 2 ? new Color(1f, 0.88f, 0.65f, 1f) : new Color(1f, 0.95f, 0.85f, 1f);
                button.raycastTarget = true;
                Button click = button.gameObject.AddComponent<Button>();
                click.navigation = new Navigation { mode = Navigation.Mode.None };
                click.onClick.AddListener(() => Go(stageNumber, room));
                Text("Label", button.transform, ButtonNames[b], Ink, 16f, 0f, 1f, 104f, 26f);
            }
        }

        Image leave = Box("Leave", root, ribbonSprite, 0f, -312f, 300f, 66f);
        leave.pixelsPerUnitMultiplier = 2.4f;
        leave.raycastTarget = true;
        leave.gameObject.AddComponent<Button>().onClick.AddListener(() => Destroy(gameObject));
        Text("LeaveText", leave.transform, "CLOSE (Esc)", Color.white, 22f, 0f, 2f, 180f, 36f);
    }

    private static Image Box(string name, Transform parent, Sprite sprite, float x, float y, float width, float height)
    {
        Image image = RoomIntro.NewImage(name, parent, sprite);
        image.type = Image.Type.Sliced;
        RoomIntro.Place(image.rectTransform, new Vector2(x, y), new Vector2(width, height));
        return image;
    }

    private static TextMeshProUGUI Text(string name, Transform parent, string content, Color color, float size,
                                        float x, float y, float width, float height)
    {
        TextMeshProUGUI text = RoomIntro.NewText(name, parent, color, size);
        text.text = content;
        RoomIntro.Place(text.rectTransform, new Vector2(x, y), new Vector2(width, height));
        return text;
    }
}
