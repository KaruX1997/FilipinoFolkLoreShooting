using UnityEngine;

// Floor spikes that cycle: hidden -> warning (tips peek out) -> up (hurts) -> hidden ...
// startDelay lets a row of spikes rise one after another like a wave.
public class SpikeTrap : MonoBehaviour
{
    public Sprite downSprite;
    public Sprite warnSprite;
    public Sprite upSprite;
    public float hiddenTime = 2f;
    public float warnTime = 0.6f;
    public float upTime = 1.2f;
    public float startDelay = 0f;
    public int damage = 10;   // player HP is on a x10 scale (heroes 100-150)

    private SpriteRenderer spriteRenderer;
    private int phase;          // 0 hidden, 1 warning, 2 up
    private float phaseTimer;
    private PlayerHealth playerInside;
    private bool hitThisCycle;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        phaseTimer = -startDelay;
        SetPhase(0);
    }

    void Update()
    {
        phaseTimer += Time.deltaTime;

        float duration = phase == 0 ? hiddenTime : phase == 1 ? warnTime : upTime;
        if (phaseTimer >= duration)
        {
            phaseTimer = 0f;
            SetPhase((phase + 1) % 3);
        }

        if (phase == 2 && playerInside != null && !hitThisCycle)
        {
            hitThisCycle = true;
            playerInside.TakeDamage(HazardPower.Scale(damage), Element.Earth);
        }
    }

    private void SetPhase(int newPhase)
    {
        phase = newPhase;
        if (phase == 2) hitThisCycle = false;

        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = phase == 0 ? downSprite : phase == 1 ? warnSprite : upSprite;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInside = other.GetComponent<PlayerHealth>();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInside = null;
    }
}
