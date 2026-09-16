using UnityEngine;

// Bagani's attack kit: Space is a free, instant, point-blank swing; Q is a special slash
// that costs energy and travels further (still short of a gun's range).
public class MeleeAttack : MonoBehaviour
{
    [Header("Normal attack (Space) - free, instant, short range")]
    public float normalRange = 2f;
    public int normalDamage = 3;
    public float normalSwingAngle = 70f;
    public float normalSwingDuration = 0.15f;
    public float normalCooldown = 0.35f;

    [Header("Special attack (Q) - costs energy, sends out a slash")]
    public PlayerEnergy energy;
    public BulletPool slashPool;
    public float specialEnergyCost = 20f;
    public float specialSwingAngle = 90f;
    public float specialSwingDuration = 0.2f;
    public float specialCooldown = 0.5f;
    public float slashOffset = 0.5f;

    private Vector2 aimDirection = Vector2.up;
    private PlayerWalkAnimator walkAnimator;
    private float normalCooldownTimer;
    private float specialCooldownTimer;

    void Start()
    {
        walkAnimator = GetComponent<PlayerWalkAnimator>();
    }

    void Update()
    {
        Vector2 movementInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        if (movementInput != Vector2.zero)
        {
            aimDirection = movementInput.normalized;
        }

        if (normalCooldownTimer > 0f)
        {
            normalCooldownTimer -= Time.deltaTime;
        }

        if (specialCooldownTimer > 0f)
        {
            specialCooldownTimer -= Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.Space) && normalCooldownTimer <= 0f)
        {
            NormalSwing();
        }

        if (Input.GetKeyDown(KeyCode.Q) && specialCooldownTimer <= 0f
            && energy != null && energy.TrySpend(specialEnergyCost))
        {
            SpecialSlash();
        }
    }

    private void NormalSwing()
    {
        normalCooldownTimer = normalCooldown;

        if (walkAnimator != null)
        {
            walkAnimator.TriggerAttack(normalSwingAngle, normalSwingDuration);
        }

        Vector2 hitCenter = (Vector2)transform.position + aimDirection * (normalRange * 0.5f);
        Collider2D[] hits = Physics2D.OverlapCircleAll(hitCenter, normalRange * 0.5f);

        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Enemy")) continue;

            EnemyHealth enemyHealth = hit.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(normalDamage);
            }
        }
    }

    private void SpecialSlash()
    {
        specialCooldownTimer = specialCooldown;

        if (walkAnimator != null)
        {
            walkAnimator.TriggerAttack(specialSwingAngle, specialSwingDuration);
        }

        if (slashPool == null) return;

        Vector3 spawnPosition = transform.position + (Vector3)(aimDirection * slashOffset);

        // The slash sprite faces up by default, so rotate it to match the aim direction.
        float facingAngle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg - 90f;

        GameObject slash = slashPool.GetBullet();
        slash.transform.SetPositionAndRotation(spawnPosition, Quaternion.Euler(0f, 0f, facingAngle));

        Bullet bulletComponent = slash.GetComponent<Bullet>();
        bulletComponent.SetDirection(aimDirection);
    }
}
