using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 3f;
    public int damage = 1;

    // Turn the sprite to point where it flies (arrows). The sprite must point right.
    public bool rotateToDirection = false;

    [HideInInspector] public BulletPool pool;
    [HideInInspector] public int bonusDamage;

    private Vector2 direction = Vector2.up;
    private float spawnTime;
    private float travelled;

    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection.normalized;

        if (rotateToDirection && direction.sqrMagnitude > 0f)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    void OnEnable()
    {
        spawnTime = Time.time;
        travelled = 0f;
        bonusDamage = 0;
    }

    void Update()
    {
        // Space.World: direction is always a world-space heading, regardless of whether
        // this bullet's own rotation was set to visually face that direction (e.g. a slash).
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
        travelled += speed * Time.deltaTime;

        bool outOfRange = pool != null && pool.maxRange > 0f && travelled >= pool.maxRange;
        if (outOfRange || Time.time - spawnTime >= lifetime)
        {
            ReturnToPool();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        SecretSpot secret = other.GetComponent<SecretSpot>();
        if (secret != null && secret.WantsHits)
        {
            secret.Hit();
            ReturnToPool();
            return;
        }

        ThornBush thorn = other.GetComponent<ThornBush>();
        if (thorn != null)
        {
            thorn.Hit();
            ReturnToPool();
            return;
        }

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