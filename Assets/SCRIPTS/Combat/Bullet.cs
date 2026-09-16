using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 3f;
    public int damage = 1;

    [HideInInspector] public BulletPool pool;
    [HideInInspector] public int bonusDamage;

    private Vector2 direction = Vector2.up;
    private float spawnTime;

    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection.normalized;
    }

    void OnEnable()
    {
        spawnTime = Time.time;
        bonusDamage = 0;
    }

    void Update()
    {
        // Space.World: direction is always a world-space heading, regardless of whether
        // this bullet's own rotation was set to visually face that direction (e.g. a slash).
        transform.Translate(direction * speed * Time.deltaTime, Space.World);

        if (Time.time - spawnTime >= lifetime)
        {
            ReturnToPool();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage + bonusDamage);
            }

            ReturnToPool();
        }
    }

    private void ReturnToPool()
    {
        // Pool may be unassigned if this bullet was Instantiated directly (e.g. in a test scene).
        if (pool != null)
        {
            pool.ReturnBullet(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}