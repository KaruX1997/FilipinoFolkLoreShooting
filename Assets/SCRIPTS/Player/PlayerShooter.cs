using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    public BulletPool[] weapons;
    public float bulletOffset = 0.75f;
    public int damageBonus = 0;

    private int currentWeaponIndex;
    private Vector2 lastDirection = Vector2.up;
    private PintadosSkill pintadosSkill;
    private PlayerWalkAnimator walkAnimator;

    public string CurrentWeaponName => weapons.Length > 0 ? weapons[currentWeaponIndex].displayName : "None";
    public Vector2 AimDirection => lastDirection;

    void Start()
    {
        pintadosSkill = GetComponent<PintadosSkill>();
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

        if (Input.GetKeyDown(KeyCode.Space))
        {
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

        FireBullet(Vector3.zero);

        // Pintados' skill: duplicate weapon fires alongside the main shot for its duration.
        if (pintadosSkill != null && pintadosSkill.enabled && pintadosSkill.IsDualWielding)
        {
            Vector3 sideOffset = new Vector3(-lastDirection.y, lastDirection.x, 0f) * pintadosSkill.dualWieldOffset;
            FireBullet(sideOffset);
        }
    }

    private void FireBullet(Vector3 extraOffset)
    {
        Vector3 spawnPosition =
            transform.position + (Vector3)(lastDirection * bulletOffset) + extraOffset;

        GameObject newBullet = weapons[currentWeaponIndex].GetBullet();
        newBullet.transform.SetPositionAndRotation(spawnPosition, Quaternion.identity);

        Bullet bulletComponent = newBullet.GetComponent<Bullet>();
        bulletComponent.SetDirection(lastDirection);
        bulletComponent.bonusDamage = damageBonus;
    }
}
