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

    public int Price => priceNow != null ? priceNow() : price;
}

// The pop-up shop. The game pauses while it's open. Click a card to buy, and the LEAVE
// button (or Esc) to close. Cards are in a grid: one row per potion, one column per size.
// Offers with page 1 go on a second tab (STATS); the tab buttons only show if there is one.
public class ShopScreen : MonoBehaviour
{
    private static readonly Color Ink = new Color(0.25f, 0.14f, 0.1f, 1f);
    private static readonly Color Bad = new Color(0.75f, 0.1f, 0.1f, 1f);
    private static readonly Color Good = new Color(0.1f, 0.45f, 0.15f, 1f);

    private class Card
    {
        public ShopOffer offer;
        public Button button;
        public Image icon;
        public TextMeshProUGUI price;
        public TextMeshProUGUI effect;
    }

    private class RowHeader
    {
        public ShopOffer offer;
        public TextMeshProUGUI owned;
    }

    private readonly List<RowHeader> rows = new List<RowHeader>();
    private readonly List<GameObject>[] pages = { new List<GameObject>(), new List<GameObject>() };
    private readonly List<Image> tabs = new List<Image>();
    private static readonly float[] RowY = { 128f, 22f, -84f, -190f };
    private static readonly float[] ColumnX = { -290f, -40f, 210f, 460f };
    private const float CardWidth = 238f, CardHeight = 98f;

    private readonly List<Card> cards = new List<Card>();
    private PlayerCurrency gold;
    private Action onBought;
    private Sprite paper;
    private GameObject canvasObject;
    private TextMeshProUGUI goldText;
    private TextMeshProUGUI message;

    public static bool IsOpen { get; private set; }

