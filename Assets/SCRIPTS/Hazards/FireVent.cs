using UnityEngine;

// A fire vent in a rock alcove (Stage 5): glows, then erupts on a timer - a fan of flames in front of it
// that burns the hero AND monsters standing there. A WIND hit fans it: it erupts at once, much bigger.
public class FireVent : MonoBehaviour, IFieldTarget
{
    public float interval = 4.5f;
    public float warning = 0.9f;
    public float radius = 1.4f;
    public int heroDamage = 12;
    public int monsterDamage = 18;

    private float timer;
    private float bigger = 1f;
    private Bounds look;
    private SpriteRenderer[] renderers;
    private float lastWind;

    public static void Setup(GameObject holder, Bounds visible)
    {
        FireVent vent = holder.AddComponent<FireVent>();
        vent.look = visible;
        vent.timer = Random.Range(1.5f, vent.interval);
        BoxCollider2D box = holder.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = (Vector2)holder.transform.InverseTransformPoint(visible.center);
        box.size = visible.size * 0.9f;
    }

    void Start() { renderers = GetComponentsInChildren<SpriteRenderer>(); }

    // Where the flames land: just in front of (below) the alcove.
    private Vector3 Mouth => new Vector3(look.center.x, look.min.y - 0.35f, 0f);

    void Update()
    {
        timer -= Time.deltaTime;
        // Warning: the alcove glows brighter and brighter.
        float glow = timer < warning ? 1f - timer / warning : 0f;
        foreach (SpriteRenderer sr in renderers)
            if (sr != null) sr.color = new Color(1f, 1f - glow * 0.35f, 1f - glow * 0.7f, 1f);
        if (timer <= 0f) Erupt();
    }

    private void Erupt()
    {
        timer = interval;
        float r = radius * bigger;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null)
        {
            EffectPlayer.Play(fx.fireWall, Mouth + new Vector3(0f, 0.2f, 0f), 0f, r * 0.9f, 16f);
            EffectPlayer.Play(fx.flames2, Mouth + new Vector3(-r * 0.45f, 0f, 0f), 0f, r * 0.5f, 14f);
            EffectPlayer.Play(fx.flames3, Mouth + new Vector3(r * 0.45f, 0f, 0f), 0f, r * 0.5f, 14f);
            if (bigger > 1f) EffectPlayer.Play(fx.pixelBoomBig, Mouth, 0f, r * 0.8f, 18f);
        }
        CameraFollow.Shake(bigger > 1f ? 0.15f : 0.05f, 0.15f);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && Vector2.Distance(player.transform.position, Mouth) < r)
        {
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (health != null) health.TakeDamage(HazardPower.Scale(heroDamage), Element.Fire);
        }
        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (Vector2.Distance(enemy.transform.position, Mouth) >= r) continue;
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            if (health == null || health.currentHealth <= 0) continue;
            health.TakeDamage(Mathf.RoundToInt(monsterDamage * bigger), false, Element.Fire);
            EnemyStatus.On(enemy).Burn(3, 2f);
        }
        bigger = 1f;
    }

    public void HitBy(Element element)
    {
        if (element != Element.Wind || Time.time - lastWind < 0.5f) return;
        lastWind = Time.time;
        bigger = 1.8f;
        timer = Mathf.Min(timer, 0.15f);
        PlayerHealth hero = FindAnyObjectByType<PlayerHealth>();
        if (hero != null) DamagePopup.ShowAbove(hero, "FANNED!", new Color(1f, 0.6f, 0.2f, 1f));
    }
}
