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
        CanvasGroup group = canvasObject.AddComponent<CanvasGroup>();
        group.alpha = 0f;

        Image shade = RoomIntro.NewImage("Shade", canvasObject.transform, null);
        RoomIntro.Stretch(shade.rectTransform);
        shade.color = new Color(0.1f, 0.01f, 0.02f, 0.8f);

        GameObject cardObject = new GameObject("Card", typeof(RectTransform));
        cardObject.transform.SetParent(canvasObject.transform, false);
        RectTransform card = cardObject.GetComponent<RectTransform>();
        RoomIntro.Place(card, Vector2.zero, new Vector2(1280f, 720f));

        Image paper = RoomIntro.NewImage("Paper", card, paperSprite);
        paper.type = Image.Type.Sliced;
        RoomIntro.Place(paper.rectTransform, new Vector2(0f, -30f), new Vector2(660f, 460f));

        Image ribbon = RoomIntro.NewImage("Ribbon", card, ribbonSprite);
        ribbon.type = Image.Type.Sliced;
        ribbon.pixelsPerUnitMultiplier = 1.28f;
        RoomIntro.Place(ribbon.rectTransform, new Vector2(0f, 200f), new Vector2(760f, 150f));

        Color ink = new Color(0.25f, 0.14f, 0.1f, 1f);
        Text("RibbonText", card, "YOU DIED", Color.white, 64f, 203f, 80f);
        Text("Where", card, WhereText(), ink, 34f, -75f, 50f);
        Text("Luck", card, "Better luck next time!", ink, 26f, -125f, 40f);
        Text("Restart", card, "Press R to try again", new Color(0.7f, 0.1f, 0.1f, 1f), 36f, -185f, 50f);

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
            case RoomType.Start: break;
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
