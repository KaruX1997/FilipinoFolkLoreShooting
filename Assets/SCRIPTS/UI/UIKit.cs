using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One shared look for the pop-up windows (storage, gear cards, enhance, stage gate): dark wood panels
// with a gold rim, recessed item slots, coloured buttons that light up under the mouse, header plates
// with gold rules. All sprites are drawn here in code (9-sliced), so no art needs wiring.
// Canvases from RoomIntro.NewScreenCanvas use 64 reference px per unit, so 1 sprite pixel = 1 UI unit.
public static class UIKit
{
    public static readonly Color Gold = new Color(0.95f, 0.78f, 0.36f, 1f);
    public static readonly Color Cream = new Color(1f, 0.94f, 0.82f, 1f);
    public static readonly Color Muted = new Color(0.72f, 0.62f, 0.5f, 1f);
    public static readonly Color Good = new Color(0.3f, 0.68f, 0.3f, 1f);
    public static readonly Color Bad = new Color(0.78f, 0.24f, 0.18f, 1f);
    public static readonly Color Red = new Color(0.66f, 0.16f, 0.12f, 1f);
    public static readonly Color Blue = new Color(0.22f, 0.42f, 0.72f, 1f);
    public static readonly Color Purple = new Color(0.46f, 0.24f, 0.66f, 1f);
    public static readonly Color Stone = new Color(0.42f, 0.36f, 0.32f, 1f);
    public static readonly Color GoodText = new Color(0.5f, 0.92f, 0.45f, 1f);
    public static readonly Color BadText = new Color(1f, 0.45f, 0.38f, 1f);

    private static Sprite frame, inset, pill, rim;

    // ---------------------------------------------------------------- sprites

    // Dark wood panel, gold rim, rounded corners.
    public static Sprite Frame => frame != null ? frame : frame = Draw(48, 48, 7, 12, (x, y, d, w, h) =>
    {
        if (d < 1f) return new Color(0.06f, 0.04f, 0.03f, 1f);
        if (d < 3f) return y > h - 4 ? new Color(1f, 0.9f, 0.55f, 1f) : new Color(0.85f, 0.62f, 0.25f, 1f);
        if (d < 4f) return new Color(0.1f, 0.06f, 0.04f, 1f);
        float t = y / (float)h;
        return Color.Lerp(new Color(0.13f, 0.09f, 0.07f, 0.97f), new Color(0.22f, 0.15f, 0.11f, 0.97f), t);
    });

    // A recessed slot (grey, tint it): dark top edge, light bottom bevel.
    public static Sprite Inset => inset != null ? inset : inset = Draw(32, 32, 5, 8, (x, y, d, w, h) =>
    {
        if (d < 1f) return new Color(0.05f, 0.05f, 0.05f, 1f);
        if (d < 2f) return y < 3 ? new Color(0.62f, 0.62f, 0.62f, 1f) : new Color(0.12f, 0.12f, 0.12f, 1f);
        return new Color(0.3f, 0.3f, 0.3f, 1f);
    });

    // A button / plate (white, tint it): lighter top, darker bottom lip.
    public static Sprite Pill => pill != null ? pill : pill = Draw(32, 28, 6, 9, (x, y, d, w, h) =>
    {
        if (d < 1f) return new Color(0.15f, 0.15f, 0.15f, 1f);
        if (y < 3) return new Color(0.55f, 0.55f, 0.55f, 1f);
        if (d < 2f && y > h - 3) return Color.white;
        return y > h / 2 ? new Color(0.95f, 0.95f, 0.95f, 1f) : new Color(0.82f, 0.82f, 0.82f, 1f);
    });

    // A thin gold ring (tint it) to put round a picked slot.
    public static Sprite Rim => rim != null ? rim : rim = Draw(32, 32, 6, 8, (x, y, d, w, h) =>
        d < 2.5f ? Color.white : new Color(1f, 1f, 1f, 0f));

    private delegate Color Pixel(int x, int y, float edgeDistance, int w, int h);

