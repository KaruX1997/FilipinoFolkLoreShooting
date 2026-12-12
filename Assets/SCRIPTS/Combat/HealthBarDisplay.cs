using UnityEngine;

// Attach to a health bar's container (parent of its background/fill sprites), positioned
// above whatever it belongs to. Owners (EnemyHealth, PetBear) call UpdateBar() whenever
// health changes so the bar stays in sync in real time.
public class HealthBarDisplay : MonoBehaviour
{
    public Transform fill;
    public SpriteRenderer fillRenderer;
    public float barWidth = 0.8f;
    public Color fullColor = new Color(0.2f, 0.85f, 0.3f, 1f);
    public Color lowColor = new Color(0.85f, 0.2f, 0.2f, 1f);

    // One colour for the whole bar (enemy red, elite purple, boss pure red); it darkens a little when low.
    public void SetColor(Color color)
    {
        fullColor = color;
        lowColor = color * 0.6f;
        lowColor.a = 1f;
        if (fillRenderer != null) fillRenderer.color = color;
    }

    public void UpdateBar(float current, float max)
    {
        if (fill == null || max <= 0f) return;

        float percent = Mathf.Clamp01(current / max);
        float width = barWidth * percent;

        // Keep the left edge fixed and shrink toward it, like a normal health bar,
        // instead of scaling evenly from the center.
        fill.localScale = new Vector3(width, fill.localScale.y, 1f);
        fill.localPosition = new Vector3(-barWidth / 2f + width / 2f, fill.localPosition.y, 0f);

        if (fillRenderer != null)
        {
            fillRenderer.color = Color.Lerp(lowColor, fullColor, percent);
        }
    }
}
