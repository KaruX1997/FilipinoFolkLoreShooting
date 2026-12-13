using UnityEngine;

// An arrow fired by an ArrowTrap: flies along its own right, hurts the player, and
// disappears after travelling `range` units.
public class TrapArrow : MonoBehaviour
{
    public float speed = 7f;
    public float range = 10f;
    public int damage = 10;   // player HP is on a x10 scale (heroes 100-150)

    private float travelled;

    void Update()
    {
        float step = speed * Time.deltaTime;
        transform.position += transform.right * step;
        travelled += step;

        if (travelled >= range) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health != null) health.TakeDamage(HazardPower.Scale(damage), Element.Wind);

        Destroy(gameObject);
    }
}
