using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One thing for sale. To sell something new, add another ShopOffer to the list in
// RoomManager.OpenShop().
public class ShopOffer
{
    public string name;
    public string effect;
    public Sprite icon;
    public int price;
    public Func<string> whyNot;   // returns a reason you can't use it ("HP is full"), or null
    public Action give;           // what buying it does
    public Func<string> owned;    // e.g. "1/3", how many you carry

    public bool comingSoon;       // an empty slot for a future item

    // Where it sits in the shop grid: a row per potion, a column per size.
    public int row;
    public int column;
    public string rowLabel;       // e.g. "HP", shown at the left of the row
    public bool locked;           // shown, but can't be bought yet (unlocks in a later stage)
    public string columnTitle;    // e.g. "MINI", shown above the column (taken from the top row)
    public int page;              // 0 = POTIONS tab, 1 = STATS tab
    public Func<int> priceNow;    // optional: a price that changes (stat potions get dearer each buy)
    public bool crystals;         // paid in crystals (Items/CrystalBank) instead of gold

    public int Price => priceNow != null ? priceNow() : price;
}

// The pop-up shop. The game pauses while it's open. Click a card to buy, and the LEAVE
// button (or Esc) to close. Cards are in a grid: one row per potion, one column per size.
// Offers with page 1 go on a second tab (STATS); the tab buttons only show if there is one.
public class ShopScreen : MonoBehaviour
{
    // Light text colours: everything sits on dark wood (UI/UIKit).
    private static readonly Color Ink = new Color(1f, 0.94f, 0.82f, 1f);
    private static readonly Color Bad = new Color(1f, 0.45f, 0.38f, 1f);
    private static readonly Color Good = new Color(0.5f, 0.92f, 0.45f, 1f);

    private class Card
    {
        public ShopOffer offer;
        public Button button;
        public Image icon;
        public TextMeshProUGUI price;
        public TextMeshProUGUI effect;
        public Image back;
        public Image priceIcon;
        public Image pricePlate;
        public float flashUntil;
    }

    private class RowHeader
    {
        public ShopOffer offer;
        public TextMeshProUGUI owned;
    }

    private readonly List<RowHeader> rows = new List<RowHeader>();
    private readonly List<GameObject>[] pages = { new List<GameObject>(), new List<GameObject>() };
    private readonly List<Button> tabs = new List<Button>();
    private Sprite coinSprite;
    private static readonly float[] RowY = { 128f, 22f, -84f, -190f };
    private static readonly float[] ColumnX = { -290f, -40f, 210f, 460f };
    private const float CardWidth = 238f, CardHeight = 98f;

    private readonly List<Card> cards = new List<Card>();
    private PlayerCurrency gold;
    private Action onBought;
    private Sprite paper;
    private GameObject canvasObject;
    private TextMeshProUGUI goldText, crystalText;
    private TextMeshProUGUI message;

    public static bool IsOpen { get; private set; }