    public static void Open(List<ShopOffer> offers, PlayerCurrency gold, Sprite ribbon, Sprite paper, Sprite coin, Action onBought)
    {
        if (IsOpen) return;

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
        else if (!gold.SpendRelics(offer.Price))
        {
            Say("Not enough gold!", Bad);
        }
        else
        {
            offer.give();
            Say("Bought " + offer.name + "!", Good);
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

        foreach (Card card in cards)
        {
            bool locked = card.offer.locked || card.offer.comingSoon;
            bool canBuy = !locked && gold.relics >= card.offer.Price;
            card.button.interactable = !card.offer.comingSoon;
            card.icon.color = locked ? new Color(0.35f, 0.35f, 0.35f, 0.8f) : new Color(1f, 1f, 1f, canBuy ? 1f : 0.45f);
            card.price.color = locked ? Ink : canBuy ? Good : Bad;
            if (!locked) card.price.text = card.offer.Price + " GOLD";
        }

        foreach (RowHeader row in rows)
        {
            if (row.offer.owned != null) row.owned.text = row.offer.owned();
        }
    }

    // ---------------------------------------------------------------- building the window

    private void Build(List<ShopOffer> offers, Sprite ribbonSprite, Sprite coin)
    {
        canvasObject = RoomIntro.NewScreenCanvas("ShopCanvas", 80);
        canvasObject.AddComponent<GraphicRaycaster>();   // makes the buttons clickable
        Transform root = canvasObject.transform;

        Image shade = RoomIntro.NewImage("Shade", root, null);
        RoomIntro.Stretch(shade.rectTransform);
        shade.color = new Color(0f, 0f, 0f, 0.65f);

        Box("Board", root, paper, 0f, -20f, 1200f, 640f);

        Image ribbon = Box("Ribbon", root, ribbonSprite, 0f, 300f, 600f, 115f);
        ribbon.pixelsPerUnitMultiplier = 1.4f;
        Text("Title", root, "SHOP", Color.white, 48f, 0f, 302f, 400f, 64f);

        Image coinImage = RoomIntro.NewImage("Coin", root, coin);
        coinImage.preserveAspect = true;
        RoomIntro.Place(coinImage.rectTransform, new Vector2(400f, 232f), new Vector2(44f, 44f));
        goldText = Text("Gold", root, "", Ink, 36f, 470f, 232f, 100f, 46f);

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
            {
                page.Add(Text("Size" + c, root, offer.columnTitle, Ink, 24f, ColumnX[c], 192f, CardWidth, 32f).gameObject);
            }

            // Row name + how many you have, left of the first card in the row.
            if (offer.column == 0)
            {
                page.Add(Text("Row" + r, root, offer.rowLabel, Ink, 26f, -500f, RowY[r] + 14f, 150f, 34f).gameObject);
                RowHeader header = new RowHeader
                {
                    offer = offer,
                    owned = Text("Owned" + r, root, "", Ink, 18f, -500f, RowY[r] - 20f, 150f, 26f)
                };
                page.Add(header.owned.gameObject);
                rows.Add(header);
            }
        }

        // Tabs: POTIONS / STATS.
        if (hasStats)
        {
            string[] names = { "POTIONS", "STATS" };
            for (int i = 0; i < names.Length; i++)
            {
                int pageNumber = i;
                Image tab = Box("Tab" + names[i], root, paper, -470f + i * 190f, 236f, 175f, 52f);
                tab.pixelsPerUnitMultiplier = 2.5f;
                tab.raycastTarget = true;
                Button button = tab.gameObject.AddComponent<Button>();
                button.navigation = new Navigation { mode = Navigation.Mode.None };
                button.onClick.AddListener(() => ShowPage(pageNumber));
                Text("Label", tab.transform, names[i], Ink, 22f, 0f, 1f, 160f, 34f);
                tabs.Add(tab);
            }
        }
        ShowPage(0);

        message = Text("Message", root, "Click a potion to buy it", Ink, 26f, 0f, -262f, 700f, 36f);

        Image leave = Box("Leave", root, ribbonSprite, 0f, -312f, 300f, 66f);
        leave.pixelsPerUnitMultiplier = 2.4f;
        leave.raycastTarget = true;
        leave.gameObject.AddComponent<Button>().onClick.AddListener(Close);
        Text("LeaveText", leave.transform, "LEAVE (Esc)", Color.white, 22f, 0f, 2f, 180f, 36f);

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
            tabs[i].color = i == page ? new Color(1f, 0.93f, 0.8f, 1f) : new Color(0.6f, 0.56f, 0.5f, 1f);
        }
    }

    private GameObject BuildCard(Transform root, ShopOffer offer, float x, float y)
    {
        Image back = Box("Card " + offer.rowLabel + " " + offer.name, root, paper, x, y, CardWidth, CardHeight);
        back.pixelsPerUnitMultiplier = 2f;
        back.color = offer.locked || offer.comingSoon ? new Color(0.62f, 0.6f, 0.57f, 1f) : new Color(1f, 0.93f, 0.8f, 1f);
        back.raycastTarget = true;

        Card card = new Card { offer = offer };
        card.button = back.gameObject.AddComponent<Button>();
        card.button.navigation = new Navigation { mode = Navigation.Mode.None };   // Space shouldn't re-buy
        card.button.onClick.AddListener(() => Buy(card));

        Transform t = back.transform;
        card.icon = RoomIntro.NewImage("Icon", t, offer.icon);
        card.icon.preserveAspect = true;
        card.icon.enabled = offer.icon != null;
        RoomIntro.Place(card.icon.rectTransform, new Vector2(-78f, 0f), new Vector2(66f, 66f));

        Text("Name", t, offer.name, Ink, 22f, 30f, 28f, 160f, 28f);
        card.effect = Text("Effect", t, offer.effect, Ink, 16f, 30f, 2f, 160f, 24f);
        string priceText = offer.comingSoon ? "" : offer.locked ? "LOCKED" : offer.Price + " GOLD";
        card.price = Text("Price", t, priceText, Good, 22f, 30f, -28f, 160f, 28f);

        cards.Add(card);
        return back.gameObject;
    }

    private static Image Box(string name, Transform parent, Sprite sprite, float x, float y, float width, float height)
    {
        Image image = RoomIntro.NewImage(name, parent, sprite);
        image.type = Image.Type.Sliced;
        RoomIntro.Place(image.rectTransform, new Vector2(x, y), new Vector2(width, height));
        return image;
    }

    private static TextMeshProUGUI Text(string name, Transform parent, string content, Color color, float size,
                                        float x, float y, float width, float height)
    {
        TextMeshProUGUI text = RoomIntro.NewText(name, parent, color, size);
        text.text = content;
        RoomIntro.Place(text.rectTransform, new Vector2(x, y), new Vector2(width, height));
        return text;
    }
}
