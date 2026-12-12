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
    private const float PathY = -260f;

    private GameObject canvasObject;
    private CanvasGroup screen;
    private RectTransform card;
    private Image floorImage;
    private Image heroImage;
    private TextMeshProUGUI ribbonText;
    private TextMeshProUGUI titleText;
    private TextMeshProUGUI subtitleText;
    private TextMeshProUGUI elementsText;
    private RectTransform pathRow;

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
        ribbonText.text = info.ribbon;
        titleText.text = info.title;
        subtitleText.text = info.subtitle;
        elementsText.text = info.elements ?? "";

        floorImage.sprite = info.floor;
        Color dim = info.floor != null ? info.floorTint * 0.35f : new Color(0.06f, 0.05f, 0.08f);
        dim.a = 1f;
        floorImage.color = dim;

        for (int i = pathRow.childCount - 1; i >= 0; i--) Destroy(pathRow.GetChild(i).gameObject);

        for (int i = 0; i < info.path.Length; i++)
        {
            Image icon = NewImage("Step" + (i + 1), pathRow, info.path[i]);
            icon.preserveAspect = true;
            float size = i == info.step ? 76f : 54f;
            Place(icon.rectTransform, new Vector2(StepX(info, i), 0f), new Vector2(size, size));

            // Rooms already done are faded out.
            icon.color = new Color(1f, 1f, 1f, i < info.step ? 0.35f : i == info.step ? 1f : 0.8f);
        }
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

        GameObject cardObject = new GameObject("Card", typeof(RectTransform));
        cardObject.transform.SetParent(canvasObject.transform, false);
        card = cardObject.GetComponent<RectTransform>();
        Place(card, Vector2.zero, new Vector2(1280f, 720f));

        Image paper = NewImage("Paper", card, paperSprite);
        paper.type = Image.Type.Sliced;
        Place(paper.rectTransform, new Vector2(0f, 65f), new Vector2(660f, 270f));

        Image ribbon = NewImage("Ribbon", card, ribbonSprite);
        ribbon.type = Image.Type.Sliced;
        ribbon.pixelsPerUnitMultiplier = 1.28f;
        Place(ribbon.rectTransform, new Vector2(0f, 210f), new Vector2(760f, 130f));

        Color ink = new Color(0.25f, 0.14f, 0.1f, 1f);
        ribbonText = NewText("RibbonText", card, Color.white, 40f);
        Place(ribbonText.rectTransform, new Vector2(0f, 212f), new Vector2(560f, 60f));
        titleText = NewText("Title", card, ink, 72f);
        Place(titleText.rectTransform, new Vector2(0f, 75f), new Vector2(560f, 90f));
        subtitleText = NewText("Subtitle", card, ink, 28f);
        Place(subtitleText.rectTransform, new Vector2(0f, 5f), new Vector2(560f, 50f));
        elementsText = NewText("Elements", card, ink, 22f);
        Place(elementsText.rectTransform, new Vector2(0f, -38f), new Vector2(600f, 34f));

        GameObject row = new GameObject("Path", typeof(RectTransform));
        row.transform.SetParent(card, false);
        pathRow = row.GetComponent<RectTransform>();
        Place(pathRow, new Vector2(0f, PathY), new Vector2(1000f, 80f));

        heroImage = NewImage("Hero", card, null);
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
