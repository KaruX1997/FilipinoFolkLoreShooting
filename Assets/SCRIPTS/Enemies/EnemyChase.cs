using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    public float speed = 2f;
    public float detectionRadius = 6f;

    // When this enemy is hit, it and its friends within this radius start chasing.
    public float alertGroupRadius = 6f;
    public float retargetInterval = 0.5f;

    // Set by effects like PoisonZone to slow/unslow this enemy without touching its base speed.
    [HideInInspector] public float speedMultiplier = 1f;

    // Enemies start idle and only chase once the player enters detectionRadius.
    public bool IsAware { get; private set; }

    private Transform player;
    private Transform target;
    private float retargetTimer;

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        if (!IsAware)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);

            if (distanceToPlayer <= detectionRadius)
            {
                IsAware = true;
            }
            else
            {
                return;
            }
        }

        // Re-picks the closest of the player or any summoned pet every retargetInterval,
        // instead of always beelining the player and walking straight through pets.
        retargetTimer -= Time.deltaTime;

        if (retargetTimer <= 0f || target == null)
        {
            retargetTimer = retargetInterval;
            target = FindClosestTarget();
        }

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            speed * speedMultiplier * Time.deltaTime
        );
    }

    // Called by EnemyHealth when this enemy takes damage.
    public void AlertGroup()
    {
        IsAware = true;

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, alertGroupRadius))
        {
            if (!hit.CompareTag("Enemy")) continue;
            EnemyChase other = hit.GetComponent<EnemyChase>();
            if (other != null) other.IsAware = true;
        }
    }

    private Transform FindClosestTarget()
    {
        Transform closest = player;
        float closestDistance = Vector2.Distance(transform.position, player.position);

        PetBear[] pets = FindObjectsByType<PetBear>(FindObjectsSortMode.None);

        foreach (PetBear pet in pets)
        {
            float distance = Vector2.Distance(transform.position, pet.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = pet.transform;
            }
        }

        return closest;
    }
}
