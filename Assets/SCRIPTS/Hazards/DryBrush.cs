using System.Collections;
using UnityEngine;

// Dry brush (Stage 1 rooms): any FIRE hit sets it ablaze. While it burns it hurts and burns every monster
// close by (plant monsters badly) and lights the brush next to it. Burnt brush is gone for the room.
public class DryBrush : MonoBehaviour, IFieldTarget
{
    public float burnSeconds = 4f;
    public float radius = 1.6f;
    public float spreadRadius = 3.2f;
    public int damagePerTick = 6;

    private bool burning, burnt;
    private SpriteRenderer[] renderers;
    private Bounds look;

    public static void Setup(GameObject holder, Bounds visible)
    {
        DryBrush brush = holder.AddComponent<DryBrush>();
        brush.look = visible;
        BoxCollider2D box = holder.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = (Vector2)holder.transform.InverseTransformPoint(visible.center);
        box.size = visible.size * 0.8f;
    }

    void Start()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
    }

    public void HitBy(Element element)
    {
        if (element == Element.Fire) Ignite();
    }

    public void Ignite()
    {
        if (burning || burnt) return;
        burning = true;
        StartCoroutine(Burn());
    }

    private IEnumerator Burn()
    {
        SkillEffects fx = WeaponSkill.Effects;
        Vector3 center = look.center;
        float t = 0f, nextFlame = 0f, nextTick = 0f;
        bool spread = false;
        while (t < burnSeconds)
        {
            float k = t / burnSeconds;
            Color c = Color.Lerp(new Color(1f, 0.6f, 0.3f, 1f), new Color(0.25f, 0.18f, 0.12f, 1f), k);
            foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = c;

            if (t >= nextFlame && fx != null)
            {
                // Different flames each time (fire wall, bursts, pixel fire).
                Sprite[][] flames = { fx.fireWall, fx.fireBurst, fx.fireBurst2 };
                Sprite[] frames = flames[Random.Range(0, flames.Length)];
                Vector3 at = center + new Vector3(Random.Range(-0.4f, 0.4f) * look.size.x, Random.Range(-0.3f, 0.2f) * look.size.y, 0f);
                EffectPlayer.Play(frames, at, 0f, 0.5f + Random.value * 0.3f, 18f);
                nextFlame = t + 0.35f;
            }
            if (t >= nextTick)
            {
                foreach (Collider2D hit in Physics2D.OverlapCircleAll(center, radius))
                {
                    if (!hit.CompareTag("Enemy")) continue;
                    EnemyHealth health = hit.GetComponent<EnemyHealth>();
                    if (health == null || health.currentHealth <= 0) continue;
                    bool plant = PlantRegen.IsPlant(hit.gameObject);
                    health.TakeDamage(plant ? damagePerTick * 2 : damagePerTick, false, Element.Fire);
                    EnemyStatus.On(hit.gameObject).Burn(plant ? 6 : 3, plant ? 4f : 2f);
                }
                nextTick = t + 0.5f;
            }
            if (!spread && t > 0.8f)
            {
                spread = true;
                foreach (Collider2D hit in Physics2D.OverlapCircleAll(center, spreadRadius))
                {
                    DryBrush other = hit.GetComponent<DryBrush>();
                    if (other != null && other != this) other.Ignite();
                }
            }
            t += Time.deltaTime;
            yield return null;
        }

        burning = false;
        burnt = true;
        // Leaves a low, dark stub you can walk through.
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(0.2f, 0.15f, 0.12f, 0.7f);
        transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y * 0.4f, 1f);
        foreach (BoxCollider2D box in GetComponents<BoxCollider2D>()) box.enabled = false;
        RoomArea.RemoveObstacleNear(center, look.size.x);
    }
}
