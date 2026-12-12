using UnityEngine;

// Plays a list of sprite frames once at a spot, then removes itself (slashes, explosions).
public class EffectPlayer : MonoBehaviour
{
    private Sprite[] frames;
    private float framesPerSecond;
    private SpriteRenderer spriteRenderer;
    private float timer;

    public static void Play(Sprite[] frames, Vector3 position, float angle, float scale, float fps = 24f,
                            bool flipY = false, Color? color = null)
    {
        if (frames == null || frames.Length == 0) return;

        GameObject effect = new GameObject("Effect");
        effect.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, angle));
        effect.transform.localScale = new Vector3(scale, flipY ? -scale : scale, 1f);

        EffectPlayer player = effect.AddComponent<EffectPlayer>();
        player.frames = frames;
        player.framesPerSecond = fps;
        player.spriteRenderer = effect.AddComponent<SpriteRenderer>();
        player.spriteRenderer.sortingOrder = 6;
        player.spriteRenderer.sprite = frames[0];
        if (color.HasValue) player.spriteRenderer.color = color.Value;

        // Stays bright in dark stages.
        RoomManager rooms = FindAnyObjectByType<RoomManager>();
        if (rooms != null && rooms.glowMaterial != null) player.spriteRenderer.sharedMaterial = rooms.glowMaterial;
    }

    void Update()
    {
        timer += Time.deltaTime;
        int frame = Mathf.FloorToInt(timer * framesPerSecond);
        if (frame >= frames.Length)
        {
            Destroy(gameObject);
            return;
        }
        spriteRenderer.sprite = frames[frame];
    }
}
