using System.Collections.Generic;
using UnityEngine;

// Babaylan's summoned companion: a tank. It chases the nearest enemy and soaks up hits,
// but bites slowly and one enemy at a time; Babaylan's fire bolts do the killing.
public class PetBear : MonoBehaviour
{
    public float speed = 3f;
    public int maxHealth = 150;
    public int damage = 10;
    public float retargetInterval = 0.5f;
    public float attackInterval = 1.5f;   // seconds between bites
    public float hurtInterval = 1f;       // seconds between hits it takes
    public HealthBarDisplay healthBar;
    public GameObject damagePopupPrefab;
    public Color damagePopupColor = new Color(0.95f, 0.2f, 0.2f, 1f);

    private int currentHealth;
    private Transform target;
    private float retargetTimer;
    private float attackTimer;
    private float hurtTimer;
    private readonly List<Collider2D> enemiesInContact = new List<Collider2D>();

    void Start()
    {
        DepthSort.Group(gameObject);   // walks in front of / behind props like everyone else
        currentHealth = maxHealth;

        if (healthBar != null)
        {
            healthBar.UpdateBar(currentHealth, maxHealth);
        }
    }

    void Update()
    {
        retargetTimer -= Time.deltaTime;

        if (retargetTimer <= 0f)
        {
            retargetTimer = retargetInterval;
            FindNearestEnemy();
        }

        if (target != null)
        {
            transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
        }

        attackTimer -= Time.deltaTime;
        hurtTimer -= Time.deltaTime;

        enemiesInContact.RemoveAll(enemyCollider => enemyCollider == null);
        if (enemiesInContact.Count == 0) return;

        if (attackTimer <= 0f)
        {
            attackTimer = attackInterval;
            Bite();
        }

        if (hurtTimer <= 0f)
        {
            hurtTimer = hurtInterval;
            TakeContactDamage();
        }
    }

    private void FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float closestDistance = float.MaxValue;
        Transform closest = null;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = enemy.transform;
            }
        }

        target = closest;
    }

    // Bites ONE enemy at a time: the one it's chasing, or else whoever is touching it.
    private void Bite()
    {
        Collider2D victim = enemiesInContact.Find(c => target != null && c.transform == target);
        if (victim == null) victim = enemiesInContact[0];

        EnemyHealth enemyHealth = victim.GetComponent<EnemyHealth>();
        if (enemyHealth != null) enemyHealth.TakeDamage(damage);
    }

    // The enemies don't know how to attack a pet (EnemyDamage only checks for the Player
    // tag), so every enemy touching the bear hurts it with its own damage stat.
    private void TakeContactDamage()
    {
        int total = 0;
        foreach (Collider2D enemyCollider in enemiesInContact)
        {
            EnemyDamage enemyDamage = enemyCollider.GetComponent<EnemyDamage>();
            total += enemyDamage != null ? enemyDamage.damage : 1;
        }

        if (total > 0) TakeDamage(total);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;

        if (!enemiesInContact.Contains(other))
        {
            enemiesInContact.Add(other);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        enemiesInContact.Remove(other);
    }

    private void TakeDamage(int amount)
    {
        currentHealth -= amount;

        if (healthBar != null)
        {
            healthBar.UpdateBar(currentHealth, maxHealth);
        }

        if (damagePopupPrefab != null)
        {
            GameObject popup = Instantiate(damagePopupPrefab, transform.position, Quaternion.identity);
            popup.GetComponent<DamagePopup>().Show(amount, damagePopupColor);
        }

        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}
