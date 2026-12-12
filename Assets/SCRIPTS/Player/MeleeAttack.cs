using UnityEngine;

// Bagani's attack kit: Space is a free, instant, point-blank swing; Q is a special slash
// that costs energy and travels further (still short of a gun's range).
public class MeleeAttack : MonoBehaviour
{
    [Header("Normal attack (Space) - free, instant, short range")]
    public float normalRange = 2.6f;
    public int normalDamage = 30;
    public float normalSwingAngle = 70f;
    public float normalSwingDuration = 0.15f;
    public float normalCooldown = 0.35f;

    // Attack-speed buffs lower this (0.85 = swings come 15% sooner).
    [HideInInspector] public float cooldownMultiplier = 1f;

    [Header("Special attack (Q) - costs energy, sends out a slash")]
    public PlayerEnergy energy;
    public BulletPool slashPool;
    public float specialEnergyCost = 20f;
    public float specialSwingAngle = 90f;
    public float specialSwingDuration = 0.2f;
    public float specialCooldown = 0.5f;
    public float slashOffset = 0.5f;

    private Vector2 aimDirection = Vector2.up;
    public Vector2 AimDirection => aimDirection;
    private PlayerWalkAnimator walkAnimator;
    private HeroSpriteAnimator heroSprite;   // the Warrior sprite (if Bagani uses it)
    public string specialAnimation = "Attack 2";
    private float normalCooldownTimer;
    private float specialCooldownTimer;

    void Start()
    {
        walkAnimator = GetComponent<PlayerWalkAnimator>();
    }

    void OnEnable()
    {
        heroSprite = GetComponentInChildren<HeroSpriteAnimator>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;   // loading screen is up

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

        // A sword with a special (WeaponSkill) uses Q instead.
        if (Input.GetKeyDown(KeyCode.Q) && specialCooldownTimer <= 0f && !WeaponSkill.TakesQ(gameObject)
            && energy != null && energy.TrySpend(specialEnergyCost))
        {
            SpecialSlash();
        }
    }

    private void NormalSwing()
    {
        normalCooldownTimer = normalCooldown * cooldownMultiplier * PlayerStats.CooldownOf(this);
        if (heroSprite != null) heroSprite.PlayAttack();

        if (walkAnimator != null)
        {
            walkAnimator.TriggerAttack(normalSwingAngle, normalSwingDuration);
        }

        // A wide arc in front of Bagani: everything inside gets hit.
        Vector2 hitCenter = (Vector2)transform.position + aimDirection * (normalRange * 0.45f);
        Collider2D[] hits = Physics2D.OverlapCircleAll(hitCenter, normalRange * 0.6f);

        foreach (Collider2D hit in hits)
        {
            ThornBush thorn = hit.GetComponent<ThornBush>();
            if (thorn != null) { thorn.Hit(); continue; }

            SecretSpot secret = hit.GetComponent<SecretSpot>();
            if (secret != null) { secret.Hit(); continue; }

            if (!hit.CompareTag("Enemy")) continue;

            EnemyHealth enemyHealth = hit.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                bool crit = Random.value < PlayerStats.CritChanceOf(this);
                float amount = normalDamage * PlayerStats.AttackMultiplier(this) * (crit ? PlayerStats.CritDamage : 1f);
                GearPowers powers = GearPowers.Of(this);
                if (powers != null) amount = powers.Modify(enemyHealth, amount);
                enemyHealth.TakeDamage(Mathf.RoundToInt(amount), crit, ElementChart.AttackElement(this));
                if (powers != null) powers.OnHit(enemyHealth, crit);
            }
        }
    }

    private void SpecialSlash()
    {
        specialCooldownTimer = specialCooldown;
        HeroHUD.SkillUsed(KeyCode.Q);
        if (heroSprite != null) heroSprite.PlayCustom(specialAnimation, 0.4f);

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
        bulletComponent.statMultiplier = PlayerStats.AttackMultiplier(this) * PlayerStats.SkillPower(this);
        bulletComponent.critChance = PlayerStats.CritChanceOf(this);
    }
}
