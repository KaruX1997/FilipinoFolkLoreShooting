using UnityEngine;

// Big crystals (Stage 2): cover that blocks bullets, but every hit cracks it. On the last hit it shatters:
// shards cut every monster around it, and it stops blocking.
public class CrystalCover : MonoBehaviour, IFieldTarget
{
    public int hitsToShatter = 6;
    public int shardDamage = 25;
    public float shardRadius = 2.4f;

    private int hits;
    private float flash, lastHit;
    private bool broken;
    private SpriteRenderer[] renderers;
    private Bounds look;

    public static void Setup(GameObject holder, Bounds visible)
    {
        holder.AddComponent<CrystalCover>().look = visible;
    }

    void Start()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
    }

    void Update()
    {
        if (flash <= 0f || broken) return;
        flash -= Time.deltaTime;
        float k = 1f - (float)hits / hitsToShatter * 0.35f;
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = flash > 0f ? Color.white * 1.4f : new Color(1f, k, 1f, 1f);
    }

    public void HitBy(Element element)
    {
        // One swing / one shot = one crack (a shot touches two colliders of the same crystal).
        if (broken || Time.time - lastHit < 0.08f) return;
        lastHit = Time.time;
        hits++;
        flash = 0.08f;
        if (hits >= hitsToShatter) Shatter();
    }

    private void Shatter()
    {
        broken = true;
        Vector3 center = look.center;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null)
        {
            EffectPlayer.Play(fx.iceRing, center, 0f, 1.1f, 22f, color: new Color(1f, 0.6f, 1f, 1f));
            EffectPlayer.Play(fx.iceBurst, center, Random.Range(0f, 360f), 0.8f, 24f, color: new Color(0.85f, 0.6f, 1f, 1f));
            EffectPlayer.Play(fx.thunderImpact, center, 0f, 0.7f, 26f, color: new Color(1f, 0.8f, 1f, 1f));
        }
        CameraFollow.Shake(0.12f, 0.2f);

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(center, shardRadius))
        {
            if (!hit.CompareTag("Enemy")) continue;
            EnemyHealth health = hit.GetComponent<EnemyHealth>();
            if (health != null && health.currentHealth > 0) health.TakeDamage(shardDamage, false, Element.Earth);
        }

        foreach (BoxCollider2D box in GetComponents<BoxCollider2D>()) box.enabled = false;
        Cover cover = GetComponent<Cover>();
        if (cover != null) Destroy(cover);
        RoomArea.RemoveObstacleNear(new Vector2(center.x, look.min.y), look.size.x);
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(0.8f, 0.6f, 0.9f, 0.55f);
        transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y * 0.3f, 1f);
    }
}
