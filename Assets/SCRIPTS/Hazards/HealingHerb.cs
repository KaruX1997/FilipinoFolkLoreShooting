using UnityEngine;

// A healing tree (Stage 1 boss room, against the Duwende's endless poison): walk up to its trunk to cure poison
// and get a little HP back. Then its glow fades and it recharges for `regrow` seconds. While ready it shines
// gold-green (unlit, so it stands out), has a soft glow on the ground and drops sparkles + falling leaves of light.
public class HealingHerb : MonoBehaviour
{
    public float regrow = 8f;
    public int heal = 10;
    [HideInInspector] public bool sprout;   // grown by a curse (Nuno sa Punso): withers after one cure

    private float readyAt;
    private SpriteRenderer[] looks;
    private SpriteRenderer halo;
    private Bounds area;

    public static void Setup(GameObject holder, Bounds visible)
    {
        HealingHerb tree = holder.AddComponent<HealingHerb>();
        tree.area = visible;
        // trunk is solid like any tree; the cure reaches a step around its base
        DecorLayout.Solid(holder, visible, 0.3f);
        CircleCollider2D trigger = holder.AddComponent<CircleCollider2D>();
        trigger.isTrigger = true;
        float sx = Mathf.Max(0.01f, holder.transform.lossyScale.x);
        trigger.offset = (Vector2)holder.transform.InverseTransformPoint(new Vector3(visible.center.x, visible.min.y + 0.3f, 0f));
        trigger.radius = 1.3f / sx;
    }

    void Start()
    {
        looks = GetComponentsInChildren<SpriteRenderer>();
        RoomManager rm = FindAnyObjectByType<RoomManager>();
        if (rm != null && rm.glowMaterial != null)
            foreach (SpriteRenderer sr in looks) sr.material = rm.glowMaterial;   // shines in any light

        GameObject glow = new GameObject("HealGlow");
        glow.transform.position = new Vector3(area.center.x, area.min.y + 0.2f, 0f);
        glow.transform.SetParent(transform, true);
        halo = glow.AddComponent<SpriteRenderer>();
        halo.sprite = MonsterSkillFX.Disc();
        halo.sortingOrder = -1;
        if (rm != null && rm.glowMaterial != null) halo.material = rm.glowMaterial;
        float d = 3f / Mathf.Max(0.01f, halo.sprite.bounds.size.x);
        Vector3 ls = transform.lossyScale;
        glow.transform.localScale = new Vector3(d / Mathf.Max(0.01f, ls.x), d * 0.55f / Mathf.Max(0.01f, ls.y), 1f);
    }

    void Update()
    {
        bool ready = Time.time >= readyAt;
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 3f);
        Color c = ready ? Color.Lerp(new Color(0.75f, 1f, 0.7f), new Color(1f, 0.95f, 0.6f), pulse) : new Color(0.55f, 0.55f, 0.5f, 1f);
        foreach (SpriteRenderer sr in looks) if (sr != null) sr.color = new Color(c.r, c.g, c.b, sr.color.a);
        if (halo != null) halo.color = ready ? new Color(0.6f, 1f, 0.5f, 0.25f + 0.15f * pulse) : new Color(0.5f, 0.5f, 0.5f, 0.08f);
        if (!ready || WeaponSkill.Effects == null) return;
        if (Random.value < 0.08f)   // sparkles all over the crown
            EffectPlayer.Play(WeaponSkill.Effects.sparkle,
                new Vector2(Random.Range(area.min.x, area.max.x), Random.Range(area.center.y, area.max.y)), 0f, 0.6f, 14f,
                color: new Color(0.8f, 1f, 0.6f, 1f));
        if (Random.value < 0.02f)   // motes of light drifting up from the roots
            EffectPlayer.Play(WeaponSkill.Effects.spiritRise, new Vector2(area.center.x + Random.Range(-0.6f, 0.6f), area.min.y + 0.3f),
                0f, 0.5f, 12f, color: new Color(0.7f, 1f, 0.6f, 1f));
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (Time.time < readyAt || !other.CompareTag("Player")) return;
        PlayerAilments ailments = other.GetComponent<PlayerAilments>();
        PlayerHealth health = other.GetComponent<PlayerHealth>();
        bool poisoned = ailments != null && ailments.Has(Ailment.Poison);
        bool hurt = health != null && health.currentHealth < health.maxHealth;
        if (!poisoned && !hurt) return;

        if (poisoned) ailments.Cure(Ailment.Poison);
        if (health != null) health.Heal(heal);
        readyAt = Time.time + regrow;
        if (sprout) Destroy(gameObject, 0.6f);
        if (health != null) DamagePopup.ShowAbove(health, poisoned ? "CURED!" : "+" + heal, new Color(0.55f, 1f, 0.55f, 1f));
        if (WeaponSkill.Effects != null)
        {
            EffectPlayer.Play(WeaponSkill.Effects.spiritRise, other.transform.position, 0f, 1.2f, 16f, color: new Color(0.55f, 1f, 0.55f, 1f));
            EffectPlayer.Play(WeaponSkill.Effects.sparkle, other.transform.position, 0f, 1f, 16f, color: new Color(1f, 1f, 0.7f, 1f));
        }
    }
}
