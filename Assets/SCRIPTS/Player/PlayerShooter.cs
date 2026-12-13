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

    // Babaylan: every SplitEvery-th fire bolt also lets out 3 spirits that chase enemies.
    public const int SplitEvery = 3;
    public const float SpiritDamageShare = 0.5f;   // each spirit = this much of a bolt's damage
    private int boltCount;

    // Pintados: every PierceEvery-th arrow is a golden piercing arrow (x1.5 damage, through 3 more enemies).
    public const int PierceEvery = 4;
    public const float TwinArrowDamage = 0.6f;
    private int arrowCount;
    private bool powerShotVolley;
    public int ArrowsUntilPierce => PierceEvery - arrowCount % PierceEvery;
    private bool IsPintados => pintadosSkill != null && pintadosSkill.enabled;

    // Twin Shot opens with a fan of arrows at once (so the press always does something you can see).
    public void Volley(int count, float spread)
    {
        if (weapons.Length == 0) return;
        HeroSpriteAnimator hero = GetComponentInChildren<HeroSpriteAnimator>();
        if (hero != null) hero.PlayAttack();
        powerShotVolley = true;
        GameAudio.Play(Sfx.Arrow, 0.9f, 0.9f, 0f);
        GameAudio.Play(Sfx.Arrow, 0.6f, 1.15f, 0f);
        for (int i = 0; i < count; i++)
        {
            float turn = count == 1 ? 0f : -spread / 2f + spread * i / (count - 1);
            FireBullet(true, Vector2.zero, turn);
        }
        powerShotVolley = false;
    }
    public int BoltsUntilSplit => SplitEvery - boltCount % SplitEvery;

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

        if (pintadosSkill != null && pintadosSkill.enabled) GameAudio.Play(Sfx.Arrow, 0.5f, 1f, 0.05f);   // Pintados' bow
        else GameAudio.Play(Sfx.FireSpell, 0.35f, 1.15f, 0.05f);              // Babaylan's fire bolt

        // Pintados' default Q (no special bow yet): Twin Shot - every shot is 2 arrows side by side.
        bool powerShot = pintadosSkill != null && pintadosSkill.enabled && pintadosSkill.IsDualWielding;
        if (!powerShot)
        {
            FireBullet(false);
            SpiritSplit();
            return;
        }
        arrowCount++;   // twin arrows count once toward the piercing arrow
        Vector2 side = new Vector2(-lastDirection.y, lastDirection.x) * 0.22f;
        FireBullet(true, side, 4f);
        FireBullet(true, -side, -4f);
    }

    private void FireBullet(bool powerShot, Vector2 sideOffset = default, float turn = 0f)
    {
        Vector3 spawnPosition =
            transform.position + (Vector3)(lastDirection * bulletOffset + sideOffset);

        GameObject newBullet = weapons[currentWeaponIndex].GetBullet();
        newBullet.transform.SetPositionAndRotation(spawnPosition, Quaternion.identity);

        Bullet bulletComponent = newBullet.GetComponent<Bullet>();
        bulletComponent.SetDirection(Quaternion.Euler(0f, 0f, turn) * lastDirection);
        bulletComponent.bonusDamage = damageBonus;
        // Babaylan's fire bolt is magic (INT); Power Shot is a skill (also INT).
        bool magic = GetComponent<BabaylanSkill>() != null && GetComponent<BabaylanSkill>().enabled;
        // Twin Shot / volley arrows hit softer (x0.6): Q is cheap now, it's for spamming, not one-shotting.
        bulletComponent.statMultiplier = PlayerStats.AttackMultiplier(this, magic) * (powerShot ? PlayerStats.SkillPower(this) * TwinArrowDamage : 1f);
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
        newBullet.transform.localScale = weapons[currentWeaponIndex].bulletPrefab.transform.localScale * (powerShot ? 1.2f : 1f);

        if (IsPintados)
        {
            bulletComponent.hawkEye = true;   // Mata ng Lawin
            if (!powerShot || turn >= 0f)
            {
                if (!powerShot) arrowCount++;
                if (arrowCount % PierceEvery == 0 && arrowCount > 0 && !powerShotVolley)
                {
                    bulletComponent.pierce = 3;
                    bulletComponent.statMultiplier *= 1.5f;
                    newBullet.transform.localScale *= 1.3f;
                    if (look != null) look.color = new Color(1f, 0.85f, 0.35f, 1f);
                    GameAudio.Play(Sfx.Arrow, 0.8f, 0.8f, 0f);   // golden piercing arrow
                    GameAudio.Play(Sfx.Sparkle, 0.35f, 1.2f);
                }
            }
        }
    }

    private void SpiritSplit()
    {
        BabaylanSkill babaylan = GetComponent<BabaylanSkill>();
        if (babaylan == null || !babaylan.enabled) return;
        boltCount++;
        if (boltCount % SplitEvery != 0) return;
        GameAudio.Play(Sfx.Sparkle, 0.45f, 0.9f);   // spirits split off the bolt

        Bullet bolt = weapons[currentWeaponIndex].bulletPrefab != null ? weapons[currentWeaponIndex].bulletPrefab.GetComponent<Bullet>() : null;
        float damage = (bolt != null ? bolt.damage : 10) * PlayerStats.AttackMultiplier(this, true) * SpiritDamageShare;
        Vector3 from = transform.position + (Vector3)(lastDirection * bulletOffset);
        Color[] colours = { new Color(0.55f, 1f, 0.85f, 1f), new Color(0.75f, 0.6f, 1f, 1f), new Color(1f, 0.85f, 0.5f, 1f) };
        for (int i = 0; i < 3; i++)
        {
            Vector2 spread = Quaternion.Euler(0f, 0f, (i - 1) * 35f) * lastDirection * 0.35f;
            SpiritWisp.Send(from + (Vector3)spread, damage, colours[i]);
        }
        if (WeaponSkill.Effects != null) EffectPlayer.Play(WeaponSkill.Effects.spiritRise, from, 0f, 0.9f, 20f, color: new Color(0.7f, 1f, 0.9f, 1f));
    }
}
