using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 3;
    public int currentHealth;
    public GameObject relicDropPrefab;
    public HealthBarDisplay healthBar;
    public GameObject damagePopupPrefab;
    public Color damagePopupColor = new Color(1f, 0.95f, 0.4f, 1f);

    private RoomManager roomManager;
    private PlayerEnergy playerEnergy;
    private bool isDead;
    private int damageSinceEnergyDrop;

    void Start()
    {
        currentHealth = maxHealth;
        roomManager = FindFirstObjectByType<RoomManager>();
        playerEnergy = FindFirstObjectByType<PlayerEnergy>();

        if (healthBar != null)
        {
            healthBar.UpdateBar(currentHealth, maxHealth);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        // Getting shot from afar wakes this enemy and its group.
        EnemyChase chase = GetComponent<EnemyChase>();
        if (chase != null) chase.AlertGroup();

        EnemySpriteAnimator sprite = GetComponentInChildren<EnemySpriteAnimator>();
        if (sprite != null) sprite.PlayHurt();

        if (healthBar != null)
        {
            healthBar.UpdateBar(currentHealth, maxHealth);
        }

        if (damagePopupPrefab != null)
        {
            GameObject popup = Instantiate(damagePopupPrefab, transform.position, Quaternion.identity);
            popup.GetComponent<DamagePopup>().Show(damage, damagePopupColor);
        }

        // Bosses have no minions to kill for energy, so hurting them drops some.
        if (IsBoss && roomManager != null && currentHealth > 0)
        {
            damageSinceEnergyDrop += damage;
            if (damageSinceEnergyDrop >= maxHealth * roomManager.drops.bossEnergyEvery)
            {
                damageSinceEnergyDrop = 0;
                roomManager.SpawnEnergy(transform.position + (Vector3)(Random.insideUnitCircle.normalized * 1.2f));
            }
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private bool IsBoss => GetComponent<BossRangedAttack>() != null;

    private void Die()
    {
        // Destroy(gameObject) doesn't take effect until end of frame, so without this
        // guard two hits landing in the same frame (e.g. Pintados' dual-wield) would
        // both pass the currentHealth <= 0 check and double-count this death to RoomManager.
        isDead = true;

        if (roomManager != null)
        {
            roomManager.EnemyDefeated();
        }

        if (playerEnergy != null && playerEnergy.killEnergyReward > 0f)
        {
            playerEnergy.GainEnergy(playerEnergy.killEnergyReward);
        }

        // Each kill drops energy OR gold at random. Bosses always drop their gold.
        if (roomManager != null && !IsBoss && roomManager.RollEnergyDrop(playerEnergy))
        {
            roomManager.SpawnEnergy(transform.position);
        }
        else if (relicDropPrefab != null)
        {
            Instantiate(relicDropPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
