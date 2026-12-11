using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 5;
    public int currentHealth;

    public Slider healthBar;
    public GameObject gameOverPanel;
    public GameObject damagePopupPrefab;
    public Color damagePopupColor = new Color(0.95f, 0.2f, 0.2f, 1f);

    // Armor: chance (0-1) that a hit is fully blocked. Set per hero (Bagani has armor).
    [Range(0f, 1f)] public float armorBlockChance = 0f;

    // After a hit you can't be hurt again for this long (the hero blinks).
    public float invincibleTime = 0.8f;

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

    public void TakeDamage(int damage)
    {
        if (shield != null && shield.IsShielded)
        {
            return;
        }

        if (invincibleTimer > 0f) return;

        // Armor: sometimes the hit just bounces off.
        if (armorBlockChance > 0f && Random.value < armorBlockChance)
        {
            invincibleTimer = invincibleTime * 0.5f;
            StartBlink();
            if (damagePopupPrefab != null)
            {
                GameObject blockPopup = Instantiate(damagePopupPrefab, transform.position, Quaternion.identity);
                blockPopup.GetComponent<DamagePopup>().ShowText("BLOCK", new Color(0.75f, 0.85f, 1f, 1f));
            }
            return;
        }

        invincibleTimer = invincibleTime;
        StartBlink();

        currentHealth -= damage;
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
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        healthBar.value = currentHealth;
    }
}