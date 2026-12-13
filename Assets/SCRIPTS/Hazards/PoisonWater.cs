using UnityEngine;

// Poison pools (Stage 4 caves): painted green water that hurts whoever wades in it - the hero (except
// Babaylan, she is immune) AND the monsters (cave monsters are weak to poison: lure them in!).
// Bridges are safe. Added by Room/BlueprintBuilder to the water of a room with RoomBlueprint.poisonWater.
public class PoisonWater : MonoBehaviour
{
    public float tick = 0.6f;
    public int heroDamage = 6;
    public int monsterDamage = 6;

    [HideInInspector] public WaterArt art;
    private float timer;

    void Update()
    {
        if (art == null) return;
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = tick;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && art.Slows(player.transform.position) && !RoomArea.FrozenAt(player.transform.position))
        {
            BabaylanSkill babaylan = player.GetComponent<BabaylanSkill>();
            bool immune = babaylan != null && babaylan.enabled;
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (!immune && health != null) health.TakeDamage(HazardPower.Scale(heroDamage), Element.Poison);
        }

        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (!art.Slows(enemy.transform.position)) continue;
            if (EnemyChase.Immune(enemy, RoomArea.Floor.Poison)) continue;   // floaters
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            if (health != null && health.currentHealth > 0) health.TakeDamage(monsterDamage, false, Element.Poison);
        }
    }
}
