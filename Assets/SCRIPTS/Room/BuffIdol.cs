using System.Collections;
using UnityEngine;

// The forest idol in the boss clearing: touch it once for a blessing before (or during) the boss fight:
// heals a quarter of your HP, refills some energy and makes you quicker for a while.
public class BuffIdol : MonoBehaviour
{
    public float healPercent = 0.25f;
    public float energyPercent = 0.4f;
    public float speedBoost = 1.2f;
    public float boostSeconds = 15f;

    private bool used;
    private SpriteRenderer[] renderers;
    private Bounds look;

    public static void Setup(GameObject holder, Bounds visible)
    {
        BuffIdol idol = holder.AddComponent<BuffIdol>();
        idol.look = visible;
        BoxCollider2D box = holder.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = (Vector2)holder.transform.InverseTransformPoint(new Vector3(visible.center.x, visible.min.y + 0.5f, 0f));
        box.size = new Vector2(visible.size.x * 0.9f, 1.6f);
    }

    void Start()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
    }

    void Update()
    {
        if (used) return;
        float k = 0.8f + 0.2f * Mathf.Sin(Time.time * 2.5f);
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(k, 1f, k, 1f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used || !other.CompareTag("Player")) return;
        used = true;
        ColdWater.WarmUntil = Time.time + 45f;   // Stage 9's blue-flame brazier: warm for a while (no cold water damage)

        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health != null) health.Heal(Mathf.RoundToInt(health.maxHealth * healPercent));
        PlayerEnergy energy = other.GetComponent<PlayerEnergy>();
        if (energy != null) energy.GainEnergy(Mathf.RoundToInt(energy.maxEnergy * energyPercent));
        PlayerController controller = other.GetComponent<PlayerController>();
        if (controller != null) StartCoroutine(Boost(controller));

        DamagePopup.ShowAbove(health, "BLESSED!", new Color(0.55f, 1f, 0.55f, 1f));
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null)
        {
            EffectPlayer.Play(fx.spiritRise, other.transform.position, 0f, 1f, 14f, color: new Color(0.6f, 1f, 0.6f, 1f));
            EffectPlayer.Play(fx.iceRing, look.center, 0f, 1.2f, 18f, color: new Color(0.5f, 1f, 0.5f, 1f));
        }
        ScreenFlash.Flash(new Color(0.5f, 1f, 0.5f, 0.2f), 0.3f);
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(0.6f, 0.6f, 0.6f, 1f);
    }

    private IEnumerator Boost(PlayerController controller)
    {
        controller.powerSpeedMultiplier = Mathf.Max(controller.powerSpeedMultiplier, speedBoost);
        yield return new WaitForSeconds(boostSeconds);
        if (controller != null) controller.powerSpeedMultiplier = 1f;
    }
}
