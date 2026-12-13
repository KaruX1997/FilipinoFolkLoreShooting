using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The short loading screen between rooms. The game pauses, the screen fades to the stage's
// floor tiles, the next room is built behind it, and a card shows where you are
// ("STAGE 1 / ROOM 1") while your hero runs along the stage's path.
// It builds its own Canvas, so there is nothing to set up except the sprites below.
public class RoomIntro : MonoBehaviour
{
    // What one loading screen shows. Filled in by RoomManager once the room is built.
    public class Info
    {
        public string ribbon;        // "STAGE 1 - FOREST EDGE"
        public string title;         // "ROOM 1"
        public string subtitle;      // "Defeat all the enemies"
        public Sprite floor;         // the stage's floor tile
        public Color floorTint = Color.white;
        public Sprite[] path;        // one icon per room of the stage, the boss last
        public int step;             // where the hero is on the path (-1 = not in the first room yet)
        public bool walk;            // true = the hero runs there from the step before
        public string elements;      // "WEAK: ... RESIST: ..." (ElementChart.Describe), empty = hidden
        // Look of the card (2026-12-13 redesign): the stage's painted map behind everything, the stage's
        // theme colour on the banner and the track, a coloured room chip, the boss's face in boss rooms.
        public int stage;
        public Sprite picture;       // RoomManager.stageMapSprites[stage - 1]
        public Color theme = new Color(0.9f, 0.7f, 0.3f, 1f);   // StageTheme.Glow(stage)
        public string kind;          // "FIGHT 2/4", "ELITE", "BOSS", "CAMP", "SHRINE", "TREASURE"
        public Color kindColor = new Color(0.42f, 0.36f, 0.32f, 1f);
        public Sprite face;          // boss room: the boss's idle frame
        public Color faceColor = Color.white;
    }

    [Header("Sprites")]
    public Sprite ribbonSprite;
    public Sprite paperSprite;

    [Header("Timing (seconds)")]
    public float fadeOutTime = 0.25f;
    public float showTime = 1.4f;
    public float fadeInTime = 0.3f;

    [Header("Hero size on the loading screen")]
    public float heroScale = 1.5f;

    public bool IsPlaying { get; private set; }

    private const float NodeSpacing = 130f;
    private const float PathY = -205f;

    private GameObject canvasObject;
    private CanvasGroup screen;
    private RectTransform card;
    private Image floorImage;
    private Image heroImage;
    private Image pictureImage;
    private AspectRatioFitter pictureFit;

    // One short tip is shown at the bottom of every loading card.
    private static readonly string[] Tips =
    {
        "Belts and amulets slowly refill your energy / mana - wear both.",
        "Raise the shield right before a hit for a PERFECT BLOCK.",
        "Every boss uses its ultimate at 50% and 10% HP - be ready.",
        "Chests hide in the far corners of fight rooms.",
        "Two worn items of the same element give a set bonus (BISA).",
        "Hit a stage's WEAK element for x1.5 damage - see MAPA in the book (B).",
        "Potions heal a percent of your max HP - bigger is better later.",
        "Swap gear only in the Camp or the Shrine (STORAGE).",
        "Died? A retry keeps your gold, gear and potions.",
        "Stuck on a boss? Re-run the stage: repeat loot turns into gold for potions.",
        "Hold Q as Bagani to dash through danger for free.",
        "Babaylan: E again while your Anito is out = its ULTIMATE.",
        "Pintados: every 4th arrow is a golden arrow that pierces.",
        "Elites always drop a weapon. Bosses drop a weapon and more.",
        "Enhance your gear slots at the Shrine with crystals.",
    };


    // buildRoom runs while the screen is fully covered and returns what to show.
    // startCovered = skip the fade-out (used when the run begins).
    public void Play(Func<Info> buildRoom, bool startCovered)
    {
        if (IsPlaying) return;
        if (canvasObject == null) BuildScreen();
        StartCoroutine(Run(buildRoom, startCovered));
    }

    private IEnumerator Run(Func<Info> buildRoom, bool startCovered)
    {
        IsPlaying = true;
        Time.timeScale = 0f;   // nothing moves or attacks while loading

        canvasObject.SetActive(true);
        card.gameObject.SetActive(false);
        screen.alpha = startCovered ? 1f : 0f;

        if (!startCovered) yield return Fade(0f, 1f, fadeOutTime);

        Info info = null;
        try { info = buildRoom(); }
        catch (Exception e) { Debug.LogException(e); }   // never leave the game stuck paused

        HeroSpriteAnimator hero = FindAnyObjectByType<HeroSpriteAnimator>();
        if (info != null)
        {
            if (hero != null) hero.SetLoadingRun(true);
            Fill(info);
            card.gameObject.SetActive(true);

            for (float t = 0f; t < showTime; t += Step())
            {
                // The card pops in, then the hero runs to the next stop.
                card.localScale = Vector3.one * Mathf.Lerp(0.8f, 1f, Mathf.SmoothStep(0f, 1f, t / 0.2f));
                UpdateHero(hero, info, Mathf.Clamp01(t / (showTime * 0.85f)));
                yield return null;
            }
        }

        if (hero != null) hero.SetLoadingRun(false);
        Time.timeScale = 1f;

        yield return Fade(1f, 0f, fadeInTime);
        canvasObject.SetActive(false);
        IsPlaying = false;
    }

