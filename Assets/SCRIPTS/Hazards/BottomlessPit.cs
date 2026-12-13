using UnityEngine;

// A bottomless pit (Stage 8 catacombs): painted as black void (WaterArt.PaintPit). Step off the causeway and
// you fall: damage + back at the room's door. Normal monsters that stumble in fall to their death (lure them!);
// Elites and bosses are too heavy-footed - they just get pushed back out.
public class BottomlessPit : MonoBehaviour
{
    public int fallDamage = 15;
    public float fallDelay = 0.15f;

    [HideInInspector] public WaterArt art;
    [HideInInspector] public Vector3 respawn;
    private float inPitFor;

    void Update()
    {
        if (art == null) return;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            if (art.Slows(player.transform.position) && !RoomArea.FrozenAt(player.transform.position)) inPitFor += Time.deltaTime; else inPitFor = 0f;
            if (inPitFor > fallDelay) { inPitFor = 0f; Fall(player); }
        }

        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            if (!art.Slows(enemy.transform.position) || RoomArea.FrozenAt(enemy.transform.position)) continue;
            if (EnemyChase.Immune(enemy, RoomArea.Floor.Pit)) continue;   // bats, ghosts, wisps fly over
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            if (health == null || health.currentHealth <= 0) continue;
            bool heavy = enemy.name.Contains("Elite") || enemy.name.Contains("Boss") || health.maxHealth >= 250;
            if (heavy)
            {
                Vector2 back = (Vector2)RoomArea.Inside.center - (Vector2)enemy.transform.position;
                enemy.transform.position += (Vector3)(back.normalized * 3f * Time.deltaTime);
                continue;
            }
            SkillEffects fx = WeaponSkill.Effects;
            if (fx != null) EffectPlayer.Play(fx.dust2, enemy.transform.position, 0f, 1f, 12f, color: new Color(0.3f, 0.3f, 0.35f, 1f));
            enemy.transform.localScale *= 0.6f;
            health.TakeDamage(health.currentHealth + 1, false, Element.Death);
        }
    }

    private void Fall(GameObject player)
    {
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.dust2, player.transform.position, 0f, 1f, 12f, color: new Color(0.3f, 0.3f, 0.35f, 1f));
        PlayerHealth health = player.GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.TakeDamage(HazardPower.Scale(fallDamage));
            DamagePopup.ShowAbove(health, "FELL!", new Color(0.8f, 0.8f, 1f, 1f));
        }
        player.transform.position = respawn;
        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        if (body != null) { body.position = respawn; body.linearVelocity = Vector2.zero; }
        CameraFollow cam = FindAnyObjectByType<CameraFollow>();
        if (cam != null) cam.SnapToTarget();
        CameraFollow.Shake(0.15f, 0.2f);
    }
}
