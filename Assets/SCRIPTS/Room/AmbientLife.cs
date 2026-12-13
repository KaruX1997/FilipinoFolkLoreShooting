using UnityEngine;

// Small moving things that make a room feel alive: fireflies, falling leaves, spores,
// embers, snow... Purely visual. RoomManager adds one per room from DungeonConfig.ambient.
public enum AmbientKind { None, Fireflies, Leaves, Spores, Embers, Snow, Ash }

public class AmbientLife : MonoBehaviour
{
    private class Mote
    {
        public Transform t;
        public SpriteRenderer sr;
        public Vector2 home;
        public float phase, speed, size, spin;
    }

    private AmbientKind kind;
    private Rect area;
    private Color color;
    private Mote[] motes;

    public static AmbientLife Create(AmbientKind kind, int count, Rect worldArea, Color color, Sprite moteSprite, Sprite leafSprite, Material glow)
    {
        if (kind == AmbientKind.None || count <= 0 || moteSprite == null) return null;

        AmbientLife life = new GameObject("Ambient_" + kind).AddComponent<AmbientLife>();
        life.kind = kind;
        life.area = worldArea;
        life.color = color;
        life.motes = new Mote[count];

        bool leafy = kind == AmbientKind.Leaves && leafSprite != null;
        bool glows = kind == AmbientKind.Fireflies || kind == AmbientKind.Embers || kind == AmbientKind.Spores;

        for (int i = 0; i < count; i++)
        {
            GameObject obj = new GameObject("Mote");
            obj.transform.SetParent(life.transform, false);
            SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = leafy ? leafSprite : moteSprite;
            sr.sortingOrder = 20;   // above everything in the room
            if (glows && glow != null) sr.sharedMaterial = glow;

            Mote m = new Mote
            {
                t = obj.transform,
                sr = sr,
                home = new Vector2(Random.Range(worldArea.xMin, worldArea.xMax), Random.Range(worldArea.yMin, worldArea.yMax)),
                phase = Random.Range(0f, 100f),
                speed = Random.Range(0.6f, 1.4f),
                size = leafy ? Random.Range(0.25f, 0.4f) : Random.Range(0.12f, 0.3f),
                spin = Random.Range(-180f, 180f)
            };
            obj.transform.position = m.home;
            // m.size is in world units, whatever the sprite's own size is.
            float spriteSize = sr.sprite != null ? Mathf.Max(0.01f, Mathf.Max(sr.sprite.bounds.size.x, sr.sprite.bounds.size.y)) : 1f;
            obj.transform.localScale = Vector3.one * (m.size / spriteSize);
            life.motes[i] = m;
        }

        return life;
    }

    void Update()
    {
        float time = Time.time;
        if (motes == null) return;

        foreach (Mote m in motes)
        {
            if (m == null || m.t == null || m.sr == null) continue;
            Vector2 p = m.t.position;
            float a = 1f;

            switch (kind)
            {
                case AmbientKind.Fireflies:   // lazy figure-eights that blink on and off
                    p = m.home + new Vector2(Mathf.Sin(time * 0.5f * m.speed + m.phase) * 1.2f, Mathf.Sin(time * 0.9f * m.speed + m.phase) * 0.6f);
                    a = 0.3f + 0.7f * Mathf.Max(0f, Mathf.Sin(time * 2f * m.speed + m.phase));
                    break;
                case AmbientKind.Spores:      // drift slowly upward, swaying
                case AmbientKind.Embers:
                    p.y += 0.4f * m.speed * Time.deltaTime * (kind == AmbientKind.Embers ? 2f : 1f);
                    p.x = m.home.x + Mathf.Sin(time * m.speed + m.phase) * 0.4f;
                    a = 0.5f + 0.5f * Mathf.Sin(time * 3f + m.phase);
                    break;
                case AmbientKind.Leaves:      // fall diagonally, swinging and spinning
                case AmbientKind.Snow:
                case AmbientKind.Ash:
                    p.y -= (kind == AmbientKind.Leaves ? 0.6f : 0.45f) * m.speed * Time.deltaTime;
                    p.x += (Mathf.Sin(time * 1.5f * m.speed + m.phase) * 0.6f + 0.25f) * Time.deltaTime;
                    if (kind == AmbientKind.Leaves) m.t.Rotate(0f, 0f, m.spin * Time.deltaTime);
                    a = 0.85f;
                    break;
            }

            // Wrap around inside the room.
            if (p.y > area.yMax) p.y = area.yMin;
            if (p.y < area.yMin) p.y = area.yMax;
            if (p.x > area.xMax) p.x = area.xMin;
            if (p.x < area.xMin) p.x = area.xMax;

            m.t.position = p;
            m.sr.color = new Color(color.r, color.g, color.b, color.a * a);
        }
    }
}
