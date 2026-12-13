using UnityEngine;

// Snare roots (Stage 1, Lily Pond Hollow): step in and they grab you for a moment, then let go and
// rest before they can grab again. WIND cuts them for good.
public class SnareRoots : MonoBehaviour, IFieldTarget
{
    public float holdSeconds = 1.2f;
    public float rearmSeconds = 3f;

    private float holdLeft, rest;
    private bool cut;
    private PlayerController held;
    private SpriteRenderer[] renderers;

    public static void Setup(GameObject holder, Bounds visible)
    {
        holder.AddComponent<SnareRoots>();
        BoxCollider2D box = holder.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = (Vector2)holder.transform.InverseTransformPoint(new Vector3(visible.center.x, visible.min.y + 0.3f, 0f));
        box.size = new Vector2(visible.size.x * 0.8f, 0.6f);
    }

    void Start()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (cut || rest > 0f || held != null || !other.CompareTag("Player")) return;
        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null) return;
        held = player;
        holdLeft = holdSeconds;
        player.speedMultiplier = 0f;
        DamagePopup.ShowAbove(player.GetComponent<PlayerHealth>(), "ROOTED!", new Color(0.6f, 0.9f, 0.4f, 1f));
        CameraFollow.Shake(0.08f, 0.15f);
    }

    void Update()
    {
        if (rest > 0f) rest -= Time.deltaTime;
        if (held == null) return;
        holdLeft -= Time.deltaTime;
        float wobble = Mathf.Sin(Time.time * 30f) * 0.05f;
        transform.localScale = new Vector3(transform.localScale.x, Mathf.Abs(transform.localScale.y) * (1f + wobble), 1f);
        if (holdLeft <= 0f) Release();
    }

    private void Release()
    {
        if (held != null) held.speedMultiplier = 1f;
        held = null;
        rest = rearmSeconds;
    }

    public void HitBy(Element element)
    {
        if (cut || element != Element.Wind) return;
        cut = true;
        Release();
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null) EffectPlayer.Play(fx.windSlash, transform.position + Vector3.up * 0.3f, Random.Range(0f, 360f), 0.6f, 26f);
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(0.45f, 0.4f, 0.3f, 0.5f);
        transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y * 0.35f, 1f);
        foreach (BoxCollider2D box in GetComponents<BoxCollider2D>()) box.enabled = false;
    }

    void OnDestroy()
    {
        if (held != null) held.speedMultiplier = 1f;
    }
}
