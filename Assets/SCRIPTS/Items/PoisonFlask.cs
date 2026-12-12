using UnityEngine;

// Pintados' thrown net (Lambat): flies spinning, then spreads out as a PoisonZone, which
// slows the enemies in it. (Still called "Poison" in code from when it was a flask.)
public class PoisonFlask : MonoBehaviour
{
    public float speed = 8f;
    public float lifetime = 1.5f;
    public float spinSpeed = 540f;
    public GameObject poisonZonePrefab;

    private Vector2 direction = Vector2.up;
    private float spawnTime;

    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection.normalized;
    }

    void Start()
    {
        spawnTime = Time.time;
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
        transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);

        if (Time.time - spawnTime >= lifetime)
        {
            Impact();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Impact();
        }
    }

    private void Impact()
    {
        if (poisonZonePrefab != null)
        {
            Instantiate(poisonZonePrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
