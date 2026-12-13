using UnityEngine;

// A dropped Hiyas gem (Player/GearForge): bobs and glows in its element colour; walking over it puts it in
// the gem bag (saved). Socket it at the Shrine's ENHANCE.
public class GemPickup : MonoBehaviour
{
    public Element element = Element.Fire;
    public int tier = 1;
    private Vector3 home;
    private float phase;

    void Start()
    {
        home = transform.position;
        phase = Random.value * 6f;
    }

    void Update()
    {
        transform.position = home + Vector3.up * (Mathf.Sin(Time.time * 3f + phase) * 0.1f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        GearForge.AddGem(element, tier);
        GameAudio.Play(Sfx.Sparkle, 0.75f, 1.1f);
        Color color = GearItem.ElementColor(element);
        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health != null) DamagePopup.ShowAbove(health, "+ " + GearForge.GemName(element, tier).ToUpper(), color);
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.sparkle, transform.position, 0f, 0.9f, 14f, color: color);
        Destroy(gameObject);
    }
}
