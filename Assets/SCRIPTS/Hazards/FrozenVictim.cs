using UnityEngine;

// A frozen victim (Stage 10): an old body locked in ice. Three hits shatter it into a BLOOD mist that eats at
// every monster standing in it (the Frozen Cave's monsters are weak to Blood).
public class FrozenVictim : MonoBehaviour, IFieldTarget
{
    public int hitsToShatter = 3;
    private int hits;
    private float lastHit;
    private bool shattered;
    private Bounds look;

    public static void Setup(GameObject holder, Bounds visible)
    {
        FrozenVictim v = holder.AddComponent<FrozenVictim>();
        v.look = visible;
        foreach (SpriteRenderer sr in holder.GetComponentsInChildren<SpriteRenderer>())
            sr.color *= new Color(0.62f, 0.85f, 1f, 1f);   // icy blue
        BoxCollider2D box = holder.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = (Vector2)holder.transform.InverseTransformPoint(visible.center);
        box.size = new Vector2(Mathf.Max(0.8f, visible.size.x), Mathf.Max(0.8f, visible.size.y));
    }

    public void HitBy(Element element)
    {
        if (shattered || Time.time - lastHit < 0.15f) return;
        lastHit = Time.time;
        hits++;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.iceBurst, look.center, 0f, 0.6f, 20f);
        if (hits < hitsToShatter) return;
        shattered = true;
        Vector3 at = look.center;
        if (fx != null) EffectPlayer.Play(fx.iceRing, at, 0f, 1.2f, 20f);
        GameObject mist = new GameObject("BloodMist");
        mist.transform.position = at;
        mist.AddComponent<BloodMist>();
        RoomArea.Track(mist);
        foreach (Collider2D col in GetComponents<Collider2D>()) col.enabled = false;
        foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>()) if (sr != null) sr.enabled = false;
    }
}

// A red cloud from a shattered frozen victim: 8 Blood damage every 0.5 s to monsters inside, for 4 s.
public class BloodMist : MonoBehaviour
{
    public float radius = 2.2f;
    public float seconds = 4f;
    private float tick;

    void Start()
    {
        SkillEffects fx = WeaponSkill.Effects;
        if (fx == null) return;
        EffectPlayer.Play(fx.poisonBurst2, transform.position, 0f, radius * 0.8f, 10f, color: new Color(0.85f, 0.1f, 0.15f, 0.85f));
        EffectPlayer.Play(fx.dust2, transform.position, 0f, radius, 8f, color: new Color(0.7f, 0.05f, 0.1f, 0.7f));
    }

    void Update()
    {
        seconds -= Time.deltaTime;
        if (seconds <= 0f) { Destroy(gameObject); return; }
        tick -= Time.deltaTime;
        if (tick > 0f) return;
        tick = 0.5f;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.dust, transform.position + (Vector3)(Random.insideUnitCircle * radius * 0.6f), 0f, 0.9f, 10f, color: new Color(0.8f, 0.1f, 0.15f, 0.7f));
        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (Vector2.Distance(enemy.transform.position, transform.position) > radius) continue;
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            if (health != null && health.currentHealth > 0) health.TakeDamage(8, false, Element.Blood);
        }
    }
}
