using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int damage = 10;   // player HP is on a x10 scale (heroes 100-150)
    public float tickInterval = 0.5f;

    private EnemyChase chase;
    private PlayerHealth playerInRange;
    private float tickTimer;

    void Start()
    {
        chase = GetComponent<EnemyChase>();
    }

    void Update()
    {
        if (playerInRange == null) return;

        // Not vulnerable to an enemy that hasn't spotted the player yet.
        if (chase != null && !chase.IsAware) return;

        tickTimer -= Time.deltaTime;

        if (tickTimer <= 0f)
        {
            tickTimer = tickInterval;
            playerInRange.TakeDamage(damage);

            EnemySpriteAnimator sprite = GetComponentInChildren<EnemySpriteAnimator>();
            if (sprite != null) sprite.PlayAttack(playerInRange.transform.position.x - transform.position.x);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = other.GetComponent<PlayerHealth>();
        tickTimer = 0f;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = null;
    }
}
