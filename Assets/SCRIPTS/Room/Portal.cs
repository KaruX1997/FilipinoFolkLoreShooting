using UnityEngine;

// A portal that leads to the next room. RoomManager creates these after a room is
// cleared. Standing inside one for holdTime seconds picks it (E is a skill key, so no
// button press). The ring grows while you stand in it so you can see it charging.
public class Portal : MonoBehaviour
{
    public RoomType roomType;
    public float holdTime = 0.5f;
    public float spinSpeed = 120f;
    public Transform ring;

    private RoomManager roomManager;
    private bool playerInside;
    private float holdTimer;
    private bool used;
    private Vector3 ringBaseScale = Vector3.one;

    public void Setup(RoomManager manager, RoomType type, Transform ringTransform)
    {
        roomManager = manager;
        roomType = type;
        ring = ringTransform;
        if (ring != null) ringBaseScale = ring.localScale;
    }

    void Update()
    {
        if (ring != null)
        {
            ring.Rotate(0f, 0f, -spinSpeed * Time.deltaTime);

            float pulse = 1f + Mathf.Sin(Time.time * 4f) * 0.05f;
            float charge = 1f + (holdTimer / holdTime) * 0.35f;
            ring.localScale = ringBaseScale * pulse * charge;
        }

        if (used) return;

        holdTimer = playerInside ? holdTimer + Time.deltaTime : 0f;

        if (holdTimer >= holdTime)
        {
            used = true;
            GameAudio.Play(Sfx.Teleport, 0.9f);
            if (roomManager != null) roomManager.ChoosePortal(this);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInside = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInside = false;
    }
}
