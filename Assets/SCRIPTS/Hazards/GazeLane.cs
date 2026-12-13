using System.Collections;
using UnityEngine;

// Medusa's gaze lane (Stage 3): a line between two petrified statues. Every few seconds it glows (warning),
// then flashes - anyone still standing in it is PETRIFIED (can't move) for a moment. Step out of the lane!
public class GazeLane : MonoBehaviour
{
    public float interval = 6.5f;
    public float warnSeconds = 1.2f;
    public float stoneSeconds = 1.3f;
    public float halfWidth = 0.55f;

    private Vector2 a, b;
    private SpriteRenderer line;
    private float timer;

    public static GazeLane Create(Vector2 from, Vector2 to, System.Collections.Generic.List<GameObject> objects)
    {
        GameObject go = new GameObject("GazeLane");
        go.transform.position = (from + to) / 2f;
        GazeLane lane = go.AddComponent<GazeLane>();
        lane.a = from;
        lane.b = to;
        lane.timer = Random.Range(2.5f, 4.5f);

        Texture2D texture = new Texture2D(1, 8, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        for (int y = 0; y < 8; y++)
        {
            float edge = 1f - Mathf.Abs(y - 3.5f) / 4f;
            texture.SetPixel(0, y, new Color(1f, 0.95f, 0.5f, edge));
        }
        texture.Apply();
        lane.line = go.AddComponent<SpriteRenderer>();
        lane.line.sprite = Sprite.Create(texture, new Rect(0, 0, 1, 8), new Vector2(0.5f, 0.5f), 8f);
        lane.line.sortingOrder = -1;
        float length = Vector2.Distance(from, to);
        go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(to.y - from.y, to.x - from.x) * Mathf.Rad2Deg);
        go.transform.localScale = new Vector3(length * 8f, lane.halfWidth * 2f, 1f);
        lane.line.color = new Color(1f, 1f, 1f, 0f);
        objects?.Add(go);
        return lane;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = interval;
        StartCoroutine(Gaze());
    }

    private IEnumerator Gaze()
    {
        // Warning: the lane glows brighter and brighter.
        float t = 0f;
        while (t < warnSeconds)
        {
            float k = t / warnSeconds;
            line.color = new Color(1f, 1f, 1f, 0.15f + 0.45f * k * (0.6f + 0.4f * Mathf.Sin(t * 30f)));
            t += Time.deltaTime;
            yield return null;
        }

        // The gaze: a bright flash, then stone for whoever stands in it.
        line.color = new Color(1f, 1f, 0.85f, 1f);
        SkillEffects fx = WeaponSkill.Effects;
        if (fx != null)
        {
            EffectPlayer.Play(fx.thunderImpact, a, 0f, 0.6f, 24f, color: new Color(1f, 0.9f, 0.4f, 1f));
            EffectPlayer.Play(fx.thunderImpact, b, 0f, 0.6f, 24f, color: new Color(1f, 0.9f, 0.4f, 1f));
        }
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && DistanceToLane(player.transform.position) < halfWidth + 0.15f) StartCoroutine(Petrify(player));
        yield return new WaitForSeconds(0.25f);
        line.color = new Color(1f, 1f, 1f, 0f);
    }

    private IEnumerator Petrify(GameObject player)
    {
        // Through PlayerAilments (same as Medusa's own gaze): it greys you, restores you even if this lane is
        // destroyed mid-effect, and obeys the no-chain rule (the old direct version could leave you stuck).
        PlayerAilments ailments = PlayerAilments.On(player);
        ailments.Apply(Ailment.Stone, stoneSeconds, 0);
        yield break;
    }

    private float DistanceToLane(Vector2 p)
    {
        Vector2 ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return Vector2.Distance(p, a + ab * t);
    }
}
