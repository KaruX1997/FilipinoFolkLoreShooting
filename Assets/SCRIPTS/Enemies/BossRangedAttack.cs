using UnityEngine;

public class BossRangedAttack : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float fireInterval = 2f;
    public float fireOffset = 0.8f;

    // Optional: fire from a hand/weapon anchor instead of an offset from the body center.
    public Transform weaponHold;

    private Transform player;
    private EnemyChase chase;
    private EnemyWalkAnimator walkAnimator;
    private float fireTimer;

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        chase = GetComponent<EnemyChase>();
        walkAnimator = GetComponent<EnemyWalkAnimator>();
        fireTimer = fireInterval;
        // Old placeholder bolt: bosses with real skills (Enemies/MonsterSkills) don't use it any more.
        if (GetComponent<MonsterSkills>() != null) enabled = false;
    }

    void Update()
    {
        if (player == null || bulletPrefab == null) return;

        // Don't open fire before the boss has actually noticed the player.
        if (chase != null && !chase.IsAware) return;

        fireTimer -= Time.deltaTime;

        if (fireTimer <= 0f)
        {
            fireTimer = fireInterval;
            FireAtPlayer();
        }
    }

    private void FireAtPlayer()
    {
        if (walkAnimator != null)
        {
            walkAnimator.TriggerShoot();
        }

        Vector2 direction = (player.position - transform.position).normalized;

        EnemySpriteAnimator sprite = GetComponentInChildren<EnemySpriteAnimator>();
        if (sprite != null) sprite.PlayAttack(direction.x);

        Vector3 spawnPosition = weaponHold != null
            ? weaponHold.position
            : transform.position + (Vector3)(direction * fireOffset);

        GameObject bullet = Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);
        bullet.GetComponent<EnemyBullet>().SetDirection(direction);
    }
}
