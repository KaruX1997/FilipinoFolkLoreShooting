using UnityEngine;

// An ash geyser (Stage 5): a smoking crater that rumbles, then blows a cloud of hot ash for a moment.
// Inside the cloud the hero is slowed and singed. A WIND hit blows the cloud away at once.
public class AshGeyser : MonoBehaviour, IFieldTarget
{
    public float interval = 5f;
    public float rumble = 0.7f;
    public float cloudSeconds = 2.2f;
    public float radius = 1.35f;
    public int damage = 8;    // was 3 (2026-12-13: hazards too soft)

    private float timer, cloudLeft, hurtTimer, puffTimer;
    private bool slowing;
    private SpriteRenderer cloud;
    private PlayerController slowed;

    public static AshGeyser Create(Vector3 at, System.Collections.Generic.List<GameObject> objects)
    {
        GameObject go = new GameObject("AshGeyser");
        go.transform.position = at;
        SpriteRenderer crater = go.AddComponent<SpriteRenderer>();
        crater.sprite = Disc(new Color(0.12f, 0.09f, 0.08f, 1f), new Color(0.35f, 0.22f, 0.16f, 1f), new Color(1f, 0.45f, 0.15f, 1f));
        crater.sortingOrder = -1;
        go.transform.localScale = new Vector3(1.1f, 0.75f, 1f);

        AshGeyser geyser = go.AddComponent<AshGeyser>();
        geyser.timer = Random.Range(1f, geyser.interval);
        BoxCollider2D box = go.AddComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = new Vector2(0.9f, 0.9f);

        GameObject c = new GameObject("AshCloud");
        c.transform.SetParent(go.transform, false);
        c.transform.localPosition = new Vector3(0f, 0.6f, 0f);
        c.transform.localScale = new Vector3(geyser.radius * 2f / 1.1f, geyser.radius * 1.6f / 0.75f, 1f);
        geyser.cloud = c.AddComponent<SpriteRenderer>();
        geyser.cloud.sprite = Disc(new Color(0.35f, 0.32f, 0.3f, 0.75f), new Color(0.5f, 0.47f, 0.44f, 0.55f), new Color(0.62f, 0.58f, 0.55f, 0.3f));
        geyser.cloud.sortingOrder = 7;
        geyser.cloud.enabled = false;
        objects?.Add(go);
        return geyser;
    }

    void Update()
    {
        SkillEffects fx = WeaponSkill.Effects;
        if (cloudLeft > 0f)
        {
            cloudLeft -= Time.deltaTime;
            cloud.color = new Color(1f, 1f, 1f, Mathf.Clamp01(cloudLeft / 0.6f));
            puffTimer -= Time.deltaTime;
            if (puffTimer <= 0f && fx != null)
            {
                puffTimer = 0.25f;
                EffectPlayer.Play(Random.value < 0.5f ? fx.dust : fx.dust2,
                                  transform.position + (Vector3)(Random.insideUnitCircle * radius * 0.7f) + new Vector3(0f, 0.6f, 0f),
                                  0f, 1.6f, 12f, color: new Color(0.55f, 0.5f, 0.48f, 0.9f));
            }
            HurtInside();
            if (cloudLeft <= 0f) EndCloud();
            return;
        }

        timer -= Time.deltaTime;
        if (timer < rumble && fx != null && Random.value < 0.08f)
            EffectPlayer.Play(fx.dust, transform.position, 0f, 0.8f, 14f, color: new Color(0.45f, 0.4f, 0.38f, 1f));
        if (timer <= 0f)
        {
            timer = interval;
            cloudLeft = cloudSeconds;
            cloud.enabled = true;
            if (fx != null) EffectPlayer.Play(fx.pixelBoom, transform.position + new Vector3(0f, 0.3f, 0f), 0f, 1.2f, 16f,
                                              color: new Color(0.6f, 0.55f, 0.5f, 1f));
        }
    }

    private void HurtInside()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;
        Vector2 d = (Vector2)player.transform.position - ((Vector2)transform.position + new Vector2(0f, 0.3f));
        bool inside = d.x * d.x + d.y * d.y * 1.6f < radius * radius;
        PlayerController controller = player.GetComponent<PlayerController>();
        if (inside && controller != null && controller.speedMultiplier > 0.6f)
        {
            controller.speedMultiplier = 0.6f;
            slowed = controller;
            slowing = true;
        }
        else if (!inside) Release();

        hurtTimer -= Time.deltaTime;
        if (inside && hurtTimer <= 0f)
        {
            hurtTimer = 0.5f;
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (health != null) health.TakeDamage(HazardPower.Scale(damage), Element.Fire);
        }
    }

    private void Release()
    {
        if (slowing && slowed != null && Mathf.Approximately(slowed.speedMultiplier, 0.6f)) slowed.speedMultiplier = 1f;
        slowing = false;
    }

    private void EndCloud()
    {
        cloudLeft = 0f;
        cloud.enabled = false;
        Release();
    }

    void OnDestroy() { Release(); }

    public void HitBy(Element element)
    {
        if (element != Element.Wind || cloudLeft <= 0f) return;
        EndCloud();
        PlayerHealth hero = FindAnyObjectByType<PlayerHealth>();
        if (hero != null) DamagePopup.ShowAbove(hero, "BLOWN AWAY!", new Color(0.8f, 1f, 0.7f, 1f));
    }

    // A round pixel disc: dark middle, mid ring, bright rim.
    private static Sprite Disc(Color middle, Color ring, Color rim)
    {
        const int n = 24;
        Texture2D t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Point;
        float c = (n - 1) / 2f;
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float r = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / (n / 2f);
            Color col = r < 0.55f ? middle : r < 0.85f ? ring : r < 1f ? rim : new Color(0, 0, 0, 0);
            t.SetPixel(x, y, col);
        }
        t.Apply();
        return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
    }
}
