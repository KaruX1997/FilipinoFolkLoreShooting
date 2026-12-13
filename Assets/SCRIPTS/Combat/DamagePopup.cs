using UnityEngine;
using TMPro;

// A floating "-N" number that rises and fades, then destroys itself. Whoever just took
// damage (PlayerHealth, EnemyHealth, PetBear) spawns one of these directly at the moment
// TakeDamage() runs, so the number always matches the real-time hit.
public class DamagePopup : MonoBehaviour
{
    public TextMeshProUGUI label;
    public float riseSpeed = 1f;
    public float lifetime = 0.8f;

    private float timer;
    private Color baseColor;

    public void Show(int amount, Color color)
    {
        baseColor = color;

        if (label != null)
        {
            label.text = "-" + amount;
            label.color = color;
        }
    }

    // Shows a word instead of a number (e.g. "BLOCK").
    public void ShowText(string text, Color color)
    {
        baseColor = color;

        if (label != null)
        {
            label.text = text;
            label.color = color;
        }
    }

    // Floating text above the player (picking up energy, drinking a potion...).
    public static void ShowAbove(PlayerHealth player, string text, Color color)
    {
        if (player == null || player.damagePopupPrefab == null) return;

        GameObject popup = Instantiate(player.damagePopupPrefab, player.transform.position, Quaternion.identity);
        popup.GetComponent<DamagePopup>().ShowText(text, color);
    }

    // Floating text at a spot (a boss calling out its skill name).
    public static void ShowAt(GameObject prefab, Vector3 position, string text, Color color)
    {
        if (prefab == null) return;
        GameObject popup = Instantiate(prefab, position, Quaternion.identity);
        DamagePopup p = popup.GetComponent<DamagePopup>();
        if (p == null) return;
        p.lifetime = 1.3f;
        p.ShowText(text, color);
    }

    void Update()
    {
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;
        timer += Time.deltaTime;

        if (label != null)
        {
            float alpha = Mathf.Clamp01(1f - timer / lifetime);
            label.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
        }

        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}
