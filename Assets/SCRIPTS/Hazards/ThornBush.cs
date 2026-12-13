using UnityEngine;

// A thorny bush that blocks the way: touching it hurts and pushes you back.
// Shoot or slash it `hitsToBreak` times to clear it.
public class ThornBush : MonoBehaviour
{
    public int hitsToBreak = 3;
    public int damage = 10;   // player HP is on a x10 scale (heroes 100-150)
    public float hurtCooldown = 0.8f;
    public float pushDistance = 0.8f;
    public Color hitColor = new Color(1f, 0.5f, 0.5f, 1f);

    private SpriteRenderer spriteRenderer;
    private Color normalColor;
    private float flashTimer;
    private float hurtTimer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) normalColor = spriteRenderer.color;
    }

    void Update()
    {
        if (hurtTimer > 0f) hurtTimer -= Time.deltaTime;

        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f && spriteRenderer != null) spriteRenderer.color = normalColor;
        }
    }

    // Called by Bullet and MeleeAttack.
    public void Hit()
    {
        hitsToBreak--;
        if (hitsToBreak <= 0)
        {
            Destroy(gameObject);
            return;
        }

        if (spriteRenderer != null) spriteRenderer.color = hitColor;
        flashTimer = 0.1f;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (hurtTimer > 0f || !other.CompareTag("Player")) return;

        hurtTimer = hurtCooldown;

        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health != null) health.TakeDamage(HazardPower.Scale(damage), Element.Earth);

        Vector3 away = other.transform.position - transform.position;
        away.z = 0f;
        if (away.sqrMagnitude < 0.001f) away = Vector3.left;
        other.transform.position += away.normalized * pushDistance;
    }
}
