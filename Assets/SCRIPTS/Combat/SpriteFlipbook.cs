using UnityEngine;

// Loops a list of sprite frames on this object's SpriteRenderer — a tiny animation player
// for simple effects like a flickering fire bolt, without needing an Animator Controller.
public class SpriteFlipbook : MonoBehaviour
{
    public Sprite[] frames;
    public float framesPerSecond = 12f;

    private SpriteRenderer spriteRenderer;
    private float timer;
    private int frameIndex;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Pooled objects (bullets) get re-enabled instead of re-created, so restart here.
    void OnEnable()
    {
        timer = 0f;
        frameIndex = 0;
        ShowFrame();
    }

    void Update()
    {
        if (frames == null || frames.Length == 0 || framesPerSecond <= 0f) return;

        timer += Time.deltaTime;

        if (timer >= 1f / framesPerSecond)
        {
            timer = 0f;
            frameIndex = (frameIndex + 1) % frames.Length;
            ShowFrame();
        }
    }

    private void ShowFrame()
    {
        if (spriteRenderer != null && frames != null && frames.Length > 0)
        {
            spriteRenderer.sprite = frames[frameIndex];
        }
    }
}
