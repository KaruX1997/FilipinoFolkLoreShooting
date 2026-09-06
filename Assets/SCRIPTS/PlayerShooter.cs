using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float bulletOffset = 0.75f;

    private Vector2 lastDirection = Vector2.up;

    void Update()
    {
        Vector2 movementInput = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        if (movementInput != Vector2.zero)
        {
            lastDirection = movementInput.normalized;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Vector3 spawnPosition =
                transform.position + (Vector3)(lastDirection * bulletOffset);

            GameObject newBullet =
                Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);

            newBullet.GetComponent<Bullet>().SetDirection(lastDirection);
        }
    }
}