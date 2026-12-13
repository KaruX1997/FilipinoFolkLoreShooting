using UnityEngine;

// Old dragon bones lying on the floor (Stage 6): you walk over them... until an EARTH hit raises them
// into a bone wall for a while - blocks walking AND shots (yours and the monsters'). Then they sink again.
public class DragonBones : MonoBehaviour, IFieldTarget
{
    public float wallSeconds = 10f;

    private Bounds look;
    private float left;
    private BoxCollider2D solid, cover;
    private Rect blocked;
    private SpriteRenderer[] renderers;
    private Vector3 baseScale;

    public static void Setup(GameObject holder, Bounds visible)
    {
        DragonBones bones = holder.AddComponent<DragonBones>();
        bones.look = visible;
        // Trigger so hits reach it while it lies flat.
        BoxCollider2D hitBox = holder.AddComponent<BoxCollider2D>();
        hitBox.isTrigger = true;
        hitBox.offset = (Vector2)holder.transform.InverseTransformPoint(visible.center);
        hitBox.size = visible.size * 0.8f;

        float w = visible.size.x * 0.8f, h = Mathf.Clamp(visible.size.y * 0.35f, 0.4f, 0.9f);
        Vector2 c = new Vector2(visible.center.x, visible.min.y + h / 2f);
        bones.blocked = new Rect(c.x - w / 2f, c.y - h / 2f, w, h);
        bones.solid = holder.AddComponent<BoxCollider2D>();
        bones.solid.offset = (Vector2)holder.transform.InverseTransformPoint(c);
        bones.solid.size = new Vector2(w, h);
        bones.solid.enabled = false;
        bones.cover = holder.AddComponent<BoxCollider2D>();
        bones.cover.isTrigger = true;
        bones.cover.offset = (Vector2)holder.transform.InverseTransformPoint(visible.center);
        bones.cover.size = new Vector2(w, visible.size.y * 0.9f);
        bones.cover.enabled = false;
    }

    void Start()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
        baseScale = transform.localScale;
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(0.75f, 0.7f, 0.65f, 0.85f);
    }

    void Update()
    {
        if (left <= 0f) return;
        left -= Time.deltaTime;
        if (left <= 0f) Lower();
    }

    public void HitBy(Element element)
    {
        if (element != Element.Earth) return;
        bool wasUp = left > 0f;
        left = wallSeconds;
        if (wasUp) return;
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null)
        {
            EffectPlayer.Play(fx.rockSpikes, new Vector3(look.center.x, look.min.y + 0.3f, 0f), 0f, look.size.x * 0.6f, 18f);
            EffectPlayer.Play(fx.dust2, new Vector3(look.center.x, look.min.y, 0f), 0f, look.size.x * 0.7f, 12f);
        }
        CameraFollow.Shake(0.1f, 0.15f);
        transform.localScale = new Vector3(baseScale.x, baseScale.y * 1.25f, 1f);
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = Color.white;
        solid.enabled = true;
        cover.enabled = true;
        if (GetComponent<Cover>() == null) gameObject.AddComponent<Cover>().enabled = true;
        RoomArea.AddObstacle(blocked);
        PlayerHealth hero = FindAnyObjectByType<PlayerHealth>();
        if (hero != null) DamagePopup.ShowAbove(hero, "BONE WALL!", new Color(0.95f, 0.9f, 0.75f, 1f));
    }

    private void Lower()
    {
        transform.localScale = baseScale;
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(0.75f, 0.7f, 0.65f, 0.85f);
        solid.enabled = false;
        cover.enabled = false;
        Cover c = GetComponent<Cover>();
        if (c != null) Destroy(c);
        RoomArea.RemoveObstacleNear(blocked.center, Mathf.Max(blocked.width, blocked.height) * 0.6f);
    }
}
