using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject itemPrefab;

    private float healthMultiplier = 1f;
    private float damageMultiplier = 1f;

    // Called by RoomManager to scatter a room's enemies all at once, already waiting when
    // the player enters, instead of trickling them in over time.
    // prefabOverride: a stage-specific enemy (from DungeonConfig); null = use itemPrefab.
    public void StartSpawning(int count, Vector2 areaMin, Vector2 areaMax, float healthMultiplier = 1f, float damageMultiplier = 1f, GameObject prefabOverride = null)
    {
        this.healthMultiplier = healthMultiplier;
        this.damageMultiplier = damageMultiplier;

        for (int i = 0; i < count; i++)
        {
            Vector3 spawnPos = new Vector3(
                Random.Range(areaMin.x, areaMax.x),
                Random.Range(areaMin.y, areaMax.y),
                0f
            );

            GameObject prefab = prefabOverride != null ? prefabOverride : itemPrefab;
            GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity);
            ApplyDifficulty(enemy);
        }
    }

    private void ApplyDifficulty(GameObject enemy)
    {
        EnemyHealth health = enemy.GetComponent<EnemyHealth>();

        if (health != null)
        {
            health.maxHealth = Mathf.RoundToInt(health.maxHealth * healthMultiplier);
            health.currentHealth = health.maxHealth;
        }

        EnemyDamage damage = enemy.GetComponent<EnemyDamage>();

        if (damage != null)
        {
            damage.damage = Mathf.RoundToInt(damage.damage * damageMultiplier);
        }
    }
}
