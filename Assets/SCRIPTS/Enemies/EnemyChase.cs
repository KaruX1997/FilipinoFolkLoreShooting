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

    // Before noticing the player, enemies stroll around where they spawned (so rooms feel alive).
    [Header("Wandering while unaware")]
    public bool wander = true;
    public float wanderRadius = 2.5f;
    [Range(0.1f, 1f)] public float wanderSpeedFactor = 0.35f;

    // Enemies start idle and only chase once the player enters detectionRadius.
    public bool IsAware { get; private set; }

    // True while strolling (not yet aware) — the sprite plays its walk frames.
    public bool IsWandering { get; private set; }

    private Vector2 home;
    private float feetOffset = -0.3f;
    private Vector2 wanderGoal;
    private float wanderWait;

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

        // Feet = bottom of the body box; that's what bumps into tree trunks and rocks.
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        feetOffset = box != null ? (box.offset.y - box.size.y / 2f) * transform.lossyScale.y : -0.3f;
        transform.position = RoomArea.PushOut(RoomArea.Clamp(transform.position), feetOffset);
        home = transform.position;
        wanderGoal = home;
        wanderWait = Random.Range(0.5f, 3f);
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
                IsWandering = false;
            }
            else
            {
                Wander();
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

        Vector2 next = Vector2.MoveTowards(
            transform.position,
            target.position,
            speed * speedMultiplier * RoomArea.SpeedAt(transform.position) * Time.deltaTime
        );
        transform.position = RoomArea.Slide(transform.position, next, feetOffset);
        StayInside();
    }

    // Enemies move by script (no wall collisions), so keep them inside the room's walls.
    // Also runs every LateUpdate, so knock-backs, shield pushes and anything else can't park one outside.
    private void StayInside()
    {
        Vector2 p = transform.position;
        Vector2 inside = RoomArea.Clamp(p);
        if (p == inside) return;
        if (!warnedOutside && Vector2.Distance(p, inside) > 1.5f)
        {
            warnedOutside = true;
            Debug.LogWarning($"[EnemyChase] {name} was {Vector2.Distance(p, inside):0.0}u outside the room at {p} - pulled back in.");
        }
        transform.position = new Vector3(inside.x, inside.y, transform.position.z);
    }

    private bool warnedOutside;

    void LateUpdate()
    {
        StayInside();
        // Knock-backs and shield pushes can shove a monster onto a tree's base: step it off again.
        Vector2 p = transform.position;
        Vector2 free = RoomArea.PushOut(p, feetOffset);
        if (free != p) transform.position = new Vector3(free.x, free.y, transform.position.z);
    }

    // Walk to a random spot near home, wait a bit, pick another.
    private void Wander()
    {
        IsWandering = false;
        if (!wander) return;

        if (wanderWait > 0f)
        {
            wanderWait -= Time.deltaTime;
            if (wanderWait <= 0f) wanderGoal = RoomArea.Clamp(home + Random.insideUnitCircle * wanderRadius);
            return;
        }

        Vector2 here = transform.position;
        if (Vector2.Distance(here, wanderGoal) <= 0.05f)
        {
            wanderWait = Random.Range(1.5f, 4f);
            return;
        }

        IsWandering = true;
        Vector2 step = Vector2.MoveTowards(here, wanderGoal, speed * wanderSpeedFactor * speedMultiplier * RoomArea.SpeedAt(here) * Time.deltaTime);
        Vector2 moved = RoomArea.Slide(here, step, feetOffset);
        if (moved == here) wanderGoal = here;   // bumped into a tree: pick another spot
        transform.position = moved;
        StayInside();
    }

    // Called by EnemyHealth when this enemy takes damage.
    public void AlertGroup()
    {
        IsAware = true;
        IsWandering = false;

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
