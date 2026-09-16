using UnityEngine;

// Same limb-swing idea as PlayerWalkAnimator, but driven by EnemyChase.IsAware instead
// of player input: an idle (undetected) enemy stands still, an aware one swings its
// arms/legs while it chases.
public class EnemyWalkAnimator : MonoBehaviour
{
    public Transform leftArm;
    public Transform rightArm;
    public Transform leftLeg;
    public Transform rightLeg;

    public float swingSpeed = 8f;
    public float swingAngle = 20f;

    // A brief, distinct pose on the weapon arm each time BossRangedAttack fires.
    public float shootRecoilAngle = 50f;
    public float shootDuration = 0.15f;

    private EnemyChase chase;
    private float walkTime;
    private float shootTimer;

    // Called by BossRangedAttack each time it fires a bolt.
    public void TriggerShoot()
    {
        shootTimer = shootDuration;
    }

    void Start()
    {
        chase = GetComponent<EnemyChase>();
    }

    void Update()
    {
        bool isMoving = chase != null && chase.IsAware;

        walkTime += Time.deltaTime * swingSpeed;
        float swing = isMoving ? Mathf.Sin(walkTime) * swingAngle : 0f;

        SetSwing(leftLeg, swing);
        SetSwing(rightLeg, -swing);
        SetSwing(leftArm, -swing);

        if (shootTimer > 0f)
        {
            shootTimer -= Time.deltaTime;
            SetSwing(rightArm, shootRecoilAngle);
        }
        else
        {
            SetSwing(rightArm, swing);
        }
    }

    private void SetSwing(Transform limb, float angle)
    {
        if (limb != null)
        {
            limb.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
