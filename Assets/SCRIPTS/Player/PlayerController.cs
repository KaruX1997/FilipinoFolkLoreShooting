using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 4f;
    public float acceleration = 60f;
    public float deceleration = 60f;

    // Set by slowing hazards (e.g. PoisonSwamp). 1 = normal speed.
    [HideInInspector] public float speedMultiplier = 1f;
    private float stuckFor;
    [HideInInspector] public float gearSpeedMultiplier = 1f;   // move speed from gear (PlayerGear)
    [HideInInspector] public float powerSpeedMultiplier = 1f;  // short boosts from gear powers (GearPowers)

    // Speed Potion: seconds left, and how much faster you walk meanwhile.
    public float SpeedBoostLeft { get; private set; }

    // The hero sorts as one piece from the root (top-down depth, see Room/DepthSort), with a shadow at the feet.
    void Awake()
    {
        DepthSort.Group(gameObject);
        GameObject feet = new GameObject("FeetShadow");
        feet.transform.SetParent(transform, false);
        feet.transform.localPosition = new Vector3(0f, -0.45f / Mathf.Max(0.01f, transform.lossyScale.y), 0f);
        DepthSort.Shadow(feet.transform, 0.75f, 0.3f);
    }
    private float boostMultiplier = 1f;

    private Vector2 currentVelocity;

    public void StartSpeedBoost(float multiplier, float seconds)
    {
        boostMultiplier = multiplier;
        SpeedBoostLeft = seconds;
    }

    // Update is called once per frame
    void Update()
    {
        SpeedBoostLeft = Mathf.Max(0f, SpeedBoostLeft - Time.deltaTime);
        // Safety net: nothing in the game holds you still for more than 3 s. If a stun / stone / snare left
        // speedMultiplier at 0 (its owner was destroyed mid-effect), give the legs back.
        if (speedMultiplier <= 0f) stuckFor += Time.deltaTime; else stuckFor = 0f;
        if (stuckFor > 3f)
        {
            Debug.Log("[PlayerController] stuck at speed 0 for 3 s - released");
            speedMultiplier = 1f;
            stuckFor = 0f;
        }
        float boost = SpeedBoostLeft > 0f ? boostMultiplier : 1f;

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector2 inputDirection = new Vector2(horizontal, vertical).normalized;
        // Wading through a river is slow (RoomArea); feet are a little below the middle.
        float terrain = RoomArea.SpeedAt((Vector2)transform.position + Vector2.down * 0.45f);
        Vector2 targetVelocity = inputDirection * speed * speedMultiplier * gearSpeedMultiplier * powerSpeedMultiplier * boost * terrain;

        // Snap to full speed quickly, but still smooth enough to avoid a jarring stop.
        float rate = inputDirection.sqrMagnitude > 0f ? acceleration : deceleration;
        // On an ice sheet (Stage 9) you slide: speeding up, turning and stopping all take a while.
        if (IceSheet.SlipperyAt((Vector2)transform.position + Vector2.down * 0.45f)) rate *= 0.08f;
        currentVelocity = Vector2.MoveTowards(currentVelocity, targetVelocity, rate * Time.deltaTime);

        transform.position += (Vector3)currentVelocity * Time.deltaTime;

        // Footsteps while walking.
        if (currentVelocity.sqrMagnitude > 1f && Time.timeScale > 0f)
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f) { stepTimer = 0.34f; GameAudio.Play(Sfx.Footstep, 0.22f, 1f, 0.1f); }
        }
        else stepTimer = 0.05f;
    }

    private float stepTimer;
}
