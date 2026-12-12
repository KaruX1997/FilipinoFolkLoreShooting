using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject itemPrefab;

    private float healthMultiplier = 1f;
    private float damageMultiplier = 1f;

    [Tooltip("Enemies try to stand at least this far apart, so they're scattered around the room.")]
    public float minSpacing = 2.5f;

    // Called by RoomManager to scatter a room's enemies all at once, already waiting when
    // the player enters, instead of trickling them in over time.
    // prefabOverride: a stage-specific enemy (from DungeonConfig); null = use itemPrefab.
    // mix: more enemy types for this stage; each enemy picks one of them or prefabOverride.
    public void StartSpawning(int count, Vector2 areaMin, Vector2 areaMax, float healthMultiplier = 1f, float damageMultiplier = 1f,
                              GameObject prefabOverride = null, GameObject[] mix = null)
    {
        this.healthMultiplier = healthMultiplier;
        this.damageMultiplier = damageMultiplier;

        List<GameObject> choices = new List<GameObject>();
        choices.Add(prefabOverride != null ? prefabOverride : itemPrefab);
        if (mix != null)
        {
            foreach (GameObject extra in mix) if (extra != null) choices.Add(extra);
        }

        List<Vector3> placed = new List<Vector3>();

        for (int i = 0; i < count; i++)
        {
            Vector3 spawnPos = FreeSpot(areaMin, areaMax, placed);
            placed.Add(spawnPos);

            GameObject prefab = choices[Random.Range(0, choices.Count)];
            GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity);
            ApplyDifficulty(enemy);
        }
    }

    // A random point that isn't too close to the enemies already placed (gives up after a few tries).
    private Vector3 FreeSpot(Vector2 areaMin, Vector2 areaMax, List<Vector3> placed)
    {
        Vector3 best = Vector3.zero;
        float bestGap = -1f;

        for (int attempt = 0; attempt < 12; attempt++)
        {
            Vector3 p = new Vector3(Random.Range(areaMin.x, areaMax.x), Random.Range(areaMin.y, areaMax.y), 0f);
            float gap = float.MaxValue;
            foreach (Vector3 other in placed) gap = Mathf.Min(gap, Vector3.Distance(p, other));

            if (gap >= minSpacing) return p;
            if (gap > bestGap) { bestGap = gap; best = p; }
        }

        return best;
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
