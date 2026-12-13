using UnityEngine;

// Babaylan's passive: every monster she kills lets out a small spirit that floats up, then flies to her
// and gives back mana (mana never refills by itself). Elites give more; bosses give none (they drop bolts).
public class ManaWisp : MonoBehaviour
{
    public const float PerKill = 3f, PerElite = 10f;

    private PlayerEnergy target;
    private float amount, age;
    private Vector3 start;
    private SpriteRenderer look;

    public static void OnKill(Vector3 where, bool boss, bool elite, PlayerEnergy energy)
    {
        if (boss || energy == null) return;
        BabaylanSkill babaylan = energy.GetComponent<BabaylanSkill>();
        if (babaylan == null || !babaylan.enabled) return;

        GameObject go = new GameObject("ManaWisp");
        go.transform.position = where;
        go.transform.localScale = Vector3.one * (elite ? 0.7f : 0.45f);
        ManaWisp wisp = go.AddComponent<ManaWisp>();
        wisp.target = energy;
        wisp.amount = elite ? PerElite : PerKill;
        wisp.start = where;
        wisp.look = go.AddComponent<SpriteRenderer>();
        wisp.look.sprite = HeroAura.GlowSprite;
        wisp.look.color = new Color(0.55f, 0.75f, 1f, 1f);
        wisp.look.sortingOrder = 7;
        if (RoomManager.glowMaterialShared != null) wisp.look.sharedMaterial = RoomManager.glowMaterialShared;
    }

    void Update()
    {
        if (target == null) { Destroy(gameObject); return; }
        age += Time.deltaTime;
        look.color = new Color(0.55f, 0.75f, 1f, 0.7f + 0.3f * Mathf.Sin(Time.time * 18f));

        // First rise and wobble for a moment, then home in faster and faster.
        if (age < 0.45f)
        {
            transform.position = start + new Vector3(Mathf.Sin(age * 14f) * 0.15f, age * 1.6f, 0f);
            return;
        }
        float speed = 5f + (age - 0.45f) * 14f;
        Vector3 goal = target.transform.position;
        transform.position = Vector3.MoveTowards(transform.position, goal, speed * Time.deltaTime);
        if (Random.value < 0.3f && WeaponSkill.Effects != null)
            EffectPlayer.Play(WeaponSkill.Effects.sparkle, transform.position, 0f, 0.2f, 8f, color: new Color(0.6f, 0.8f, 1f, 1f));

        if (Vector2.Distance(transform.position, goal) < 0.3f || age > 4f)
        {
            target.GainEnergy(amount);
            GameAudio.Play(Sfx.Sparkle, 0.25f, 1.5f, 0.15f);
            PlayerHealth health = target.GetComponent<PlayerHealth>();
            if (health != null) DamagePopup.ShowAbove(health, "+" + Mathf.RoundToInt(amount) + " MANA", new Color(0.55f, 0.75f, 1f, 1f));
            Destroy(gameObject);
        }
    }
}
