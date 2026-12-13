using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The ENHANCE forge at the Shrine (Room/HubLayout). Everything here is saved (Player/GearForge) and paid
// with crystals (Items/CrystalBank):
//   left  = your SLOTS: ENHANCE raises the slot (+8% to whatever item you wear there, max +10; weapon slot
//           +5 / +10 also boost the Q skill), and the slot's gem
//           sockets (click a gem to take it out, click an empty socket to choose where the next gem goes).
//   right = the HIYAS gem bag: click a gem to socket it, MERGE = 3 of a tier -> 1 of the next tier,
//           MAKE = a new Butil of that element for crystals.
// The game pauses while it's open; Esc or CLOSE leaves.
public class EnhanceScreen : MonoBehaviour
{
    // Message colours (light, they sit on dark wood).
    private static readonly Color Ink = new Color(1f, 0.94f, 0.82f, 1f);
    private static readonly Color Good = new Color(0.5f, 0.92f, 0.45f, 1f);
    private static readonly Color Bad = new Color(1f, 0.45f, 0.38f, 1f);

    public static bool IsOpen { get; private set; }

    private PlayerGear gear;
    private Sprite ribbon, paper;
    private GameObject canvasObject;
    private Transform dynamic;           // rebuilt on every change
    private TextMeshProUGUI crystalText, message;
    private GearSlot targetSlot = GearSlot.Weapon;
    private int targetSocket = -1;       // -1 = first empty socket

