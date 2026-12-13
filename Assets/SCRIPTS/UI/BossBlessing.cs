using UnityEngine;
using UnityEngine.UI;
using TMPro;

// After a stage boss falls: pick ONE blessing card (the hero's only "level up").
//   BUHAY  = more max HP        DIWA = more max energy / mana        BILIS = faster walking (Bagani: TIBAY = armor)
// Picking one also heals you to full. Other growth comes from stat potions (shop), gear and the forge.
// Pauses the game; click a card or press Z / X / C (WASD walks, 1-4 are potions).
public class BossBlessing : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    public const float HpGainPct = 0.15f;   // of the hero's starting max HP, per card
    public const int EnergyGain = 15;
    public const float SpeedGain = 0.2f;     // walk speed per card (base 4)
    public const float MaxWalkSpeed = 5.6f;
    public const float ArmorGain = 4f;        // Bagani's TIBAY card: armor % per pick
    public const float MaxBlessingArmor = 28f;
    private bool bagani;

    private GameObject player, canvasObject;
    private System.Action done;
    private float openedAt;
    private bool speedOffered;
    private static int baseMaxHealth;        // the hero's max HP at the start of the run
    private static int baseFor = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() { IsOpen = false; baseFor = -1; baseMaxHealth = 0; }

    // The hero's base HP, remembered once per run (RoomManager.BeginRun calls this for a new run).
    public static void RememberBase(GameObject player, bool newRun)
    {
        PlayerHealth health = player != null ? player.GetComponent<PlayerHealth>() : null;
        if (health == null) return;
        if (newRun || baseFor < 0) { baseMaxHealth = health.maxHealth; baseFor = 1; }
    }

    private static int HpGain(PlayerHealth h) => Mathf.Max(5, Mathf.RoundToInt((baseMaxHealth > 0 ? baseMaxHealth : h.maxHealth) * HpGainPct));

    public static void Open(GameObject player, RoomManager rooms, System.Action onDone)
    {
        if (IsOpen || player == null) { onDone?.Invoke(); return; }
        GameAudio.Play(Sfx.Sparkle, 0.8f);
        BossBlessing screen = new GameObject("BossBlessing").AddComponent<BossBlessing>();
        screen.player = player;
        screen.done = onDone;
        screen.Build(rooms);
        screen.openedAt = Time.unscaledTime;
        IsOpen = true;
        Time.timeScale = 0f;
    }

    void Update()
    {
        if (Time.unscaledTime - openedAt < 0.4f) return;   // no accidental pick from a held key
        if (Input.GetKeyDown(KeyCode.Z)) Pick(0);
        else if (Input.GetKeyDown(KeyCode.X)) Pick(1);
        else if (Input.GetKeyDown(KeyCode.C) && speedOffered) Pick(2);
    }

    void OnDestroy()
    {
        IsOpen = false;
        Time.timeScale = 1f;
        if (canvasObject != null) Destroy(canvasObject);
    }

    private void Pick(int which)
    {
        if (Time.unscaledTime - openedAt < 0.4f) return;
        GameAudio.Play(Sfx.Heal, 0.9f, 1f, 0f);
        PlayerHealth health = player.GetComponent<PlayerHealth>();
        PlayerEnergy energy = player.GetComponent<PlayerEnergy>();
        PlayerController walker = player.GetComponent<PlayerController>();
        string text = "";
        Color colour = Color.white;
        switch (which)
        {
            case 0:
                if (health != null) { int gain = HpGain(health); health.SetMaxHealth(health.maxHealth + gain); text = "+" + gain + " MAX HP!"; }
                colour = new Color(1f, 0.45f, 0.4f, 1f);
                break;
            case 1:
                if (energy != null) { energy.maxEnergy += EnergyGain; text = "+" + EnergyGain + " MAX " + EnergyWord().ToUpper() + "!"; }
                colour = new Color(0.45f, 0.75f, 1f, 1f);
                break;
            default:
                if (bagani)
                {
                    PlayerGear gear = player.GetComponent<PlayerGear>();
                    if (gear != null) { gear.blessingArmorPct += ArmorGain; gear.Refresh(); }
                    text = "+" + Mathf.RoundToInt(ArmorGain) + "% ARMOR!";
                    colour = new Color(1f, 0.82f, 0.4f, 1f);
                    break;
                }
                if (walker != null) { walker.speed = Mathf.Min(MaxWalkSpeed, walker.speed + SpeedGain); text = "FASTER WALK!"; }
                colour = new Color(0.5f, 1f, 0.55f, 1f);
                break;
        }
        // The blessing heals everything.
        if (health != null) health.Heal(health.maxHealth);
        if (energy != null) energy.GainEnergy(energy.maxEnergy);
        if (health != null) DamagePopup.ShowAbove(health, text, colour);
        if (WeaponSkill.Effects != null) EffectPlayer.Play(WeaponSkill.Effects.spiritRise, player.transform.position, 0f, 1.6f, 18f, color: colour);
        System.Action after = done;
        Destroy(gameObject);
        after?.Invoke();
    }

    private static string EnergyWord()
    {
        PlayerHUD hud = FindAnyObjectByType<PlayerHUD>();
        return hud != null ? hud.energyLabel : "Energy";
    }

    // ---------------------------------------------------------------- building

    private void Build(RoomManager rooms)
    {
        canvasObject = RoomIntro.NewScreenCanvas("BlessingCanvas", 88);
        canvasObject.AddComponent<GraphicRaycaster>();
        Transform root = canvasObject.transform;
        UIKit.Shade(root, 0.75f);
        UIKit.Title(root, "BASBAS · BLESSING", 250f, 440f);
        UIKit.Text(root, "Boss beaten! Pick one - it also heals you to full.", UIKit.Cream, 17f, new Vector2(0f, 200f), new Vector2(700f, 26f));

        PlayerHealth health = player.GetComponent<PlayerHealth>();
        PlayerEnergy energy = player.GetComponent<PlayerEnergy>();
        PlayerController walker = player.GetComponent<PlayerController>();
        PlayerGear worn = player.GetComponent<PlayerGear>();
        bagani = worn != null && worn.heroNumber == 1;
        // Third card: Bagani = TIBAY (armor), the others = BILIS (walk speed). Hidden once maxed.
        speedOffered = bagani ? worn.blessingArmorPct < MaxBlessingArmor - 0.01f
                              : walker != null && walker.speed < MaxWalkSpeed - 0.01f;

        DropSettings drops = rooms != null ? rooms.drops : null;
        Sprite hpIcon = drops != null && drops.healthPotionTiers != null && drops.healthPotionTiers.Length > 3 ? drops.healthPotionTiers[3] : null;
        Sprite enIcon = drops != null && drops.spiritPotionTiers != null && drops.spiritPotionTiers.Length > 3 ? drops.spiritPotionTiers[3] : null;
        Sprite spIcon = drops != null && drops.speedPotionTiers != null && drops.speedPotionTiers.Length > 3 ? drops.speedPotionTiers[3] : null;

        string word = EnergyWord();
        int count = speedOffered ? 3 : 2;
        float gap = 230f, x0 = -(count - 1) * gap / 2f;
        Card(root, 0, "Z", "BUHAY", "Life", hpIcon, new Color(0.75f, 0.2f, 0.18f, 1f),
             "+" + (health != null ? HpGain(health) : 0) + " max HP",
             health != null ? health.maxHealth + "  →  " + (health.maxHealth + HpGain(health)) : "", new Vector2(x0, -10f));
        Card(root, 1, "X", "DIWA", "Spirit", enIcon, new Color(0.2f, 0.42f, 0.78f, 1f),
             "+" + EnergyGain + " max " + word,
             energy != null ? Mathf.RoundToInt(energy.maxEnergy) + "  →  " + Mathf.RoundToInt(energy.maxEnergy + EnergyGain) : "", new Vector2(x0 + gap, -10f));
        if (speedOffered && bagani)
            Card(root, 2, "C", "TIBAY", "Toughness", (worn.equipped.TryGetValue(GearSlot.Shield, out GearItem shield) && shield != null ? shield.icon : null), new Color(0.72f, 0.52f, 0.16f, 1f),
                 "+" + Mathf.RoundToInt(ArmorGain) + "% armor (less damage taken)",
                 Mathf.RoundToInt(worn.ArmorPct) + "%  →  " + Mathf.RoundToInt(Mathf.Min(PlayerGear.MaxArmorPct, worn.ArmorPct + ArmorGain)) + "%",
                 new Vector2(x0 + gap * 2f, -10f));
        else if (speedOffered)
            Card(root, 2, "C", "BILIS", "Swiftness", spIcon, new Color(0.22f, 0.6f, 0.3f, 1f),
                 "Walk faster", Mathf.RoundToInt(walker.speed / 4f * 100f) + "%  →  " + Mathf.RoundToInt(Mathf.Min(MaxWalkSpeed, walker.speed + SpeedGain) / 4f * 100f) + "%",
                 new Vector2(x0 + gap * 2f, -10f));
        UIKit.Text(root, "Attack speed, STR, INT and DEX: stat potions in the shop. More power: gear, sets and the forge.",
                   UIKit.Muted, 13f, new Vector2(0f, -215f), new Vector2(760f, 22f));
    }

    private void Card(Transform root, int which, string key, string name, string english, Sprite icon, Color colour,
                      string effect, string change, Vector2 at)
    {
        Image panel = UIKit.Panel(root, at, new Vector2(210f, 300f));
        UIKit.GradientBox(panel.transform, new Vector2(0f, 60f), new Vector2(180f, 130f), Color.Lerp(colour, Color.white, 0.25f), UIKit.Dim(colour, 0.5f), false, 8f);
        UIKit.Glow(panel.transform, new Vector2(0f, 60f), new Vector2(150f, 150f), UIKit.Alpha(colour, 0.6f));
        if (icon != null) UIKit.Picture(panel.transform, icon, new Vector2(0f, 60f), new Vector2(84f, 84f));
        UIKit.Text(panel.transform, name, UIKit.Gold, 26f, new Vector2(0f, -22f), new Vector2(190f, 32f)).fontStyle = FontStyles.Bold;
        UIKit.Text(panel.transform, english, UIKit.Muted, 13f, new Vector2(0f, -46f), new Vector2(190f, 18f));
        UIKit.Text(panel.transform, effect, UIKit.Cream, 17f, new Vector2(0f, -74f), new Vector2(190f, 24f));
        UIKit.Text(panel.transform, change, UIKit.GoodText, 15f, new Vector2(0f, -98f), new Vector2(190f, 22f));
        UIKit.Button(panel.transform, "PICK  [" + key + "]", new Vector2(0f, -128f), new Vector2(150f, 34f), colour, () => Pick(which), 16f);
    }
}
