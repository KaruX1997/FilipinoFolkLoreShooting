using UnityEngine;

// Plays a pixel-art enemy's frame animations (idle / run / attack) from sprite sheets,
// and flips it to face where it's going. Put it on a child "Sprite" object of the enemy.
//
// - Idle vs Run comes from EnemyChase.IsAware (an enemy that hasn't noticed you stands still).
// - EnemyDamage (contact hit) and BossRangedAttack (shot) call PlayAttack().
// - EnemyHealth calls PlayHurt() (hurt frames, at most every hurtCooldown s, + red flash) and, on the
//   killing blow, SpawnCorpse() (a separate object plays the death frames, then fades out).
//   Monsters without hurt/death frames just flash / fade.
public class EnemySpriteAnimator : MonoBehaviour
{
    public Sprite[] idleFrames;
    public Sprite[] runFrames;
    public Sprite[] attackFrames;
    public Sprite[] hurtFrames;    // from the sheets' Hurt animation (Tools/monster_import.py)
    public Sprite[] deathFrames;   // from the sheets' Death / Dead animation
    public float framesPerSecond = 10f;
    [Tooltip("Hurt frames play at most this often, so a boss under fire isn't stun-locked in its hurt pose.")]
    public float hurtCooldown = 0.9f;
    public float attackDuration = 0.4f;

    [Header("Size in the world (ignores the enemy's own stretched scale)")]
    public float visualScale = 1f;
    // Babaylan's Anito (AnitoAlly) has no EnemyChase: it says itself whether it's walking.
    [HideInInspector] public bool allyMode, allyMoving;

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
        if (skillTimer > 0f) skillTimer -= Time.deltaTime;
        if (hurtAnimTimer > 0f) hurtAnimTimer -= Time.deltaTime;

        bool isMoving = allyMode ? allyMoving : chase != null && chase.enabled && (chase.IsAware || chase.IsWandering);
        Sprite[] wanted = skillTimer > 0f && HasFrames(skillFrames) ? skillFrames
                        : hurtAnimTimer > 0f && HasFrames(hurtFrames) ? hurtFrames
                        : attackTimer > 0f && HasFrames(attackFrames) ? attackFrames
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

    // A monster skill's cast pose (MonsterSkills): plays `frames` (or the attack frames) for `seconds`, over
    // everything else, at its own speed.
    public void PlaySkill(Sprite[] frames, float seconds, float fps, float faceX = 0f)
    {
        if (faceX < 0f) facingLeft = true;
        else if (faceX > 0f) facingLeft = false;
        skillFrames = HasFrames(frames) ? frames : attackFrames;
        skillTimer = seconds;
        skillFps = fps > 0f ? fps : framesPerSecond;
        currentFrames = null;
    }

    // Jump height for Leap skills (the picture rises, the feet / shadow stay).
    public void Hop(float height)
    {
        if (float.IsNaN(hopBaseY)) hopBaseY = transform.localPosition.y;
        Vector3 p = transform.localPosition;
        transform.localPosition = new Vector3(p.x, hopBaseY + height, p.z);
    }

    private Sprite[] skillFrames;
    private float skillTimer, skillFps;
    private float hopBaseY = float.NaN;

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

    private float hurtAnimTimer, nextHurtAnim;

    public void PlayHurt()
    {
        if (spriteRenderer == null) return;

        hurtTimer = hurtFlashDuration;
        spriteRenderer.color = hurtColor;

        // The real hurt pose, now and then (not on every hit).
        if (HasFrames(hurtFrames) && Time.time >= nextHurtAnim && framesPerSecond > 0f)
        {
            hurtAnimTimer = Mathf.Min(hurtFrames.Length / framesPerSecond, 0.4f);
            nextHurtAnim = Time.time + hurtCooldown;
            currentFrames = null;   // restart from the first hurt frame
        }
    }

    // The killing blow: leave a corpse that plays the death frames once, rests a moment and fades out.
    // It's a separate object (no Enemy tag, no collider), so the real enemy can be destroyed at once.
    public void SpawnCorpse()
    {
        if (spriteRenderer == null) return;
        GameObject corpse = new GameObject(transform.root.name + "_Corpse");
        corpse.transform.position = transform.position;
        corpse.transform.rotation = transform.rotation;
        corpse.transform.localScale = transform.lossyScale;
        SpriteRenderer sr = corpse.AddComponent<SpriteRenderer>();
        sr.sprite = spriteRenderer.sprite;
        sr.sharedMaterial = spriteRenderer.sharedMaterial;
        sr.sortingLayerID = spriteRenderer.sortingLayerID;
        sr.sortingOrder = 0;
        sr.color = normalColor;
        if (shadow != null)
        {
            SpriteRenderer sh = new GameObject("Shadow").AddComponent<SpriteRenderer>();
            sh.transform.SetParent(corpse.transform, true);
            sh.transform.position = shadow.transform.position;
            sh.transform.localScale = Vector3.Scale(shadow.transform.lossyScale, new Vector3(1f / corpse.transform.localScale.x, 1f / corpse.transform.localScale.y, 1f));
            sh.sprite = shadow.sprite;
            sh.sharedMaterial = shadow.sharedMaterial;
            sh.sortingOrder = -1;
            sh.color = shadow.color;
        }
        EnemyCorpse c = corpse.AddComponent<EnemyCorpse>();
        c.frames = deathFrames;
        c.fps = framesPerSecond;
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
        bool casting = skillTimer > 0f && currentFrames == skillFrames;
        float fps = casting ? skillFps : framesPerSecond;

        if (frameTimer >= 1f / fps)
        {
            frameTimer = 0f;
            // a cast pose holds its last frame instead of looping
            frameIndex = casting ? Mathf.Min(frameIndex + 1, currentFrames.Length - 1) : (frameIndex + 1) % currentFrames.Length;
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
