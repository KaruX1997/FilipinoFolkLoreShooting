using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public Slider healthBar;
    public GameObject gameOverPanel;
    public GameObject damagePopupPrefab;
    public Color damagePopupColor = new Color(0.95f, 0.2f, 0.2f, 1f);

    // Armor: chance (0-1) that a hit is fully blocked. Set per hero (Bagani has armor).
    [Range(0f, 1f)] public float armorBlockChance = 0f;

    // After a hit you can't be hurt again for this long (the hero blinks).
    public float invincibleTime = 0.8f;
    [HideInInspector] public float dodgeUntil;   // Bagani's Sugod dash: no damage until then

    private PlayerShield shield;
    private float invincibleTimer;
    private SpriteRenderer[] blinkingRenderers;

    void Start()
    {
        currentHealth = maxHealth;
        shield = GetComponent<PlayerShield>();

        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;

        gameOverPanel.SetActive(false);
    }

    // Called when a hero is picked: sets their HP and fills it up.
    public void SetMaxHealth(int value)
    {
        maxHealth = Mathf.Max(1, value);
        currentHealth = maxHealth;
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
    }

    void Update()
    {
        if (invincibleTimer <= 0f) return;

        invincibleTimer -= Time.deltaTime;
        bool visible = invincibleTimer <= 0f || Mathf.Repeat(invincibleTimer * 12f, 1f) < 0.5f;
        SetBlinkVisible(visible);
    }

    // A hazard of some element (poison pond = Poison, spikes/thorns = Earth, darts = Wind):
    // half damage if your shield, belt or amulet is attuned to it (ElementChart.HazardFactor).
    public void TakeDamage(int damage, Element hazard)
    {
        TakeDamage(Mathf.Max(1, Mathf.RoundToInt(damage * ElementChart.HazardFactor(this, hazard))));
    }

    // Life drain (Dracula's ultimate): can't be blocked, dodged or shielded, no blink - only potions keep you up.
    public void Drain(int amount)
    {
        if (amount <= 0 || currentHealth <= 0) return;
        currentHealth -= amount;
        healthBar.value = currentHealth;
        if (damagePopupPrefab != null)
        {
            GameObject popup = Instantiate(damagePopupPrefab, transform.position, Quaternion.identity);
            popup.GetComponent<DamagePopup>().ShowText("-" + amount, new Color(0.9f, 0.1f, 0.2f, 1f));
        }
        if (currentHealth <= 0) { invincibleTimer = 0f; currentHealth = 1; TakeDamage(1); }
    }

    public void TakeDamage(int damage)
    {
        if (Time.time < dodgeUntil) return;

        if (shield != null && shield.IsShielded)
        {
            shield.Absorbed();   // perfect block check
            GameAudio.Play(Sfx.ShieldBlock, 0.7f, 1f, 0.12f);
            return;
        }

        if (invincibleTimer > 0f) return;

        // Block: sometimes the hit just bounces off (hero armor + shield gear).
        PlayerGear gear = GetComponent<PlayerGear>();
        float blockChance = armorBlockChance + (gear != null ? gear.BlockPct / 100f : 0f);
        if (blockChance > 0f && Random.value < blockChance)
        {
            invincibleTimer = invincibleTime * 0.5f;
            StartBlink();
            GameAudio.Play(Sfx.ShieldBlock, 0.8f);
            if (damagePopupPrefab != null)
            {
                GameObject blockPopup = Instantiate(damagePopupPrefab, transform.position, Quaternion.identity);
                blockPopup.GetComponent<DamagePopup>().ShowText("BLOCK", new Color(0.75f, 0.85f, 1f, 1f));
            }
            return;
        }

        // Armor (shield gear): every hit is a bit smaller.
        // Marked for death (Grave Reaper's possession): every hit is bigger for a while.
        PlayerAilments ailing = GetComponent<PlayerAilments>();
        if (ailing != null && ailing.Marked) damage = Mathf.RoundToInt(damage * PlayerAilments.MarkDamage);

        if (gear != null && gear.ArmorPct > 0f)
        {
            damage = Mathf.Max(1, Mathf.RoundToInt(damage * (1f - gear.ArmorPct / 100f)));
        }

        GearPowers powers = GetComponent<GearPowers>();
        if (powers != null) damage = powers.BeforeHurt(damage);
        if (damage <= 0) return;   // a power blocked it (Basbas ng Diwata)

        invincibleTimer = invincibleTime;
        StartBlink();

        currentHealth -= damage;
        if (powers != null) powers.AfterHurt();
        GameAudio.Play(Sfx.Hit, 0.9f, 0.8f, 0.1f);
        MeleeAttack bagani = GetComponent<MeleeAttack>();
        if (bagani != null && bagani.enabled) bagani.AddRage();   // Tapang
        healthBar.value = currentHealth;

        HeroSpriteAnimator hero = GetComponentInChildren<HeroSpriteAnimator>();
        if (hero != null) hero.PlayHurt();

        if (damagePopupPrefab != null)
        {
            GameObject popup = Instantiate(damagePopupPrefab, transform.position, Quaternion.identity);
            popup.GetComponent<DamagePopup>().Show(damage, damagePopupColor);
        }

        if (currentHealth <= 0)
        {
            gameOverPanel.SetActive(true);
            GameAudio.Died();

            RoomManager rooms = FindAnyObjectByType<RoomManager>();
            if (rooms != null) rooms.KeepLootForRetry();   // retries keep gold, gear and potions
            GameOverScreen screen = gameOverPanel.GetComponent<GameOverScreen>();
            if (screen != null)
            {
                SpriteRenderer look = hero != null ? hero.GetComponentInChildren<SpriteRenderer>() : null;
                screen.Show(look != null ? look.sprite : null);
            }

            Destroy(gameObject);
        }
    }

    private void StartBlink()
    {
        // Only blink renderers that are showing right now (the picked hero's sprite).
        SetBlinkVisible(true);
        blinkingRenderers = System.Array.FindAll(GetComponentsInChildren<SpriteRenderer>(), r => r.enabled);
    }

    private void SetBlinkVisible(bool visible)
    {
        if (blinkingRenderers == null) return;
        foreach (SpriteRenderer r in blinkingRenderers) if (r != null) r.enabled = visible;
        if (visible && invincibleTimer <= 0f) blinkingRenderers = null;
    }

    public void Heal(int amount)
    {
        if (amount > 0 && currentHealth < maxHealth) GameAudio.Play(Sfx.Heal, 0.6f, 1f, 2.5f);
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        healthBar.value = currentHealth;
    }
}