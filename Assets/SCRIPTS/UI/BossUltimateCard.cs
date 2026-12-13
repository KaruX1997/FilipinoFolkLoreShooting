using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The small card that drops in at the top of the screen while a boss channels its ultimate (Enemies/MonsterSkills):
// boss face on a glow, "<BOSS> · ULTIMATE", the skill name and a bar that fills until it lands. Doesn't pause,
// doesn't cover the fight (top middle, 420 x 90 on a 1280 x 720 screen).
public class BossUltimateCard : MonoBehaviour
{
    private RectTransform card;
    private Image bar;
    private CanvasGroup group;
    private float channel, age;
    private static BossUltimateCard current;

    public static void Show(string bossName, string skillName, Sprite face, Color faceTint, Color glow, float channelSeconds,
                            string hint = null)
    {
        if (current != null) Destroy(current.gameObject);
        GameAudio.Play(Sfx.MonsterGrowl, 1f, 0.7f, 0.5f);
        GameAudio.Play(Sfx.Lightning, 0.5f, 0.8f, 0.5f);
        GameObject canvas = RoomIntro.NewScreenCanvas("BossUltimateCard", 55);
        BossUltimateCard c = canvas.AddComponent<BossUltimateCard>();
        current = c;
        c.channel = Mathf.Max(0.3f, channelSeconds);
        c.group = canvas.AddComponent<CanvasGroup>();
        c.group.blocksRaycasts = false;

        RoomIntro intro = FindAnyObjectByType<RoomIntro>();
        Image back = RoomIntro.NewImage("Card", canvas.transform, intro != null ? intro.paperSprite : null);
        back.type = Image.Type.Sliced;
        back.color = new Color(0.16f, 0.1f, 0.14f, 0.92f);
        c.card = back.rectTransform;
        RoomIntro.Place(c.card, new Vector2(0f, 400f), new Vector2(430f, 92f));

        Image edge = RoomIntro.NewImage("Edge", c.card, null);
        edge.color = new Color(glow.r, glow.g, glow.b, 0.85f);
        RoomIntro.Place(edge.rectTransform, new Vector2(0f, -44f), new Vector2(430f, 4f));

        Image halo = RoomIntro.NewImage("Halo", c.card, MonsterSkillFX.Disc());
        halo.color = new Color(glow.r, glow.g, glow.b, 0.55f);
        RoomIntro.Place(halo.rectTransform, new Vector2(-170f, 0f), new Vector2(80f, 80f));
        if (face != null)
        {
            Image portrait = RoomIntro.NewImage("Face", c.card, face);
            portrait.preserveAspect = true;
            portrait.color = faceTint;
            RoomIntro.Place(portrait.rectTransform, new Vector2(-170f, 2f), new Vector2(76f, 76f));
        }

        TextMeshProUGUI who = RoomIntro.NewText("Who", c.card, new Color(glow.r, glow.g, glow.b, 1f), 15f);
        who.text = bossName.ToUpperInvariant() + "  ·  ULTIMATE";
        RoomIntro.Place(who.rectTransform, new Vector2(40f, 26f), new Vector2(320f, 22f));
        TextMeshProUGUI skill = RoomIntro.NewText("Skill", c.card, Color.white, 28f);
        skill.text = skillName;
        RoomIntro.Place(skill.rectTransform, new Vector2(40f, -2f), new Vector2(320f, 36f));

        Image barBack = RoomIntro.NewImage("BarBack", c.card, null);
        barBack.color = new Color(0f, 0f, 0f, 0.5f);
        RoomIntro.Place(barBack.rectTransform, new Vector2(40f, -30f), new Vector2(300f, 8f));
        c.bar = RoomIntro.NewImage("Bar", barBack.rectTransform, null);
        c.bar.color = glow;
        c.bar.rectTransform.anchorMin = new Vector2(0f, 0f);
        c.bar.rectTransform.anchorMax = new Vector2(0f, 1f);
        c.bar.rectTransform.pivot = new Vector2(0f, 0.5f);
        c.bar.rectTransform.anchoredPosition = Vector2.zero;
        c.bar.rectTransform.sizeDelta = new Vector2(0f, 0f);

        // After a death in this stage: one small line telling you how to beat it.
        if (!string.IsNullOrEmpty(hint))
        {
            TextMeshProUGUI tip = RoomIntro.NewText("Hint", c.card, new Color(1f, 0.92f, 0.6f, 1f), 14f);
            tip.text = "Hint: " + hint;
            RoomIntro.Place(tip.rectTransform, new Vector2(0f, -60f), new Vector2(430f, 20f));
        }
    }

    // The channel was interrupted: the card flashes BROKEN and leaves.
    public static void Broken()
    {
        if (current == null) return;
        current.channel = Mathf.Min(current.channel, current.age);
        TextMeshProUGUI who = current.card.Find("Skill")?.GetComponent<TextMeshProUGUI>();
        if (who != null) { who.text = "INTERRUPTED!"; who.color = new Color(1f, 0.9f, 0.3f, 1f); }
    }

    void Update()
    {
        age += Time.deltaTime;
        // drop in, wait for the channel, then fade out
        float y = Mathf.Lerp(400f, 255f, Mathf.SmoothStep(0f, 1f, age / 0.25f));
        card.anchoredPosition = new Vector2(0f, y);
        bar.rectTransform.sizeDelta = new Vector2(300f * Mathf.Clamp01(age / channel), 0f);
        float fadeStart = channel + 0.5f;
        group.alpha = age < fadeStart ? 1f : Mathf.Clamp01(1f - (age - fadeStart) / 0.4f);
        if (age > fadeStart + 0.45f) Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (current == this) current = null;
    }
}
