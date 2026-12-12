using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 30;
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
        // HP bar colour: normal monsters red, bosses pure red (RoomManager makes Elites purple).
        if (healthBar != null && !barColored) healthBar.SetColor(IsBoss ? BossBar : EnemyBar);
        currentHealth = maxHealth;
        roomManager = FindFirstObjectByType<RoomManager>();
        playerEnergy = FindFirstObjectByType<PlayerEnergy>();

        if (healthBar != null)
        {
            healthBar.UpdateBar(currentHealth, maxHealth);
        }
    }

    public void TakeDamage(int damage) => TakeDamage(damage, false);

    public void TakeDamage(int damage, bool crit) => TakeDamage(damage, crit, Element.None);

    // crit = a critical hit: the number pops up orange with a "!".
    // element = what the hit is made of; this stage's monsters may be weak to it or resist it (ElementChart).
    public void TakeDamage(int damage, bool crit, Element element)
    {
        if (isDead) return;

        int verdict = ElementChart.Verdict(gameObject, element);
        if (verdict != 0) damage = Mathf.Max(1, Mathf.RoundToInt(damage * ElementChart.DamageMultiplier(verdict)));

        // Cursed (Dark element) enemies take more damage from everything.
        EnemyStatus status = GetComponent<EnemyStatus>();
        if (status != null && status.IsCursed) damage = Mathf.RoundToInt(damage * EnemyStatus.CurseDamage);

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
            DamagePopup text = popup.GetComponent<DamagePopup>();
            if (verdict > 0) text.ShowText("WEAK! " + damage + (crit ? "!" : ""), new Color(1f, 0.3f, 0.15f, 1f));
            else if (verdict < 0) text.ShowText("RESIST " + damage, new Color(0.7f, 0.72f, 0.78f, 1f));
            else if (crit) text.ShowText(damage + "!", new Color(1f, 0.5f, 0.1f, 1f));
            else text.Show(damage, damagePopupColor);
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

    public static readonly Color EnemyBar = new Color(0.85f, 0.22f, 0.22f, 1f);
    public static readonly Color EliteBar = new Color(0.62f, 0.25f, 0.9f, 1f);
    public static readonly Color BossBar = new Color(1f, 0f, 0f, 1f);
    private bool barColored;

    // Called right after spawning (Elites); Start then leaves the colour alone.
    public void SetBarColor(Color color)
    {
        barColored = true;
        if (healthBar != null) healthBar.SetColor(color);
    }

    public bool IsBoss => GetComponent<BossRangedAttack>() != null;

    private void Die()
    {
        // Destroy(gameObject) doesn't take effect until end of frame, so without this
        // guard two hits landing in the same frame (e.g. Pintados' dual-wield) would
        // both pass the currentHealth <= 0 check and double-count this death to RoomManager.
        isDead = true;

        // Belt/amulet powers that trigger on a kill (Agos, Bilis ng Hangin, ...).
        GearPowers powers = playerEnergy != null ? playerEnergy.GetComponent<GearPowers>() : FindAnyObjectByType<GearPowers>();
        if (powers != null) powers.OnKill(transform.position, gameObject);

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
