using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// "STAGE CLEAR!" after a stage's boss: pops in, stays ~2.5 s, then fades away by itself
// (the game keeps running). Every stage looks different: its own ribbon colour, the stage's
// own props on both sides, and the beaten boss lying under the title. Coins burst out.
// Shown by RoomManager; built in code like RoomIntro.
public class StageClearBanner : MonoBehaviour
{
    private const float PopTime = 0.35f, HoldUntil = 2.6f, FadeTime = 0.7f;

    private CanvasGroup group;
    private RectTransform card;
    private readonly List<RectTransform> coins = new List<RectTransform>();
    private readonly List<Vector2> coinVelocity = new List<Vector2>();
    private float age;

    public class Look
    {
        public string stageName;
        public Sprite ribbon;
        public Color titleColor = Color.white;
        public List<Sprite> props = new List<Sprite>();   // the stage's own decorations
        public Sprite boss;                               // the beaten boss
        public Sprite coin;
        public string rewardText;                         // e.g. "+50% HP   +30% Energy"
    }

    public static void Show(Look look)
    {
        GameAudio.Play(Sfx.Levelup, 1f, 1f, 0.5f);
        new GameObject("StageClearBanner").AddComponent<StageClearBanner>().Build(look);
    }

    void Update()
    {
        age += Time.unscaledDeltaTime;

        // Pop in: grow past full size, then settle.
        float pop = Mathf.Clamp01(age / PopTime);
        float scale = pop < 0.7f ? Mathf.Lerp(0.4f, 1.12f, pop / 0.7f) : Mathf.Lerp(1.12f, 1f, (pop - 0.7f) / 0.3f);
        card.localScale = Vector3.one * scale;

        // Coins fly out and fall.
        for (int i = 0; i < coins.Count; i++)
        {
            coinVelocity[i] += new Vector2(0f, -900f) * Time.unscaledDeltaTime;
            coins[i].anchoredPosition += coinVelocity[i] * Time.unscaledDeltaTime;
            coins[i].Rotate(0f, 0f, 360f * Time.unscaledDeltaTime);
        }

        group.alpha = age < HoldUntil ? 1f : 1f - (age - HoldUntil) / FadeTime;
        if (age >= HoldUntil + FadeTime) Destroy(gameObject);
    }

    private void Build(Look look)
    {
        GameObject canvas = RoomIntro.NewScreenCanvas("StageClearCanvas", 95);
        canvas.transform.SetParent(transform, false);
        group = canvas.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;

        card = new GameObject("Card", typeof(RectTransform)).GetComponent<RectTransform>();
        card.SetParent(canvas.transform, false);
        RoomIntro.Place(card, new Vector2(0f, 150f), new Vector2(1200f, 400f));

        // The beaten boss, lying down and greyed, behind the ribbon.
        if (look.boss != null)
        {
            Image boss = Picture("Boss", look.boss, new Vector2(0f, -85f), 150f);
            boss.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            boss.color = new Color(0.55f, 0.55f, 0.6f, 0.9f);
        }

        // The stage's own props on both sides.
        float[] xs = { -470f, 470f, -575f, 575f };
        for (int i = 0; i < look.props.Count && i < xs.Length; i++)
        {
            Image prop = Picture("Prop" + i, look.props[i], new Vector2(xs[i], i < 2 ? 10f : -25f), i < 2 ? 120f : 95f);
            if (xs[i] > 0f) prop.rectTransform.localScale = new Vector3(-1f, 1f, 1f);   // mirror the right side
        }

        Image ribbon = RoomIntro.NewImage("Ribbon", card, look.ribbon);
        ribbon.preserveAspect = true;
        RoomIntro.Place(ribbon.rectTransform, new Vector2(0f, 20f), new Vector2(820f, 116f));

        TextMeshProUGUI title = RoomIntro.NewText("Title", card, look.titleColor, 56f);
        title.text = "STAGE CLEAR!";
        title.fontStyle = FontStyles.Bold;
        title.outlineWidth = 0.25f;
        title.outlineColor = new Color32(30, 20, 20, 255);
        RoomIntro.Place(title.rectTransform, new Vector2(0f, 26f), new Vector2(640f, 70f));

        TextMeshProUGUI stage = RoomIntro.NewText("Stage", card, Color.white, 30f);
        stage.text = look.stageName;
        stage.outlineWidth = 0.2f;
        stage.outlineColor = new Color32(20, 15, 15, 255);
        RoomIntro.Place(stage.rectTransform, new Vector2(0f, -55f), new Vector2(700f, 40f));

        if (!string.IsNullOrEmpty(look.rewardText))
        {
            TextMeshProUGUI reward = RoomIntro.NewText("Reward", card, new Color(0.6f, 1f, 0.6f, 1f), 26f);
            reward.text = look.rewardText;
            reward.outlineWidth = 0.2f;
            reward.outlineColor = new Color32(10, 30, 10, 255);
            RoomIntro.Place(reward.rectTransform, new Vector2(0f, -95f), new Vector2(700f, 36f));
        }

        // A burst of coins.
        if (look.coin != null)
        {
            for (int i = 0; i < 14; i++)
            {
                Image coin = Picture("Coin" + i, look.coin, new Vector2(0f, 20f), 36f);
                coins.Add(coin.rectTransform);
                float angle = Random.Range(20f, 160f) * Mathf.Deg2Rad;
                coinVelocity.Add(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(350f, 650f));
            }
        }
    }

    private Image Picture(string name, Sprite sprite, Vector2 position, float size)
    {
        Image image = RoomIntro.NewImage(name, card, sprite);
        image.preserveAspect = true;
        RoomIntro.Place(image.rectTransform, position, new Vector2(size, size));
        return image;
    }
}
