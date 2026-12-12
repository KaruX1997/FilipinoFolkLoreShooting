using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    public BulletPool[] weapons;
    public float bulletOffset = 0.75f;
    public int damageBonus = 0;

    // Attack-speed buffs lower this (0.85 = shots come 15% sooner). 1 = weapon's base rate.
    public float cooldownMultiplier = 1f;

    private int currentWeaponIndex;
    private Vector2 lastDirection = Vector2.up;
    private PintadosSkill pintadosSkill;
    private PlayerWalkAnimator walkAnimator;
    private float fireTimer;

    public string CurrentWeaponName => weapons.Length > 0 ? weapons[currentWeaponIndex].displayName : "None";
    public Vector2 AimDirection => lastDirection;

    void Start()
    {
        pintadosSkill = GetComponent<PintadosSkill>();
        walkAnimator = GetComponent<PlayerWalkAnimator>();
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
            lastDirection = movementInput.normalized;
        }

        // Weapon switching is off for now: Q is Pintados' dual-wield special, and every
        // character only ever has one meaningful weapon equipped until loot-based weapon
        // variety exists. SwitchWeapon()/AddWeapon() are left intact — rebind this to a
        // free key once looting multiple weapons is actually a thing.
        // if (Input.GetKeyDown(KeyCode.Q))
        // {
        //     SwitchWeapon();
        // }

        // Hold Space to keep shooting, limited by the weapon's fire cooldown.
        if (fireTimer > 0f) fireTimer -= Time.deltaTime;

        if (Input.GetKey(KeyCode.Space) && fireTimer <= 0f && weapons.Length > 0)
        {
            fireTimer = weapons[currentWeaponIndex].fireCooldown * cooldownMultiplier * PlayerStats.CooldownOf(this);
            Fire();
        }
    }

    private void SwitchWeapon()
    {
        if (weapons.Length <= 1) return;

        currentWeaponIndex = (currentWeaponIndex + 1) % weapons.Length;
    }

    public bool HasWeapon(BulletPool pool)
    {
        foreach (BulletPool weapon in weapons)
        {
            if (weapon == pool) return true;
        }

        return false;
    }

    // Called by LootBox when it rolls a weapon reward. Adds a new slot rather than
    // replacing one, so Q-cycling keeps working the same way it always has.
    public void AddWeapon(BulletPool newWeapon)
    {
        if (newWeapon == null || HasWeapon(newWeapon)) return;

        System.Array.Resize(ref weapons, weapons.Length + 1);
        weapons[weapons.Length - 1] = newWeapon;
        currentWeaponIndex = weapons.Length - 1;
    }

    private void Fire()
    {
        if (weapons.Length == 0) return;

        if (walkAnimator != null)
        {
            walkAnimator.TriggerShoot();
        }

        HeroSpriteAnimator hero = GetComponentInChildren<HeroSpriteAnimator>();
        if (hero != null) hero.PlayAttack();

        // Pintados' skill: one bigger arrow that hits a single enemy for double damage.
        bool powerShot = pintadosSkill != null && pintadosSkill.enabled && pintadosSkill.IsDualWielding;
        FireBullet(powerShot);
    }

    private void FireBullet(bool powerShot)
    {
        Vector3 spawnPosition =
            transform.position + (Vector3)(lastDirection * bulletOffset);

        GameObject newBullet = weapons[currentWeaponIndex].GetBullet();
        newBullet.transform.SetPositionAndRotation(spawnPosition, Quaternion.identity);

        Bullet bulletComponent = newBullet.GetComponent<Bullet>();
        bulletComponent.SetDirection(lastDirection);
        bulletComponent.bonusDamage = damageBonus;
        // Babaylan's fire bolt is magic (INT); Power Shot is a skill (also INT).
        bool magic = GetComponent<BabaylanSkill>() != null && GetComponent<BabaylanSkill>().enabled;
        bulletComponent.statMultiplier = PlayerStats.AttackMultiplier(this, magic) * (powerShot ? PlayerStats.SkillPower(this) : 1f);
        bulletComponent.critChance = PlayerStats.CritChanceOf(this);

        // Babaylan's staff element (Tungkod ng Apoy, Yelo, ...): coloured bolt + elemental hit.
        PlayerGear gear = GetComponent<PlayerGear>();
        bulletComponent.element = magic && gear != null ? gear.ElementOf(GearSlot.Weapon) : Element.None;
        bulletComponent.owner = this;
        SpriteRenderer look = newBullet.GetComponent<SpriteRenderer>();
        if (look != null) look.color = bulletComponent.element == Element.None || bulletComponent.element == Element.Fire
            ? Color.white : GearItem.ElementColor(bulletComponent.element);

        // Bullets are reused, so set the size on every shot.
        bulletComponent.damageMultiplier = powerShot ? pintadosSkill.damageMultiplier : 1;
        newBullet.transform.localScale = weapons[currentWeaponIndex].bulletPrefab.transform.localScale * (powerShot ? 1.5f : 1f);
    }
}
