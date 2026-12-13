using System.Collections;
using UnityEngine;

// Pollen flowers (Stage 2): walk close and they puff a sleepy cloud. Stay in it and you get DROWSY
// (very slow) for a moment. Rests a few seconds between puffs.
public class PollenFlower : MonoBehaviour
{
    public float triggerRange = 1.8f;
    public float cloudRadius = 1.7f;
    public float drowsySeconds = 1.6f;
    public float drowsySpeed = 0.3f;
    public float rest = 5f;

    private float cooldown;
    private Transform player;
    private Bounds look;

    public static void Setup(GameObject holder, Bounds visible)
    {
        holder.AddComponent<PollenFlower>().look = visible;
    }

    void Update()
    {
        if (cooldown > 0f) { cooldown -= Time.deltaTime; return; }
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p == null) return;
            player = p.transform;
        }
        if (Vector2.Distance(player.position, look.center) > triggerRange) return;
        cooldown = rest;
        StartCoroutine(Puff());
    }

    private IEnumerator Puff()
    {
        Vector3 center = look.center;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null)
        {
            EffectPlayer.Play(fx.poisonBurst2, center, 0f, 1.1f, 14f, color: new Color(1f, 0.85f, 1f, 0.8f));
            EffectPlayer.Play(fx.iceRing, center, 0f, 0.9f, 16f, color: new Color(1f, 0.95f, 0.5f, 0.7f));
        }
        yield return new WaitForSeconds(0.35f);
        if (player == null || Vector2.Distance(player.position, center) > cloudRadius) yield break;

        PlayerController controller = player.GetComponent<PlayerController>();
        if (controller == null) yield break;
        DamagePopup.ShowAbove(player.GetComponent<PlayerHealth>(), "DROWSY...", new Color(1f, 0.85f, 1f, 1f));
        controller.speedMultiplier = drowsySpeed;
        yield return new WaitForSeconds(drowsySeconds);
        if (controller != null && controller.speedMultiplier == drowsySpeed) controller.speedMultiplier = 1f;
    }
}
