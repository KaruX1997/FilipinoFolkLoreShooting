using UnityEngine;

// Status effects on an enemy, from weapon specials (WeaponSkill). Added to the enemy the
// first time it gets one. Bosses shrug off control effects faster (half time, no knock-back).
//   Burn   : damage every half second
//   Poison : damage every half second + slower
//   Freeze : can't move or hurt you, turns icy blue
//   Stun   : can't move or hurt you
//   Knock  : pushed away (stops at walls); KnockUp also bounces it in the air + short stun
public class EnemyStatus : MonoBehaviour
{
    private const float TickTime = 0.5f;
    private static readonly Color BurnColor = new Color(1f, 0.55f, 0.25f, 1f);
    private static readonly Color PoisonColor = new Color(0.6f, 1f, 0.45f, 1f);
    private static readonly Color FreezeColor = new Color(0.55f, 0.85f, 1f, 1f);
    private static readonly Color StunColor = new Color(1f, 1f, 0.55f, 1f);
    private static readonly Color CurseColor = new Color(0.65f, 0.4f, 1f, 1f);
    private float curseLeft;

    // Cursed (Dark element): takes +25% damage from everything (EnemyHealth reads this).
    public bool IsCursed => curseLeft > 0f;
    public const float CurseDamage = 1.25f;

    public void Curse(float seconds)
    {
        seconds *= ElementChart.StatusFactor(gameObject, Element.Dark);
        if (curseLeft <= 0f) Say("SUMPA", CurseColor);
        curseLeft = Mathf.Max(curseLeft, seconds);
    }

    private EnemyHealth health;
    private EnemyChase chase;
    private EnemyDamage contact;
    private EnemySpriteAnimator look;
    private SpriteRenderer lookRenderer;

    private float burnLeft, poisonLeft, freezeLeft, stunLeft, hopLeft, hopTime;
    private int burnDamage, poisonDamage;
    private float poisonSlow = 1f;
    private float tick;
    private bool tinted, controlled;

    private bool IsBoss => health != null && health.IsBoss;

    public static EnemyStatus On(GameObject enemy)
    {
        EnemyStatus status = enemy.GetComponent<EnemyStatus>();
        return status != null ? status : enemy.AddComponent<EnemyStatus>();
    }

    void Awake()
    {
        health = GetComponent<EnemyHealth>();
        chase = GetComponent<EnemyChase>();
        contact = GetComponent<EnemyDamage>();
        look = GetComponentInChildren<EnemySpriteAnimator>();
        lookRenderer = look != null ? look.GetComponent<SpriteRenderer>() : null;
    }

    public bool IsBurning => burnLeft > 0f;
    public bool IsPoisoned => poisonLeft > 0f && poisonDamage > 0;

    public void Burn(int damagePerTick, float seconds)
    {
        seconds *= ElementChart.StatusFactor(gameObject, Element.Fire);
        if (burnLeft <= 0f) Say("BURN", BurnColor);
        burnDamage = Mathf.Max(burnDamage, damagePerTick);
        burnLeft = Mathf.Max(burnLeft, seconds);
    }

    public void Poison(int damagePerTick, float seconds, float slow)
    {
        seconds *= ElementChart.StatusFactor(gameObject, Element.Poison);
        if (poisonLeft <= 0f) Say("POISON", PoisonColor);
        poisonDamage = Mathf.Max(poisonDamage, damagePerTick);
        poisonLeft = Mathf.Max(poisonLeft, seconds);
        poisonSlow = Mathf.Min(poisonSlow, slow);
    }

    // Slower, no damage (ice).
    public void Chill(float seconds, float slow)
    {
        seconds *= ElementChart.StatusFactor(gameObject, Element.Ice);
        if (poisonLeft <= 0f) { Say("CHILL", FreezeColor); poisonDamage = 0; }
        poisonLeft = Mathf.Max(poisonLeft, seconds);
        poisonSlow = Mathf.Min(poisonSlow, slow);
    }

    public void Freeze(float seconds)
    {
        if (IsBoss) seconds *= 0.4f;
        seconds *= ElementChart.StatusFactor(gameObject, Element.Ice);
        if (freezeLeft <= 0f) Say("FROZEN", FreezeColor);
        freezeLeft = Mathf.Max(freezeLeft, seconds);
    }

