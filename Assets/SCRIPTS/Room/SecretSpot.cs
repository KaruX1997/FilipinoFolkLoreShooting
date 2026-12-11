using UnityEngine;

// Sprites for the secret (on RoomManager, Inspector: "Secrets").
[System.Serializable]
public class SecretSettings
{
    public Sprite baleteTree;
    public Sprite hiddenStone;
    public Sprite bush;
    public Sprite sparkle;
}

// The stage's hidden secret. It looks like normal decoration with a faint sparkle every
// few seconds. Trigger it and a TREASURE portal is added to the choices once the room
// is cleared. Three kinds (picked at random):
//   BaleteTree  - hit it 3 times (shot or sword). Balete trees are spirit homes in folklore.
//   HiddenStone - step on it.
//   Bush        - walk into it.
public class SecretSpot : MonoBehaviour
{
    public enum Kind { BaleteTree, HiddenStone, Bush }

    public Kind kind;
    public int hitsNeeded = 3;
    public SpriteRenderer sparkle;
    public float sparkleEvery = 3f;
    public Color foundColor = new Color(1f, 0.85f, 0.4f, 1f);

    private RoomManager roomManager;
    private SpriteRenderer body;
    private bool found;
    private float sparkleTimer;

    // Only the tree soaks up shots; bullets fly straight past stones and bushes.
    public bool WantsHits => !found && kind == Kind.BaleteTree;

    public void Setup(RoomManager manager, Kind secretKind, SpriteRenderer sparkleRenderer)
    {
        roomManager = manager;
        kind = secretKind;
        sparkle = sparkleRenderer;
        body = GetComponent<SpriteRenderer>();
        sparkleTimer = Random.Range(0f, sparkleEvery);
    }

    void Update()
    {
        if (sparkle == null) return;

        if (found)
        {
            // Found: steady pulsing glow.
            sparkle.enabled = true;
            sparkle.transform.localScale = Vector3.one * (1f + Mathf.Sin(Time.time * 6f) * 0.25f);
            return;
        }

        // Hidden: a quick twinkle every few seconds, easy to miss in a fight.
        sparkleTimer += Time.deltaTime;
        float t = sparkleTimer % sparkleEvery;
        sparkle.enabled = t < 0.35f;
        sparkle.transform.localScale = Vector3.one * (0.6f + t * 1.5f);
    }

    // Called by Bullet and MeleeAttack.
    public void Hit()
    {
        if (!WantsHits) return;

        hitsNeeded--;
        if (body != null) body.color = Color.Lerp(body.color, foundColor, 0.35f);
        if (hitsNeeded <= 0) Reveal();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (found || kind == Kind.BaleteTree || !other.CompareTag("Player")) return;
        Reveal();
    }

    private void Reveal()
    {
        if (found) return;
        found = true;

        if (body != null) body.color = foundColor;
        if (roomManager != null) roomManager.SecretFound(transform.position);
    }
}
