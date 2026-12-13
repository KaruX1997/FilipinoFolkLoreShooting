using UnityEngine;

// A demon summoning circle on the floor (Stage 6): while the room's fight is on it calls up a small monster
// every few seconds (RoomManager decides what, max 4). Break it: 8 hits - LIGHT and EARTH hits count double.
public class SummoningCircle : MonoBehaviour, IFieldTarget
{
    public float interval = 9f;
    public int maxSummons = 4;
    public int hitsToBreak = 8;
    public System.Action<Vector3> onSummon;

    private float timer = 5f, lastHit;
    private int summoned, hits;
    private bool broken;
    private SpriteRenderer[] renderers;
    private Bounds look;

    public static void Setup(GameObject prop, Bounds visible)
    {
        SummoningCircle circle = prop.AddComponent<SummoningCircle>();
        circle.look = visible;
        BoxCollider2D box = prop.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = (Vector2)prop.transform.InverseTransformPoint(visible.center);
        Vector3 s = prop.transform.lossyScale;
        box.size = new Vector2(visible.size.x * 0.7f / Mathf.Abs(s.x), visible.size.y * 0.7f / Mathf.Abs(s.y));
    }

    void Start() { renderers = GetComponentsInChildren<SpriteRenderer>(); }

    void Update()
    {
        if (broken || summoned >= maxSummons) return;
        timer -= Time.deltaTime;
        float glow = timer < 1.2f ? 1f - timer / 1.2f : 0f;
        foreach (SpriteRenderer sr in renderers)
            if (sr != null) sr.color = new Color(1f, 1f - glow * 0.6f, 1f - glow * 0.6f, 1f);
        if (timer > 0f) return;
        timer = interval;
        summoned++;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null)
        {
            EffectPlayer.Play(fx.spiritRise, look.center, 0f, 1.2f, 16f, color: new Color(1f, 0.35f, 0.3f, 1f));
            EffectPlayer.Play(fx.flames3, look.center, 0f, 0.8f, 14f);
        }
        onSummon?.Invoke(look.center);
    }

    public void HitBy(Element element)
    {
        if (broken || Time.time - lastHit < 0.08f) return;
        lastHit = Time.time;
        hits += element == Element.Light || element == Element.Earth ? 2 : 1;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.shockBurst, look.center + (Vector3)Random.insideUnitCircle * 0.4f, 0f, 0.5f, 24f,
                                          color: new Color(1f, 0.5f, 0.4f, 1f));
        if (hits < hitsToBreak) return;
        broken = true;
        if (fx != null) EffectPlayer.Play(fx.pixelBoomBig, look.center, 0f, 1.4f, 18f, color: new Color(1f, 0.6f, 0.5f, 1f));
        PlayerHealth hero = FindAnyObjectByType<PlayerHealth>();
        if (hero != null) DamagePopup.ShowAbove(hero, "CIRCLE BROKEN!", new Color(1f, 0.85f, 0.5f, 1f));
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(0.35f, 0.3f, 0.3f, 0.6f);
    }
}
