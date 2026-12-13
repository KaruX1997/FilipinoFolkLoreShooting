using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The end of the run: beating Stage 12's boss (the Demon of Curse Land). A royal card pops up over a dimmed screen -
// golden light rays turning behind a pixel crown, the hero's portrait inside a laurel wreath, the CHAMPION
// ribbon, the run's numbers, the beaten boss lying at the bottom, gold coins raining and stars twinkling.
// The game pauses; PLAY AGAIN (or R) starts a new run. Everything except the passed-in sprites is drawn here.
public class ChampionScreen : MonoBehaviour
{
    public class Look
    {
        public string heroName = "Hero";
        public Sprite portrait;
        public Sprite ribbon;
        public Sprite coin;
        public Sprite boss;
        public string bossName = "Demon";
        public int gold;
        public float runSeconds;
        public int stages = 12;
    }

    private RectTransform card, rays, crown;
    private readonly List<RectTransform> falling = new List<RectTransform>();
    private readonly List<Vector2> fallSpeed = new List<Vector2>();
    private readonly List<Image> stars = new List<Image>();
    private float age;
    private float oldTimeScale = 1f;

    private static readonly Color Gold = new Color(1f, 0.84f, 0.3f, 1f);
    private static readonly Color Cream = new Color(1f, 0.96f, 0.85f, 1f);

    public static void Show(Look look)
    {
        GameAudio.Play(Sfx.Levelup, 1f, 1f, 0.2f);
        GameAudio.Play(Sfx.Sparkle, 0.8f);
        new GameObject("ChampionScreen").AddComponent<ChampionScreen>().Build(look);
    }

    void Update()
    {
        age += Time.unscaledDeltaTime;

        // Card pops in (overshoot, settle), crown drops in after it and then bobs.
        float pop = Mathf.Clamp01(age / 0.45f);
        float s = pop < 0.7f ? Mathf.Lerp(0.3f, 1.08f, pop / 0.7f) : Mathf.Lerp(1.08f, 1f, (pop - 0.7f) / 0.3f);
        card.localScale = Vector3.one * s;

        float drop = Mathf.Clamp01((age - 0.35f) / 0.4f);
        float bounce = drop < 1f ? (1f - drop) * 260f : Mathf.Sin(age * 2.2f) * 6f;
        crown.anchoredPosition = new Vector2(0f, 228f + bounce);
        crown.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(age * 1.6f) * 4f);

        rays.localRotation = Quaternion.Euler(0f, 0f, age * 12f);
        rays.localScale = Vector3.one * (1f + Mathf.Sin(age * 1.3f) * 0.04f);

        for (int i = 0; i < falling.Count; i++)
        {
            RectTransform r = falling[i];
            r.anchoredPosition += fallSpeed[i] * Time.unscaledDeltaTime;
            r.Rotate(0f, 0f, fallSpeed[i].x * 2f * Time.unscaledDeltaTime);
            if (r.anchoredPosition.y < -420f) r.anchoredPosition = new Vector2(Random.Range(-640f, 640f), 420f);
        }

        for (int i = 0; i < stars.Count; i++)
        {
            float t = Mathf.Abs(Mathf.Sin(age * (1.2f + i * 0.17f) + i));
            stars[i].color = new Color(1f, 0.95f, 0.7f, t);
            stars[i].rectTransform.localScale = Vector3.one * (0.6f + t * 0.6f);
        }

