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
    private float rallyFactor = 1f, rallyUntil;
    // An Orc Captain's war-cry: x`factor` speed for `seconds`.
    public void Rally(float factor, float seconds) { rallyFactor = Mathf.Max(1f, factor); rallyUntil = Time.time + seconds; }
    private float RallySpeed => Time.time < rallyUntil ? rallyFactor : 1f;
    [HideInInspector] public float holdUntil;   // Time.time: stands still until then (MonsterSkills casting)

    // Before noticing the player, enemies stroll around where they spawned (so rooms feel alive).
    [Header("Wandering while unaware")]
    // Deadly floors (RoomArea.DeadlyAt: lava, pits, poison water): monsters walk around them. Floaters
    // (wisps, ghosts, bats...) cross anything; fireproof ones (fire slimes, drakes...) cross lava.
    // Both are also set from the monster's name in Start, so prefabs don't need editing.
    public bool floats;
    public bool fireproof;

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
    private float pathTimer;
    private Vector2? pathStep;

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        string n = name.ToLowerInvariant();
        foreach (string w in new[] { "santelmo", "ghost", "wisp", "bat", "yurei", "onre", "jinn", "spirit", "wraith", "phantom" })
            if (n.Contains(w)) floats = true;
        foreach (string w in new[] { "fire", "ember", "magma", "lava", "dragon", "drake", "salamander" })
            if (n.Contains(w)) fireproof = true;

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
        if (Time.time < holdUntil) { IsWandering = false; return; }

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

        // Path finding: when a pit, lava or props are in the way, walk toward the next cell of the way around
        // (across a bridge, through a gap) instead of straight at the target. Floaters just go straight.
        Vector2 goal = target.position;
        if (!floats)
        {
            pathTimer -= Time.deltaTime;
            if (pathTimer <= 0f)
            {
                pathTimer = 0.2f;
                pathStep = RoomPaths.Next(transform.position, goal, feetOffset, fireproof);
            }
            if (pathStep.HasValue) goal = pathStep.Value;
        }

        Vector2 next = Vector2.MoveTowards(
            transform.position,
            goal,
            speed * speedMultiplier * RallySpeed * RoomArea.SpeedAt(transform.position) * Time.deltaTime
        );
        transform.position = AvoidDeadly(transform.position, RoomArea.Slide(transform.position, next, feetOffset));
        StayInside();
    }

    // Can this monster stand here (is it not lava / a pit / poison water it would be hurt by)?
    public bool CanStand(Vector2 point) => IgnoresFloor(RoomArea.DeadlyAt(point));

    public bool IgnoresFloor(RoomArea.Floor floor) =>
        floor == RoomArea.Floor.Safe || floats || (fireproof && floor == RoomArea.Floor.Lava);

    // For the floor hazards: is this monster unhurt by that floor?
    public static bool Immune(GameObject enemy, RoomArea.Floor floor)
    {
        EnemyChase chase = enemy != null ? enemy.GetComponent<EnemyChase>() : null;
        return chase != null && (chase.floats || (chase.fireproof && floor == RoomArea.Floor.Lava));
    }

    // A step onto a deadly floor is turned aside (45 / 90 degrees either way) along its edge, else cancelled.
    private Vector2 AvoidDeadly(Vector2 from, Vector2 to)
    {
        if (CanStand(to) || !CanStand(from)) return to;
        Vector2 step = to - from;
        foreach (float angle in new[] { 45f, -45f, 90f, -90f, 135f, -135f })
        {
            Vector2 turned = from + (Vector2)(Quaternion.Euler(0f, 0f, angle) * step);
            if (CanStand(turned) && !RoomArea.Blocked(turned + new Vector2(0f, feetOffset), 0.22f)) return turned;
        }
        return from;
    }

    // Spawned or shoved onto a deadly floor: walk back to the nearest safe ground.
    private void LeaveDeadlyFloor()
    {
        Vector2 p = transform.position;
        if (CanStand(p)) return;
        for (float r = 0.3f; r <= 6f; r += 0.3f)
        for (int k = 0; k < 12; k++)
        {
            Vector2 q = p + new Vector2(Mathf.Cos(k * 0.5236f), Mathf.Sin(k * 0.5236f)) * r;
            if (!CanStand(q) || RoomArea.Blocked(q + new Vector2(0f, feetOffset), 0.22f)) continue;
            Vector2 moved = Vector2.MoveTowards(p, q, Mathf.Max(speed, 3f) * Time.deltaTime);
            transform.position = new Vector3(moved.x, moved.y, transform.position.z);
            return;
        }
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
        LeaveDeadlyFloor();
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
            if (wanderWait <= 0f && !CanStand(wanderGoal)) { wanderGoal = transform.position; wanderWait = 0.5f; }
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
        Vector2 moved = AvoidDeadly(here, RoomArea.Slide(here, step, feetOffset));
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

        AnitoAlly anito = AnitoAlly.Current;
        if (anito != null && Vector2.Distance(transform.position, anito.transform.position) < closestDistance) closest = anito.transform;

        return closest;
    }
}
