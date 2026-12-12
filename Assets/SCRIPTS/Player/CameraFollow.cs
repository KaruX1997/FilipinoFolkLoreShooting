using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 0.15f;

    private Vector3 velocity;

    // Screen shake (big hits, thunder). Any script can call CameraFollow.Shake(...).
    private static float shakeStrength, shakeLeft, shakeTime;
    private Vector3 shakeOffset;

    public static void Shake(float strength, float seconds)
    {
        if (strength >= shakeStrength * (shakeTime > 0f ? shakeLeft / shakeTime : 0f))
        {
            shakeStrength = strength;
            shakeLeft = shakeTime = seconds;
        }
    }

    // Jump straight to the target (used after a portal teleport, so the camera doesn't glide).
    public void SnapToTarget()
    {
        if (target == null) return;
        transform.position = new Vector3(target.position.x, target.position.y, transform.position.z);
        velocity = Vector3.zero;
        shakeOffset = Vector3.zero;
    }

    void LateUpdate()
    {
        if (target == null) return;

        transform.position -= shakeOffset;   // follow from the un-shaken spot

        Vector3 desiredPosition = new Vector3(target.position.x, target.position.y, transform.position.z);
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothTime);

        shakeOffset = Vector3.zero;
        if (shakeLeft > 0f)
        {
            shakeLeft -= Time.deltaTime;
            float power = shakeStrength * Mathf.Clamp01(shakeLeft / shakeTime);
            shakeOffset = (Vector3)(Random.insideUnitCircle * power);
            transform.position += shakeOffset;
        }
    }
}
