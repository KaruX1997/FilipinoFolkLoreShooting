using UnityEngine;

// Things in a room that react to elements (Room/RoomBlueprints): dry brush burns with FIRE, snare roots
// are cut by WIND. Bullets call Hit on what they touch, area skills call Area around their blast.
public interface IFieldTarget
{
    void HitBy(Element element);
}

public static class FieldReactions
{
    public static void Area(Element element, Vector3 center, float radius)
    {
        if (element == Element.None) return;
        if (IcePatch.Cools(element)) IcePatch.Freeze(center, Mathf.Max(1.2f, radius), element);
        if (element == Element.Fire) IceSheet.Melt(center, Mathf.Clamp(radius, 1f, 1.8f));
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(center, radius))
        {
            IFieldTarget target = hit.GetComponent<IFieldTarget>();
            if (target != null) target.HitBy(element);
        }
    }

    // What a player bullet is made of: its own element (staffs), the worn weapon's, or fire for the fire bolt.
    public static Element OfBullet(Bullet bullet)
    {
        if (bullet.element != Element.None) return bullet.element;
        Element worn = ElementChart.AttackElement(bullet.owner);
        if (worn != Element.None) return worn;
        return bullet.explosionRadius > 0f ? Element.Fire : Element.None;   // Babaylan's Fire Bolt
    }
}

// Rocks and ruin pillars: stop every bullet, yours and the monsters'. Hide behind them.
public class Cover : MonoBehaviour
{
    public static void Setup(GameObject holder, Bounds visible)
    {
        holder.AddComponent<Cover>();
        // A taller block than the walking one, so shots at the body of the rock stop too.
        BoxCollider2D box = holder.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        Vector2 center = new Vector2(visible.center.x, visible.min.y + visible.size.y * 0.35f);
        box.offset = (Vector2)holder.transform.InverseTransformPoint(center);
        box.size = new Vector2(visible.size.x * 0.7f, visible.size.y * 0.6f);
    }
}
