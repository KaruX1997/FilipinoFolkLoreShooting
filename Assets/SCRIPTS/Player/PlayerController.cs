using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 8f;
    public float acceleration = 60f;
    public float deceleration = 60f;

    // Set by slowing hazards (e.g. PoisonSwamp). 1 = normal speed.
    [HideInInspector] public float speedMultiplier = 1f;

    private Vector2 currentVelocity;

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector2 inputDirection = new Vector2(horizontal, vertical).normalized;
        Vector2 targetVelocity = inputDirection * speed * speedMultiplier;

        // Snap to full speed quickly, but still smooth enough to avoid a jarring stop.
        float rate = inputDirection.sqrMagnitude > 0f ? acceleration : deceleration;
        currentVelocity = Vector2.MoveTowards(currentVelocity, targetVelocity, rate * Time.deltaTime);

        transform.position += (Vector3)currentVelocity * Time.deltaTime;
    }
}
