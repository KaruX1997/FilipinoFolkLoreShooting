using UnityEngine;

public class RelicPickup : MonoBehaviour
{
    public int value = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerCurrency currency = other.GetComponent<PlayerCurrency>();

        if (currency != null)
        {
            currency.AddRelics(value);
            GameAudio.Play(Sfx.Coin, 0.55f, 1f, 0.05f);
        }

        Destroy(gameObject);
    }
}
