using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// The "how to beat it" flash card that drops in when you walk into a stage's boss room (after the loading
// screen). Pauses the game; SPACE / ENTER / click FIGHT! starts the fight. The boss's portrait, name, its
// ULTIMATE and the trick to survive it, two more tips and what it is weak to. Tips are written per boss
// below (keyed by prefab name) - edit them here.
public class BossTipsCard : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() => IsOpen = false;

    private class Tips { public string ultimate; public string[] more; }

    private static readonly Dictionary<string, Tips> All = new Dictionary<string, Tips>
    {
        { "Boss_VineWeep", new Tips { ultimate = "Its curse poisons you and NEVER stops by itself. Run to a glowing healing TREE at the edge of the room - touching it cures you.",
            more = new[] { "Poison stacks up to x3 - step out of the green clouds fast.", "Roots burst up under your feet: keep moving." } } },
        { "Boss_Minotaur", new Tips { ultimate = "You can't dodge it. Raise a shield / block, or hit him HARD while he roars (8% of his HP) to break it.",
            more = new[] { "He charges in a straight line - sidestep, don't run away.", "Ground slams leave a red ring first: step out of it." } } },
        { "Boss_Medusa", new Tips { ultimate = "Her eyes turn you to stone. Hide behind a STATUE or ROCK before they open.",
            more = new[] { "Her normal gaze is a straight line - stand to the side.", "Falling rocks: watch the red circles on the floor." } } },
        { "Boss_DarkOracle", new Tips { ultimate = "You can't dodge the curse. Hurt her a lot while she chants (10% of her HP) to break it - save your skills for this.",
            more = new[] { "Curse rain circles fall one after another: keep walking.", "Stay out of her purple cloud." } } },
        { "Boss_Santelmo", new Tips { ultimate = "The falling sun burns the WHOLE room - only the GOLD CIRCLE is safe. Run into it.",
            more = new[] { "He burns everything near him: fight from range.", "Fireball fans: go between the balls, not away." } } },
        { "Boss_RedDragon", new Tips { ultimate = "When she flies up, stand UNDER HER in her SHADOW - the fire never falls there. Everywhere else takes massive damage.",
            more = new[] { "Her breath is a cone in front of her - stay at her side.", "She can't hurt you by touch while she's in the air." } } },
        { "Boss_GraveReaper", new Tips { ultimate = "He takes your soul if you're close. Be MORE THAN 7 STEPS AWAY when he channels.",
            more = new[] { "He calls ghosts (Onre) - kill them fast.", "After his ultimate you're MARKED: +25% damage taken for 6 s. Play safe." } } },
        { "Boss_CryptReaper", new Tips { ultimate = "His chain pulls you in for a poison sweep. Keep a TOMB or PILLAR between you - the chain can't pass it.",
            more = new[] { "He throws the chain every 10 s - stay near cover.", "He calls weeping ghosts (Yurei) - kill them first." } } },
        { "Boss_IceGolem", new Tips { ultimate = "A blizzard freezes the whole room. Stand in the GOLD CIRCLE or you're frozen for 2 s.",
            more = new[] { "Ice slams leave a red ring: step out.", "He slides across the floor - don't stand in his line." } } },
        { "Boss_IceJinn", new Tips { ultimate = "You can't dodge her wish. Burst her down while she channels (10% of her HP) to break it.",
            more = new[] { "Frost nova around her: don't hug her.", "Ice rain falls in circles - keep walking." } } },
        { "Boss_Dracula", new Tips { ultimate = "Below half HP he drains your blood for 6 s and heals himself. Drink potions and keep hitting - outdamage the drain.",
            more = new[] { "He vanishes and bursts up under you - move when he disappears.", "Blood bullets fly in fans: walk between them." } } },
        { "Boss_Demon", new Tips { ultimate = "THREE blasts hit the whole room. The GOLD CIRCLE is safe - it moves and shrinks after every blast. Keep running to it.",
            more = new[] { "Hell rain: red circles on the floor, keep moving.", "Keep a big HP potion ready for the final stage." } } },
    };

    private GameObject canvasObject;
    private float openedAt;

    // Called when the boss room is built: waits for the loading screen, then pauses and shows the card.
    public static void ShowFor(GameObject boss, int stage, RoomIntro intro)
    {
        if (boss == null) return;
        string key = boss.name.Replace("(Clone)", "").Trim();
        if (!All.ContainsKey(key)) return;
        GameAudio.Play(Sfx.MonsterGrowl, 0.9f, 0.85f, 0.5f);
        BossTipsCard card = new GameObject("BossTipsCard").AddComponent<BossTipsCard>();
        card.StartCoroutine(card.WaitThenShow(boss, key, stage, intro));
    }

    private IEnumerator WaitThenShow(GameObject boss, string key, int stage, RoomIntro intro)
    {
        yield return null;
        while (intro != null && intro.IsPlaying) yield return null;
        yield return new WaitForSecondsRealtime(0.25f);
        if (boss == null) { Destroy(gameObject); yield break; }
        Build(boss, key, stage);
        IsOpen = true;
        openedAt = Time.unscaledTime;
        Time.timeScale = 0f;
    }

    void Update()
    {
        if (!IsOpen || Time.unscaledTime - openedAt < 0.5f) return;
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    private void Close()
    {
        if (Time.unscaledTime - openedAt < 0.3f) return;
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (IsOpen) Time.timeScale = 1f;
        IsOpen = false;
        if (canvasObject != null) Destroy(canvasObject);
    }

    private void Build(GameObject boss, string key, int stage)
    {
        Tips tips = All[key];
        MonsterLore.Entry lore = MonsterLore.Of(key);
        MonsterSkills skills = boss.GetComponent<MonsterSkills>();
        MonsterSkill ult = null;
        if (skills != null && skills.skills != null) foreach (MonsterSkill s in skills.skills) if (s != null && s.ultimate) ult = s;

        canvasObject = RoomIntro.NewScreenCanvas("BossTipsCanvas", 87);
        canvasObject.AddComponent<GraphicRaycaster>();
        Transform root = canvasObject.transform;
        UIKit.Shade(root, 0.72f);

        Color blood = new Color(0.75f, 0.12f, 0.1f, 1f);
        UIKit.Glow(root, new Vector2(0f, 0f), new Vector2(1100f, 760f), new Color(0.7f, 0.05f, 0.05f, 0.3f));
        UIKit.Panel(root, new Vector2(0f, -10f), new Vector2(840f, 470f));
        // Title banner
        UIKit.GradientBox(root, new Vector2(0f, 205f), new Vector2(520f, 58f), new Color(0.88f, 0.2f, 0.15f, 1f), new Color(0.35f, 0.04f, 0.04f, 1f), false, 12f);
        UIKit.Sliced("Rim", root, UIKit.Rim, new Vector2(0f, 205f), new Vector2(528f, 64f), UIKit.Gold);
        UIKit.Text(root, "STAGE " + stage + " BOSS · TIPS", Color.white, 26f, new Vector2(0f, 207f), new Vector2(500f, 40f)).characterSpacing = 3f;

        // Left: portrait on a red glow, name, title
        UIKit.Glow(root, new Vector2(-280f, 60f), new Vector2(230f, 230f), new Color(1f, 0.25f, 0.2f, 0.75f));
        Sprite face = HeroHUD.AnitoFace(boss);
        if (face != null)
        {
            Image pic = UIKit.Picture(root, face, new Vector2(-280f, 60f), new Vector2(170f, 170f));
            SpriteRenderer look = boss.GetComponentInChildren<SpriteRenderer>();
            if (look != null) pic.color = new Color(look.color.r, look.color.g, look.color.b, 1f);
        }
        UIKit.Text(root, lore != null ? lore.name.ToUpper() : key, UIKit.Gold, 26f, new Vector2(-280f, -55f), new Vector2(250f, 34f)).fontStyle = FontStyles.Bold;
        UIKit.Text(root, lore != null ? lore.title : "", UIKit.Muted, 14f, new Vector2(-280f, -82f), new Vector2(250f, 22f));
        UIKit.Text(root, Elements(boss), UIKit.Cream, 14f, new Vector2(-280f, -115f), new Vector2(250f, 44f)).enableWordWrapping = true;

        // Right: ULTIMATE plate + the trick, then two tips
        float x = 125f;
        UIKit.GradientBox(root, new Vector2(x, 128f), new Vector2(520f, 34f), new Color(0.85f, 0.62f, 0.15f, 1f), new Color(0.45f, 0.25f, 0.05f, 1f), true, 8f);
        UIKit.Text(root, "ULTIMATE:  " + (ult != null ? ult.name.ToUpper() : "?"), Color.white, 18f, new Vector2(x, 129f), new Vector2(500f, 28f)).fontStyle = FontStyles.Bold;
        UIKit.GradientBox(root, new Vector2(x, 66f), new Vector2(520f, 84f), new Color(0.35f, 0.24f, 0.16f, 0.95f), new Color(0.25f, 0.16f, 0.1f, 0.6f), false, 8f);
        TextMeshProUGUI how = UIKit.Body(root, "<color=#FFD27A><b>HOW TO SURVIVE:</b></color> " + tips.ultimate, UIKit.Cream, 16f, new Vector2(x, 66f), new Vector2(500f, 78f));
        how.fontSizeMin = 10f;

        UIKit.Header(root, "TIPS", new Vector2(x, 2f), 520f, blood, 120f);
        for (int i = 0; i < tips.more.Length; i++)
        {
            float y = -38f - i * 44f;
            UIKit.GradientBox(root, new Vector2(x, y), new Vector2(520f, 38f), new Color(0.3f, 0.22f, 0.18f, 0.85f), new Color(0.3f, 0.22f, 0.18f, 0.15f), true, 8f);
            UIKit.Chip(root, (i + 1).ToString(), new Vector2(x - 238f, y), new Vector2(28f, 24f), blood, 13f);
            TextMeshProUGUI t = UIKit.Body(root, tips.more[i], UIKit.Cream, 15f, new Vector2(x + 18f, y), new Vector2(470f, 34f));
            t.fontSizeMin = 9f;
        }
        UIKit.Text(root, "Every boss uses its ultimate on a timer AND always at 50% and 10% HP.", UIKit.Muted, 13f, new Vector2(x, -132f), new Vector2(520f, 20f));

        UIKit.Button(root, "FIGHT!   (SPACE)", new Vector2(0f, -200f), new Vector2(260f, 54f), blood, Close, 22f);
    }

    private static string Elements(GameObject boss)
    {
        EnemyElement e = boss.GetComponent<EnemyElement>();
        if (e == null) return "";
        string weak = Words(e.extraWeak), resist = Words(e.extraResist);
        return (weak != "" ? "<color=#8FE07A>WEAK:</color> " + weak : "") + (resist != "" ? "\n<color=#FF8A70>RESISTS:</color> " + resist : "");
    }

    private static string Words(Element[] list)
    {
        if (list == null) return "";
        List<string> words = new List<string>();
        foreach (Element el in list) words.Add(GearItem.ElementWord(el));
        return string.Join(", ", words);
    }
}
