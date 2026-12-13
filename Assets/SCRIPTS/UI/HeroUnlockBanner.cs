using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// "NEW HERO UNLOCKED!" card at the top of the screen (HeroUnlocks). The game keeps running; it waits
// for the loading screen to go, stays ~5 s and fades. Real time, so pauses don't freeze it.
public class HeroUnlockBanner : MonoBehaviour
{
    private CanvasGroup group;
    private RectTransform card;

    public static void Show(int hero)
    {
        HeroHUD hud = FindAnyObjectByType<HeroHUD>();
        Sprite portrait = hud != null && hud.heroes != null && hero - 1 < hud.heroes.Length && hud.heroes[hero - 1] != null
            ? hud.heroes[hero - 1].portrait : null;
        new GameObject("HeroUnlockBanner").AddComponent<HeroUnlockBanner>().Build(hero, portrait);
    }

    private void Build(int hero, Sprite portrait)
    {
        GameObject canvas = RoomIntro.NewScreenCanvas("HeroUnlockCanvas", 70);
        canvas.transform.SetParent(transform, false);
        group = canvas.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;

        GameObject holder = new GameObject("Card", typeof(RectTransform));
        holder.transform.SetParent(canvas.transform, false);
        card = (RectTransform)holder.transform;
        card.anchorMin = card.anchorMax = new Vector2(0.5f, 1f);
        card.anchoredPosition = new Vector2(0f, -120f);
        card.sizeDelta = new Vector2(620f, 150f);
        Transform t = card;

        Color gold = UIKit.Gold;
        UIKit.Glow(t, Vector2.zero, new Vector2(820f, 300f), UIKit.Alpha(new Color(1f, 0.75f, 0.3f, 1f), 0.45f));
        UIKit.GradientBox(t, Vector2.zero, new Vector2(600f, 130f), new Color(0.55f, 0.36f, 0.1f, 0.97f), new Color(0.16f, 0.07f, 0.03f, 0.97f), false, 16f);
        UIKit.GradientBox(t, new Vector2(0f, 46f), new Vector2(588f, 30f), new Color(1f, 1f, 1f, 0.25f), new Color(1f, 1f, 1f, 0f), false, 12f);
        UIKit.Sliced("Rim", t, UIKit.Rim, Vector2.zero, new Vector2(608f, 138f), gold);

        UIKit.Glow(t, new Vector2(-220f, 0f), new Vector2(170f, 170f), UIKit.Alpha(gold, 0.6f));
        UIKit.Sliced("Ring", t, UIKit.Rim, new Vector2(-220f, 0f), new Vector2(108f, 108f), gold);
        UIKit.Picture(t, portrait, new Vector2(-220f, 0f), new Vector2(96f, 96f));

        TextMeshProUGUI head = UIKit.Text(t, "NEW HERO UNLOCKED!", gold, 30f, new Vector2(60f, 30f), new Vector2(440f, 40f));
        head.fontStyle = FontStyles.Bold;
        UIKit.Text(t, HeroUnlocks.Name(hero).ToUpper(), Color.white, 40f, new Vector2(60f, -12f), new Vector2(440f, 46f)).fontStyle = FontStyles.Bold;
        UIKit.Text(t, "Pick them on the hero select screen in your next run.", UIKit.Cream, 15f, new Vector2(60f, -46f), new Vector2(440f, 22f));

        GameAudio.Play(Sfx.Levelup, 1f, 1f, 0f);
        GameAudio.Play(Sfx.Sparkle, 0.8f, 1f, 0f);
        StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        // Wait for the loading screen (it pauses the game) to finish.
        float waited = 0f;
        while (Time.timeScale == 0f && waited < 8f) { waited += Time.unscaledDeltaTime; yield return null; }
        yield return new WaitForSecondsRealtime(0.4f);

        for (float k = 0f; k < 1f; k += Time.unscaledDeltaTime / 0.35f)
        {
            group.alpha = k;
            card.localScale = Vector3.one * Mathf.Lerp(1.25f, 1f, k);
            yield return null;
        }
        group.alpha = 1f; card.localScale = Vector3.one;
        yield return new WaitForSecondsRealtime(4.5f);
        for (float k = 1f; k > 0f; k -= Time.unscaledDeltaTime / 0.8f) { group.alpha = k; yield return null; }
        Destroy(gameObject);
    }
}
