using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The card that flies across the screen when a skill is used: a sword (Bagani only), the hero's face and
// the skill's name. It never pauses the game and can't be clicked.
public class SkillSplash : MonoBehaviour
{
    public float slideIn = 0.15f;
    public float hold = 0.55f;
    public float slideOut = 0.2f;

    private const float Y = 190f;

    private RectTransform card;
    private RectTransform sword;
    private Image face;
    private TextMeshProUGUI skillName;
    private Coroutine playing;

    public void Setup(Sprite panel, Sprite ribbon, Sprite swordSprite)
    {
        card = new GameObject("SkillSplash", typeof(RectTransform)).GetComponent<RectTransform>();
        card.SetParent(transform, false);
        RoomIntro.Place(card, new Vector2(0f, Y), new Vector2(600f, 150f));
        card.localRotation = Quaternion.Euler(0f, 0f, 4f);   // tilted, looks more like action

        Image back = RoomIntro.NewImage("Back", card, panel);
        back.type = Image.Type.Sliced;
        back.pixelsPerUnitMultiplier = 2f;
        RoomIntro.Place(back.rectTransform, Vector2.zero, new Vector2(560f, 130f));

        Image blade = RoomIntro.NewImage("Sword", card, swordSprite);
        blade.enabled = swordSprite != null;   // no sword for heroes that don't use one
        sword = blade.rectTransform;
        RoomIntro.Place(sword, new Vector2(70f, 0f), new Vector2(480f, 192f));

        Image banner = RoomIntro.NewImage("Ribbon", card, ribbon);
        banner.type = Image.Type.Sliced;
        RoomIntro.Place(banner.rectTransform, new Vector2(80f, 0f), new Vector2(400f, 80f));

        skillName = RoomIntro.NewText("Name", card, Color.white, 38f);
        RoomIntro.Place(skillName.rectTransform, new Vector2(80f, 2f), new Vector2(285f, 50f));

        face = RoomIntro.NewImage("Face", card, null);
        face.preserveAspect = true;
        RoomIntro.Place(face.rectTransform, new Vector2(-195f, 8f), new Vector2(200f, 200f));

        card.gameObject.SetActive(false);
    }

    public void Play(Sprite portrait, string title)
    {
        face.sprite = portrait;
        skillName.text = title.ToUpper() + "!";

        // Re-cast while it's still showing: start over.
        if (playing != null) StopCoroutine(playing);
        playing = StartCoroutine(Fly());
    }

    private IEnumerator Fly()
    {
        card.gameObject.SetActive(true);

        for (float t = 0f; t < slideIn; t += Time.deltaTime)
        {
            Move(Mathf.Lerp(-1000f, 0f, Ease(t / slideIn)));
            sword.anchoredPosition = new Vector2(Mathf.Lerp(-500f, 70f, t / slideIn), 0f);
            yield return null;
        }

        for (float t = 0f; t < hold; t += Time.deltaTime)
        {
            float drift = t / hold;
            Move(drift * 25f);   // keeps gliding slowly
            sword.anchoredPosition = new Vector2(70f + drift * 60f, 0f);
            yield return null;
        }

        for (float t = 0f; t < slideOut; t += Time.deltaTime)
        {
            float k = t / slideOut;
            Move(Mathf.Lerp(25f, 1000f, k * k));
            yield return null;
        }

        card.gameObject.SetActive(false);
        playing = null;
    }

    private void Move(float x)
    {
        card.anchoredPosition = new Vector2(x, Y);
    }

    private static float Ease(float t)
    {
        t = 1f - Mathf.Clamp01(t);
        return 1f - t * t * t;
    }
}
