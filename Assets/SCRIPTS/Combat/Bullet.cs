using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 3f;
    public int damage = 10;

    // Turn the sprite to point where it flies (arrows). The sprite must point right.
    public bool rotateToDirection = false;

    // Area damage: also hurts other enemies this close to the one it hits (0 = one enemy
    // only). explosionMaxTargets counts the first enemy too.
    public float explosionRadius = 0f;

    [HideInInspector] public Element element;          // set by PlayerShooter (Babaylan's staff)
    [HideInInspector] public MonoBehaviour owner;
    private float iceCheck;
    public int explosionMaxTargets = 3;

    [HideInInspector] public BulletPool pool;
    [HideInInspector] public int bonusDamage;
    [HideInInspector] public int damageMultiplier = 1;   // Pintados' Twin Shot (PintadosSkill.damageMultiplier)
    [HideInInspector] public float statMultiplier = 1f;  // the hero's STR/INT + gear (PlayerStats)
    [HideInInspector] public float critChance;           // from the hero's belt
    [HideInInspector] public int pierce;                 // Pintados' piercing arrow: passes through this many more enemies
    [HideInInspector] public bool hawkEye;               // Pintados' Mata ng Lawin: +25% damage / +10% crit after 5u of flight

    private Vector2 direction = Vector2.up;
    private float spawnTime;
    private float travelled;
    private bool spent;   // already hit something

    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection.normalized;

        if (rotateToDirection && direction.sqrMagnitude > 0f)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    void OnEnable()
    {
        spawnTime = Time.time;
        travelled = 0f;
        bonusDamage = 0;
        damageMultiplier = 1;
        statMultiplier = 1f;
        critChance = 0f;
        pierce = 0;
        hawkEye = false;
        spent = false;
    }

    void Update()
    {
        // Space.World: direction is always a world-space heading, regardless of whether
        // this bullet's own rotation was set to visually face that direction (e.g. a slash).
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
        travelled += speed * Time.deltaTime;

        // ICE shots freeze the water they fly over into little walkways (Stage 3 canals).
        iceCheck -= Time.deltaTime;
        if (iceCheck <= 0f)
        {
            iceCheck = 0.12f;
            Element made = FieldReactions.OfBullet(this);
            if (RoomArea.InWater(transform.position) && IcePatch.Cools(made))
                IcePatch.Freeze(transform.position, 0.9f, made);
            if (made == Element.Fire) IceSheet.Melt(transform.position, 0.9f);   // Stage 9 ice sheets
        }

        bool outOfRange = pool != null && pool.maxRange > 0f && travelled >= pool.maxRange;
        if (outOfRange || Time.time - spawnTime >= lifetime)
        {
            ReturnToPool();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // One bullet hits one target. Without this, enemies standing on top of each other
        // were all hurt by the same arrow.
        if (spent) return;

        SecretSpot secret = other.GetComponent<SecretSpot>();
        if (secret != null && secret.WantsHits)
        {
            secret.Hit();
            ReturnToPool();
            return;
        }

        ThornBush thorn = other.GetComponent<ThornBush>();
        if (thorn != null)
        {
            thorn.Hit();
            ReturnToPool();
            return;
        }

        // Dry brush catches FIRE, snare roots are cut by WIND (Hazards/FieldReactions).
        IFieldTarget field = other.GetComponent<IFieldTarget>();
        if (field != null) field.HitBy(FieldReactions.OfBullet(this));

        // Rocks and pillars stop the shot.
        if (other.GetComponent<Cover>() != null)
        {
            if (explosionRadius > 0f) FieldReactions.Area(FieldReactions.OfBullet(this), transform.position, explosionRadius);
            ReturnToPool();
            return;
        }

        if (other.CompareTag("Enemy"))
        {
            HitEnemy(other);
            if (explosionRadius > 0f)
            {
                Explode(other);
                FieldReactions.Area(FieldReactions.OfBullet(this), transform.position, explosionRadius);
            }

            // A piercing arrow keeps flying through the next enemies.
            if (pierce > 0)
            {
                pierce--;
                if (WeaponSkill.Effects != null) EffectPlayer.Play(WeaponSkill.Effects.sparkle, transform.position, 0f, 0.5f, 10f, color: new Color(1f, 0.85f, 0.4f, 1f));
                return;
            }
            ReturnToPool();
        }
    }

    public const float HawkEyeDistance = 5f;

    private void HitEnemy(Collider2D enemy)
    {
        EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
        if (enemyHealth != null) {
            bool far = hawkEye && travelled >= HawkEyeDistance;
            bool crit = (critChance > 0f || far) && Random.value < critChance + (far ? 0.1f : 0f);
            float amount = (damage + bonusDamage) * damageMultiplier * statMultiplier * (crit ? PlayerStats.CritDamage : 1f) * (far ? 1.25f : 1f);
            GearPowers powers = GearPowers.Of(owner);
            if (powers != null) amount = powers.Modify(enemyHealth, amount);
            enemyHealth.TakeDamage(Mathf.RoundToInt(amount), crit, ElementChart.AttackElement(owner));
            if (powers != null) powers.OnHit(enemyHealth, crit, amount);
            if (element != Element.None) ElementFX.StaffHit(element, enemy.transform.position, enemy, Mathf.RoundToInt(amount), owner);
        }
    }

    // Hurts the closest other enemies around the impact.
    private void Explode(Collider2D firstEnemy)
    {
        GameAudio.Play(Sfx.Explosion, 0.3f, 1.3f, 0.1f);
        Vector3 center = transform.position;
        ExplosionFlash.Spawn(GetComponent<SpriteRenderer>(), explosionRadius);

        Collider2D[] nearby = Physics2D.OverlapCircleAll(center, explosionRadius);
        System.Array.Sort(nearby, (a, b) => (a.transform.position - center).sqrMagnitude.CompareTo((b.transform.position - center).sqrMagnitude));

        int hits = 1;
        foreach (Collider2D enemy in nearby)
        {
            if (hits >= explosionMaxTargets) break;
            if (enemy == firstEnemy || !enemy.CompareTag("Enemy")) continue;
            HitEnemy(enemy);
            hits++;
        }
    }

    private void ReturnToPool()
    {
        if (spent) return;
        spent = true;

        // Pool may be unassigned if this bullet was Instantiated directly (e.g. in a test scene).
        if (pool != null)
        {
            pool.ReturnBullet(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}