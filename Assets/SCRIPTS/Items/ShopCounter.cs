using UnityEngine;

// The shopkeeper in the Shrine room. Stepping up to them opens the shop window.
// Walk away and come back to open it again.
public class ShopCounter : MonoBehaviour
{
    public System.Action<GameObject> onPlayerArrived;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) onPlayerArrived?.Invoke(other.gameObject);
    }
}