        if (age > 1f && Input.GetKeyDown(KeyCode.R)) PlayAgain();
    }

    private void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        if (Time.timeScale == 0f) Time.timeScale = oldTimeScale > 0f ? oldTimeScale : 1f;
    }

    private void Build(Look look)
    {
        oldTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        GameObject canvasObj = RoomIntro.NewScreenCanvas("ChampionCanvas", 120);
        canvasObj.transform.SetParent(transform, false);
        canvasObj.AddComponent<GraphicRaycaster>();
        Transform root = canvasObj.transform;

        // Dim, royal-purple vignette over the game.
        Image shade = RoomIntro.NewImage("Shade", root, Vignette());
        RoomIntro.Stretch(shade.rectTransform);
        shade.color = new Color(0.12f, 0.04f, 0.18f, 0.92f);

        // Turning golden rays behind everything.
        Image rayImg = RoomIntro.NewImage("Rays", root, Rays());
        rays = rayImg.rectTransform;
        RoomIntro.Place(rays, new Vector2(0f, 60f), new Vector2(1100f, 1100f));
        rayImg.color = new Color(1f, 0.85f, 0.4f, 0.35f);

        // Twinkling stars scattered around the screen.
        Sprite star = Star();
        for (int i = 0; i < 22; i++)
        {
            Image st = RoomIntro.NewImage("Star" + i, root, star);
            Vector2 at = new Vector2(Random.Range(-620f, 620f), Random.Range(-330f, 330f));
            if (Mathf.Abs(at.x) < 300f && Mathf.Abs(at.y) < 250f) at.x += Mathf.Sign(at.x + 0.01f) * 320f;
            RoomIntro.Place(st.rectTransform, at, Vector2.one * Random.Range(14f, 26f));
            stars.Add(st);
        }

        // Gold rain.
        if (look.coin != null)
            for (int i = 0; i < 26; i++)
            {
                Image c = RoomIntro.NewImage("Coin" + i, root, look.coin);
                c.preserveAspect = true;
                RoomIntro.Place(c.rectTransform, new Vector2(Random.Range(-640f, 640f), Random.Range(0f, 820f) - 400f), Vector2.one * Random.Range(22f, 38f));
                falling.Add(c.rectTransform);
                fallSpeed.Add(new Vector2(Random.Range(-40f, 40f), -Random.Range(90f, 200f)));
            }

        // ---- the card
        card = new GameObject("Card", typeof(RectTransform)).GetComponent<RectTransform>();
        card.SetParent(root, false);
        RoomIntro.Place(card, new Vector2(0f, 0f), new Vector2(760f, 640f));

        Image panel = RoomIntro.NewImage("Panel", card, Panel());
        panel.type = Image.Type.Sliced;
        RoomIntro.Place(panel.rectTransform, new Vector2(0f, -20f), new Vector2(620f, 470f));

        // Laurel wreath + hero portrait.
        Image wreath = RoomIntro.NewImage("Wreath", card, Laurel());
        RoomIntro.Place(wreath.rectTransform, new Vector2(0f, 105f), new Vector2(210f, 210f));
        if (look.portrait != null)
        {
            Image face = RoomIntro.NewImage("Portrait", card, look.portrait);
            face.preserveAspect = true;
            RoomIntro.Place(face.rectTransform, new Vector2(0f, 112f), new Vector2(118f, 118f));
        }

        // The crown, dropping onto the wreath.
        Image crownImg = RoomIntro.NewImage("Crown", card, Crown());
        crownImg.preserveAspect = true;
        crown = crownImg.rectTransform;
        RoomIntro.Place(crown, new Vector2(0f, 228f), new Vector2(150f, 135f));

        // Ribbon with the title.
        if (look.ribbon != null)
        {
            Image rib = RoomIntro.NewImage("Ribbon", card, look.ribbon);
            rib.preserveAspect = true;
            RoomIntro.Place(rib.rectTransform, new Vector2(0f, -22f), new Vector2(720f, 112f));
        }
        Text("Title", "CHAMPION!", Gold, 62f, new Vector2(0f, -16f), new Vector2(560f, 76f), 0.3f);

        Text("Congrats", "CONGRATULATIONS, " + look.heroName.ToUpperInvariant() + "!", Cream, 30f, new Vector2(0f, -88f), new Vector2(580f, 40f), 0.2f);
        Text("Line", "All " + look.stages + " stages conquered.  " + look.bossName + " has fallen.", Color.white, 22f, new Vector2(0f, -122f), new Vector2(580f, 30f), 0.15f);
        Text("Tagalog", "Ikaw ang Kampeon ng Alamat!", new Color(1f, 0.75f, 0.45f, 1f), 24f, new Vector2(0f, -152f), new Vector2(580f, 32f), 0.18f);

        int m = Mathf.FloorToInt(look.runSeconds / 60f), sec = Mathf.FloorToInt(look.runSeconds % 60f);
        Text("Stats", "STAGES  " + look.stages + "/" + look.stages + "      GOLD  " + look.gold + "      TIME  " + m + ":" + sec.ToString("00"),
            new Color(0.85f, 0.95f, 1f, 1f), 20f, new Vector2(0f, -188f), new Vector2(580f, 28f), 0.15f);

        // The beaten boss, lying under the card.
        if (look.boss != null)
        {
            Image b = RoomIntro.NewImage("Boss", card, look.boss);
            b.preserveAspect = true;
            b.color = new Color(0.5f, 0.45f, 0.55f, 0.85f);
            RoomIntro.Place(b.rectTransform, new Vector2(-235f, -215f), new Vector2(110f, 110f));
            b.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        }

        // PLAY AGAIN button.
        Image btn = RoomIntro.NewImage("PlayAgain", card, Panel());
        btn.type = Image.Type.Sliced;
        btn.color = new Color(0.95f, 0.75f, 0.25f, 1f);
        btn.raycastTarget = true;
        RoomIntro.Place(btn.rectTransform, new Vector2(0f, -250f), new Vector2(240f, 54f));
        btn.gameObject.AddComponent<Button>().onClick.AddListener(PlayAgain);
        TextMeshProUGUI bt = RoomIntro.NewText("Label", btn.transform, new Color(0.25f, 0.12f, 0.05f, 1f), 26f);
        bt.text = "PLAY AGAIN  (R)";
        RoomIntro.Stretch(bt.rectTransform);
    }

    private TextMeshProUGUI Text(string name, string text, Color color, float size, Vector2 at, Vector2 box, float outline)
    {
        TextMeshProUGUI t = RoomIntro.NewText(name, card, color, size);
        t.text = text;
        t.outlineWidth = outline;
        t.outlineColor = new Color32(30, 12, 30, 255);
        RoomIntro.Place(t.rectTransform, at, box);
        return t;
    }

    // ------------------------------------------------------------------ drawn sprites (pixel art)

    private static Sprite Make(int w, int h, Color32[] px, float ppu = 100f, Vector4 border = default)
    {
        Texture2D tex = new Texture2D(w, h) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        tex.SetPixels32(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu, 0, SpriteMeshType.FullRect, border);
    }

    // A gold crown with five points, red and blue gems and a darker band (drawn white-free, full colour).
    private static Sprite Crown()
    {
        const int w = 40, h = 36;
        Color32[] px = new Color32[w * h];
        Color32 gold = new Color32(255, 205, 60, 255), light = new Color32(255, 240, 150, 255), dark = new Color32(180, 120, 20, 255),
                outline = new Color32(70, 40, 10, 255), ruby = new Color32(220, 40, 60, 255), sapphire = new Color32(60, 120, 230, 255),
                emerald = new Color32(50, 190, 100, 255);
        bool[,] fill = new bool[w, h];
        for (int x = 3; x < w - 3; x++)
        for (int y = 2; y < 11; y++) fill[x, y] = true;                       // band
        int[] peaks = { 5, 12, 20, 28, 35 };
        foreach (int p in peaks)
            for (int y = 10; y < 31; y++)
            {
                int half = Mathf.Max(0, Mathf.RoundToInt((30 - y) * 0.3f) + (p == 20 ? 1 : 0));
                for (int x = p - half; x <= p + half; x++) if (x > 2 && x < w - 3) fill[x, y] = true;
            }
        for (int x = 3; x < w - 3; x++) for (int y = 10; y < 13; y++) fill[x, y] = true;   // body between the points
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            Color32 c = new Color32(0, 0, 0, 0);
            if (fill[x, y])
            {
                bool edge = x == 0 || y == 0 || x == w - 1 || y == h - 1 || !fill[x - 1, y] || !fill[x + 1, y] || !fill[x, y - 1] || !fill[x, y + 1];
                c = edge ? outline : y < 4 ? dark : y > 22 || x % 7 == 1 ? light : gold;
                if (y >= 4 && y <= 8 && !edge) c = (y == 4 || y == 8) ? dark : gold;   // band trim
            }
            px[y * w + x] = c;
        }
        // Gems on the band and balls on the points.
        void Dot(int cx, int cy, int r, Color32 col)
        {
            for (int y = cy - r; y <= cy + r; y++)
            for (int x = cx - r; x <= cx + r; x++)
                if (x >= 0 && y >= 0 && x < w && y < h && (x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r)
                    px[y * w + x] = (x - cx == -1 && y - cy == 1) ? new Color32(255, 255, 255, 255) : col;
        }
        Dot(11, 6, 2, sapphire); Dot(20, 6, 2, ruby); Dot(29, 6, 2, emerald);
        foreach (int p in peaks) Dot(p, 31, 2, p == 20 ? ruby : light);
        return Make(w, h, px);
    }

    // A ring of laurel leaves, open at the top (gold-green), for around the portrait.
    private static Sprite Laurel()
    {
        const int n = 64;
        Color32[] px = new Color32[n * n];
        Color32 leaf = new Color32(120, 190, 70, 255), leafDark = new Color32(60, 120, 40, 255), goldRib = new Color32(240, 200, 80, 255);
        float c = (n - 1) / 2f;
        // Leaves all round the ring except the top (70..110 degrees), each leaf an oval tilted along the ring.
        for (float deg = 114f; deg <= 426f; deg += 16f)
        {
            float rad = deg * Mathf.Deg2Rad;
            Vector2 at = new Vector2(c + Mathf.Cos(rad) * 24f, c + Mathf.Sin(rad) * 24f);
            Vector2 along = new Vector2(-Mathf.Sin(rad), Mathf.Cos(rad));
            for (int y = -7; y <= 7; y++)
            for (int x = -7; x <= 7; x++)
            {
                Vector2 d = new Vector2(x, y);
                float u = Vector2.Dot(d, along), v = Vector2.Dot(d, new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)));
                if (u * u / 26f + v * v / 8f > 1f) continue;
                int px0 = Mathf.RoundToInt(at.x + x), py0 = Mathf.RoundToInt(at.y + y);
                if (px0 < 0 || py0 < 0 || px0 >= n || py0 >= n) continue;
                px[py0 * n + px0] = v < 0f ? leafDark : leaf;
            }
        }
        // Gold ribbon tie at the bottom.
        for (int y = 3; y < 9; y++) for (int x = (int)c - 4; x <= (int)c + 4; x++) px[y * n + x] = goldRib;
        return Make(n, n, px);
    }

    // Light rays: 16 soft wedges from the centre.
    private static Sprite Rays()
    {
        const int n = 128;
        Color32[] px = new Color32[n * n];
        float c = (n - 1) / 2f;
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float dx = x - c, dy = y - c, r = Mathf.Sqrt(dx * dx + dy * dy) / c;
            if (r > 1f) continue;
            float a = Mathf.Atan2(dy, dx);
            float wedge = Mathf.Pow(Mathf.Abs(Mathf.Cos(a * 8f)), 6f);
            byte al = (byte)(255f * wedge * (1f - r) * Mathf.Clamp01(r * 4f));
            px[y * n + x] = new Color32(255, 255, 255, al);
        }
        Texture2D tex = new Texture2D(n, n) { filterMode = FilterMode.Bilinear };
        tex.SetPixels32(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
    }

    // A four-point twinkle.
    private static Sprite Star()
    {
        const int n = 15;
        Color32[] px = new Color32[n * n];
        int c = n / 2;
        for (int i = 0; i < n; i++)
        {
            int len = Mathf.Abs(i - c);
            byte a = (byte)Mathf.Clamp(255 - len * 34, 0, 255);
            px[c * n + i] = new Color32(255, 255, 255, a);
            px[i * n + c] = new Color32(255, 255, 255, a);
        }
        px[(c + 1) * n + c + 1] = px[(c - 1) * n + c - 1] = px[(c + 1) * n + c - 1] = px[(c - 1) * n + c + 1] = new Color32(255, 255, 255, 180);
        return Make(n, n, px);
    }

    // Dark violet card with a gold double border (9-sliced).
    private static Sprite Panel()
    {
        const int n = 24;
        Color32[] px = new Color32[n * n];
        Color32 fill = new Color32(45, 22, 60, 245), gold = new Color32(240, 195, 75, 255), goldDark = new Color32(150, 100, 30, 255);
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            int d = Mathf.Min(Mathf.Min(x, n - 1 - x), Mathf.Min(y, n - 1 - y));
            px[y * n + x] = d == 0 ? goldDark : d == 1 || d == 4 ? gold : d == 2 ? goldDark : fill;
            if (d < 3 && (x < 3 || x > n - 4) && (y < 3 || y > n - 4)) px[y * n + x] = gold;   // corner studs
        }
        return Make(n, n, px, 100f, new Vector4(7, 7, 7, 7));
    }

    // Transparent in the middle, dark at the edges.
    private static Sprite Vignette()
    {
        const int n = 64;
        Color32[] px = new Color32[n * n];
        float c = (n - 1) / 2f;
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float r = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / c;
            px[y * n + x] = new Color32(255, 255, 255, (byte)(255f * Mathf.Clamp01(0.55f + r * 0.45f)));
        }
        Texture2D tex = new Texture2D(n, n) { filterMode = FilterMode.Bilinear };
        tex.SetPixels32(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
    }
}
