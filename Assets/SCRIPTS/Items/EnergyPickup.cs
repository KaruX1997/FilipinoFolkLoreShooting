using UnityEngine;

// A blue bolt dropped by enemies. Walk over it to refill energy / mana.
// If your energy is already full it stays on the floor, so it isn't wasted.
public class EnergyPickup : MonoBehaviour
{
    public float value = 20f;

    private Collider2D player;

    // Trigger "stay" events stop when a still body falls asleep, so remember who is inside.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        player = other;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other == player) player = null;
    }

    void Update()
    {
        if (player == null) return;

        PlayerEnergy energy = player.GetComponent<PlayerEnergy>();
        if (energy == null || energy.currentEnergy >= energy.maxEnergy) return;

        energy.GainEnergy(value);
        GameAudio.Play(Sfx.Pickup, 0.6f, 1.25f);

        DamagePopup.ShowAbove(player.GetComponent<PlayerHealth>(), "+" + Mathf.RoundToInt(value), new Color(0.45f, 0.85f, 1f, 1f));

        Destroy(gameObject);
    }
}
