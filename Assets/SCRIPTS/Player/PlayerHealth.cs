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

    private PlayerShield shield;

    void Start()
    {
        currentHealth = maxHealth;
        shield = GetComponent<PlayerShield>();

        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;

        gameOverPanel.SetActive(false);
    }

    public void TakeDamage(int damage)
    {
        if (shield != null && shield.IsShielded)
        {
            return;
        }

        currentHealth -= damage;
        healthBar.value = currentHealth;

        if (damagePopupPrefab != null)
        {
            GameObject popup = Instantiate(damagePopupPrefab, transform.position, Quaternion.identity);
            popup.GetComponent<DamagePopup>().Show(damage, damagePopupColor);
        }

        if (currentHealth <= 0)
        {
            gameOverPanel.SetActive(true);
            Destroy(gameObject);
        }
    }

    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        healthBar.value = currentHealth;
    }
}