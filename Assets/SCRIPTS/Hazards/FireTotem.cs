using UnityEngine;

// A demon fire totem (Stage 5 boss room): spits fireballs at the hero. Rocks block them.
// Break it: 12 hits, WATER and ICE hits count triple.
public class FireTotem : MonoBehaviour, IFieldTarget
{
    public float interval = 2.6f;
    public float range = 10f;
    public int hitsToBreak = 12;

    private float timer = 2f, lastHit;
    private int hits;
    private bool broken;
    private Bounds look;
    private SpriteRenderer[] renderers;

    public static void Setup(GameObject holder, Bounds visible)
    {
        FireTotem totem = holder.AddComponent<FireTotem>();
        totem.look = visible;
        BoxCollider2D box = holder.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = (Vector2)holder.transform.InverseTransformPoint(visible.center);
        box.size = visible.size * 0.8f;
    }

    void Start() { renderers = GetComponentsInChildren<SpriteRenderer>(); }

    private Vector3 Eye => new Vector3(look.center.x, look.center.y + look.extents.y * 0.3f, 0f);

    void Update()
    {
        if (broken) return;
        timer -= Time.deltaTime;
        float glow = timer < 0.6f ? 1f - timer / 0.6f : 0f;
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(1f, 1f - glow * 0.5f, 1f - glow * 0.8f, 1f);
        if (timer > 0f) return;
        timer = interval;
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null || Vector2.Distance(player.transform.position, Eye) > range) return;
        TotemFireball.Shoot(Eye, player.transform.position + new Vector3(0f, 0.4f, 0f));
    }

    public void HitBy(Element element)
    {
        if (broken || Time.time - lastHit < 0.08f) return;
        lastHit = Time.time;
        hits += element == Element.Water || element == Element.Ice ? 3 : 1;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.pixelBoom, Eye + (Vector3)Random.insideUnitCircle * 0.3f, 0f, 0.6f, 24f);
        if (hits < hitsToBreak) return;
        broken = true;
        if (fx != null) EffectPlayer.Play(fx.pixelBoomBig, look.center, 0f, 1.6f, 18f);
        CameraFollow.Shake(0.2f, 0.25f);
        PlayerHealth hero = FindAnyObjectByType<PlayerHealth>();
        if (hero != null) DamagePopup.ShowAbove(hero, "TOTEM BROKEN!", new Color(0.6f, 0.9f, 1f, 1f));
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(0.4f, 0.38f, 0.38f, 1f);
    }
}

// The totem's fireball: flies straight, burns the hero, stops on rocks/walls.
public class TotemFireball : MonoBehaviour
{
    public float speed = 5f;
    public int damage = 10;
    private Vector2 direction;
    private float life = 3f;

    public static void Shoot(Vector3 from, Vector3 to)
    {
        SkillEffects fx = WeaponSkill.Effects;
        GameObject go = new GameObject("TotemFireball");
        go.transform.position = from;
        go.transform.localScale = Vector3.one * 0.7f;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = 6;
        RoomManager rooms = FindAnyObjectByType<RoomManager>();
        if (rooms != null && rooms.glowMaterial != null) sr.sharedMaterial = rooms.glowMaterial;
        Sprite[] frames = fx != null && fx.flames1 != null && fx.flames1.Length > 0 ? fx.flames1 : null;
        if (frames != null)
        {
            sr.sprite = frames[0];
            SpriteFlipbook flip = go.AddComponent<SpriteFlipbook>();
            flip.frames = frames;
            flip.framesPerSecond = 14f;
        }
        TotemFireball ball = go.AddComponent<TotemFireball>();
        ball.direction = ((Vector2)(to - from)).normalized;
        RoomArea.Track(go);
    }

    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
        life -= Time.deltaTime;
        if (life <= 0f || !RoomArea.Inside.Contains(transform.position)) { Destroy(gameObject); return; }

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, 0.3f))
        {
            if (hit.GetComponent<Cover>() != null) { Pop(); return; }
            if (hit.CompareTag("Player"))
            {
                PlayerHealth health = hit.GetComponent<PlayerHealth>();
                if (health != null) health.TakeDamage(HazardPower.Scale(damage), Element.Fire);
                Pop();
                return;
            }
        }
    }

    private void Pop()
    {
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.fireBurst2, transform.position, 0f, 0.6f, 24f);
        Destroy(gameObject);
    }
}
