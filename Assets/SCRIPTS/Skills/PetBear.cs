using System.Collections.Generic;
using UnityEngine;

// Babaylan's summoned companion: chases the nearest enemy and fights it. Deliberately
// fragile (low maxHealth) so summoning always carries some risk instead of being a
// permanent extra body.
public class PetBear : MonoBehaviour
{
    public float speed = 3f;
    public int maxHealth = 5;
    public int damage = 1;
    public float retargetInterval = 0.5f;
    public float tickInterval = 0.5f;
    public HealthBarDisplay healthBar;
    public GameObject damagePopupPrefab;
    public Color damagePopupColor = new Color(0.95f, 0.2f, 0.2f, 1f);

    private int currentHealth;
    private Transform target;
    private float retargetTimer;
    private float tickTimer;
    private readonly List<Collider2D> enemiesInContact = new List<Collider2D>();

    void Start()
    {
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

        // Keep trading hits with whatever's still touching it, instead of only hitting once
        // on first contact and then going quiet while they stay pressed together.
        tickTimer -= Time.deltaTime;

        if (tickTimer <= 0f)
        {
            tickTimer = tickInterval;
            TradeDamageWithContacts();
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

    private void TradeDamageWithContacts()
    {
        enemiesInContact.RemoveAll(enemyCollider => enemyCollider == null);

        foreach (Collider2D enemyCollider in enemiesInContact)
        {
            EnemyHealth enemyHealth = enemyCollider.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }

            // The enemy doesn't know how to attack a pet (its own EnemyDamage only checks
            // for the Player tag), so simulate the trade using its own damage stat.
            EnemyDamage enemyDamage = enemyCollider.GetComponent<EnemyDamage>();
            int incomingDamage = enemyDamage != null ? enemyDamage.damage : 1;
            TakeDamage(incomingDamage);
        }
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
