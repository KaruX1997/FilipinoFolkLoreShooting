using UnityEngine;

// A shaft of daylight in a cave (Stage 4): a soft beam from above and a bright spot on the floor.
// Cave monsters hate it: inside the spot they are burnt by the light and pushed back out of it.
public class LightShaft : MonoBehaviour
{
    public static Material GlowMaterial;   // unlit, so the shaft shines in a dark cave (RoomManager sets it)

    public float radius = 1.7f;
    public int damage = 5;
    public float tick = 0.5f;
    public float push = 2f;

    private float timer;
    private SpriteRenderer spot, beam;

    public static LightShaft Create(Vector3 floor, float beamTopY, System.Collections.Generic.List<GameObject> objects)
    {
        GameObject go = new GameObject("LightShaft");
        go.transform.position = floor;
        LightShaft shaft = go.AddComponent<LightShaft>();

        // Floor spot: a soft warm oval.
        shaft.spot = Child(go, "Spot", Soft(32, 32, true), new Vector3(shaft.radius * 2f, shaft.radius * 1.3f, 1f), Vector3.zero, -1);
        // Beam: a tall fading column from the ceiling down to the spot.
        float height = Mathf.Max(1f, beamTopY - floor.y);
        shaft.beam = Child(go, "Beam", Soft(16, 32, false), new Vector3(shaft.radius * 1.6f, height, 1f),
                           new Vector3(0f, height / 2f, 0f), 6);
        objects?.Add(go);
        return shaft;
    }

    void Update()
    {
        float k = 0.85f + 0.15f * Mathf.Sin(Time.time * 1.7f);
        if (spot != null) spot.color = new Color(1f, 0.93f, 0.7f, 0.45f * k);
        if (beam != null) beam.color = new Color(1f, 0.95f, 0.75f, 0.22f * k);

        Vector2 c = transform.position;
        timer -= Time.deltaTime;
        bool hurt = timer <= 0f;
        if (hurt) timer = tick;
        foreach (GameObject enemy in GameObject.FindGameObjectsWithTag("Enemy"))
        {
            Vector2 p = enemy.transform.position;
            Vector2 d = p - c;
            if (d.x * d.x / (radius * radius) + d.y * d.y / (radius * radius * 0.45f) > 1f) continue;
            // Shoved back into the dark.
            Vector2 away = d.sqrMagnitude > 0.001f ? d.normalized : Random.insideUnitCircle.normalized;
            enemy.transform.position = RoomArea.Slide(enemy.transform.position, (Vector2)enemy.transform.position + away * push * Time.deltaTime, 0f);
            if (!hurt) continue;
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            if (health != null && health.currentHealth > 0) health.TakeDamage(damage, false, Element.Light);
        }
    }

    private static SpriteRenderer Child(GameObject parent, string name, Sprite sprite, Vector3 scale, Vector3 offset, int order)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        go.transform.localPosition = offset;
        go.transform.localScale = scale;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        if (GlowMaterial != null) sr.sharedMaterial = GlowMaterial;
        return sr;
    }

    // round = floor oval (fades to the edge); else = beam (fades to the sides and downwards).
    private static Sprite Soft(int w, int h, bool round)
    {
        Texture2D t = new Texture2D(w, h, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Point;
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            float u = (x + 0.5f) / w * 2f - 1f, v = (y + 0.5f) / h * 2f - 1f;
            float a = round ? Mathf.Clamp01(1f - Mathf.Sqrt(u * u + v * v)) : Mathf.Clamp01(1f - Mathf.Abs(u)) * Mathf.Lerp(0.5f, 1f, (v + 1f) / 2f);
            a = Mathf.Round(a * 4f) / 4f;   // banded, pixel-art style
            t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
        }
        t.Apply();
        return Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), Mathf.Max(w, h));
    }
}
