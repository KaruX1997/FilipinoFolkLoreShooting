using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Esc (or P) during play = PAUSED: the game stops and a wood panel offers RESUME, MAGIC BOOK, CONTROLS
// (the book's GABAY page), RESTART STAGE (back to this stage's camp with the camp's gear), NEW RUN and QUIT.
// It only opens while nothing else is paused (loading screen, book, shop, bag, cards...), so Esc keeps
// closing those windows first. Added to the Player at run start by RoomManager.
public class PauseMenu : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() => IsOpen = false;

    private GameObject canvasObject;
    private int lastPausedFrame = -10;
    private float openedAt;
    private PlayerHealth health;

    void Start() { health = GetComponent<PlayerHealth>(); }

    void Update()
    {
        if (IsOpen)
        {
            if (Time.unscaledTime - openedAt > 0.15f && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))) Resume();
            return;
        }

        // Something else has the game paused (or just closed this frame / last frame): Esc belongs to it.
        if (Time.timeScale == 0f) { lastPausedFrame = Time.frameCount; return; }
        if (Time.frameCount - lastPausedFrame <= 1) return;
        if (health != null && health.currentHealth <= 0) return;
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P)) Open();
    }

    void OnDestroy()
    {
        if (IsOpen) { Time.timeScale = 1f; IsOpen = false; }
        if (canvasObject != null) Destroy(canvasObject);
    }

    private void Open()
    {
        IsOpen = true;
        openedAt = Time.unscaledTime;
        Time.timeScale = 0f;
        Build();
    }

    private void Resume()
    {
        IsOpen = false;
        if (canvasObject != null) Destroy(canvasObject);
        canvasObject = null;
        Time.timeScale = 1f;
        lastPausedFrame = Time.frameCount;   // the same Esc press must not re-open it
    }

    private void OpenBook(bool guide)
    {
        Resume();
        MagicBook book = GetComponent<MagicBook>();
        if (book != null) book.OpenFromPause(guide);
    }

    private void Build()
    {
        canvasObject = RoomIntro.NewScreenCanvas("PauseCanvas", 95);
        canvasObject.AddComponent<GraphicRaycaster>();
        Transform root = canvasObject.transform;
        UIKit.Shade(root, 0.65f);

        RoomManager rooms = FindAnyObjectByType<RoomManager>();
        int stage = rooms != null ? rooms.CurrentDungeonNumber : 1;
        Color theme = StageTheme.Glow(stage);

        UIKit.Glow(root, new Vector2(0f, 0f), new Vector2(700f, 700f), UIKit.Alpha(theme, 0.25f));
        UIKit.Panel(root, new Vector2(0f, -41f), new Vector2(440f, 582f));
        UIKit.GradientBox(root, new Vector2(0f, 245f), new Vector2(330f, 62f), Color.Lerp(theme, Color.white, 0.1f), UIKit.Dim(theme, 0.3f), false, 14f);
        UIKit.Sliced("Rim", root, UIKit.Rim, new Vector2(0f, 245f), new Vector2(338f, 70f), UIKit.Gold);
        TextMeshProUGUI title = UIKit.Text(root, "PAUSED", Color.white, 34f, new Vector2(0f, 247f), new Vector2(300f, 46f));
        title.characterSpacing = 8f;

        string where = rooms != null && rooms.dungeons != null && stage - 1 < rooms.dungeons.Length ? "STAGE " + stage + "  ·  " + rooms.dungeons[stage - 1].dungeonName.ToUpper() : "";
        UIKit.Text(root, where, UIKit.Gold, 17f, new Vector2(0f, 190f), new Vector2(400f, 26f));

        Vector2 size = new Vector2(320f, 44f);
        const float step = 54f;
        float y = 130f;
        UIKit.Button(root, "RESUME   (ESC)", new Vector2(0f, y), size, UIKit.Good, Resume, 20f); y -= step;
        UIKit.Button(root, "MAGIC BOOK   (B)", new Vector2(0f, y), size, UIKit.Purple, () => OpenBook(false), 20f); y -= step;
        UIKit.Button(root, "CONTROLS & TIPS", new Vector2(0f, y), size, UIKit.Blue, () => OpenBook(true), 20f); y -= step;
        // Music (+ ambience) and sound effects on / off, saved between runs.
        Vector2 half = new Vector2(size.x / 2f - 6f, size.y);
        TextMeshProUGUI musicLabel = null, soundLabel = null;
        musicLabel = UIKit.Button(root, MusicText(), new Vector2(-size.x / 4f - 3f, y), half, new Color(0.3f, 0.45f, 0.6f, 1f),
            () => { GameAudio.MusicOn = !GameAudio.MusicOn; GameAudio.ApplySettings(); musicLabel.text = MusicText(); }, 18f);
        soundLabel = UIKit.Button(root, SoundText(), new Vector2(size.x / 4f + 3f, y), half, new Color(0.3f, 0.45f, 0.6f, 1f),
            () => { GameAudio.SoundOn = !GameAudio.SoundOn; soundLabel.text = SoundText(); }, 18f);
        y -= step;
        if (StageRetry.HasSnapshot)
        {
            UIKit.Button(root, "RESTART STAGE " + StageRetry.Stage, new Vector2(0f, y), size, new Color(0.75f, 0.5f, 0.15f, 1f), RestartOnKey.Retry, 20f);
            y -= step;
        }
        UIKit.Button(root, "MAIN MENU  (saves)", new Vector2(0f, y), size, new Color(0.45f, 0.3f, 0.6f, 1f), RestartOnKey.MainMenu, 20f); y -= step;
        UIKit.Button(root, "NEW RUN", new Vector2(0f, y), size, UIKit.Red, RestartOnKey.NewRun, 20f); y -= step;
        UIKit.Button(root, "QUIT GAME", new Vector2(0f, y), size, UIKit.Stone, Quit, 20f);

        UIKit.Text(root, "Your run saves at every camp. Main Menu keeps your loot - CONTINUE from the title.", UIKit.Muted, 12f, new Vector2(0f, -310f), new Vector2(420f, 20f));
    }

    private static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private static string MusicText() => "MUSIC: " + (GameAudio.MusicOn ? "ON" : "OFF");
    private static string SoundText() => "SOUND: " + (GameAudio.SoundOn ? "ON" : "OFF");
}