    // Real seconds since the last frame (the game clock is stopped), ignoring hitches.
    private static float Step()
    {
        return Mathf.Min(Time.unscaledDeltaTime, 0.05f);
    }

    private IEnumerator Fade(float from, float to, float seconds)
    {
        for (float t = 0f; t < seconds; t += Step())
        {
            screen.alpha = Mathf.Lerp(from, to, t / seconds);
            yield return null;
        }
        screen.alpha = to;
    }

    // Restarting with R mid-load must not leave the next run frozen.
    void OnDestroy()
    {
        if (IsPlaying) Time.timeScale = 1f;
    }

    private void Fill(Info info)
    {
        // Background: the stage's painted map (or its floor tile), darkened.
        floorImage.sprite = info.floor;
        Color dim = info.floor != null ? info.floorTint * 0.3f : new Color(0.06f, 0.05f, 0.08f);
        dim.a = 1f;
        floorImage.color = dim;
        pictureImage.enabled = info.picture != null;
        if (info.picture != null)
        {
            pictureImage.sprite = info.picture;
            pictureFit.aspectRatio = info.picture.rect.width / info.picture.rect.height;
            pictureImage.color = new Color(0.5f, 0.5f, 0.55f, 1f);
        }

        for (int i = card.childCount - 1; i >= 0; i--) Destroy(card.GetChild(i).gameObject);
        Color theme = info.theme;
        Color deep = UIKit.Dim(theme, 0.3f);

        // Camp-style colour grade over the picture (2026-12-14 polish): theme colour at the top melting into
        // a deep shade at the bottom, plus dark side vignettes.
        UIKit.GradientBox(card, Vector2.zero, new Vector2(1400f, 800f), UIKit.Alpha(theme, 0.32f), UIKit.Alpha(UIKit.Dim(theme, 0.15f), 0.55f), false, 0f);
        UIKit.GradientBox(card, new Vector2(-560f, 0f), new Vector2(300f, 800f), new Color(0f, 0f, 0f, 0.7f), new Color(0f, 0f, 0f, 0f), true, 0f);
        UIKit.GradientBox(card, new Vector2(560f, 0f), new Vector2(300f, 800f), new Color(0f, 0f, 0f, 0f), new Color(0f, 0f, 0f, 0.7f), true, 0f);

        // Dark fades at the top and bottom so the text reads over any picture.
        UIKit.GradientBox(card, new Vector2(0f, 290f), new Vector2(1400f, 150f), new Color(0f, 0f, 0f, 0.85f), new Color(0f, 0f, 0f, 0f), false, 0f);
        UIKit.GradientBox(card, new Vector2(0f, -275f), new Vector2(1400f, 190f), new Color(0f, 0f, 0f, 0f), new Color(0f, 0f, 0f, 0.9f), false, 0f);

        // Stage banner: theme gradient, gold rim, STAGE N plate, the stage name.
        UIKit.Glow(card, new Vector2(0f, 290f), new Vector2(980f, 160f), UIKit.Alpha(theme, 0.35f));
        UIKit.GradientBox(card, new Vector2(0f, 290f), new Vector2(780f, 70f), Color.Lerp(theme, Color.white, 0.15f), deep, false, 14f);
        UIKit.Sliced("Rim", card, UIKit.Rim, new Vector2(0f, 290f), new Vector2(790f, 78f), UIKit.Gold);
        UIKit.GradientBox(card, new Vector2(0f, 306f), new Vector2(760f, 22f), new Color(1f, 1f, 1f, 0.22f), new Color(1f, 1f, 1f, 0f), false, 10f);
        if (info.stage > 0)
        {
            UIKit.GradientBox(card, new Vector2(-305f, 290f), new Vector2(136f, 46f), UIKit.Gold, new Color(0.6f, 0.4f, 0.12f, 1f), false, 10f);
            UIKit.Text(card, "STAGE " + info.stage, new Color(0.2f, 0.1f, 0.05f, 1f), 24f, new Vector2(-305f, 291f), new Vector2(126f, 38f));
        }
        string name = info.ribbon ?? "";
        int dash = name.IndexOf(" - ");
        if (dash >= 0) name = name.Substring(dash + 3);
        TextMeshProUGUI stageName = UIKit.Text(card, name, Color.white, 38f, new Vector2(info.stage > 0 ? 70f : 0f, 291f), new Vector2(info.stage > 0 ? 560f : 740f, 52f));
        stageName.characterSpacing = 4f;
        stageName.fontStyle = FontStyles.Bold;

        // Room card: wood panel, coloured room chip, big title, rule, the room's text.
        bool face = info.face != null;
        float textX = face ? 85f : 0f, textW = face ? 470f : 620f;
        UIKit.Glow(card, new Vector2(0f, 40f), new Vector2(860f, 380f), UIKit.Alpha(info.kindColor, 0.35f));
        UIKit.Panel(card, new Vector2(0f, 40f), new Vector2(720f, 250f));
        // A wash of the room's colour over the top of the panel + a thin shine, so each room kind has its own card.
        UIKit.GradientBox(card, new Vector2(0f, 110f), new Vector2(690f, 100f), UIKit.Alpha(info.kindColor, 0.32f), UIKit.Alpha(info.kindColor, 0f), false, 12f);
        UIKit.GradientBox(card, new Vector2(0f, 155f), new Vector2(680f, 10f), new Color(1f, 1f, 1f, 0.18f), new Color(1f, 1f, 1f, 0f), false, 4f);
        if (!string.IsNullOrEmpty(info.kind))
        {
            UIKit.GradientBox(card, new Vector2(0f, 165f), new Vector2(210f, 40f), Color.Lerp(info.kindColor, Color.white, 0.2f), UIKit.Dim(info.kindColor, 0.55f), false, 12f);
            UIKit.Sliced("KindRim", card, UIKit.Rim, new Vector2(0f, 165f), new Vector2(216f, 46f), UIKit.Gold);
            UIKit.Text(card, info.kind, Color.white, 20f, new Vector2(0f, 166f), new Vector2(196f, 32f)).characterSpacing = 3f;
        }
        if (face)
        {
            UIKit.Glow(card, new Vector2(-250f, 35f), new Vector2(260f, 260f), new Color(1f, 0.2f, 0.15f, 0.8f));
            Image boss = UIKit.Picture(card, info.face, new Vector2(-250f, 40f), new Vector2(190f, 190f));
            boss.color = new Color(info.faceColor.r, info.faceColor.g, info.faceColor.b, 1f);
        }
        TextMeshProUGUI title = UIKit.Text(card, info.title, UIKit.Gold, 56f, new Vector2(textX, 100f), new Vector2(textW, 64f));
        title.fontStyle = FontStyles.Bold;
        UIKit.GradientBox(card, new Vector2(textX, 62f), new Vector2(textW * 0.8f, 3f), UIKit.Alpha(UIKit.Gold, 0f), UIKit.Gold, true, 0f).rectTransform.localScale = new Vector3(1f, 1f, 1f);
        TextMeshProUGUI sub = UIKit.Body(card, info.subtitle ?? "", UIKit.Cream, 21f, new Vector2(textX, 0f), new Vector2(textW, 105f));
        sub.alignment = TextAlignmentOptions.Center;
        sub.fontSizeMin = 12f;
        if (!string.IsNullOrEmpty(info.elements))
            UIKit.Text(card, info.elements, UIKit.Muted, 16f, new Vector2(textX, -65f), new Vector2(textW, 24f));

        // The path: a track in the theme colour, lit up to where you are, one node per room.
        int n = info.path != null ? info.path.Length : 0;
        if (n > 0)
        {
            float left = StepX(info, 0), right = StepX(info, n - 1);
            UIKit.GradientBox(card, new Vector2((left + right) / 2f, PathY - 45f), new Vector2(right - left, 12f), new Color(0.12f, 0.1f, 0.1f, 0.9f), new Color(0.2f, 0.17f, 0.16f, 0.9f), false, 6f);
            if (info.step > 0)
            {
                float lit = StepX(info, info.step);
                UIKit.GradientBox(card, new Vector2((left + lit) / 2f, PathY - 45f), new Vector2(lit - left, 8f), Color.Lerp(theme, Color.white, 0.3f), theme, true, 4f);
            }
            for (int i = 0; i < n; i++)
            {
                bool now = i == info.step, done = i < info.step, boss = i == n - 1;
                float size = now ? 74f : 56f;
                Vector2 at = new Vector2(StepX(info, i), PathY - 45f);
                if (now) UIKit.Glow(card, at, new Vector2(150f, 150f), UIKit.Alpha(theme, 0.9f));
                Color ring = boss ? new Color(0.8f, 0.15f, 0.12f, 1f) : now ? theme : done ? new Color(0.3f, 0.6f, 0.3f, 1f) : new Color(0.3f, 0.27f, 0.26f, 1f);
                UIKit.GradientBox(card, at, new Vector2(size, size), Color.Lerp(ring, Color.white, 0.2f), UIKit.Dim(ring, 0.4f), false, 31f);   // 64 px texture: radius 31 = a circle
                UIKit.Sliced("NodeRim", card, UIKit.Rim, at, new Vector2(size + 6f, size + 6f), now || boss ? UIKit.Gold : UIKit.Alpha(UIKit.Gold, 0.4f));
                Image icon = UIKit.Picture(card, info.path[i], at, new Vector2(size * 0.72f, size * 0.72f));
                icon.color = new Color(1f, 1f, 1f, done ? 0.45f : 1f);
            }
        }

        // A tip at the bottom.
        TextMeshProUGUI tip = UIKit.Text(card, "<color=#" + UIKit.Hex(UIKit.Gold) + ">TIP</color>   " + Tips[UnityEngine.Random.Range(0, Tips.Length)],
            UIKit.Cream, 18f, new Vector2(0f, -318f), new Vector2(1000f, 28f));
        tip.fontStyle = FontStyles.Italic;

        heroImage.transform.SetAsLastSibling();   // on the canvas, above the card
    }

