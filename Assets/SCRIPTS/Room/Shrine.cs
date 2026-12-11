using UnityEngine;

// Shrine (Dambana) room placeholder: touching it heals the player to full, once.
// Later step: choose between "heal to full" and "lose 2 HP for a Rare buff".
public class Shrine : MonoBehaviour
{
    public Color usedColor = new Color(0.45f, 0.45f, 0.5f, 1f);

    private bool used;

    // Called after the player heals here (the Shop room uses it: heal OR buy).
    public System.Action onUsed;

    // Turns the shrine off without healing (e.g. the player chose to buy instead).
    public void Close()
    {
        if (used) return;
        used = true;
        foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>()) sr.color = usedColor;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used || !other.CompareTag("Player")) return;

        PlayerHealth health = other.GetComponent<PlayerHealth>();
        if (health == null) return;

        used = true;
        health.Heal(health.maxHealth);

        foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>())
        {
            sr.color = usedColor;
        }

        onUsed?.Invoke();
    }
}
