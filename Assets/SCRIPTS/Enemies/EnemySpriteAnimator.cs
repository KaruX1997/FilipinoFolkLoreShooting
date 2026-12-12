using UnityEngine;

// Plays a pixel-art enemy's frame animations (idle / run / attack) from sprite sheets,
// and flips it to face where it's going. Put it on a child "Sprite" object of the enemy.
//
// - Idle vs Run comes from EnemyChase.IsAware (an enemy that hasn't noticed you stands still).
// - EnemyDamage (contact hit) and BossRangedAttack (shot) call PlayAttack().
// - EnemyHealth calls PlayHurt() — the pack has no hurt animation, so it flashes red.
public class EnemySpriteAnimator : MonoBehaviour
{
    public Sprite[] idleFrames;
    public Sprite[] runFrames;
    public Sprite[] attackFrames;
    public float framesPerSecond = 10f;
    public float attackDuration = 0.4f;

    [Header("Size in the world (ignores the enemy's own stretched scale)")]
    public float visualScale = 1f;

    [Header("Hurt flash (placeholder)")]
    public Color hurtColor = new Color(1f, 0.35f, 0.35f, 1f);
    public float hurtFlashDuration = 0.12f;

    private SpriteRenderer spriteRenderer;
    private EnemyChase chase;
    private Color normalColor;

    private Sprite[] currentFrames;
    private int frameIndex;
    private float frameTimer;
    private float attackTimer;
    private float hurtTimer;
    private bool facingLeft;
    private Vector3 lastPosition;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        chase = GetComponentInParent<EnemyChase>();
        normalColor = spriteRenderer != null ? spriteRenderer.color : Color.white;
        lastPosition = transform.position;
        StandOnFeet();
    }

    // Depth + grounding: the sprite moves under a "Feet" point at the bottom of the body
    // (sorted there, so monsters walk behind trees and in front of them), with a soft shadow.
    private void StandOnFeet()
    {
        Transform root = transform.parent;
        if (root == null || root.name == "Feet") return;
        BoxCollider2D box = root.GetComponent<BoxCollider2D>();
        float feetY = box != null ? box.offset.y - box.size.y / 2f : 0f;
        Transform feet = DepthSort.MakeFeet(root, transform, feetY);
        float width = box != null ? box.size.x * Mathf.Abs(root.lossyScale.x) * 1.15f : 0.8f * visualScale;
        shadow = DepthSort.Shadow(feet, Mathf.Clamp(width, 0.5f, 4f));
        feetOffset = feetY;
        scaleAtSpawn = visualScale;
    }

    private SpriteRenderer shadow;
    private float feetOffset, scaleAtSpawn = 1f;

    // Elites are drawn bigger right after they spawn (visualScale x1.5): grow upward from the feet, not
    // from the middle, and widen the shadow to match.
    void Start()
    {
        if (shadow == null || scaleAtSpawn <= 0f || Mathf.Approximately(visualScale, scaleAtSpawn)) return;
        float k = visualScale / scaleAtSpawn;
        Vector3 p = transform.localPosition;
        transform.localPosition = new Vector3(p.x, -feetOffset * k, p.z);
        Vector3 s = shadow.transform.localScale;
        shadow.transform.localScale = new Vector3(s.x * k, s.y * k, 1f);
    }

    void Update()
    {
        // Face the direction the enemy actually moved this frame.
        float movedX = transform.position.x - lastPosition.x;
        lastPosition = transform.position;

        if (movedX < -0.001f) facingLeft = true;
        else if (movedX > 0.001f) facingLeft = false;

        if (attackTimer > 0f) attackTimer -= Time.deltaTime;

        bool isMoving = chase != null && chase.enabled && (chase.IsAware || chase.IsWandering);
        Sprite[] wanted = attackTimer > 0f && HasFrames(attackFrames) ? attackFrames
                        : isMoving && HasFrames(runFrames) ? runFrames
                        : idleFrames;

        SetFrames(wanted);
        StepAnimation();

        if (hurtTimer > 0f)
        {
            hurtTimer -= Time.deltaTime;

            if (hurtTimer <= 0f && spriteRenderer != null)
            {
                spriteRenderer.color = normalColor;
            }
        }
    }

    void LateUpdate()
    {
        // Undo the parent's non-uniform scale so the pixel art isn't squashed, and flip
        // horizontally to face left (the sheets are drawn facing right).
        Vector3 parentScale = transform.parent != null ? transform.parent.lossyScale : Vector3.one;
        float scaleX = visualScale / parentScale.x;
        float scaleY = visualScale / parentScale.y;

        transform.localScale = new Vector3(facingLeft ? -scaleX : scaleX, scaleY, 1f);
    }

    // faceX: optional horizontal direction of the target, so the attack faces it.
    public void PlayAttack(float faceX = 0f)
    {
        if (faceX < 0f) facingLeft = true;
        else if (faceX > 0f) facingLeft = false;

        attackTimer = attackDuration;
        currentFrames = null; // restart the attack from its first frame
    }

    // The color the enemy normally has (status effects restore it when they wear off).
    public Color NormalTint => normalColor;

    // Changes the enemy's normal color (used for Elite enemies); the hurt flash returns to it.
    public void SetTint(Color tint)
    {
        normalColor = tint;
        if (spriteRenderer != null && hurtTimer <= 0f) spriteRenderer.color = tint;
    }

    public void PlayHurt()
    {
        if (spriteRenderer == null) return;

        hurtTimer = hurtFlashDuration;
        spriteRenderer.color = hurtColor;
    }

    private void SetFrames(Sprite[] frames)
    {
        if (frames == currentFrames) return;

        currentFrames = frames;
        frameIndex = 0;
        frameTimer = 0f;
        ShowFrame();
    }

    private void StepAnimation()
    {
        if (!HasFrames(currentFrames) || framesPerSecond <= 0f) return;

        frameTimer += Time.deltaTime;

        if (frameTimer >= 1f / framesPerSecond)
        {
            frameTimer = 0f;
            frameIndex = (frameIndex + 1) % currentFrames.Length;
            ShowFrame();
        }
    }

    private void ShowFrame()
    {
        if (spriteRenderer != null && HasFrames(currentFrames))
        {
            spriteRenderer.sprite = currentFrames[frameIndex];
        }
    }

    private static bool HasFrames(Sprite[] frames)
    {
        return frames != null && frames.Length > 0;
    }
}
