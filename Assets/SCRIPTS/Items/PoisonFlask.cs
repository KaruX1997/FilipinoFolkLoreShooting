using UnityEngine;

public class PoisonFlask : MonoBehaviour
{
    public float speed = 8f;
    public float lifetime = 1.5f;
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
        transform.Translate(direction * speed * Time.deltaTime);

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
