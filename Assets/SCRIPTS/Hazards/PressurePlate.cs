using System.Collections;
using UnityEngine;

// Pressure plate (Stage 3 ruins): step on it and the side walls shoot a volley of darts along its row.
// A short click + warning first, then it rests before it can fire again.
public class PressurePlate : MonoBehaviour
{
    public static Sprite DartSprite;          // RoomManager hands over the trap arrow sprite
    public static Material DartMaterial;

    public float warnSeconds = 0.35f;
    public float rest = 2.5f;
    public int damage = 10;
    public float dartSpeed = 9f;

    [HideInInspector] public float leftWall, rightWall;   // x of the room's inner walls
    private float cooldown;
    private SpriteRenderer[] renderers;

    void Start() { renderers = GetComponentsInChildren<SpriteRenderer>(); }

    void Update() { if (cooldown > 0f) cooldown -= Time.deltaTime; }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (cooldown > 0f || !other.CompareTag("Player")) return;
        cooldown = rest;
        StartCoroutine(Volley());
    }

    private IEnumerator Volley()
    {
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = new Color(1f, 0.55f, 0.45f, 1f);
        transform.position += Vector3.down * 0.05f;          // the plate sinks a little
        CameraFollow.Shake(0.05f, 0.1f);
        yield return new WaitForSeconds(warnSeconds);

        float y = transform.position.y + 0.3f;
        float range = rightWall - leftWall;
        for (int i = -1; i <= 1; i++)
        {
            Shoot(new Vector3(leftWall, y + i * 0.55f, 0f), 0f, range);
            Shoot(new Vector3(rightWall, y + i * 0.55f + 0.27f, 0f), 180f, range);
        }
        yield return new WaitForSeconds(0.4f);
        transform.position += Vector3.up * 0.05f;
        foreach (SpriteRenderer sr in renderers) if (sr != null) sr.color = Color.white;
    }

    private void Shoot(Vector3 from, float angle, float range)
    {
        GameObject dart = new GameObject("Dart");
        dart.transform.SetPositionAndRotation(from, Quaternion.Euler(0f, 0f, angle));
        SpriteRenderer sr = dart.AddComponent<SpriteRenderer>();
        sr.sprite = DartSprite;
        sr.sortingOrder = 2;
        if (DartMaterial != null) sr.sharedMaterial = DartMaterial;
        CircleCollider2D hitbox = dart.AddComponent<CircleCollider2D>();
        hitbox.isTrigger = true;
        hitbox.radius = 0.2f;
        TrapArrow flight = dart.AddComponent<TrapArrow>();
        flight.speed = dartSpeed;
        flight.range = range;
        flight.damage = damage;
    }
}
