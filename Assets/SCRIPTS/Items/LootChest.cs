using UnityEngine;

// A treasure chest placed by a hand-made room (Room/RoomBlueprints). Walk into it to open it once;
// RoomManager decides what spills out (gear + gold) through onOpened.
public class LootChest : MonoBehaviour
{
    public System.Action<Vector3> onOpened;
    public bool goldOnly;       // relic pedestals (Stage 2): gold, no gear
    public bool mimic;          // Stage 4: it bites first (then coughs up gold)
    public int biteDamage = 15;
    private bool opened;
    private SpriteRenderer[] renderers;
    private Bounds look;

    public static LootChest Setup(GameObject holder, Bounds visible)
    {
        LootChest chest = holder.AddComponent<LootChest>();
        chest.look = visible;
        BoxCollider2D box = holder.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = (Vector2)holder.transform.InverseTransformPoint(visible.center);
        box.size = visible.size * 1.3f;
        return chest;
    }

    void Start()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
    }

    void Update()
    {
        if (opened) return;
        // Gentle golden pulse so it reads as "take me".
        float k = 0.85f + 0.15f * Mathf.Sin(Time.time * 4f);
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(1f, 1f, k, 1f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (opened || !other.CompareTag("Player")) return;
        opened = true;
        GameAudio.Play(mimic ? Sfx.MonsterGrowl : Sfx.ChestOpen, 0.9f);
        SkillEffects fx = WeaponSkill.Effects;
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(0.7f, 0.65f, 0.6f, 1f);
        if (fx != null && !mimic) EffectPlayer.Play(fx.iceRing, look.center, 0f, 0.8f, 20f, color: new Color(1f, 0.85f, 0.3f, 1f));
        CameraFollow.Shake(0.1f, 0.15f);
        if (mimic)
        {
            PlayerHealth hero = other.GetComponent<PlayerHealth>();
            if (hero != null) hero.TakeDamage(biteDamage);
            DamagePopup.ShowAbove(hero, "MIMIC!", new Color(1f, 0.35f, 0.3f, 1f));
            CameraFollow.Shake(0.2f, 0.25f);
            if (fx != null) EffectPlayer.Play(fx.fireBurst2, look.center, 0f, 0.7f, 22f, color: new Color(1f, 0.5f, 0.5f, 1f));
        }
        else DamagePopup.ShowAbove(other.GetComponent<PlayerHealth>(), goldOnly ? "RELIC!" : "TREASURE!", new Color(1f, 0.85f, 0.3f, 1f));
        onOpened?.Invoke(new Vector3(look.center.x, look.min.y - 0.8f, 0f));
    }
}
