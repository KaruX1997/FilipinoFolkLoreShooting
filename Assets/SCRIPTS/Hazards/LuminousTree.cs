using System.Collections.Generic;
using UnityEngine;

// Luminous trees (Stage 2): while lit, every monster close by takes only half damage ("SHIELD").
// A DARK or DEATH hit snuffs the tree for the rest of the room.
public class LuminousTree : MonoBehaviour, IFieldTarget
{
    public const float Radius = 4f;
    public const float Shield = 0.5f;

    private static readonly List<LuminousTree> lit = new List<LuminousTree>();

    private SpriteRenderer[] renderers;
    private Bounds look;
    private bool snuffed;
    private GameObject ring;

    // 1 = no shield here; less = damage multiplier (EnemyHealth).
    public static float ShieldFactor(Vector3 position)
    {
        foreach (LuminousTree tree in lit)
            if (tree != null && Vector2.Distance(tree.look.center, position) < Radius) return Shield;
        return 1f;
    }

    public static void Setup(GameObject holder, Bounds visible)
    {
        LuminousTree tree = holder.AddComponent<LuminousTree>();
        tree.look = visible;
        BoxCollider2D box = holder.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = (Vector2)holder.transform.InverseTransformPoint(visible.center);
        box.size = visible.size * 0.7f;
    }

    void OnEnable() { if (!snuffed && !lit.Contains(this)) lit.Add(this); }
    void OnDisable() { lit.Remove(this); }

    void Start()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
        ring = MakeRing();
    }

    void Update()
    {
        if (snuffed) return;
        float k = 0.85f + 0.25f * Mathf.Sin(Time.time * 3f);
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(k, 1f, 1f, 1f);
        if (ring != null) ring.transform.Rotate(0f, 0f, 12f * Time.deltaTime);
    }

    public void HitBy(Element element)
    {
        if (snuffed || (element != Element.Dark && element != Element.Death)) return;
        snuffed = true;
        lit.Remove(this);
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null)
        {
            EffectPlayer.Play(fx.spiritRise, look.center, 0f, 1.2f, 14f, color: new Color(0.4f, 0.2f, 0.6f, 1f));
            EffectPlayer.Play(fx.poisonBurst2, look.center, 0f, 0.9f, 20f, color: new Color(0.3f, 0.1f, 0.45f, 1f));
        }
        ScreenFlash.Flash(new Color(0.15f, 0f, 0.3f, 0.25f), 0.25f);
        PlayerHealth hero = FindAnyObjectByType<PlayerHealth>();
        if (hero != null) DamagePopup.ShowAbove(hero, "SHIELD BROKEN!", new Color(0.75f, 0.5f, 1f, 1f));
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(0.35f, 0.35f, 0.45f, 1f);
        if (ring != null) Destroy(ring);
    }

    // A faint circle on the ground showing how far the shield reaches.
    private GameObject MakeRing()
    {
        const int size = 64;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        float c = (size - 1) / 2f;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float r = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
            bool dash = Mathf.Abs(r - 30f) < 0.8f && Mathf.Sin(Mathf.Atan2(y - c, x - c) * 16f) > 0f;
            texture.SetPixel(x, y, dash ? new Color(0.6f, 1f, 1f, 0.45f) : new Color(0f, 0f, 0f, 0f));
        }
        texture.Apply();
        GameObject go = new GameObject("ShieldRange");
        go.transform.position = new Vector3(look.center.x, look.min.y + 0.2f, 0f);
        go.transform.SetParent(transform, true);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size / (Radius * 2f));
        sr.sortingOrder = -1;
        go.transform.localScale = new Vector3(1f / Mathf.Abs(transform.lossyScale.x), 0.6f / Mathf.Abs(transform.lossyScale.y), 1f);
        return go;
    }
}
