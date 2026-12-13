using UnityEngine;

// An open grave (Stage 7): while the fight is on, the dead climb out of it every few seconds (max 5).
// A SPIRIT hit seals it at once (LIGHT hits count triple, anything else 1 - 10 to seal it).
public class OpenGrave : MonoBehaviour, IFieldTarget
{
    public float interval = 7f;
    public int maxRisen = 5;
    public int hitsToSeal = 10;
    public System.Action<Vector3> onRise;

    private float timer = 4f, lastHit;
    private int risen, hits;
    private bool sealedUp;
    private Bounds look;
    private SpriteRenderer[] renderers;

    public static void Setup(GameObject holder, Bounds visible)
    {
        OpenGrave grave = holder.AddComponent<OpenGrave>();
        grave.look = visible;
        BoxCollider2D box = holder.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = (Vector2)holder.transform.InverseTransformPoint(visible.center);
        box.size = visible.size * 0.8f;
    }

    void Start() { renderers = GetComponentsInChildren<SpriteRenderer>(); }

    void Update()
    {
        if (sealedUp || risen >= maxRisen) return;
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = interval;
        risen++;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null)
        {
            EffectPlayer.Play(fx.dust2, look.center, 0f, 1.2f, 12f, color: new Color(0.5f, 0.45f, 0.4f, 1f));
            EffectPlayer.Play(fx.spiritRise, look.center, 0f, 0.9f, 16f, color: new Color(0.6f, 1f, 0.7f, 1f));
        }
        onRise?.Invoke(new Vector3(look.center.x, look.min.y - 0.3f, 0f));
    }

    public void HitBy(Element element)
    {
        if (sealedUp || Time.time - lastHit < 0.08f) return;
        lastHit = Time.time;
        hits += element == Element.Spirit ? hitsToSeal : element == Element.Light ? 3 : 1;
        if (hits < hitsToSeal) return;
        sealedUp = true;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.spiritRise, look.center, 0f, 1.4f, 16f, color: new Color(0.7f, 0.9f, 1f, 1f));
        PlayerHealth hero = FindAnyObjectByType<PlayerHealth>();
        if (hero != null) DamagePopup.ShowAbove(hero, "GRAVE SEALED!", new Color(0.7f, 0.9f, 1f, 1f));
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(0.6f, 0.75f, 0.9f, 1f);
    }
}

// A freshly dug grave (Stage 7 shop room): hit it 3 times to dig - usually gold, sometimes a ghoul climbs out.
public class FreshGrave : MonoBehaviour, IFieldTarget
{
    public System.Action<Vector3, bool> onDug;   // where, ghoul?
    private int hits;
    private float lastHit;
    private bool dug;
    private Bounds look;

    public static void Setup(GameObject holder, Bounds visible)
    {
        holder.AddComponent<FreshGrave>().look = visible;
        BoxCollider2D box = holder.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = (Vector2)holder.transform.InverseTransformPoint(visible.center);
        box.size = visible.size * 0.8f;
    }

    public void HitBy(Element element)
    {
        if (dug || Time.time - lastHit < 0.1f) return;
        lastHit = Time.time;
        hits++;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.dust, look.center, 0f, 0.8f, 14f, color: new Color(0.55f, 0.45f, 0.35f, 1f));
        if (hits < 3) return;
        dug = true;
        bool ghoul = Random.value < 0.35f;
        PlayerHealth hero = FindAnyObjectByType<PlayerHealth>();
        if (hero != null) DamagePopup.ShowAbove(hero, ghoul ? "GHOUL!" : "DUG UP!", ghoul ? new Color(1f, 0.4f, 0.35f, 1f) : new Color(1f, 0.85f, 0.3f, 1f));
        onDug?.Invoke(new Vector3(look.center.x, look.min.y - 0.4f, 0f), ghoul);
    }
}
