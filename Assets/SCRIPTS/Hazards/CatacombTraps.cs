using UnityEngine;

// A stone sarcophagus (Stage 8): cover. Some of them burst open in the middle of the fight and let
// a skeleton out (RoomManager decides what climbs out).
public class Sarcophagus : MonoBehaviour
{
    public System.Action<Vector3> onOpen;
    private float openAt = -1f;
    private Bounds look;

    public static void Setup(GameObject holder, Bounds visible)
    {
        Sarcophagus s = holder.AddComponent<Sarcophagus>();
        s.look = visible;
        if (Random.value < 0.45f) s.openAt = Time.time + Random.Range(6f, 16f);
    }

    void Update()
    {
        if (openAt < 0f || Time.time < openAt) return;
        openAt = -1f;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null)
        {
            EffectPlayer.Play(fx.dust2, look.center, 0f, look.size.x * 0.7f, 12f, color: new Color(0.6f, 0.58f, 0.55f, 1f));
            EffectPlayer.Play(fx.spiritRise, look.center, 0f, 0.9f, 16f, color: new Color(0.8f, 0.9f, 0.7f, 1f));
        }
        CameraFollow.Shake(0.08f, 0.15f);
        onOpen?.Invoke(new Vector3(look.center.x, look.min.y - 0.5f, 0f));
    }
}

// A heap of old bones (Stage 8): cover - until an EARTH hit shatters it into flying shrapnel that cuts every
// monster close by.
public class BonePile : MonoBehaviour, IFieldTarget
{
    public float radius = 2.6f;
    public int damage = 35;
    private bool shattered;
    private Bounds look;

    public static void Setup(GameObject holder, Bounds visible)
    {
        holder.AddComponent<BonePile>().look = visible;
        BoxCollider2D box = holder.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = (Vector2)holder.transform.InverseTransformPoint(visible.center);
        box.size = visible.size * 0.8f;
    }

    public void HitBy(Element element)
    {
        if (shattered || element != Element.Earth) return;
        shattered = true;
        Vector3 c = new Vector3(look.center.x, look.min.y + 0.3f, 0f);
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null)
        {
            EffectPlayer.Play(fx.rockSpikes, c, 0f, radius * 0.6f, 18f, color: new Color(0.95f, 0.9f, 0.8f, 1f));
            EffectPlayer.Play(fx.pixelBoomBig, c, 0f, radius * 0.5f, 18f, color: new Color(0.9f, 0.85f, 0.75f, 1f));
        }
        CameraFollow.Shake(0.15f, 0.2f);
        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (Vector2.Distance(enemy.transform.position, c) > radius) continue;
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            if (health != null && health.currentHealth > 0) health.TakeDamage(damage, false, Element.Earth);
        }
        PlayerHealth hero = FindAnyObjectByType<PlayerHealth>();
        if (hero != null) DamagePopup.ShowAbove(hero, "SHRAPNEL!", new Color(0.95f, 0.9f, 0.75f, 1f));
        // The heap is gone: no more cover, walk through.
        foreach (Collider2D col in GetComponents<Collider2D>()) col.enabled = false;
        Cover cover = GetComponent<Cover>();
        if (cover != null) Destroy(cover);
        RoomArea.RemoveObstacleNear(new Vector2(look.center.x, look.min.y), look.size.x);
        foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>()) if (sr != null) sr.enabled = false;
    }
}
