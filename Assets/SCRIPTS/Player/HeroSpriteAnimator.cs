using UnityEngine;

// Drives a pixel-art hero sprite (dragged in from an .aseprite file, which comes with its
// own auto-generated Animator) based on what the player is doing.
// Put this on the hero's sprite object, as a child of Player.
//
// - Idle / Run and left-right facing are worked out here every frame.
// - Gameplay scripts on the Player call PlayAttack(), PlaySkill() and PlayHurt().
//   Heroes without this component (e.g. Bagani's painted rig) simply ignore those calls.
//
// Two ways to animate:
// - Animator (the .aseprite heroes): states are played by name.
// - Frame animations (PNG strip heroes, e.g. the Babaylan girl): fill `frameAnimations`
//   with one entry per animation; the names work exactly like Animator state names.
public class HeroSpriteAnimator : MonoBehaviour
{
    [System.Serializable]
    public class FrameAnimation
    {
        public string name;
        public Sprite[] frames;
        public float framesPerSecond = 10f;
        public bool loop = true;
    }

    [Header("Animator state names (= the tag names inside the .aseprite file)")]
    public string idleState = "Idle";
    public string runState = "Run";
    public string attackState = "Shoot";
    public string skillState = "Shoot";

    [Header("How long attack / skill animations play before going back to Idle/Run")]
    public float attackDuration = 0.4f;
    public float skillDuration = 0.6f;

    [Header("Frame animations (only for heroes without an Animator)")]
    public FrameAnimation[] frameAnimations;

    [Header("Real hurt animation (optional; empty = only the red flash)")]
    public string hurtState = "";
    public float hurtDuration = 0.2f;

    [Header("Size in the world (ignores the Player's own stretched scale)")]
    public float visualScale = 1f;

    // The asset pack has no hurt animation, so getting hit tints the sprite instead.
    [Header("Hurt flash (placeholder)")]
    public Color hurtColor = new Color(1f, 0.3f, 0.3f, 1f);
    public float hurtFlashDuration = 0.15f;

    // Optional prop shown in the hero's hand (e.g. Babaylan's wand — the Monk sprite has
    // none). It's created as a child, so it flips and scales with the hero automatically.
    // It doesn't follow the hand frame-by-frame: tune heldWeaponOffset to sit near the hand.
    [Header("Held weapon (optional placeholder)")]
    public Sprite heldWeaponSprite;
    public Vector2 heldWeaponOffset = new Vector2(0.3f, 0.6f);
    public float heldWeaponAngle = -30f;
    public float heldWeaponScale = 1f;
    public int heldWeaponSortingOrder = 10;

    private Animator animator;
    private SpriteRenderer[] renderers;
    private Color[] originalColors;
    private PlayerShooter shooter;

    private string currentState;
    private float actionTimer;
    private float hurtTimer;
    private bool facingLeft;
    private bool loadingRun;

    private SpriteRenderer frameRenderer;
    private FrameAnimation currentFrames;
    private float frameClock;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        frameRenderer = GetComponent<SpriteRenderer>();
        if (frameRenderer == null) frameRenderer = GetComponentInChildren<SpriteRenderer>();
        shooter = GetComponentInParent<PlayerShooter>();

        CreateHeldWeapon();

        renderers = GetComponentsInChildren<SpriteRenderer>(true);
        originalColors = new Color[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
        {
            originalColors[i] = renderers[i].color;
        }
    }

    void Update()
    {
        // On the loading screen the hero just runs to the right.
        if (loadingRun)
        {
            PlayState(runState, false);
            return;
        }

        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        bool isMoving = input.sqrMagnitude > 0.01f;

        UpdateFacing(input);

        // An attack/skill animation plays out fully before Idle/Run takes over again.
        if (actionTimer > 0f)
        {
            actionTimer -= Time.deltaTime;
        }
        else
        {
            PlayState(isMoving ? runState : idleState, false);
        }

        if (hurtTimer > 0f)
        {
            hurtTimer -= Time.deltaTime;

            if (hurtTimer <= 0f)
            {
                SetTint(false);
            }
        }

        AdvanceFrames();
    }

    // Steps the current frame animation (frame-animation heroes only). On the loading
    // screen the game clock is stopped, so the real clock is used there.
    private void AdvanceFrames()
    {
        if (currentFrames == null || currentFrames.frames == null || currentFrames.frames.Length == 0) return;
        if (frameRenderer == null) return;

        frameClock += loadingRun ? Time.unscaledDeltaTime : Time.deltaTime;

        int count = currentFrames.frames.Length;
        int index = Mathf.FloorToInt(frameClock * Mathf.Max(0.1f, currentFrames.framesPerSecond));
        index = currentFrames.loop ? index % count : Mathf.Min(index, count - 1);

        frameRenderer.sprite = currentFrames.frames[index];
    }

