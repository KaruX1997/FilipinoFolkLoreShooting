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
    // Boss ultimates (MonsterSkills): HP can't drop below this until the 50% / 10% ultimate has been cast,
    // so you always get to see it, however hard you hit.
    [HideInInspector] public int hpFloor;
    // Every point of damage ever taken (before the floor): MonsterSkills reads it to see if you broke a channel.
    [HideInInspector] public int damageTaken;
    [HideInInspector] public bool isElite;
    [HideInInspector] public float guardUntil;   // takes half damage until then (SkillKind.Guard)   // set by RoomManager.SpawnEliteEnemy (crystal drops)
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

    // Plant monsters regrowing near water (PlantRegen): green "+n".
    public void Heal(int amount)
    {
        if (isDead || amount <= 0 || currentHealth >= maxHealth) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        if (healthBar != null) healthBar.UpdateBar(currentHealth, maxHealth);
        if (damagePopupPrefab != null)
        {
            GameObject popup = Instantiate(damagePopupPrefab, transform.position, Quaternion.identity);
            popup.GetComponent<DamagePopup>().ShowText("+" + amount, new Color(0.45f, 1f, 0.4f, 1f));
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

        // A lit luminous tree nearby shields this monster (Stage 2) until DARK / DEATH snuffs it.
        float shield = LuminousTree.ShieldFactor(transform.position);
        if (Time.time < guardUntil) shield *= 0.5f;   // Armored Skeleton's raised shield (MonsterSkills Guard)
        bool shielded = shield < 1f;
        if (shielded) damage = Mathf.Max(1, Mathf.RoundToInt(damage * shield));

        damageTaken += damage;
        currentHealth = hpFloor > 0 ? Mathf.Max(hpFloor, currentHealth - damage) : currentHealth - damage;
        GameAudio.Play(crit || verdict > 0 ? Sfx.SwordClash : Sfx.Hit, crit ? 0.6f : 0.42f, 1f, 0.06f);
        // The stage boss at half HP: the battle music goes into phase 2.
        if (IsBoss && currentHealth <= maxHealth / 2 && GetComponent<Summoned>() == null) GameAudio.BossHalf();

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
            if (shielded && verdict <= 0) text.ShowText("SHIELD " + damage, new Color(0.55f, 0.95f, 1f, 1f));
            else if (verdict > 0) text.ShowText("WEAK! " + damage + (crit ? "!" : ""), new Color(1f, 0.3f, 0.15f, 1f));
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

    // A new spirit for the Babaylan's roster: tell her (other heroes collect it silently for a later swap).
    private void AnitoUnlocked()
    {
        PlayerEnergy e = playerEnergy != null ? playerEnergy : FindAnyObjectByType<PlayerEnergy>();
        SummonPetSkill summoner = e != null ? e.GetComponent<SummonPetSkill>() : null;
        if (summoner == null || !summoner.enabled) return;
        PlayerHealth hero = e.GetComponent<PlayerHealth>();
        if (hero != null) DamagePopup.ShowAbove(hero, "NEW ANITO: " + AnitoRoster.NameOf(AnitoRoster.PrefabName(gameObject)).ToUpper() + " (B)", new Color(0.55f, 1f, 1f, 1f));
        if (WeaponSkill.Effects != null) EffectPlayer.Play(WeaponSkill.Effects.spiritRise, transform.position, 0f, 1.8f, 16f, color: new Color(0.5f, 1f, 1f, 1f));
    }

    private void Die()
    {
        // Destroy(gameObject) doesn't take effect until end of frame, so without this
        // guard two hits landing in the same frame (e.g. Pintados' dual-wield) would
        // both pass the currentHealth <= 0 check and double-count this death to RoomManager.
        isDead = true;
        bool stageBoss = IsBoss && GetComponent<Summoned>() == null;
        if (stageBoss || isElite) GameAudio.Play(Sfx.Explosion, 0.8f, 0.8f, 0.2f);
        else GameAudio.Play(Sfx.Hit, 0.6f, 0.7f, 0.08f);
        if (stageBoss) GameAudio.BossDefeated();
        if (TryGetComponent(out MonsterSkills deathSkills)) deathSkills.OnDeath();   // slime puddles, ember bursts

        // Belt/amulet powers that trigger on a kill (Agos, Bilis ng Hangin, ...).
        GearPowers powers = playerEnergy != null ? playerEnergy.GetComponent<GearPowers>() : FindAnyObjectByType<GearPowers>();
        if (powers != null) powers.OnKill(transform.position, gameObject);
        if ((isElite || IsBoss) && AnitoRoster.Unlock(gameObject)) { AnitoUnlocked(); GameAudio.Play(Sfx.Sparkle, 0.8f); }
        ManaWisp.OnKill(transform.position, IsBoss, isElite, playerEnergy != null ? playerEnergy : FindAnyObjectByType<PlayerEnergy>());   // Babaylan passive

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
            Instantiate(relicDropPrefab, RoomArea.SafeSpot(transform.position), Quaternion.identity);   // not in lava / a pit
        }

        // Crystals (saved currency): bosses 6, Elites 3, others 15% for 1.
        if (roomManager != null) roomManager.DropCrystals(transform.position, IsBoss ? 6 : isElite ? 3 : Random.value < 0.15f ? 1 : 0);

        // Death animation: a corpse object plays it out while this enemy is removed right away.
        EnemySpriteAnimator look = GetComponentInChildren<EnemySpriteAnimator>();
        if (look != null) look.SpawnCorpse();

        Destroy(gameObject);
    }
}
