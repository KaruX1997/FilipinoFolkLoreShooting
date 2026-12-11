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
}

// The pop-up shop. The game pauses while it's open. Click a card (or press its number)
// to buy, and the LEAVE button (or Esc) to close.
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
        for (int i = 0; i < cards.Count && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) Buy(cards[i]);
        }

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
        else if (!gold.SpendRelics(offer.price))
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
            bool canBuy = !card.offer.comingSoon && gold.relics >= card.offer.price;
            card.button.interactable = !card.offer.comingSoon;
            card.icon.color = new Color(1f, 1f, 1f, canBuy ? 1f : 0.4f);
            if (card.offer.owned != null) card.effect.text = card.offer.effect + "  (you have " + card.offer.owned() + ")";
            card.price.color = canBuy ? Good : Bad;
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

        Box("Board", root, paper, 0f, -25f, 960f, 540f);

        Image ribbon = Box("Ribbon", root, ribbonSprite, 0f, 235f, 700f, 130f);
        ribbon.pixelsPerUnitMultiplier = 1.28f;
        Text("Title", root, "SHOP", Color.white, 52f, 0f, 237f, 450f, 70f);

        Image coinImage = RoomIntro.NewImage("Coin", root, coin);
        coinImage.preserveAspect = true;
        RoomIntro.Place(coinImage.rectTransform, new Vector2(-40f, 145f), new Vector2(50f, 50f));
        goldText = Text("Gold", root, "", Ink, 40f, 40f, 145f, 100f, 50f);

        for (int i = 0; i < offers.Count; i++)
        {
            BuildCard(root, offers[i], i + 1, (i - (offers.Count - 1) / 2f) * 275f);
        }

        message = Text("Message", root, "Click an item or press its number", Ink, 28f, 0f, -190f, 700f, 40f);

        Image leave = Box("Leave", root, ribbonSprite, 0f, -243f, 320f, 72f);
        leave.pixelsPerUnitMultiplier = 2.3f;
        leave.raycastTarget = true;
        leave.gameObject.AddComponent<Button>().onClick.AddListener(Close);
        Text("LeaveText", leave.transform, "LEAVE (Esc)", Color.white, 24f, 0f, 2f, 190f, 40f);

        Refresh();
    }

    private void BuildCard(Transform root, ShopOffer offer, int number, float x)
    {
        Image back = Box("Card" + number, root, paper, x, -25f, 255f, 275f);
        back.color = offer.comingSoon ? new Color(0.65f, 0.62f, 0.58f, 1f) : new Color(1f, 0.93f, 0.8f, 1f);
        back.raycastTarget = true;

        Card card = new Card { offer = offer };
        card.button = back.gameObject.AddComponent<Button>();
        card.button.navigation = new Navigation { mode = Navigation.Mode.None };   // Space shouldn't re-buy
        card.button.onClick.AddListener(() => Buy(card));

        Transform t = back.transform;
        Text("Key", t, "[" + number + "]", Ink, 22f, -85f, 95f, 50f, 30f);

        card.icon = RoomIntro.NewImage("Icon", t, offer.icon);
        card.icon.preserveAspect = true;
        card.icon.enabled = offer.icon != null;
        RoomIntro.Place(card.icon.rectTransform, new Vector2(0f, 60f), new Vector2(90f, 90f));

        Text("Name", t, offer.name, Ink, 26f, 0f, -10f, 210f, 34f);
        card.effect = Text("Effect", t, offer.effect, Ink, 20f, 0f, -45f, 210f, 28f);
        card.price = Text("Price", t, offer.comingSoon ? "" : offer.price + " GOLD", Good, 28f, 0f, -88f, 210f, 36f);

        cards.Add(card);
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