    void LateUpdate()
    {
        // Undo the Player's non-uniform scale so the pixel art isn't squashed, and flip
        // horizontally to face left (the sprites are drawn facing right).
        Vector3 parentScale = transform.parent != null ? transform.parent.lossyScale : Vector3.one;
        float scaleX = visualScale / parentScale.x;
        float scaleY = visualScale / parentScale.y;

        transform.localScale = new Vector3(facingLeft ? -scaleX : scaleX, scaleY, 1f);
    }

    public void PlayAttack()
    {
        PlayAction(attackState, attackDuration);
    }

    public void PlaySkill()
    {
        PlayAction(skillState, skillDuration);
    }

    public void PlayHurt()
    {
        hurtTimer = hurtFlashDuration;
        SetTint(true);

        // Don't cut an attack short; otherwise show the real hurt pose if there is one.
        if (!string.IsNullOrEmpty(hurtState) && actionTimer <= 0f)
        {
            PlayAction(hurtState, hurtDuration);
        }
    }

    // Called by RoomIntro: run on the spot while the game clock is stopped.
    public void SetLoadingRun(bool on)
    {
        loadingRun = on;
        actionTimer = 0f;
        if (on) facingLeft = false;
        if (animator != null) animator.updateMode = on ? AnimatorUpdateMode.UnscaledTime : AnimatorUpdateMode.Normal;
    }

    // Plays any animation (by .aseprite tag name) for `duration` seconds, e.g. the
    // Warrior's "Attack 2" for Bagani's special slash or "Guard" while shielded.
    public void PlayCustom(string stateName, float duration)
    {
        PlayAction(stateName, duration);
    }

    private void PlayAction(string stateName, float duration)
    {
        if (PlayState(stateName, true))
        {
            actionTimer = duration;
        }
    }

    // Face the aim direction (same direction bullets go), falling back to movement input.
    private void UpdateFacing(Vector2 input)
    {
        // Bagani has no active shooter (he uses MeleeAttack), so he faces where he walks.
        float x = shooter != null && shooter.enabled ? shooter.AimDirection.x : input.x;

        if (x < -0.01f) facingLeft = true;
        else if (x > 0.01f) facingLeft = false;
    }

    // restart = true replays the animation from frame 0 even if it's already playing
    // (e.g. firing twice in a row). Returns false if the Animator has no such state.
    private bool PlayState(string stateName, bool restart)
    {
        if (string.IsNullOrEmpty(stateName)) return false;
        if (animator == null) return PlayFrames(stateName, restart);
        if (!restart && stateName == currentState) return true;

        int hash = Animator.StringToHash(stateName);

        if (!animator.HasState(0, hash))
        {
            // Some .aseprite tags carry a trailing space (the Archer's is "Run ").
            hash = Animator.StringToHash(stateName + " ");

            if (!animator.HasState(0, hash))
            {
                Debug.LogWarning($"{name}: no animation state called '{stateName}'. Check the state names on HeroSpriteAnimator.", this);
                currentState = stateName; // don't spam the warning every frame
                return false;
            }
        }

        animator.Play(hash, 0, 0f);
        currentState = stateName;
        return true;
    }

    private bool PlayFrames(string stateName, bool restart)
    {
        if (!restart && stateName == currentState) return currentFrames != null;

        currentState = stateName;
        FrameAnimation found = null;

        if (frameAnimations != null)
        {
            foreach (FrameAnimation anim in frameAnimations)
            {
                if (anim != null && anim.name == stateName) { found = anim; break; }
            }
        }

        if (found == null)
        {
            Debug.LogWarning($"{name}: no frame animation called '{stateName}'. Check frameAnimations on HeroSpriteAnimator.", this);
            return false;
        }

        currentFrames = found;
        frameClock = 0f;
        AdvanceFrames();
        return true;
    }

    private void CreateHeldWeapon()
    {
        if (heldWeaponSprite == null) return;

        GameObject prop = new GameObject("HeldWeapon");
        prop.transform.SetParent(transform, false);
        prop.transform.localPosition = heldWeaponOffset;
        prop.transform.localRotation = Quaternion.Euler(0f, 0f, heldWeaponAngle);
        prop.transform.localScale = Vector3.one * heldWeaponScale;

        SpriteRenderer propRenderer = prop.AddComponent<SpriteRenderer>();
        propRenderer.sprite = heldWeaponSprite;
        propRenderer.sortingOrder = heldWeaponSortingOrder;
    }

    private void SetTint(bool hurt)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
            {
                renderers[i].color = hurt ? hurtColor : originalColors[i];
            }
        }
    }
}
