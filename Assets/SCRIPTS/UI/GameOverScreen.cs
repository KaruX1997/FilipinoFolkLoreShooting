using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The "YOU DIED" screen, on the GameOverPanel object. PlayerHealth calls Show() when the
// hero dies. It matches the loading screen: ribbon + paper, with the hero falling over.
// Restarting with R is handled by RestartOnKey on the same panel.
public class GameOverScreen : MonoBehaviour
{
    public Sprite ribbonSprite;
    public Sprite paperSprite;
    public RoomManager roomManager;
    public float heroScale = 1.3f;

    public void Show(Sprite heroFrame)
    {
        // Hide the old plain texts and red tint; they are kept, not deleted.
        foreach (Transform child in transform) child.gameObject.SetActive(false);
        Image oldTint = GetComponent<Image>();
        if (oldTint != null) oldTint.enabled = false;

        GameObject canvasObject = RoomIntro.NewScreenCanvas("GameOverCanvas", 90);
        canvasObject.AddComponent<GraphicRaycaster>();   // RETRY / NEW RUN buttons
        CanvasGroup group = canvasObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;

        Image shade = RoomIntro.NewImage("Shade", canvasObject.transform, null);
        RoomIntro.Stretch(shade.rectTransform);
        shade.color = new Color(0.1f, 0.01f, 0.02f, 0.8f);

        GameObject cardObject = new GameObject("Card", typeof(RectTransform));
        cardObject.transform.SetParent(canvasObject.transform, false);
        RectTransform card = cardObject.GetComponent<RectTransform>();
        RoomIntro.Place(card, Vector2.zero, new Vector2(1280f, 720f));

        // Dark wood card (UI/UIKit) with a blood-red gradient banner, like the other new windows.
        UIKit.Glow(card, new Vector2(0f, -20f), new Vector2(900f, 700f), new Color(0.7f, 0.05f, 0.08f, 0.35f));
        UIKit.Panel(card, new Vector2(0f, -30f), new Vector2(640f, 460f));
        UIKit.GradientBox(card, new Vector2(0f, 200f), new Vector2(560f, 92f), new Color(0.85f, 0.15f, 0.12f, 1f), new Color(0.32f, 0.03f, 0.04f, 1f), false, 14f);
        UIKit.GradientBox(card, new Vector2(0f, 228f), new Vector2(548f, 30f), new Color(1f, 1f, 1f, 0.3f), new Color(1f, 1f, 1f, 0f), false, 12f);
        Image rim = UIKit.Sliced("BannerRim", card, UIKit.Rim, new Vector2(0f, 200f), new Vector2(566f, 98f), UIKit.Gold);

        Text("RibbonText", card, "YOU DIED", Color.white, 64f, 203f, 80f);
        UIKit.GradientBox(card, new Vector2(0f, -75f), new Vector2(560f, 48f), new Color(0.3f, 0.22f, 0.18f, 0.9f), new Color(0.3f, 0.22f, 0.18f, 0.2f), true, 10f);
        Text("Where", card, WhereText(), UIKit.Gold, 28f, -75f, 46f);
        // RETRY BOSS only when you died in the boss room; anywhere else it's back to camp or a new run.
        RoomManager rooms = FindAnyObjectByType<RoomManager>();
        bool bossRoom = rooms != null && rooms.CurrentRoomType == RoomType.Boss;
        RestartOnKey.BossRetryAllowed = bossRoom;
        Text("Luck", card, bossRoom ? "Learn the boss's trick and try again!" : "Pick yourself up and try again!", UIKit.Muted, 22f, -118f, 36f);
        if (StageRetry.HasSnapshot && bossRoom)
        {
            UIKit.Button(card, "B   RETRY BOSS", new Vector2(-200f, -185f), new Vector2(190f, 54f), UIKit.Red, RestartOnKey.RetryBoss, 19f);
            UIKit.Button(card, "R   BACK TO CAMP", new Vector2(0f, -185f), new Vector2(190f, 54f), UIKit.Blue, RestartOnKey.Retry, 19f);
            UIKit.Button(card, "N   NEW RUN", new Vector2(200f, -185f), new Vector2(190f, 54f), UIKit.Stone, RestartOnKey.NewRun, 19f);
            Text("Keep", card, "You keep your gold, gear and potions. Gear you already found drops as gold on a retry.", UIKit.Muted, 16f, -228f, 26f);
        }
        else if (StageRetry.HasSnapshot)
        {
            UIKit.Button(card, "R   BACK TO CAMP", new Vector2(-120f, -185f), new Vector2(220f, 54f), UIKit.Blue, RestartOnKey.Retry, 20f);
            UIKit.Button(card, "N   NEW RUN", new Vector2(120f, -185f), new Vector2(220f, 54f), UIKit.Stone, RestartOnKey.NewRun, 20f);
            Text("Keep", card, "You keep your gold, gear and potions. Gear you already found drops as gold on a retry.", UIKit.Muted, 16f, -228f, 26f);
        }
        else UIKit.Button(card, "R   TRY AGAIN", new Vector2(0f, -185f), new Vector2(300f, 54f), UIKit.Red, RestartOnKey.NewRun, 22f);

        Image hero = null;
        if (heroFrame != null)
        {
            hero = RoomIntro.NewImage("Hero", card, heroFrame);
            RoomIntro.Place(hero.rectTransform, new Vector2(0f, 40f), heroFrame.rect.size * heroScale);
        }

        StartCoroutine(Animate(group, card, hero));
    }

    // e.g. "Stage 2 - Deep Woods, Room 3"
    private string WhereText()
    {
        if (roomManager == null) return "";

        string room = "";
        switch (roomManager.CurrentRoomType)
        {
            case RoomType.Start: room = ", Camp"; break;
            case RoomType.Boss: room = ", Boss"; break;
            case RoomType.Treasure: room = ", Treasure Room"; break;
            case RoomType.Shop: room = ", Shrine"; break;
            default: room = ", Room " + roomManager.CurrentRoomNumber; break;
        }
        return "Stage " + roomManager.CurrentDungeonNumber + " - " + roomManager.CurrentStageName + room;
    }

    private static void Text(string name, Transform parent, string content, Color color, float size, float y, float height)
    {
        TextMeshProUGUI text = RoomIntro.NewText(name, parent, color, size);
        text.text = content;
        RoomIntro.Place(text.rectTransform, new Vector2(0f, y), new Vector2(540f, height));
    }

    // The screen fades in, then the hero turns grey and falls onto their back.
    private IEnumerator Animate(CanvasGroup group, RectTransform card, Image hero)
    {
        for (float t = 0f; t < 1.2f; t += Mathf.Min(Time.unscaledDeltaTime, 0.05f))
        {
            group.alpha = Mathf.Clamp01(t / 0.4f);
            card.localScale = Vector3.one * Mathf.Lerp(0.85f, 1f, Mathf.SmoothStep(0f, 1f, t / 0.3f));
            PoseHero(hero, Mathf.Clamp01((t - 0.5f) / 0.5f));
            yield return null;
        }

        group.alpha = 1f;
        card.localScale = Vector3.one;
        PoseHero(hero, 1f);
    }

    private static void PoseHero(Image hero, float fall)
    {
        if (hero == null) return;
        hero.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 90f * fall * fall);
        hero.color = Color.Lerp(Color.white, new Color(0.6f, 0.5f, 0.5f, 1f), fall);
    }
}
