using System.Collections.Generic;
using UnityEngine;

public class PoisonZone : MonoBehaviour
{
    public int damagePerTick = 0;
    public float tickInterval = 1f;
    public float slowMultiplier = 0.7f;
    public float zoneDuration = 3f;

    private readonly List<EnemyHealth> enemiesInside = new List<EnemyHealth>();
    private readonly List<EnemyChase> chasersInside = new List<EnemyChase>();
    private float tickTimer;
    private float durationTimer;

    // Seconds left on the newest zone (shown on the skill slot).
    private static PoisonZone newest;
    public static float TimeLeft => newest != null ? Mathf.Max(0f, newest.durationTimer) : 0f;

    public float rootSeconds = 0.6f;   // the net pins every enemy it lands on (bosses shorter, EnemyStatus)

    void Start()
    {
        durationTimer = zoneDuration;
        newest = this;
        tickTimer = tickInterval;

        // Lambat lands: everything under it is caught for a moment, then stays slowed.
        GameAudio.Play(Sfx.Hit, 0.7f, 0.6f);
        GameAudio.Play(Sfx.Poison, 0.45f, 1f);
        Collider2D zone = GetComponent<Collider2D>();
        float radius = zone != null ? Mathf.Max(zone.bounds.extents.x, zone.bounds.extents.y) : 1.5f;
        if (rootSeconds > 0f)
            foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, radius))
                if (hit.CompareTag("Enemy") && hit.GetComponent<EnemyHealth>() != null)
                    EnemyStatus.On(hit.gameObject).Stun(rootSeconds);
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
        // 0 = the flask only slows (a later upgrade can add damage or more slow).
        if (damagePerTick <= 0) return;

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
