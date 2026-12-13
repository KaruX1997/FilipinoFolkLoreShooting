using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The potion slots at the bottom left of the screen, next to the Q and E skills. Slot 1 is drunk with key 1, slot 2 with
// key 2, and so on. RoomManager fills it with AddSlot() when the run starts, so a new
// potion (walk speed, etc.) only needs one more AddSlot() call there.
public class PotionBar : MonoBehaviour
{
    public class Slot
    {
        public Sprite icon;
        public Sprite[] tierIcons;  // optional: one icon per potion size (PotionTiers), shown for the biggest you carry
        public readonly List<int> held = new List<int>();   // the sizes you carry, e.g. [0, 0, 1]
        public int count => held.Count;
        public Func<bool> isFull;   // true = drinking it now would be a waste
        public Action<int> drink;   // what it does, for a size
        public Func<int, string> popup;   // floating text when drunk, e.g. "+25 HP"
        public Color popupColor = Color.white;
        public Func<float> timeLeft; // for potions that last a while: seconds left, shown on the slot

        public bool showingTimer;
        public float readyAt;   // PotionTiers.DrinkCooldown between two drinks from this slot

        public RectTransform box;
        public Image iconImage;
        public TextMeshProUGUI countText;
    }

    public int maxPerSlot = 3;

    // Height of the bottom row (the Q/E skill slots use it too) and where the potions start.
    public const float RowY = 78f;
    private const float FirstX = 272f;

    private const float SlotSize = 92f;
    private const float Gap = 12f;
    private static readonly Color Ink = new Color(0.25f, 0.14f, 0.1f, 1f);
    private static readonly Color TimerColor = new Color(0.1f, 0.5f, 0.15f, 1f);

    private readonly List<Slot> slots = new List<Slot>();
    private PlayerHealth player;
    private Sprite paper;
    private GameObject canvasObject;

    public void Setup(PlayerHealth playerHealth, Sprite paperSprite)
    {
        player = playerHealth;
        paper = paperSprite;
        canvasObject = RoomIntro.NewScreenCanvas("PotionBarCanvas", 10);
    }

    public Slot AddSlot(Slot slot)
    {
        slots.Add(slot);
        BuildSlot(slot, slots.Count);

        slot.box.anchoredPosition = new Vector2(FirstX + (slots.Count - 1) * (SlotSize + Gap), RowY);
        Refresh(slot);
        return slot;
    }

    public bool IsMaxed(Slot slot) => slot.count >= maxPerSlot;

    public void Add(Slot slot, int tier = 0)
    {
        if (IsMaxed(slot)) return;
        slot.held.Add(tier);
        Refresh(slot);
    }

    private static int Biggest(Slot slot)
    {
        int best = 0;
        foreach (int tier in slot.held) if (tier > best) best = tier;
        return best;
    }

    void Update()
    {
        // Gone when the hero dies.
        if (player == null)
        {
            if (canvasObject != null) canvasObject.SetActive(false);
            return;
        }

        foreach (Slot slot in slots)
        {
            slot.box.localScale = Vector3.Lerp(slot.box.localScale, Vector3.one, Time.unscaledDeltaTime * 10f);
        }

        foreach (Slot slot in slots) UpdateTimer(slot);

        if (Time.timeScale == 0f) return;   // shop or loading screen: 1 and 2 don't drink

        for (int i = 0; i < slots.Count && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) Drink(slots[i]);
        }
    }

    // While a timed potion is working, its slot counts down the seconds instead of "x1".
    private void UpdateTimer(Slot slot)
    {
        if (slot.timeLeft == null) return;

        float left = slot.timeLeft();
        if (left > 0f)
        {
            slot.showingTimer = true;
            slot.countText.text = Mathf.CeilToInt(left) + "s";
            slot.countText.color = TimerColor;
            slot.iconImage.color = Color.white;
        }
        else if (slot.showingTimer)
        {
            slot.showingTimer = false;
            slot.countText.color = Ink;
            Refresh(slot);
        }
    }

    private void Drink(Slot slot)
    {
        if (slot.count <= 0)
        {
            DamagePopup.ShowAbove(player, "NO POTION", Color.white);
            return;
        }

        if (slot.isFull())
        {
            DamagePopup.ShowAbove(player, "FULL", Color.white);
            return;
        }
        if (Time.time < slot.readyAt)
        {
            DamagePopup.ShowAbove(player, "WAIT " + Mathf.CeilToInt(slot.readyAt - Time.time) + "s", Color.white);
            return;
        }
        slot.readyAt = Time.time + PotionTiers.DrinkCooldown;
        GameAudio.Play(Sfx.Potion, 0.9f);

        // The biggest one goes first.
        int tier = Biggest(slot);
        slot.held.Remove(tier);
        slot.drink(tier);
        DamagePopup.ShowAbove(player, slot.popup(tier), slot.popupColor);
        Refresh(slot);
        slot.box.localScale = Vector3.one * 1.25f;   // a little pop
    }

    // An empty slot is greyed out.
    private void Refresh(Slot slot)
    {
        slot.countText.text = "x" + slot.count;
        if (slot.tierIcons != null && slot.tierIcons.Length > 0)
        {
            int tier = Mathf.Min(slot.count > 0 ? Biggest(slot) : 0, slot.tierIcons.Length - 1);
            if (slot.tierIcons[tier] != null) slot.iconImage.sprite = slot.tierIcons[tier];
        }
        slot.iconImage.color = new Color(1f, 1f, 1f, slot.count > 0 ? 1f : 0.3f);
    }

    private void BuildSlot(Slot slot, int number)
    {
        Image back = RoomIntro.NewImage("Slot" + number, canvasObject.transform, paper);
        back.type = Image.Type.Sliced;
        back.pixelsPerUnitMultiplier = 2f;
        slot.box = back.rectTransform;
        slot.box.anchorMin = slot.box.anchorMax = Vector2.zero;   // bottom-left corner of the screen
        slot.box.sizeDelta = new Vector2(SlotSize, SlotSize);

        Sprite first = slot.tierIcons != null && slot.tierIcons.Length > 0 && slot.tierIcons[0] != null ? slot.tierIcons[0] : slot.icon;
        slot.iconImage = RoomIntro.NewImage("Icon", slot.box, first);
        slot.iconImage.preserveAspect = true;
        RoomIntro.Place(slot.iconImage.rectTransform, Vector2.zero, new Vector2(54f, 54f));

        TextMeshProUGUI key = RoomIntro.NewText("Key", slot.box, Ink, 24f);
        key.text = number.ToString();
        RoomIntro.Place(key.rectTransform, new Vector2(-26f, 25f), new Vector2(28f, 28f));

        slot.countText = RoomIntro.NewText("Count", slot.box, Ink, 22f);
        RoomIntro.Place(slot.countText.rectTransform, new Vector2(24f, -24f), new Vector2(36f, 26f));
    }
}
