using System.Collections.Generic;
using UnityEngine;

// The safe place where a hand-made room's portals open (Room/BlueprintBuilder reserves them when the room is
// built: dry floor the hero can walk to, clear of props, traps and water). While the fight is on the pad is a
// dim old stone plate; when the room is cleared its rune ring lights up and a portal rises on it.
public class PortalPad : MonoBehaviour
{
    public static readonly List<PortalPad> Current = new List<PortalPad>();   // this room's pads, in row order

    private SpriteRenderer ring;
    private float lit = -1f;

    public static PortalPad Create(Vector3 at, List<GameObject> objects)
    {
        GameObject go = new GameObject("PortalPad");
        go.transform.position = at;
        PortalPad pad = go.AddComponent<PortalPad>();

        SpriteRenderer stone = go.AddComponent<SpriteRenderer>();
        stone.sprite = Plate();
        stone.sortingOrder = -2;
        go.transform.localScale = new Vector3(1.9f, 1.3f, 1f);

        GameObject r = new GameObject("Runes");
        r.transform.SetParent(go.transform, false);
        pad.ring = r.AddComponent<SpriteRenderer>();
        pad.ring.sprite = Runes();
        pad.ring.sortingOrder = -1;
        if (LightShaft.GlowMaterial != null) pad.ring.material = LightShaft.GlowMaterial;
        pad.ring.color = new Color(0.55f, 0.85f, 1f, 0.12f);

        CircleCollider2D mark = go.AddComponent<CircleCollider2D>();   // so other spot searches keep off it
        mark.isTrigger = true;
        mark.radius = 0.4f;

        Current.Add(pad);
        objects?.Add(go);
        return pad;
    }

    void OnDestroy() { Current.Remove(this); }

    // Room cleared: the runes flare up (the portal itself is made by RoomManager on top of the pad).
    public void LightUp(Color color)
    {
        lit = 0f;
        ring.color = color;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null)
        {
            EffectPlayer.Play(fx.iceRing, transform.position, 0f, 1f, 20f, color: color);
            EffectPlayer.Play(fx.sparkle, transform.position + Vector3.up * 0.3f, 0f, 1.2f, 10f, color: color);
        }
    }

    void Update()
    {
        if (lit < 0f) return;
        lit += Time.deltaTime;
        Color c = ring.color;
        c.a = 0.65f + Mathf.Sin(lit * 3f) * 0.25f;
        ring.color = c;
        ring.transform.localRotation = Quaternion.Euler(0f, 0f, lit * 20f);
    }

    // A round flagstone plate with a lighter rim and a few cracks.
    private static Sprite plate, runes;
    private static Sprite Plate()
    {
        if (plate != null) return plate;
        const int n = 32;
        Texture2D tex = new Texture2D(n, n) { filterMode = FilterMode.Point };
        Color32[] px = new Color32[n * n];
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f, r = dx * dx + dy * dy;
            Color c = new Color(0, 0, 0, 0);
            if (r <= 1f)
            {
                c = r > 0.82f ? new Color(0.62f, 0.6f, 0.58f, 1f) : r > 0.7f ? new Color(0.3f, 0.29f, 0.3f, 1f) : new Color(0.46f, 0.45f, 0.46f, 1f);
                if (r <= 0.7f && ((x * 7 + y * 3) % 23 == 0 || (x == y && r < 0.5f))) c = new Color(0.36f, 0.35f, 0.37f, 1f);
                if (dy > 0.55f && r > 0.7f) c *= 0.75f;   // shadowed far rim
                c.a = 1f;
            }
            px[y * n + x] = c;
        }
        tex.SetPixels32(px);
        tex.Apply();
        plate = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return plate;
    }

    // A thin ring with little rune ticks, drawn white so it can be tinted.
    private static Sprite Runes()
    {
        if (runes != null) return runes;
        const int n = 32;
        Texture2D tex = new Texture2D(n, n) { filterMode = FilterMode.Point };
        Color32[] px = new Color32[n * n];
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
            float r = Mathf.Sqrt(dx * dx + dy * dy), a = Mathf.Atan2(dy, dx);
            bool ringPx = r > 0.58f && r < 0.68f;
            bool tick = r > 0.4f && r < 0.58f && Mathf.Repeat(a * 8f / Mathf.PI, 2f) < 0.35f;
            px[y * n + x] = ringPx || tick ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 0);
        }
        tex.SetPixels32(px);
        tex.Apply();
        runes = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return runes;
    }
}
