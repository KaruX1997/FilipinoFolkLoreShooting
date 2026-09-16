using UnityEngine;

public class Door : MonoBehaviour
{
    public RoomManager roomManager;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (roomManager != null)
        {
            roomManager.EnterDoor();
        }
    }
}
