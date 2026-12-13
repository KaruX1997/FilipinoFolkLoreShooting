using UnityEngine;

// Spider eggs / cocoons (Stage 4): hit them and they hatch little monsters (RoomManager decides what).
// A LIGHT hit scares the brood away instead - the eggs crumble and nothing comes out.
public class SpiderEggs : MonoBehaviour, IFieldTarget
{
    public System.Action<Vector3> onHatch;
    private bool done;
    private SpriteRenderer[] renderers;
    private Bounds look;

    public static void Setup(GameObject holder, Bounds visible)
    {
        holder.AddComponent<SpiderEggs>().look = visible;
        BoxCollider2D box = holder.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.offset = (Vector2)holder.transform.InverseTransformPoint(visible.center);
        box.size = visible.size * 0.8f;
    }

    void Start() { renderers = GetComponentsInChildren<SpriteRenderer>(); }

    public void HitBy(Element element)
    {
        if (done) return;
        done = true;
        SkillEffects fx = WeaponSkill.Effects;
        Vector3 at = new Vector3(look.center.x, look.min.y + 0.3f, 0f);
        if (element == Element.Light)
        {
            if (fx != null) EffectPlayer.Play(fx.iceRing, look.center, 0f, 0.9f, 20f, color: new Color(1f, 0.95f, 0.6f, 1f));
            PlayerHealth hero = FindAnyObjectByType<PlayerHealth>();
            if (hero != null) DamagePopup.ShowAbove(hero, "BROOD SCARED!", new Color(1f, 0.95f, 0.6f, 1f));
        }
        else
        {
            if (fx != null) EffectPlayer.Play(fx.poisonBurst2, look.center, 0f, 0.9f, 20f, color: new Color(0.9f, 0.9f, 0.7f, 1f));
            CameraFollow.Shake(0.08f, 0.15f);
            onHatch?.Invoke(at);
        }
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(0.5f, 0.45f, 0.4f, 0.6f);
        transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y * 0.4f, 1f);
        foreach (BoxCollider2D box in GetComponents<BoxCollider2D>()) box.enabled = false;
        RoomArea.RemoveObstacleNear(new Vector2(look.center.x, look.min.y), look.size.x);
    }
}
