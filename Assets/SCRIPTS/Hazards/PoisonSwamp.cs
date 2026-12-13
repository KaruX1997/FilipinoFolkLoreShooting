using UnityEngine;

// A poison puddle: hurts the player every tickInterval while they stand in it and slows
// them down. Babaylan (the healer) is immune, as in the design doc.
public class PoisonSwamp : MonoBehaviour
{
    public int damage = 10;   // player HP is on a x10 scale (heroes 100-150)
    public float tickInterval = 1f;
    [Range(0.1f, 1f)] public float slowMultiplier = 0.7f;

    private PlayerHealth playerHealth;
    private PlayerController playerController;
    private float tickTimer;

    void Update()
    {
        if (playerHealth == null) return;

        tickTimer += Time.deltaTime;
        if (tickTimer >= tickInterval)
        {
            tickTimer = 0f;
            playerHealth.TakeDamage(HazardPower.Scale(damage), Element.Poison);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || IsImmune(other.gameObject)) return;

        playerHealth = other.GetComponent<PlayerHealth>();
        playerController = other.GetComponent<PlayerController>();
        tickTimer = 0f;
        if (playerController != null) playerController.speedMultiplier = slowMultiplier;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (playerController != null) playerController.speedMultiplier = 1f;
        playerHealth = null;
        playerController = null;
    }

    void OnDestroy()
    {
        if (playerController != null) playerController.speedMultiplier = 1f;
    }

    private static bool IsImmune(GameObject player)
    {
        BabaylanSkill babaylan = player.GetComponent<BabaylanSkill>();
        return babaylan != null && babaylan.enabled;
    }
}
