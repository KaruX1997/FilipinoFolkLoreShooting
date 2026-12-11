using UnityEngine;

// A quick growing, fading copy of a bullet's sprite, to show where an area hit landed.
public class ExplosionFlash : MonoBehaviour
{
    private const float Duration = 0.25f;

    private SpriteRenderer spriteRenderer;
    private float timer;
    private float endScale;

    public static void Spawn(SpriteRenderer source, float radius)
    {
        if (source == null || source.sprite == null) return;

        GameObject obj = new GameObject("ExplosionFlash");
        obj.transform.position = source.transform.position;

        ExplosionFlash flash = obj.AddComponent<ExplosionFlash>();
        flash.spriteRenderer = obj.AddComponent<SpriteRenderer>();
        flash.spriteRenderer.sprite = source.sprite;
        flash.spriteRenderer.sharedMaterial = source.sharedMaterial;
        flash.spriteRenderer.color = source.color;
        flash.spriteRenderer.sortingOrder = source.sortingOrder + 1;

        // Grow until the sprite covers the whole area that was hit.
        float spriteSize = Mathf.Max(source.sprite.bounds.size.x, source.sprite.bounds.size.y);
        flash.endScale = spriteSize > 0f ? radius * 2f / spriteSize : 1f;
        flash.Update();
    }

    void Update()
    {
        timer += Time.deltaTime;
        float t = Mathf.Clamp01(timer / Duration);

        transform.localScale = Vector3.one * Mathf.Lerp(endScale * 0.3f, endScale, t);
        Color color = spriteRenderer.color;
        color.a = 0.8f * (1f - t);
        spriteRenderer.color = color;

        if (timer >= Duration) Destroy(gameObject);
    }
}
