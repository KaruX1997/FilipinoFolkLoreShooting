using UnityEngine;

// A spike floor plate (Stage 8): warns, then spikes shoot up for a moment - hurts the hero and monsters on it.
// A FIRE hit burns the bones jammed in the mechanism: the plate stays down for a while.
public class SpikeFloor : MonoBehaviour, IFieldTarget
{
    public static Sprite DownSprite, WarnSprite, UpSprite;   // set by RoomManager from its HazardSettings
    public float interval = 2.6f;
    public float warnTime = 0.6f;
    public float upTime = 0.8f;
    public int heroDamage = 10;
    public int monsterDamage = 12;

    private float timer, jammed;
    private SpriteRenderer sr;
    private bool hitThisRise;
    private float size = 1.3f;

    public static SpikeFloor Create(Vector3 at, System.Collections.Generic.List<GameObject> objects)
    {
        GameObject go = new GameObject("SpikeFloor");
        go.transform.position = at;
        SpikeFloor spikes = go.AddComponent<SpikeFloor>();
        spikes.sr = go.AddComponent<SpriteRenderer>();
        spikes.sr.sprite = DownSprite;
        spikes.sr.sortingOrder = -1;
        if (DownSprite != null)
        {
            float s = spikes.size / Mathf.Max(0.1f, DownSprite.bounds.size.x);
            go.transform.localScale = new Vector3(s, s, 1f);
        }
        spikes.timer = Random.Range(0.5f, spikes.interval);
        BoxCollider2D box = go.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        objects?.Add(go);
        return spikes;
    }

    void Update()
    {
        if (jammed > 0f)
        {
            jammed -= Time.deltaTime;
            sr.sprite = DownSprite;
            sr.color = new Color(0.55f, 0.4f, 0.35f, 1f);
            return;
        }
        sr.color = Color.white;
        timer -= Time.deltaTime;
        if (timer <= 0f) { timer = interval; hitThisRise = false; }
        bool up = timer > interval - upTime;
        bool warn = !up && timer < warnTime;
        sr.sprite = up ? (UpSprite != null ? UpSprite : DownSprite) : warn ? (WarnSprite != null ? WarnSprite : DownSprite) : DownSprite;
        if (!up || hitThisRise) return;

        Vector2 c = transform.position;
        float half = size * 0.5f;
        bool any = false;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && Mathf.Abs(player.transform.position.x - c.x) < half && Mathf.Abs(player.transform.position.y - c.y) < half)
        {
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (health != null) health.TakeDamage(HazardPower.Scale(heroDamage), Element.Earth);
            any = true;
        }
        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (Mathf.Abs(enemy.transform.position.x - c.x) >= half || Mathf.Abs(enemy.transform.position.y - c.y) >= half) continue;
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            if (health != null && health.currentHealth > 0) health.TakeDamage(monsterDamage, false, Element.Earth);
            any = true;
        }
        if (any) hitThisRise = true;
    }

    public void HitBy(Element element)
    {
        if (element != Element.Fire || jammed > 0f) return;
        jammed = 8f;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.flames2, transform.position, 0f, 0.7f, 14f);
    }
}
