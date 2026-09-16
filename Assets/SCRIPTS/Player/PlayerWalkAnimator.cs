using UnityEngine;

public class PlayerWalkAnimator : MonoBehaviour
{
    public Transform leftLeg;
    public Transform rightLeg;
    public Transform leftArm;
    public Transform rightArm;

    // Sit next to rightArm/leftArm (not parented under them), so they're each driven with
    // the exact same angle each frame to swing in sync instead of staying still.
    public Transform weaponHold;
    public Transform shieldProp;

    public float swingSpeed = 8f;
    public float swingAngle = 25f;

    // A brief, distinct pose on the weapon arm each time PlayerShooter fires, so
    // shooting reads differently from just walking.
    public float shootRecoilAngle = 55f;
    public float shootDuration = 0.12f;

    // Raised guard pose for the shield prop while PlayerShield is active, instead of it
    // just continuing its normal walk-swing while the aura is up.
    public float shieldLiftAngle = -70f;
    public float shieldLiftSpeed = 6f;

    private float walkTime;
    private float currentSwingAmount;

    private bool isAttacking;
    private float attackElapsed;
    private float attackAngle;
    private float attackDuration;

    private bool shieldLifted;
    private float shieldLiftAmount;

    // Called by PlayerShooter each time it fires a shot.
    public void TriggerShoot()
    {
        TriggerAttack(shootRecoilAngle, shootDuration);
    }

    // Called by PlayerShield on activate/deactivate.
    public void SetShieldLifted(bool lifted)
    {
        shieldLifted = lifted;
    }

    // Called by MeleeAttack (bigger angle, longer duration) for a proper swing arc,
    // or anything else that wants the weapon arm to do something other than walk-swing.
    public void TriggerAttack(float angle, float duration)
    {
        isAttacking = true;
        attackElapsed = 0f;
        attackAngle = angle;
        attackDuration = Mathf.Max(duration, 0.01f);
    }

    void Update()
    {
        bool isMoving = Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.01f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.01f;

        walkTime += Time.deltaTime * swingSpeed;

        // Ease the swing amount toward 0 when idle so the limbs settle instead of snapping.
        float targetAmount = isMoving ? 1f : 0f;
        currentSwingAmount = Mathf.MoveTowards(currentSwingAmount, targetAmount, Time.deltaTime * swingSpeed);

        float swing = Mathf.Sin(walkTime) * swingAngle * currentSwingAmount;

        SetSwing(leftLeg, swing);
        SetSwing(rightLeg, -swing);
        SetSwing(leftArm, -swing);

        // Ease between the normal walk-swing and a held-up guard pose instead of snapping,
        // so raising/lowering the shield reads as a lift rather than a flicker.
        float liftTarget = shieldLifted ? 1f : 0f;
        shieldLiftAmount = Mathf.MoveTowards(shieldLiftAmount, liftTarget, Time.deltaTime * shieldLiftSpeed);
        SetSwing(shieldProp, Mathf.Lerp(-swing, shieldLiftAngle, shieldLiftAmount));

        float rightArmAngle = swing;

        if (isAttacking)
        {
            attackElapsed += Time.deltaTime;
            float t = attackElapsed / attackDuration;

            if (t >= 1f)
            {
                isAttacking = false;
            }
            else
            {
                // Swing out and back over the duration instead of snapping to a held pose.
                rightArmAngle = Mathf.Sin(t * Mathf.PI) * attackAngle;
            }
        }

        SetSwing(rightArm, rightArmAngle);
        SetSwing(weaponHold, rightArmAngle);
    }

    private void SetSwing(Transform limb, float angle)
    {
        if (limb != null)
        {
            limb.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