    public void Stun(float seconds)
    {
        if (IsBoss) seconds *= 0.4f;
        seconds *= ElementChart.StatusFactor(gameObject, Element.Lightning);
        if (stunLeft <= 0f) Say("STUN", StunColor);
        stunLeft = Mathf.Max(stunLeft, seconds);
    }

    // Pushes the enemy away from 'from', stopping before walls.
    public void Knock(Vector2 from, float distance, bool up)
    {
        if (up)
        {
            hopTime = hopLeft = 0.5f;
            Stun(0.8f);
        }
        if (IsBoss) return;

        Vector2 direction = ((Vector2)transform.position - from).normalized;
        if (direction == Vector2.zero) direction = Vector2.right;

        float allowed = distance;
        foreach (RaycastHit2D hit in Physics2D.RaycastAll(transform.position, direction, distance + 0.5f))
        {
            if (hit.collider.isTrigger || hit.collider.CompareTag("Enemy") || hit.collider.CompareTag("Player")) continue;
            allowed = Mathf.Min(allowed, Mathf.Max(0f, hit.distance - 0.5f));
        }
        transform.position += (Vector3)(direction * allowed);
    }

    void Update()
    {
        if (health == null || health.currentHealth <= 0) return;

        burnLeft -= Time.deltaTime;
        poisonLeft -= Time.deltaTime;
        freezeLeft -= Time.deltaTime;
        stunLeft -= Time.deltaTime;
        curseLeft -= Time.deltaTime;

        // Damage over time.
        if (burnLeft > 0f || poisonLeft > 0f)
        {
            tick -= Time.deltaTime;
            if (tick <= 0f)
            {
                tick = TickTime;
                // Burn is Fire, poison is Poison: each can be weak/resisted on its own.
                if (burnLeft > 0f && burnDamage > 0) health.TakeDamage(burnDamage, false, Element.Fire);
                if (health != null && health.currentHealth > 0 && poisonLeft > 0f && poisonDamage > 0)
                    health.TakeDamage(poisonDamage, false, Element.Poison);
                if (health == null || health.currentHealth <= 0) return;
            }
        }
        else
        {
            tick = 0f;
            burnDamage = poisonDamage = 0;
            poisonSlow = 1f;
        }

        // Can't move / hurt you while frozen or stunned; slower while poisoned.
        bool stopped = freezeLeft > 0f || stunLeft > 0f;
        if (chase != null)
        {
            if (stopped) chase.speedMultiplier = 0f;
            else if (poisonLeft > 0f) chase.speedMultiplier = poisonSlow;
            else if (controlled) chase.speedMultiplier = 1f;
        }
        if (contact != null) contact.enabled = !stopped;
        controlled = stopped || poisonLeft > 0f;
    }

    void LateUpdate()
    {
        if (lookRenderer == null) return;

        // Knock-up: the sprite bounces up and down.
        if (hopLeft > 0f)
        {
            hopLeft -= Time.deltaTime;
            float t = 1f - Mathf.Max(0f, hopLeft) / hopTime;
            Vector3 p = look.transform.localPosition;
            look.transform.localPosition = new Vector3(p.x, Mathf.Sin(t * Mathf.PI) * 1.2f + BaseY(), p.z);
            if (hopLeft <= 0f) look.transform.localPosition = new Vector3(p.x, BaseY(), p.z);
        }

        Color? tint = freezeLeft > 0f ? FreezeColor : stunLeft > 0f ? StunColor
                    : burnLeft > 0f ? BurnColor : poisonLeft > 0f ? PoisonColor : curseLeft > 0f ? CurseColor : (Color?)null;
        if (tint.HasValue)
        {
            lookRenderer.color = tint.Value;
            tinted = true;
        }
        else if (tinted)
        {
            lookRenderer.color = look.NormalTint;
            tinted = false;
        }
    }

    private float baseY = float.NaN;
    private float BaseY()
    {
        if (float.IsNaN(baseY)) baseY = look.transform.localPosition.y;
        return baseY;
    }

    private void Say(string text, Color color)
    {
        if (health == null || health.damagePopupPrefab == null) return;
        GameObject popup = Instantiate(health.damagePopupPrefab, transform.position + Vector3.up * 0.6f, Quaternion.identity);
        popup.GetComponent<DamagePopup>().ShowText(text, color);
    }
}
