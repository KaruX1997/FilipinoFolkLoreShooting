using UnityEngine;

// A harmless villager in a stage's start camp: strolls around a small area, stops to rest
// or work (chop / hammer), and faces where it walks. Purely for atmosphere.
public class Villager : MonoBehaviour
{
    public Sprite[] idleFrames;
    public Sprite[] walkFrames;
    public Sprite[] workFrames;   // optional: plays sometimes instead of idle
    public float speed = 1.1f;
    public float framesPerSecond = 9f;
    public Rect area;             // world rect it stays in

    private SpriteRenderer sr;
    private Vector2 goal;
    private float waitTimer;
    private Sprite[] frames;
    private float frameClock;
    private bool working;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sortingOrder = 0;
        sr.spriteSortPoint = SpriteSortPoint.Pivot;   // sorted at the feet (pivot), like everything standing
        DepthSort.Shadow(transform, 0.7f, 0.3f);
        goal = transform.position;
        waitTimer = Random.Range(0.5f, 3f);
        frameClock = Random.Range(0f, 1f);
    }

    void Update()
    {
        Vector2 here = transform.position;
        bool walking = waitTimer <= 0f && Vector2.Distance(here, goal) > 0.05f;

        if (walking)
        {
            Vector2 next = Vector2.MoveTowards(here, goal, speed * Time.deltaTime);
            if (Mathf.Abs(next.x - here.x) > 0.0005f) sr.flipX = next.x < here.x;
            transform.position = next;

            if (Vector2.Distance(next, goal) <= 0.05f)
            {
                waitTimer = Random.Range(1.5f, 4.5f);
                working = workFrames != null && workFrames.Length > 0 && Random.value < 0.4f;
            }
        }
        else if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                goal = new Vector2(Random.Range(area.xMin, area.xMax), Random.Range(area.yMin, area.yMax));
                working = false;
            }
        }

        Sprite[] wanted = walking ? walkFrames : working ? workFrames : idleFrames;
        if (wanted != frames) { frames = wanted; frameClock = 0f; }

        if (frames != null && frames.Length > 0)
        {
            frameClock += Time.deltaTime;
            sr.sprite = frames[Mathf.FloorToInt(frameClock * framesPerSecond) % frames.Length];
        }
    }
}
