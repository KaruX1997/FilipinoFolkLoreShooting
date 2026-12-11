using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The "?" window on the hero select screen: who the hero is and what their skills do.
public class HeroInfoPopup : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    private static readonly Color Ink = new Color(0.25f, 0.14f, 0.1f, 1f);
    private GameObject canvasObject;

    public static void Open(CharacterSelectManager select, HeroHUD hud, int heroNumber)
    {
        HeroInfo info = hud.Info(heroNumber);
        if (IsOpen || info == null) return;

        IsOpen = true;
        new GameObject("HeroInfoPopup").AddComponent<HeroInfoPopup>().Build(select, hud, info, heroNumber);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    private void Close()
    {
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        IsOpen = false;
        if (canvasObject != null) Destroy(canvasObject);
    }

    private void Build(CharacterSelectManager select, HeroHUD hud, HeroInfo info, int number)
    {
        canvasObject = RoomIntro.NewScreenCanvas("HeroInfoCanvas", 120);
        canvasObject.AddComponent<GraphicRaycaster>();
        Transform root = canvasObject.transform;

        Image shade = RoomIntro.NewImage("Shade", root, null);
        RoomIntro.Stretch(shade.rectTransform);
        shade.color = new Color(0f, 0f, 0f, 0.7f);
        shade.raycastTarget = true;   // blocks clicks on the cards behind

        RoomIntro intro = hud.GetComponent<RoomIntro>();
        Image paper = Box("Paper", root, intro != null ? intro.paperSprite : null, 0f, -20f, 880f, 580f);
        paper.type = Image.Type.Sliced;
        Image ribbon = Box("Ribbon", root, hud.ribbonSprite, 0f, 262f, 620f, 110f);
        ribbon.type = Image.Type.Sliced;
        ribbon.pixelsPerUnitMultiplier = 0.6f;
        Text("Name", root, info.heroName.ToUpper(), Color.white, 50f, 0f, 265f, 380f, 70f);

        Image face = Box("Face", root, info.portrait, -300f, 110f, 190f, 190f);
        face.preserveAspect = true;

        CharacterSelectManager.HeroStats stats = number == 1 ? select.baganiStats : number == 2 ? select.pintadosStats : select.babaylanStats;
        Left(Text("Role", root, info.role, Ink, 28f, 95f, 150f, 560f, 80f));
        string armor = stats.armorBlockChance > 0f ? "     Armor " + Mathf.RoundToInt(stats.armorBlockChance * 100f) + "%" : "";
        Left(Text("Stats", root, "HP " + stats.maxHealth + "     " + stats.energyLabel + " " + stats.maxEnergy + armor,
            new Color(0.65f, 0.1f, 0.1f, 1f), 26f, 95f, 85f, 560f, 40f));

        string energyName = stats.energyLabel.ToLower();
        Row(root, 10f, "SPACE", info.attack, "free");
        Row(root, -75f, "Q", info.skillQ, hud.Cost(select, number, true) + " " + energyName);
        Row(root, -160f, "E", info.skillE, hud.Cost(select, number, false) + " " + energyName);

        MakeButton(root, hud.ribbonSprite, "PICK HERO", 160f, () => { Close(); select.SelectHero(number); });
        MakeButton(root, intro != null ? intro.ribbonSprite : hud.ribbonSprite, "BACK (Esc)", -160f, Close);
    }

    private static void Row(Transform root, float y, string key, SkillInfo skill, string cost)
    {
        Text("Key", root, key, Ink, 30f, -345f, y, 100f, 40f);
        Image icon = Box("Icon", root, skill.icon, -262f, y, 56f, 56f);
        icon.preserveAspect = true;
        Left(Text("Skill", root, skill.skillName + "  (" + cost + ")", Ink, 26f, 95f, y + 18f, 620f, 34f));
        Left(Text("Desc", root, skill.description, new Color(0.4f, 0.28f, 0.2f, 1f), 22f, 95f, y - 16f, 620f, 34f));
    }

    private static void MakeButton(Transform root, Sprite sprite, string label, float x, UnityEngine.Events.UnityAction onClick)
    {
        Image image = Box("Button", root, sprite, x, -252f, 300f, 72f);
        image.type = Image.Type.Sliced;
        // The two ribbons have different border sizes; both end up about the same width.
        image.pixelsPerUnitMultiplier = sprite != null ? sprite.border.x / 58f : 1f;
        image.raycastTarget = true;
        image.gameObject.AddComponent<Button>().onClick.AddListener(onClick);
        Text("Label", image.transform, label, Color.white, 26f, 0f, 3f, 165f, 42f);
    }

    private static void Left(TextMeshProUGUI text)
    {
        text.alignment = TextAlignmentOptions.Left;
    }

    private static Image Box(string name, Transform parent, Sprite sprite, float x, float y, float width, float height)
    {
        Image image = RoomIntro.NewImage(name, parent, sprite);
        RoomIntro.Place(image.rectTransform, new Vector2(x, y), new Vector2(width, height));
        return image;
    }

    private static TextMeshProUGUI Text(string name, Transform parent, string content, Color color, float size, float x, float y, float width, float height)
    {
        TextMeshProUGUI text = RoomIntro.NewText(name, parent, color, size);
        text.text = content;
        RoomIntro.Place(text.rectTransform, new Vector2(x, y), new Vector2(width, height));
        return text;
    }
}
