using UnityEngine;

// Lava (Stage 5 volcano): painted glowing water that burns whoever wades in it - the hero (a Fire-warding
// shield/belt/amulet halves it) and the monsters (half as much, they're used to the heat).
// WATER or ICE hits cool a stretch into a dark crust you can walk on (IcePatch in lava mode).
// Added by Room/BlueprintBuilder to the water of a room with RoomBlueprint.lava.
public class LavaPool : MonoBehaviour
{
    public float tick = 0.5f;
    public int heroDamage = 10;   // was 8
    public int monsterDamage = 4;

    [HideInInspector] public WaterArt art;
    private float timer;
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null && LightShaft.GlowMaterial != null) sr.sharedMaterial = LightShaft.GlowMaterial;   // glows in the dark
    }

    void Update()
    {
        // A slow hot pulse.
        if (sr != null)
        {
            float k = 0.9f + 0.1f * Mathf.Sin(Time.time * 2.2f);
            sr.color = new Color(1f, k, k * 0.95f, 1f);
        }

        if (art == null) return;
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = tick;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && art.Slows(player.transform.position) && !RoomArea.FrozenAt(player.transform.position))
        {
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (health != null) health.TakeDamage(HazardPower.Scale(heroDamage), Element.Fire);
        }

        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (!art.Slows(enemy.transform.position) || RoomArea.FrozenAt(enemy.transform.position)) continue;
            if (EnemyChase.Immune(enemy, RoomArea.Floor.Lava)) continue;   // fire slimes, drakes, wisps
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            if (health != null && health.currentHealth > 0) health.TakeDamage(monsterDamage, false, Element.Fire);
        }
    }
}