    public static void Open(PlayerGear gear, Sprite ribbon, Sprite paper)
    {
        if (IsOpen || GearScreen.IsOpen || ShopScreen.IsOpen || MagicBook.IsOpen || gear == null) return;
        EnhanceScreen screen = new GameObject("EnhanceScreen").AddComponent<EnhanceScreen>();
        screen.gear = gear;
        screen.ribbon = ribbon;
        screen.paper = paper;
        screen.Build();
        IsOpen = true;
        Time.timeScale = 0f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) Destroy(gameObject);
    }

    void OnDestroy()
    {
        IsOpen = false;
        Time.timeScale = 1f;
        if (canvasObject != null) Destroy(canvasObject);
    }

    // ---------------------------------------------------------------- actions

    private void LevelUp(GearSlot slot)
    {
        int level = GearForge.Level(gear.heroNumber, slot);
        if (level >= GearForge.MaxLevel) { Say("That slot is already +" + GearForge.MaxLevel + ".", Bad); return; }
        if (!GearForge.LevelUp(gear.heroNumber, slot)) { Say("Not enough crystals!", Bad); return; }
        gear.Refresh();
        int now = level + 1;
        string extra = slot == GearSlot.Weapon && now == 5 ? "  Q skill +15%!" : slot == GearSlot.Weapon && now == 10 ? "  Q skill +30%, costs 10% less!" : "";
        Say(GearFactory.SlotName(slot) + " +" + now + "  (+" + Mathf.RoundToInt(now * GearForge.PerLevel * 100f) + "% to its item)" + extra, Good);
        Sparkle(new Color(1f, 0.7f, 0.3f, 1f));
        Redraw();
    }

    private void ClickSocket(GearSlot slot, int index)
    {
        if (GearForge.GetSocket(gear.heroNumber, slot, index, out Element element, out int tier))
        {
            GearForge.Unsocket(gear.heroNumber, slot, index);
            gear.Refresh();
            Say(GearForge.GemName(element, tier) + " back in the bag.", Ink);
        }
        else Say("Now click a gem on the right to put it in this socket.", Ink);
        targetSlot = slot;
        targetSocket = index;
        Redraw();
    }

    private void ClickGem(Element element, int tier)
    {
        if (GearForge.Count(element, tier) <= 0) { Say(GearForge.GemName(element, tier) + ": " + GearForge.Describe(element, tier), Ink); return; }
        int index = targetSocket;
        if (index < 0 || index >= GearForge.Sockets(targetSlot))
        {
            index = -1;
            for (int i = 0; i < GearForge.Sockets(targetSlot); i++)
                if (!GearForge.GetSocket(gear.heroNumber, targetSlot, i, out _, out _)) { index = i; break; }
            if (index < 0) index = 0;   // all full: swap the first one
        }
        GearForge.Socket(gear.heroNumber, targetSlot, index, element, tier);
        gear.Refresh();
        gear.equipped.TryGetValue(targetSlot, out GearItem item);
        bool resonant = item != null && item.element == element;
        Say(GearForge.GemName(element, tier) + " in " + GearFactory.SlotName(targetSlot) + ": " + GearForge.Describe(element, tier) +
            (resonant ? "  RESONANCE x1.5!" : ""), Good);
        Sparkle(GearItem.ElementColor(element));
        targetSocket = -1;
        Redraw();
    }

    private void Merge(Element element)
    {
        for (int tier = 1; tier < GearForge.MaxTier; tier++)
        {
            if (!GearForge.Merge(element, tier)) continue;
            Say("3 " + GearForge.GemName(element, tier) + " -> 1 " + GearForge.GemName(element, tier + 1) + "!", Good);
            Sparkle(GearItem.ElementColor(element));
            Redraw();
            return;
        }
        Say("You need 3 gems of the same tier to merge.", Bad);
    }

    private void Make(Element element)
    {
        if (!GearForge.Make(element)) { Say("Not enough crystals!", Bad); return; }
        Say("New " + GearForge.GemName(element, 1) + ": " + GearForge.Describe(element, 1), Good);
        Redraw();
    }

    private void Sparkle(Color color)
    {
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.sparkle, gear.transform.position + Vector3.up, 0f, 1.4f, 14f, color: color);
    }

    private void Say(string text, Color color)
    {
        message.text = text;
        message.color = color;
    }

    // ---------------------------------------------------------------- layout

    private void Build()
    {
        canvasObject = RoomIntro.NewScreenCanvas("EnhanceCanvas", 60);
        canvasObject.AddComponent<GraphicRaycaster>();
        Transform root = canvasObject.transform;

        UIKit.Shade(root);
        UIKit.Panel(root, new Vector2(0f, -12f), new Vector2(1200f, 640f));
        UIKit.Title(root, "PANDAY · ENHANCE", 300f, 420f);
        UIKit.Text(root, "Levels and gems stay on your SLOTS for the whole run, so swapping items never wastes crystals.", UIKit.Muted, 14f,
                   new Vector2(-60f, 252f), new Vector2(860f, 22f)).fontStyle = FontStyles.Italic;

        UIKit.Slot(root, new Vector2(-50f, -232f), new Vector2(940f, 40f), new Color(0.45f, 0.38f, 0.34f, 1f));
        message = UIKit.Text(root, "Click ENHANCE on a slot, or click a socket and then a gem on the right.", Ink, 16f, new Vector2(-50f, -231f), new Vector2(920f, 36f));
        message.enableWordWrapping = true;
        UIKit.Button(root, "CLOSE  (Esc)", new Vector2(0f, -284f), new Vector2(240f, 42f), UIKit.Stone, () => Destroy(gameObject), 16f);

        Redraw();
    }

    private void Redraw()
    {
        if (dynamic != null) Destroy(dynamic.gameObject);
        RectTransform holder = new GameObject("Dynamic", typeof(RectTransform)).GetComponent<RectTransform>();
        holder.SetParent(canvasObject.transform, false);
        RoomIntro.Stretch(holder);
        dynamic = holder;

        crystalText = UIKit.CrystalPurse(dynamic, new Vector2(520f, 252f));

        // ---- slots (left)
        UIKit.Header(dynamic, "PUWESTO · SLOTS", new Vector2(-300f, 215f), 560f, UIKit.Red, 170f);
        GearSlot[] slots = gear.Slots;
        float rowHeight = slots.Length > 3 ? 100f : 124f;
        for (int i = 0; i < slots.Length; i++)
        {
            GearSlot slot = slots[i];
            float y = 150f - i * rowHeight;
            bool picked = slot == targetSlot;
            Image back = UIKit.Slot(dynamic, new Vector2(-300f, y), new Vector2(560f, rowHeight - 8f),
                                    picked ? new Color(0.62f, 0.52f, 0.4f, 1f) : new Color(0.45f, 0.38f, 0.34f, 1f));
            back.raycastTarget = true;
            Clickable(back, () => { targetSlot = slot; targetSocket = -1; Redraw(); });
            if (picked) UIKit.Sliced("Rim", back.transform, UIKit.Rim, Vector2.zero, new Vector2(566f, rowHeight - 2f), UIKit.Gold).raycastTarget = false;
            Transform t = back.transform;

            gear.equipped.TryGetValue(slot, out GearItem item);
            Color tone = item != null ? item.DisplayColor : UIKit.Stone;
            UIKit.Slot(t, new Vector2(-236f, 0f), new Vector2(68f, 68f), Color.Lerp(new Color(0.5f, 0.45f, 0.42f, 1f), tone, 0.3f));
            if (item != null) UIKit.Glow(t, new Vector2(-236f, 0f), new Vector2(76f, 76f), new Color(tone.r, tone.g, tone.b, 0.5f));
            UIKit.Picture(t, item != null ? item.icon : null, new Vector2(-236f, 0f), new Vector2(50f, 50f));

            int level = GearForge.Level(gear.heroNumber, slot);
            TextMeshProUGUI name = UIKit.Text(t, GearFactory.SlotName(slot).ToUpper(), UIKit.Gold, 16f, new Vector2(-120f, 28f), new Vector2(140f, 22f));
            name.alignment = TextAlignmentOptions.MidlineLeft;
            UIKit.Chip(t, "+" + level, new Vector2(-28f, 28f), new Vector2(40f, 20f), level > 0 ? UIKit.Dim(UIKit.Gold, 0.75f) : UIKit.Stone, 12f);
            TextMeshProUGUI worn = UIKit.Text(t, item != null ? item.name : "<i>nothing worn</i>", item != null ? Color.Lerp(tone, Color.white, 0.4f) : UIKit.Muted,
                                              12f, new Vector2(-95f, 8f), new Vector2(190f, 18f));
            worn.alignment = TextAlignmentOptions.MidlineLeft;
            worn.fontSizeMin = 8f;

            // Level pips: one per level, gold when reached (5 and 10 are bigger: the weapon milestones).
            for (int p = 0; p < GearForge.MaxLevel; p++)
            {
                bool big = (p + 1) % 5 == 0;
                Image pip = UIKit.Sliced("Pip", t, UIKit.Pill, new Vector2(-183f + p * 17f, -14f), big ? new Vector2(14f, 14f) : new Vector2(11f, 11f),
                                         p < level ? UIKit.Gold : new Color(0.25f, 0.22f, 0.2f, 1f));
                pip.raycastTarget = false;
            }
            string bonus = "+" + Mathf.RoundToInt(level * GearForge.PerLevel * 100f) + "% to its item";
            if (slot == GearSlot.Weapon) bonus += level >= 10 ? "  ·  Q +30%, -10% cost" : level >= 5 ? "  ·  Q +15%" : "  ·  +5: Q +15%";
            TextMeshProUGUI bonusText = UIKit.Text(t, bonus, UIKit.Cream, 11f, new Vector2(-95f, -32f), new Vector2(190f, 16f));
            bonusText.alignment = TextAlignmentOptions.MidlineLeft;
            bonusText.fontStyle = FontStyles.Normal;
            bonusText.fontSizeMin = 8f;

            // Gem sockets.
            int sockets = GearForge.Sockets(slot);
            for (int s = 0; s < sockets; s++)
            {
                int index = s;
                bool full = GearForge.GetSocket(gear.heroNumber, slot, s, out Element element, out int tier);
                bool chosen = picked && s == targetSocket;
                Vector2 at = new Vector2(64f + s * 50f, 0f);
                Image socket = UIKit.Slot(t, at, new Vector2(44f, 44f), full ? Color.Lerp(new Color(0.5f, 0.45f, 0.42f, 1f), GearItem.ElementColor(element), 0.4f) : new Color(0.3f, 0.27f, 0.25f, 1f));
                Clickable(socket, () => ClickSocket(slot, index));
                if (chosen) UIKit.Sliced("Rim", socket.transform, UIKit.Rim, Vector2.zero, new Vector2(50f, 50f), UIKit.Gold).raycastTarget = false;
                if (full)
                {
                    bool resonant = item != null && item.element == element;
                    if (resonant) UIKit.Glow(socket.transform, Vector2.zero, new Vector2(56f, 56f), new Color(1f, 0.85f, 0.4f, 0.7f)).raycastTarget = false;
                    UIKit.Picture(socket.transform, GearForge.Icon(element), Vector2.zero, new Vector2(34f, 34f)).raycastTarget = false;
                    UIKit.Chip(socket.transform, tier.ToString(), new Vector2(14f, -14f), new Vector2(16f, 14f), UIKit.Dim(GearItem.ElementColor(element), 0.6f), 10f).raycastTarget = false;
                }
                else UIKit.Text(socket.transform, "+", new Color(1f, 1f, 1f, 0.3f), 22f, Vector2.zero, new Vector2(40f, 40f)).raycastTarget = false;
            }
            UIKit.Text(t, "GEMS", UIKit.Muted, 10f, new Vector2(64f + (sockets - 1) * 25f, 32f), new Vector2(80f, 14f));

            // ENHANCE button with the crystal price.
            bool maxed = level >= GearForge.MaxLevel;
            int price = GearForge.LevelPrice(level);
            bool afford = CrystalBank.Count >= price;
            TextMeshProUGUI label = UIKit.Button(t, maxed ? "MAX" : "ENHANCE", new Vector2(205f, 8f), new Vector2(118f, 40f),
                                                 maxed ? UIKit.Dim(UIKit.Gold, 0.8f) : afford ? UIKit.Good : UIKit.Stone, () => LevelUp(slot), 15f, maxed || afford);
            if (!maxed)
            {
                label.rectTransform.anchoredPosition = new Vector2(0f, 7f);
                label.rectTransform.sizeDelta = new Vector2(106f, 18f);
                UIKit.Picture(label.transform.parent, CrystalBank.Icon, new Vector2(-14f, -9f), new Vector2(16f, 16f)).raycastTarget = false;
                TextMeshProUGUI cost = UIKit.Text(label.transform.parent, price.ToString(), afford ? Color.white : UIKit.BadText, 12f, new Vector2(10f, -9f), new Vector2(40f, 16f));
                cost.alignment = TextAlignmentOptions.MidlineLeft;
            }
        }

        // ---- gem bag (right)
        UIKit.Header(dynamic, "HIYAS · GEMS", new Vector2(300f, 215f), 560f, UIKit.Purple, 170f);
        for (int tier = 1; tier <= GearForge.MaxTier; tier++)
        {
            TextMeshProUGUI head = UIKit.Text(dynamic, GearForge.TierNames[tier], UIKit.Muted, 11f, new Vector2(198f + tier * 50f, 190f), new Vector2(50f, 16f));
            head.fontSizeMin = 7f;
        }
        UIKit.Text(dynamic, "x3 = 1 up", UIKit.Muted, 10f, new Vector2(500f, 190f), new Vector2(60f, 16f));
        UIKit.Text(dynamic, "NEW", UIKit.Muted, 10f, new Vector2(556f, 190f), new Vector2(50f, 16f));
        Element[] elements = GearForge.GemElements;
        for (int i = 0; i < elements.Length; i++)
        {
            Element element = elements[i];
            Color tone = GearItem.ElementColor(element);
            float y = 166f - i * 31f;
            if (i % 2 == 0) UIKit.Sliced("Band", dynamic, null, new Vector2(300f, y), new Vector2(556f, 30f), new Color(1f, 1f, 1f, 0.04f));
            UIKit.Picture(dynamic, GearForge.Icon(element), new Vector2(40f, y), new Vector2(26f, 26f));
            TextMeshProUGUI word = UIKit.Text(dynamic, GearItem.ElementWord(element), Color.Lerp(tone, Color.white, 0.35f), 13f, new Vector2(108f, y), new Vector2(100f, 24f));
            word.alignment = TextAlignmentOptions.MidlineLeft;
            word.fontSizeMin = 8f;
            for (int tier = 1; tier <= GearForge.MaxTier; tier++)
            {
                int t = tier;
                int count = GearForge.Count(element, tier);
                Image cell = UIKit.Slot(dynamic, new Vector2(198f + tier * 50f, y), new Vector2(44f, 26f),
                                        count > 0 ? Color.Lerp(new Color(0.5f, 0.45f, 0.42f, 1f), tone, 0.3f + 0.12f * tier) : new Color(0.28f, 0.25f, 0.23f, 1f));
                Clickable(cell, () => ClickGem(element, t));
                UIKit.Text(cell.transform, count > 0 ? count.ToString() : "-", count > 0 ? Color.white : new Color(1f, 1f, 1f, 0.3f), 14f, new Vector2(0f, 1f), new Vector2(40f, 22f)).raycastTarget = false;
            }
            bool canMerge = CanMerge(element);
            UIKit.Button(dynamic, "MERGE", new Vector2(500f, y), new Vector2(58f, 26f), UIKit.Purple, () => Merge(element), 11f, canMerge);
            bool afford = CrystalBank.Count >= GearForge.MakePrice;
            TextMeshProUGUI make = UIKit.Button(dynamic, "", new Vector2(556f, y), new Vector2(50f, 26f), UIKit.Blue, () => Make(element), 11f, afford);
            UIKit.Picture(make.transform.parent, CrystalBank.Icon, new Vector2(-10f, 1f), new Vector2(15f, 15f)).raycastTarget = false;
            UIKit.Text(make.transform.parent, GearForge.MakePrice.ToString(), afford ? Color.white : UIKit.BadText, 12f, new Vector2(10f, 1f), new Vector2(24f, 18f));
        }
    }

    private static bool CanMerge(Element element)
    {
        for (int tier = 1; tier < GearForge.MaxTier; tier++) if (GearForge.Count(element, tier) >= 3) return true;
        return false;
    }

    private static void Clickable(Image image, System.Action onClick)
    {
        image.raycastTarget = true;
        Button button = image.gameObject.AddComponent<Button>();
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        ColorBlock colors = ColorBlock.defaultColorBlock;
        colors.highlightedColor = new Color(1.2f, 1.15f, 1.05f, 1f);
        colors.colorMultiplier = 1.3f;
        button.colors = colors;
        button.targetGraphic = image;
        button.onClick.AddListener(() => onClick());
    }
}
