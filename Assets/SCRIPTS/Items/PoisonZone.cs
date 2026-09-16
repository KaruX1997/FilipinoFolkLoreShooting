using System.Collections.Generic;
using UnityEngine;

public class PoisonZone : MonoBehaviour
{
    public int damagePerTick = 1;
    public float tickInterval = 0.5f;
    public float slowMultiplier = 0.5f;
    public float zoneDuration = 3f;

    private readonly List<EnemyHealth> enemiesInside = new List<EnemyHealth>();
    private readonly List<EnemyChase> chasersInside = new List<EnemyChase>();
    private float tickTimer;
    private float durationTimer;

    void Start()
    {
        durationTimer = zoneDuration;
        tickTimer = tickInterval;
    }

    void Update()
    {
        durationTimer -= Time.deltaTime;

        if (durationTimer <= 0f)
        {
            EndZone();
            return;
        }

        tickTimer -= Time.deltaTime;

        if (tickTimer <= 0f)
        {
            tickTimer = tickInterval;
            DamageEnemiesInside();
        }
    }

    private void DamageEnemiesInside()
    {
        foreach (EnemyHealth enemyHealth in enemiesInside)
        {
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damagePerTick);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;

        EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();

        if (enemyHealth != null)
        {
            enemiesInside.Add(enemyHealth);
        }

        EnemyChase enemyChase = other.GetComponent<EnemyChase>();

        if (enemyChase != null)
        {
            enemyChase.speedMultiplier = slowMultiplier;
            chasersInside.Add(enemyChase);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();

        if (enemyHealth != null)
        {
            enemiesInside.Remove(enemyHealth);
        }

        EnemyChase enemyChase = other.GetComponent<EnemyChase>();

        if (enemyChase != null)
        {
            enemyChase.speedMultiplier = 1f;
            chasersInside.Remove(enemyChase);
        }
    }

    private void EndZone()
    {
        foreach (EnemyChase enemyChase in chasersInside)
        {
            if (enemyChase != null)
            {
                enemyChase.speedMultiplier = 1f;
            }
        }

        Destroy(gameObject);
    }
}
