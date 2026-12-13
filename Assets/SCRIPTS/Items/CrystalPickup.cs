using UnityEngine;

// A dropped crystal (CrystalBank): bobs and sparkles; walking over it banks it for good.
public class CrystalPickup : MonoBehaviour
{
    public int value = 1;
    private Vector3 home;
    private float phase;

    void Start()
    {
        home = transform.position;
        phase = Random.value * 6f;
    }

    void Update()
    {
        transform.position = home + Vector3.up * (Mathf.Sin(Time.time * 3f + phase) * 0.08f);
        transform.Rotate(0f, 0f, Mathf.Sin(Time.time * 2f + phase) * 20f * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        CrystalBank.Add(value);
        GameAudio.Play(Sfx.Sparkle, 0.7f, 1.25f);
        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health != null) DamagePopup.ShowAbove(health, "+" + value + " CRYSTAL", new Color(0.8f, 0.6f, 1f, 1f));
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.sparkle, transform.position, 0f, 0.8f, 14f, color: new Color(0.8f, 0.6f, 1f, 1f));
        Destroy(gameObject);
    }
}