    private static float StepX(Info info, float step)
    {
        return (step - (info.path.Length - 1) / 2f) * NodeSpacing;
    }

    // Copies the hero's current animation frame onto the loading screen.
    private void UpdateHero(HeroSpriteAnimator hero, Info info, float progress)
    {
        SpriteRenderer source = hero != null ? hero.GetComponentInChildren<SpriteRenderer>() : null;
        Sprite frame = source != null ? source.sprite : null;
        heroImage.enabled = frame != null;
        if (frame == null) return;

        RectTransform rt = heroImage.rectTransform;
        heroImage.sprite = frame;
        rt.pivot = new Vector2(frame.pivot.x / frame.rect.width, frame.pivot.y / frame.rect.height);
        rt.sizeDelta = frame.rect.size * heroScale;

        float from = info.walk ? info.step - 1f : info.step;
        rt.anchoredPosition = new Vector2(StepX(info, Mathf.Lerp(from, info.step, progress)), PathY - 10f);
    }

    // ---------------------------------------------------------------- building the screen

    private void BuildScreen()
    {
        canvasObject = NewScreenCanvas("RoomIntroCanvas", 100);
        screen = canvasObject.AddComponent<CanvasGroup>();

        floorImage = NewImage("Floor", canvasObject.transform, null);
        floorImage.type = Image.Type.Tiled;
        Stretch(floorImage.rectTransform);
        floorImage.color = new Color(0.06f, 0.05f, 0.08f, 1f);

        // The stage's painted map, filling the screen (cropped, never stretched).
        pictureImage = NewImage("Picture", canvasObject.transform, null);
        Stretch(pictureImage.rectTransform);
        pictureFit = pictureImage.gameObject.AddComponent<AspectRatioFitter>();
        pictureFit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        pictureImage.enabled = false;

        GameObject cardObject = new GameObject("Card", typeof(RectTransform));
        cardObject.transform.SetParent(canvasObject.transform, false);
        card = cardObject.GetComponent<RectTransform>();
        Place(card, Vector2.zero, new Vector2(1280f, 720f));

        heroImage = NewImage("Hero", canvasObject.transform, null);
        Place(heroImage.rectTransform, new Vector2(0f, PathY), new Vector2(100f, 100f));
    }

    // --- shared helpers, also used by GameOverScreen ---

    // A full-screen canvas above the HUD, laid out as if the screen were 1280 x 720.
    public static GameObject NewScreenCanvas(string name, int order)
    {
        GameObject obj = new GameObject(name);
        Canvas canvas = obj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;

        CanvasScaler scaler = obj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        scaler.referencePixelsPerUnit = 64f;   // same as the sprite pack
        return obj;
    }

    // Fills the whole parent.
    public static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    public static Image NewImage(string name, Transform parent, Sprite sprite)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        Image image = obj.AddComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = false;
        return image;
    }

    public static TextMeshProUGUI NewText(string name, Transform parent, Color color, float maxSize)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        TextMeshProUGUI text = obj.AddComponent<TextMeshProUGUI>();
        text.color = color;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.enableAutoSizing = true;   // long stage names shrink to fit
        text.fontSizeMin = 14f;
        text.fontSizeMax = maxSize;
        text.raycastTarget = false;
        return text;
    }

    public static void Place(RectTransform rt, Vector2 position, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
    }
}
