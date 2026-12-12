using UnityEngine;

// A glowing spirit (Spirit / Death element) that flies to the nearest enemy and hits it.
// SpiritWisp.Send(from, damage, color). Made by ElementFX and GearPowers.
public class SpiritWisp : MonoBehaviour
{
    private float damage, life = 3f, trailTimer;
    private Color color;
    private EnemyHealth target;
    private SpriteRenderer look;

    public static void Send(Vector3 from, float damage, Color color)
    {
        GameObject go = new GameObject("SpiritWisp");
        go.transform.position = from;
        go.transform.localScale = Vector3.one * 0.55f;
        SpiritWisp wisp = go.AddComponent<SpiritWisp>();
        wisp.damage = damage;
        wisp.color = color;
        wisp.look = go.AddComponent<SpriteRenderer>();
        wisp.look.sprite = HeroAura.GlowSprite;
        wisp.look.color = color;
        wisp.look.sortingOrder = 7;
        if (RoomManager.glowMaterialShared != null) wisp.look.sharedMaterial = RoomManager.glowMaterialShared;
    }

    void Update()
    {
        life -= Time.deltaTime;
        if (life <= 0f) { Destroy(gameObject); return; }

        if (target == null || target.currentHealth <= 0) target = Nearest();
        Vector3 goal = target != null ? target.transform.position : transform.position + Vector3.up;
        transform.position = Vector3.MoveTowards(transform.position, goal, 7f * Time.deltaTime);
        look.color = new Color(color.r, color.g, color.b, 0.75f + 0.25f * Mathf.Sin(Time.time * 20f));

        trailTimer -= Time.deltaTime;
        if (trailTimer <= 0f && WeaponSkill.Effects != null)
        {
            trailTimer = 0.05f;
            EffectPlayer.Play(WeaponSkill.Effects.sparkle, transform.position, Random.Range(0f, 90f), 0.25f, 6f, color: color);
        }

        if (target != null && Vector2.Distance(transform.position, goal) < 0.35f)
        {
            if (WeaponSkill.Effects != null) EffectPlayer.Play(WeaponSkill.Effects.spiritRise, goal, 0f, 0.8f, 22f, color: color);
            target.TakeDamage(Mathf.Max(1, Mathf.RoundToInt(damage)), false, Element.Spirit);
            Destroy(gameObject);
        }
    }

    private EnemyHealth Nearest()
    {
        EnemyHealth best = null;
        float bestDistance = 9f;
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, 9f))
        {
            if (!hit.CompareTag("Enemy")) continue;
            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            if (enemy == null || enemy.currentHealth <= 0) continue;
            float distance = Vector2.Distance(transform.position, hit.transform.position);
            if (distance < bestDistance) { bestDistance = distance; best = enemy; }
        }
        return best;
    }
}
