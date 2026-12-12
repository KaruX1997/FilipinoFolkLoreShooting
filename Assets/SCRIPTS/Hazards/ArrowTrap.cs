using UnityEngine;

// A wall turret that shoots an arrow straight ahead (its local right) every fireInterval.
// Its red eye flashes for warnTime first, so the player can see it coming.
public class ArrowTrap : MonoBehaviour
{
    public Sprite arrowSprite;
    public Material arrowMaterial;
    public float fireInterval = 1.8f;
    public float warnTime = 0.5f;
    public float startDelay = 0f;
    public float arrowSpeed = 7f;
    public float arrowRange = 10f;
    public int damage = 10;   // player HP is on a x10 scale (heroes 100-150)
    public Color warnColor = new Color(1f, 0.35f, 0.35f, 1f);

    private SpriteRenderer spriteRenderer;
    private float timer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        timer = -startDelay;
    }

    void Update()
    {
        timer += Time.deltaTime;

        bool warning = timer >= fireInterval - warnTime;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = warning && Mathf.Repeat(timer * 10f, 1f) < 0.5f ? warnColor : Color.white;
        }

        if (timer >= fireInterval)
        {
            timer = 0f;
            Fire();
        }
    }

    private void Fire()
    {
        GameObject arrow = new GameObject("TrapArrow");
        arrow.transform.SetPositionAndRotation(transform.position + transform.right * 0.6f, transform.rotation);

        SpriteRenderer sr = arrow.AddComponent<SpriteRenderer>();
        sr.sprite = arrowSprite;
        sr.sortingOrder = 2;
        if (arrowMaterial != null) sr.sharedMaterial = arrowMaterial;

        CircleCollider2D hitbox = arrow.AddComponent<CircleCollider2D>();
        hitbox.isTrigger = true;
        hitbox.radius = 0.2f;

        TrapArrow flight = arrow.AddComponent<TrapArrow>();
        flight.speed = arrowSpeed;
        flight.range = arrowRange;
        flight.damage = damage;
    }
}
