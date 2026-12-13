using UnityEngine;

// Plant monsters (names with Plant / Vine) slowly heal while standing near water.
// Added by RoomManager to every plant monster in a room that has water, and to EVERY monster in a room
// with spirit-spring water (Stage 2). Bosses heal slower.
public class PlantRegen : MonoBehaviour
{
    public float interval = 1.5f;
    public float healPercent = 0.04f;
    public float waterRange = 1.5f;

    private EnemyHealth health;
    private float timer;

    public static bool IsPlant(GameObject enemy)
    {
        string n = enemy.name;
        return n.Contains("Plant") || n.Contains("Vine");
    }

    void Start()
    {
        health = GetComponent<EnemyHealth>();
        if (health != null && health.IsBoss) healPercent *= 0.35f;
    }

    void Update()
    {
        if (health == null || health.currentHealth <= 0 || health.currentHealth >= health.maxHealth) return;
        timer += Time.deltaTime;
        if (timer < interval) return;
        timer = 0f;
        // Burning plants don't heal.
        EnemyStatus status = GetComponent<EnemyStatus>();
        if (status != null && status.IsBurning) return;
        if (!RoomArea.NearWater(transform.position, waterRange)) return;
        health.Heal(Mathf.Max(1, Mathf.RoundToInt(health.maxHealth * healPercent)));
    }
}
