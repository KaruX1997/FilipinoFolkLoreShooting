using UnityEngine;

// The glow and particles around the hero that show the element of the gear worn:
// fire = flames and embers, ice = blue sparkles, lightning = colourful sparks, poison = green clouds,
// water = splashes, wind = mint dust, earth = brown dust, light = gold sparkles.
// Weapon first; a Kalasag with its own element mixes in. Added at run start by RoomManager.
public class HeroAura : MonoBehaviour
{
    private PlayerGear gear;
    private SpriteRenderer glow;
    private float timer;
    private int tick;

    private static Sprite glowSprite;

    // A soft round glow made in code (no extra art needed).
    public static Sprite GlowSprite
    {
        get
        {
            if (glowSprite != null) return glowSprite;
            const int size = 64;
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(size / 2f - 0.5f, size / 2f - 0.5f)) / (size / 2f);
                float a = Mathf.Clamp01(1f - d);
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
            }
            texture.Apply();
            glowSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            return glowSprite;
        }
    }

    // A glowing soft circle under 'parent' (used by the hero and by gear on the floor).
    public static SpriteRenderer AddGlow(Transform parent, Vector3 localPosition, Vector2 worldSize)
    {
        GameObject go = new GameObject("Glow");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;
        Vector3 lossy = parent.lossyScale;
        go.transform.localScale = new Vector3(worldSize.x / Mathf.Max(0.01f, lossy.x), worldSize.y / Mathf.Max(0.01f, lossy.y), 1f);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GlowSprite;
        sr.sortingOrder = -1;
        if (RoomManager.glowMaterialShared != null) sr.material = RoomManager.glowMaterialShared;
        return sr;
    }

    void Start()
    {
        gear = GetComponent<PlayerGear>();
        glow = AddGlow(transform, new Vector3(0f, -0.55f / Mathf.Max(0.01f, transform.lossyScale.y), 0f), new Vector2(1.8f, 0.8f));
        glow.enabled = false;
    }

    void Update()
    {
        Element main = gear != null ? gear.ElementOf(GearSlot.Weapon) : Element.None;
        Element second = gear != null ? gear.ElementOf(GearSlot.Shield) : Element.None;
        if (main == Element.None) { main = second; second = Element.None; }

        glow.enabled = main != Element.None;
        if (main == Element.None || Time.timeScale == 0f) return;

        Color color = GearItem.ElementColor(main);
        // A 3-piece element set (Bisa) makes the aura brighter and busier.
        bool set = gear.SetElement != Element.None;
        float pulse = (set ? 0.5f : 0.35f) + 0.15f * Mathf.Sin(Time.time * (set ? 7f : 4f));
        glow.color = new Color(color.r, color.g, color.b, pulse);

        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = gear.SetElement != Element.None ? 0.06f : 0.11f;
        tick++;
        Particle(second != Element.None && tick % 3 == 0 ? second : main);
    }

    private void Particle(Element element)
    {
        SkillEffects fx = WeaponSkill.Effects;
        if (fx == null) return;
        Vector3 spot = transform.position + new Vector3(Random.Range(-0.45f, 0.45f), Random.Range(-0.5f, 0.5f), 0f);
        Color color = GearItem.ElementColor(element);

        switch (element)
        {
            case Element.Fire:
                if (tick % 2 == 0) EffectPlayer.Play(ElementFX.Pick(fx.flames1, fx.flames2, fx.flames3), spot, 0f, 0.45f, 16f);
                else EffectPlayer.Play(fx.pixelBoom, spot, 0f, 0.25f, 22f);
                break;
            case Element.Ice:
                EffectPlayer.Play(fx.sparkle, spot, Random.Range(0f, 90f), 0.35f, 5f, color: color);
                if (tick % 5 == 0) EffectPlayer.Play(fx.iceBurst, spot, 0f, 0.2f, 24f);
                break;
            case Element.Lightning:
                Color[] sparks = { Color.white, new Color(0.55f, 0.9f, 1f, 1f), new Color(0.85f, 0.6f, 1f, 1f), new Color(1f, 0.95f, 0.5f, 1f) };
                EffectPlayer.Play(fx.thunderImpact, spot, Random.Range(0f, 360f), 0.3f, 22f, color: sparks[tick % sparks.Length]);
                if (tick % 6 == 0) EffectPlayer.Play(fx.thunderThin, spot, Random.Range(0f, 360f), 0.12f, 24f, color: sparks[(tick + 1) % sparks.Length]);
                break;
            case Element.Poison:
                EffectPlayer.Play(fx.poisonBurst, spot, 0f, 0.22f, 18f);
                break;
            case Element.Water:
                EffectPlayer.Play(fx.splash, spot, 0f, 0.45f, 20f, color: color);
                break;
            case Element.Wind:
                EffectPlayer.Play(fx.dust, spot, 0f, 0.5f, 18f, color: color);
                break;
            case Element.Earth:
                EffectPlayer.Play(fx.dust2, spot, 0f, 0.5f, 16f);
                break;
            case Element.Light:
                EffectPlayer.Play(fx.sparkle, spot, Random.Range(0f, 90f), 0.4f, 5f, color: color);
                break;
            case Element.Dark:
                if (tick % 2 == 0) EffectPlayer.Play(fx.thunderThin, spot, Random.Range(0f, 360f), 0.1f, 24f, color: color);
                else EffectPlayer.Play(fx.poisonBurst, spot, 0f, 0.2f, 18f, color: new Color(0.35f, 0.15f, 0.6f, 1f));
                break;
            case Element.Death:
                EffectPlayer.Play(fx.dust2, spot, 0f, 0.4f, 14f, color: new Color(0.75f, 0.8f, 0.7f, 1f));
                if (tick % 5 == 0) EffectPlayer.Play(fx.spiritRise, transform.position + new Vector3(0f, -0.4f, 0f), 0f, 0.6f, 18f, color: color);
                break;
            case Element.Blood:
                EffectPlayer.Play(fx.splash, spot, 0f, 0.35f, 20f, color: color);
                break;
            case Element.Spirit:
                EffectPlayer.Play(fx.sparkle, spot, Random.Range(0f, 90f), 0.35f, 5f, color: color);
                if (tick % 6 == 0) EffectPlayer.Play(fx.spiritRise, transform.position + new Vector3(0f, -0.4f, 0f), 0f, 0.6f, 18f, color: color);
                break;
        }
    }
}
