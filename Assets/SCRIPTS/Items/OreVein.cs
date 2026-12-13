using UnityEngine;

// An ore vein in the cave wall (Stage 4): hit it a few times to break gold out of it (RoomManager drops it).
public class OreVein : MonoBehaviour, IFieldTarget
{
    public int hitsToBreak = 4;
    public System.Action<Vector3> onMined;
    private int hits;
    private float lastHit;
    private bool mined;
    private SpriteRenderer[] renderers;
    private Bounds look;

    public static void Setup(GameObject holder, Bounds visible)
    {
        holder.AddComponent<OreVein>().look = visible;
        BoxCollider2D box = holder.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = (Vector2)holder.transform.InverseTransformPoint(visible.center);
        box.size = visible.size * 0.8f;
    }

    void Start() { renderers = GetComponentsInChildren<SpriteRenderer>(); }

    void Update()
    {
        if (mined) return;
        float k = 0.85f + 0.15f * Mathf.Sin(Time.time * 3f);
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(k, 1f, k + 0.1f, 1f);
    }

    public void HitBy(Element element)
    {
        if (mined || Time.time - lastHit < 0.08f) return;
        lastHit = Time.time;
        hits++;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.thunderImpact, look.center + (Vector3)Random.insideUnitCircle * 0.3f, 0f, 0.4f, 28f,
                                          color: new Color(0.5f, 1f, 0.85f, 1f));
        if (hits < hitsToBreak) return;
        mined = true;
        CameraFollow.Shake(0.1f, 0.15f);
        PlayerHealth hero = FindAnyObjectByType<PlayerHealth>();
        if (hero != null) DamagePopup.ShowAbove(hero, "ORE!", new Color(1f, 0.85f, 0.3f, 1f));
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(0.55f, 0.55f, 0.55f, 1f);
        onMined?.Invoke(new Vector3(look.center.x, look.min.y - 0.6f, 0f));
    }
}
