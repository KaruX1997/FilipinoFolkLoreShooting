using UnityEngine;

// What's left of a beaten monster (EnemySpriteAnimator.SpawnCorpse): plays its death frames once, lies there
// a moment, then fades out and removes itself. Without death frames it just sinks and fades.
public class EnemyCorpse : MonoBehaviour
{
    public Sprite[] frames;
    public float fps = 10f;
    public float rest = 0.7f;
    public float fade = 0.6f;

    private SpriteRenderer sr;
    private SpriteRenderer[] all;
    private float age;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        all = GetComponentsInChildren<SpriteRenderer>();
        if (frames != null && frames.Length > 0 && sr != null) sr.sprite = frames[0];
    }

    void Update()
    {
        age += Time.deltaTime;
        bool hasFrames = frames != null && frames.Length > 0 && fps > 0f;
        float playTime = hasFrames ? frames.Length / fps : 0.15f;
        if (hasFrames && sr != null) sr.sprite = frames[Mathf.Min(frames.Length - 1, Mathf.FloorToInt(age * fps))];

        float fadeStart = playTime + rest;
        if (age > fadeStart)
        {
            float k = Mathf.Clamp01(1f - (age - fadeStart) / fade);
            foreach (SpriteRenderer r in all)
            {
                if (r == null) continue;
                Color c = r.color;
                c.a = Mathf.Min(c.a, k * (r == sr ? 1f : 0.5f));
                r.color = c;
            }
            if (!hasFrames) transform.position += Vector3.down * 0.4f * Time.deltaTime;
            if (k <= 0f) Destroy(gameObject);
        }
    }
}
