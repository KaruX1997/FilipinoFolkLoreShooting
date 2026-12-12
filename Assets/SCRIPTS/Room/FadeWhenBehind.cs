using UnityEngine;

// On a tall prop (tree, house, big crystal): turns see-through while the hero or a monster
// stands behind it, so nobody is ever hidden. Added by DepthSort.WrapProp; sits on the
// prop's sorting holder (whose position is the prop's base).
public class FadeWhenBehind : MonoBehaviour
{
    public Bounds area;                 // the prop's visible area in the world
    public float fadedAlpha = 0.3f;

    private SpriteRenderer[] renderers;
    private float[] baseAlpha;
    private float alpha = 1f, target = 1f, checkTimer;

    void Start()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
        baseAlpha = new float[renderers.Length];
        for (int i = 0; i < renderers.Length; i++) baseAlpha[i] = renderers[i].color.a;
        checkTimer = Random.Range(0f, 0.15f);
    }

    void Update()
    {
        checkTimer -= Time.deltaTime;
        if (checkTimer <= 0f)
        {
            checkTimer = 0.12f;
            target = SomeoneBehind() ? fadedAlpha : 1f;
        }

        if (Mathf.Approximately(alpha, target)) return;
        alpha = Mathf.MoveTowards(alpha, target, Time.deltaTime * 4f);
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;
            Color c = renderers[i].color;
            c.a = baseAlpha[i] * alpha;
            renderers[i].color = c;
        }
    }

    // Someone whose body overlaps the prop and who stands above (behind) its base.
    private bool SomeoneBehind()
    {
        float baseY = transform.position.y;
        foreach (Collider2D hit in Physics2D.OverlapBoxAll(area.center, area.size + new Vector3(0.4f, 0.2f, 0f), 0f))
        {
            if (!hit.CompareTag("Enemy") && !hit.CompareTag("Player")) continue;
            if (hit.bounds.min.y > baseY - 0.1f) return true;
        }
        return false;
    }
}
