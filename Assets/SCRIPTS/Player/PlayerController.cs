using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 4f;
    public float acceleration = 60f;
    public float deceleration = 60f;

    // Set by slowing hazards (e.g. PoisonSwamp). 1 = normal speed.
    [HideInInspector] public float speedMultiplier = 1f;

    // Speed Potion: seconds left, and how much faster you walk meanwhile.
    public float SpeedBoostLeft { get; private set; }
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
        float boost = SpeedBoostLeft > 0f ? boostMultiplier : 1f;

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector2 inputDirection = new Vector2(horizontal, vertical).normalized;
        Vector2 targetVelocity = inputDirection * speed * speedMultiplier * boost;

        // Snap to full speed quickly, but still smooth enough to avoid a jarring stop.
        float rate = inputDirection.sqrMagnitude > 0f ? acceleration : deceleration;
        currentVelocity = Vector2.MoveTowards(currentVelocity, targetVelocity, rate * Time.deltaTime);

        transform.position += (Vector3)currentVelocity * Time.deltaTime;
    }
}
