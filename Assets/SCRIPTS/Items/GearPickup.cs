using UnityEngine;

// A piece of gear lying on the floor. Walk into it to pick it up (it goes on if that slot is
// empty, otherwise into the bag). Made by RoomManager.DropGear. Bobs up and down so you notice it.
public class GearPickup : MonoBehaviour
{
    public GearItem item;
    public GameObject label;

    private Vector3 start;
    private bool full;   // the bag was full last time; say it only once per visit

    private SpriteRenderer glow;
    private float sparkleTimer;

    void Start()
    {
        start = transform.position;
        // A glow in the item's element colour (blue for ice, orange for fire, ...).
        glow = HeroAura.AddGlow(transform, Vector3.zero, new Vector2(1.3f, 1.3f));
    }

    void Update()
    {
        transform.position = start + new Vector3(0f, Mathf.Sin(Time.time * 3f) * 0.08f, 0f);
        if (item == null || glow == null) return;

        Color color = item.DisplayColor;
        glow.color = new Color(color.r, color.g, color.b, 0.45f + 0.2f * Mathf.Sin(Time.time * 4f));

        sparkleTimer -= Time.deltaTime;
        if (sparkleTimer <= 0f && WeaponSkill.Effects != null)
        {
            sparkleTimer = 0.35f;
            Vector3 spot = transform.position + (Vector3)(Random.insideUnitCircle * 0.45f);
            EffectPlayer.Play(WeaponSkill.Effects.sparkle, spot, Random.Range(0f, 90f), 0.3f, 4f, color: color);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerGear gear = other.GetComponent<PlayerGear>();
        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (gear == null) return;

        if (!gear.TryAdd(item))
        {
            if (!full && health != null) DamagePopup.ShowAbove(health, "PUNO ANG BAYONG - pindutin ang I", Color.white);
            full = true;
            return;
        }

        if (health != null) DamagePopup.ShowAbove(health, "BAGO: " + item.name, item.DisplayColor);
        GameAudio.Play(Sfx.Pickup, 0.9f);
        GameAudio.Play(Sfx.Sparkle, 0.6f);
        if (label != null) Destroy(label);
        Destroy(gameObject);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) full = false;
    }
}