    public static void Open(List<ShopOffer> offers, PlayerCurrency gold, Sprite ribbon, Sprite paper, Sprite coin, Action onBought)
    {
        if (IsOpen) return;
        GameAudio.Play(Sfx.Door, 0.6f);

        ShopScreen shop = new GameObject("ShopScreen").AddComponent<ShopScreen>();
        shop.gold = gold;
        shop.paper = paper;
        shop.onBought = onBought;
        shop.Build(offers, ribbon, coin);

        IsOpen = true;
        Time.timeScale = 0f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) Close();
        // A bought card flashes gold for a moment.
        foreach (Card card in cards)
        {
            if (card.flashUntil <= 0f) continue;
            float left = card.flashUntil - Time.unscaledTime;
            if (left <= 0f) { card.flashUntil = 0f; card.back.color = CardColour(card.offer); continue; }
            card.back.color = Color.Lerp(CardColour(card.offer), UIKit.Gold, left / 0.35f);
        }
    }

    private void Close()
    {
        Destroy(gameObject);
    }

    // Runs on Close and also if the scene is reloaded, so the game never stays paused.
    void OnDestroy()
    {
        IsOpen = false;
        Time.timeScale = 1f;
        if (canvasObject != null) Destroy(canvasObject);
    }

    private void Buy(Card card)
    {
        ShopOffer offer = card.offer;
        if (offer.comingSoon) return;

        string reason = offer.whyNot != null ? offer.whyNot() : null;
        if (reason != null)
        {
            Say(reason, Bad);
        }
        else if (offer.crystals ? !CrystalBank.Spend(offer.Price) : !gold.SpendRelics(offer.Price))
        {
            Say(offer.crystals ? "Not enough crystals!" : "Not enough gold!", Bad);
        }
        else
        {
            offer.give();
            GameAudio.Play(Sfx.Coin, 0.9f);
            Say("Bought " + (offer.rowLabel != null ? offer.rowLabel + " " : "") + offer.name + "!", Good);
            card.flashUntil = Time.unscaledTime + 0.35f;
            onBought?.Invoke();
        }

        Refresh();
    }

    private void Say(string text, Color color)
    {
        message.text = text;
        message.color = color;
    }

    // Updates your gold and greys out what you can't afford.
    private void Refresh()
    {
        goldText.text = gold.relics.ToString();
        if (crystalText != null) crystalText.text = CrystalBank.Count.ToString();

        foreach (Card card in cards)
        {
            bool locked = card.offer.locked || card.offer.comingSoon;
            bool canBuy = !locked && (card.offer.crystals ? CrystalBank.Count : gold.relics) >= card.offer.Price;
            card.button.interactable = !card.offer.comingSoon;
            card.icon.color = locked ? new Color(0.35f, 0.35f, 0.35f, 0.8f) : new Color(1f, 1f, 1f, canBuy ? 1f : 0.5f);
            card.price.color = locked ? UIKit.Muted : canBuy ? Color.white : Bad;
            card.price.text = card.offer.comingSoon ? "" : locked ? "LOCKED" : card.offer.Price.ToString();
            card.priceIcon.enabled = !locked;
            card.priceIcon.sprite = card.offer.crystals ? CrystalBank.Icon : coinSprite;
            card.pricePlate.color = locked ? UIKit.Stone : canBuy ? new Color(0.25f, 0.5f, 0.25f, 1f) : new Color(0.32f, 0.26f, 0.24f, 1f);
        }

        foreach (RowHeader row in rows)
        {
            if (row.offer.owned != null) row.owned.text = row.offer.owned();
        }
    }

    // ---------------------------------------------------------------- building the window

    // Each row's colour, from its label (HP red, SPIRIT blue, ...).
    private static Color RowColour(string label)
    {
        switch ((label ?? "").ToUpperInvariant())
        {
            case "HP": case "STR": return new Color(0.72f, 0.2f, 0.18f, 1f);
            case "SPIRIT": case "INT": return new Color(0.24f, 0.44f, 0.8f, 1f);
            case "LUNAS": return new Color(0.6f, 0.3f, 0.7f, 1f);
            case "SPEED": case "DEX": return new Color(0.3f, 0.62f, 0.3f, 1f);
            case "CRYSTAL": return new Color(0.55f, 0.3f, 0.82f, 1f);
            default: return new Color(0.6f, 0.5f, 0.3f, 1f);
        }
    }

    private static Color CardColour(ShopOffer offer) =>
        offer.locked || offer.comingSoon ? new Color(0.3f, 0.27f, 0.25f, 1f) : Color.Lerp(new Color(0.48f, 0.42f, 0.38f, 1f), RowColour(offer.rowLabel), 0.22f);

    private void Build(List<ShopOffer> offers, Sprite ribbonSprite, Sprite coin)
    {
        coinSprite = coin;
        canvasObject = RoomIntro.NewScreenCanvas("ShopCanvas", 80);
        canvasObject.AddComponent<GraphicRaycaster>();   // makes the buttons clickable
        Transform root = canvasObject.transform;

        UIKit.Shade(root);
        UIKit.Panel(root, new Vector2(0f, -14f), new Vector2(1230f, 650f));
        UIKit.Title(root, "SHOP", 304f, 300f);

        // Wallet, top right: gold + crystals.
        Image goldBack = UIKit.Slot(root, new Vector2(400f, 238f), new Vector2(130f, 42f), new Color(0.75f, 0.6f, 0.3f, 1f));
        UIKit.Picture(goldBack.transform, coin, new Vector2(-40f, 0f), new Vector2(34f, 34f));
        goldText = UIKit.Text(goldBack.transform, "", Ink, 24f, new Vector2(16f, 1f), new Vector2(80f, 36f));
        goldText.alignment = TextAlignmentOptions.MidlineLeft;
        crystalText = UIKit.CrystalPurse(root, new Vector2(540f, 238f));

        bool hasStats = false;
        foreach (ShopOffer offer in offers)
        {
            int p = Mathf.Clamp(offer.page, 0, pages.Length - 1);
            if (p == 1) hasStats = true;
            List<GameObject> page = pages[p];

            int r = Mathf.Clamp(offer.row, 0, RowY.Length - 1);
            int c = Mathf.Clamp(offer.column, 0, ColumnX.Length - 1);
            page.Add(BuildCard(root, offer, ColumnX[c], RowY[r]));

            // Column title (the size) above the top row.
            if (offer.row == 0 && !string.IsNullOrEmpty(offer.columnTitle))
                page.Add(UIKit.Chip(root, offer.columnTitle, new Vector2(ColumnX[c], 190f), new Vector2(120f, 22f), new Color(0.35f, 0.26f, 0.18f, 1f), 13f).gameObject);

            // Row plate + how many you carry, left of the first card in the row.
            if (offer.column == 0)
            {
                Color colour = RowColour(offer.rowLabel);
                Image plate = UIKit.Sliced("Row" + r, root, UIKit.Pill, new Vector2(-510f, RowY[r] + 12f), new Vector2(128f, 36f), colour);
                UIKit.Text(plate.transform, offer.rowLabel, Color.white, 20f, new Vector2(0f, 2f), new Vector2(118f, 30f)).characterSpacing = 3f;
                page.Add(plate.gameObject);
                RowHeader header = new RowHeader
                {
                    offer = offer,
                    owned = UIKit.Text(root, "", UIKit.Muted, 14f, new Vector2(-510f, RowY[r] - 22f), new Vector2(128f, 22f))
                };
                page.Add(header.owned.gameObject);
                rows.Add(header);
            }
        }

        // Tabs: POTIONS / STATS, top left.
        if (hasStats)
        {
            string[] names = { "POTIONS", "STATS" };
            for (int i = 0; i < names.Length; i++)
            {
                int pageNumber = i;
                TextMeshProUGUI label = UIKit.Button(root, names[i], new Vector2(-500f + i * 150f, 238f), new Vector2(140f, 40f), UIKit.Stone, () => ShowPage(pageNumber), 17f);
                tabs.Add(label.transform.parent.GetComponent<Button>());
            }
        }
        ShowPage(0);

        UIKit.Slot(root, new Vector2(-160f, -280f), new Vector2(760f, 40f), new Color(0.45f, 0.38f, 0.34f, 1f));
        message = UIKit.Text(root, "Click a potion to buy it. You carry up to 3 of each kind.", Ink, 17f, new Vector2(-160f, -279f), new Vector2(740f, 34f));
        UIKit.Button(root, "LEAVE  (Esc)", new Vector2(390f, -280f), new Vector2(240f, 44f), UIKit.Stone, Close, 17f);

        Refresh();
    }

    private void ShowPage(int page)
    {
        for (int p = 0; p < pages.Length; p++)
        {
            foreach (GameObject thing in pages[p]) thing.SetActive(p == page);
        }
        for (int i = 0; i < tabs.Count; i++)
        {
            Color c = i == page ? UIKit.Red : UIKit.Stone;
            ColorBlock colors = tabs[i].colors;
            colors.normalColor = c;
            colors.selectedColor = c;
            colors.highlightedColor = Color.Lerp(c, Color.white, 0.25f);
            tabs[i].colors = colors;
        }
    }

    private GameObject BuildCard(Transform root, ShopOffer offer, float x, float y)
    {
        Color rowColour = RowColour(offer.rowLabel);
        Image back = UIKit.Slot(root, new Vector2(x, y), new Vector2(CardWidth, CardHeight), CardColour(offer));
        back.name = "Card " + offer.rowLabel + " " + offer.name;
        back.raycastTarget = true;

        Card card = new Card { offer = offer, back = back };
        card.button = back.gameObject.AddComponent<Button>();
        card.button.navigation = new Navigation { mode = Navigation.Mode.None };   // Space shouldn't re-buy
        card.button.onClick.AddListener(() => Buy(card));
        ColorBlock colors = ColorBlock.defaultColorBlock;
        colors.highlightedColor = new Color(1.25f, 1.2f, 1.1f, 1f);
        colors.disabledColor = Color.white;
        colors.colorMultiplier = 1.3f;
        card.button.colors = colors;
        card.button.targetGraphic = back;

        Transform t = back.transform;
        if (!offer.locked && !offer.comingSoon)
            UIKit.Glow(t, new Vector2(-78f, 2f), new Vector2(84f, 80f), new Color(rowColour.r, rowColour.g, rowColour.b, 0.55f)).raycastTarget = false;
        card.icon = UIKit.Picture(t, offer.icon, new Vector2(-78f, 2f), new Vector2(62f, 62f));
        card.icon.raycastTarget = false;

        TextMeshProUGUI name = UIKit.Text(t, offer.name, Ink, 19f, new Vector2(34f, 28f), new Vector2(150f, 24f));
        name.alignment = TextAlignmentOptions.MidlineLeft;
        card.effect = UIKit.Text(t, offer.effect, UIKit.Muted, 13f, new Vector2(34f, 4f), new Vector2(150f, 22f));
        card.effect.alignment = TextAlignmentOptions.MidlineLeft;
        card.effect.fontStyle = FontStyles.Normal;
        card.effect.fontSizeMin = 8f;

        card.pricePlate = UIKit.Sliced("Price", t, UIKit.Pill, new Vector2(50f, -28f), new Vector2(110f, 26f), Color.white);
        card.pricePlate.raycastTarget = false;
        card.priceIcon = UIKit.Picture(card.pricePlate.transform, offer.crystals ? CrystalBank.Icon : coinSprite, new Vector2(-36f, 1f), new Vector2(20f, 20f));
        card.priceIcon.raycastTarget = false;
        card.price = UIKit.Text(card.pricePlate.transform, "", Color.white, 16f, new Vector2(10f, 2f), new Vector2(70f, 22f));

        cards.Add(card);
        return back.gameObject;
    }
}