    // A rounded rectangle; `paint` gets each pixel's distance to the edge.
    private static Sprite Draw(int w, int h, float radius, int border, Pixel paint)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        Color[] px = new Color[w * h];
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            float cx = Mathf.Clamp(x + 0.5f, radius, w - radius), cy = Mathf.Clamp(y + 0.5f, radius, h - radius);
            float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
            float corner = radius - Mathf.Sqrt(dx * dx + dy * dy);
            float straight = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y));
            float d = (dx != 0f || dy != 0f) ? corner : straight;
            if (d < 0f) { px[y * w + x] = new Color(0f, 0f, 0f, 0f); continue; }
            px[y * w + x] = paint(x, y, d, w, h);
        }
        tex.SetPixels(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 64f, 0, SpriteMeshType.FullRect,
                             new Vector4(border, border, border, border));
    }

    // ---------------------------------------------------------------- gradients

    private static readonly System.Collections.Generic.Dictionary<string, Sprite> gradients = new System.Collections.Generic.Dictionary<string, Sprite>();

    // A rounded box filled with a two-colour gradient (top -> bottom, or left -> right). Cached per colour pair.
    // Soft = the colour also fades in at the far edge (good for banners that melt into the page).
    public static Sprite Gradient(Color a, Color b, bool horizontal = false, float radius = 6f)
    {
        string key = ColorUtility.ToHtmlStringRGBA(a) + ColorUtility.ToHtmlStringRGBA(b) + horizontal + radius;
        if (gradients.TryGetValue(key, out Sprite cached) && cached != null) return cached;
        int border = Mathf.CeilToInt(radius) + 1;
        Sprite s = Draw(64, 64, radius, border, (x, y, d, w, h) =>
        {
            float t = horizontal ? x / (float)(w - 1) : 1f - y / (float)(h - 1);
            Color c = Color.Lerp(a, b, t);
            if (d < 1f) c.a *= d;   // soft anti-aliased edge
            return c;
        });
        s.texture.filterMode = FilterMode.Bilinear;   // smooth colour ramp
        gradients[key] = s;
        return s;
    }

    // An Image with a gradient box. Simple (not sliced) so the gradient runs the whole size.
    public static Image GradientBox(Transform parent, Vector2 at, Vector2 size, Color a, Color b, bool horizontal = false, float radius = 6f)
    {
        Image image = RoomIntro.NewImage("Gradient", parent, Gradient(a, b, horizontal, radius));
        image.type = Image.Type.Simple;
        image.raycastTarget = false;
        RoomIntro.Place(image.rectTransform, at, size);
        return image;
    }

    public static Color Alpha(Color c, float a) => new Color(c.r, c.g, c.b, a);

    // ---------------------------------------------------------------- widgets

    public static Image Shade(Transform root, float alpha = 0.72f)
    {
        Image shade = RoomIntro.NewImage("Shade", root, null);
        RoomIntro.Stretch(shade.rectTransform);
        shade.color = new Color(0.02f, 0.015f, 0.04f, alpha);
        shade.raycastTarget = true;   // clicks don't fall through to the HUD
        return shade;
    }

    public static Image Sliced(string name, Transform parent, Sprite sprite, Vector2 at, Vector2 size, Color color)
    {
        Image image = RoomIntro.NewImage(name, parent, sprite);
        image.type = Image.Type.Sliced;
        image.color = color;
        RoomIntro.Place(image.rectTransform, at, size);
        return image;
    }

    public static Image Panel(Transform parent, Vector2 at, Vector2 size) => Sliced("Panel", parent, Frame, at, size, Color.white);

    public static Image Slot(Transform parent, Vector2 at, Vector2 size, Color tint) => Sliced("Slot", parent, Inset, at, size, tint);

    // Window title: a red ribbon plate with gold text and a soft glow behind it.
    public static void Title(Transform parent, string text, float y, float width = 420f)
    {
        Image glow = RoomIntro.NewImage("TitleGlow", parent, HeroAura.GlowSprite);
        glow.color = new Color(1f, 0.7f, 0.3f, 0.35f);
        RoomIntro.Place(glow.rectTransform, new Vector2(0f, y), new Vector2(width + 160f, 110f));
        Image plate = Sliced("Title", parent, Pill, new Vector2(0f, y), new Vector2(width, 54f), Red);
        Sliced("TitleRim", plate.transform, Rim, Vector2.zero, new Vector2(width - 8f, 46f), new Color(Gold.r, Gold.g, Gold.b, 0.8f));
        TextMeshProUGUI t = Text(plate.transform, text, Gold, 32f, new Vector2(0f, 2f), new Vector2(width - 30f, 46f));
        t.characterSpacing = 6f;
    }

    // A section header: coloured plate with gold rules either side.
    public static void Header(Transform parent, string caption, Vector2 at, float width, Color colour, float plate = 160f)
    {
        float rule = (width - plate) / 2f - 8f;
        if (rule > 4f)
        {
            Sliced("RuleL", parent, null, at + new Vector2(-(plate / 2f + 8f + rule / 2f), 0f), new Vector2(rule, 2f), new Color(Gold.r, Gold.g, Gold.b, 0.6f));
            Sliced("RuleR", parent, null, at + new Vector2(plate / 2f + 8f + rule / 2f, 0f), new Vector2(rule, 2f), new Color(Gold.r, Gold.g, Gold.b, 0.6f));
        }
        Image back = Sliced("Header", parent, Pill, at, new Vector2(plate, 22f), colour);
        Text(back.transform, caption, Color.white, 13f, new Vector2(0f, 1f), new Vector2(plate - 10f, 20f)).characterSpacing = 3f;
    }

    // A button that brightens under the mouse. Returns its label.
    public static TextMeshProUGUI Button(Transform parent, string label, Vector2 at, Vector2 size, Color colour,
                                         System.Action onClick, float font = 18f, bool enabled = true)
    {
        Image back = Sliced("Button_" + label, parent, Pill, at, size, Color.white);
        back.raycastTarget = true;
        UnityEngine.UI.Button button = back.gameObject.AddComponent<UnityEngine.UI.Button>();
        button.navigation = new Navigation { mode = Navigation.Mode.None };
        button.targetGraphic = back;
        Color c = enabled ? colour : Color.Lerp(colour, Stone, 0.7f);
        ColorBlock colors = button.colors;
        colors.normalColor = c;
        colors.highlightedColor = Color.Lerp(c, Color.white, 0.25f);
        colors.pressedColor = c * 0.75f;
        colors.selectedColor = c;
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.06f;
        button.colors = colors;
        if (onClick != null) button.onClick.AddListener(() => { GameAudio.Play(Sfx.Pickup, 0.35f, 1.4f, 0.05f); onClick(); });
        TextMeshProUGUI text = Text(back.transform, label, enabled ? Color.white : new Color(1f, 1f, 1f, 0.6f), font, new Vector2(0f, 2f), size - new Vector2(12f, 6f));
        text.fontSizeMin = 8f;
        return text;
    }

    // A small coloured chip with white text (tags like BOSS, +5, WEAK).
    public static Image Chip(Transform parent, string text, Vector2 at, Vector2 size, Color colour, float font = 11f)
    {
        Image chip = Sliced("Chip", parent, Pill, at, size, colour);
        Text(chip.transform, text, Color.white, font, new Vector2(0f, 1f), size - new Vector2(6f, 2f)).fontSizeMin = 7f;
        return chip;
    }

    public static Image Glow(Transform parent, Vector2 at, Vector2 size, Color colour)
    {
        Image glow = RoomIntro.NewImage("Glow", parent, HeroAura.GlowSprite);
        glow.color = colour;
        RoomIntro.Place(glow.rectTransform, at, size);
        return glow;
    }

    public static Image Picture(Transform parent, Sprite sprite, Vector2 at, Vector2 size)
    {
        Image image = RoomIntro.NewImage("Picture", parent, sprite);
        image.preserveAspect = true;
        image.enabled = sprite != null;
        RoomIntro.Place(image.rectTransform, at, size);
        return image;
    }

    public static TextMeshProUGUI Text(Transform parent, string content, Color color, float size, Vector2 at, Vector2 box)
    {
        TextMeshProUGUI text = RoomIntro.NewText("Text", parent, color, size);
        text.text = content;
        text.fontSizeMin = Mathf.Min(10f, size);
        text.richText = true;
        RoomIntro.Place(text.rectTransform, at, box);
        return text;
    }

    // Left-aligned, wrapping, shrinks to fit its box.
    public static TextMeshProUGUI Body(Transform parent, string content, Color color, float size, Vector2 at, Vector2 box)
    {
        TextMeshProUGUI text = Text(parent, content, color, size, at, box);
        text.alignment = TextAlignmentOptions.TopLeft;
        text.fontStyle = FontStyles.Normal;
        text.enableWordWrapping = true;
        text.overflowMode = TextOverflowModes.Truncate;
        text.fontSizeMin = 8f;
        return text;
    }

    // The crystal purse: mineral icon + count on a dark chip.
    public static TextMeshProUGUI CrystalPurse(Transform parent, Vector2 at)
    {
        Image back = Slot(parent, at, new Vector2(120f, 40f), new Color(0.55f, 0.4f, 0.75f, 1f));
        Picture(back.transform, CrystalBank.Icon, new Vector2(-36f, 0f), new Vector2(34f, 34f));
        TextMeshProUGUI count = Text(back.transform, CrystalBank.Count.ToString(), Cream, 24f, new Vector2(16f, 1f), new Vector2(70f, 34f));
        count.alignment = TextAlignmentOptions.MidlineLeft;
        return count;
    }

    public static Color Dim(Color c, float k = 0.35f) => new Color(c.r * k, c.g * k, c.b * k, 1f);

    public static string Hex(Color c) => ColorUtility.ToHtmlStringRGB(c);
}
