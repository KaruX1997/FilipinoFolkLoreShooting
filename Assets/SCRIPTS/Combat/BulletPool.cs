using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoBehaviour
{
    public GameObject bulletPrefab;
    public int initialSize = 20;
    public string displayName = "Weapon";

    // Hold Space to fire: one shot every fireCooldown seconds.
    public float fireCooldown = 0.3f;

    // Shots vanish after travelling this far (0 = use the bullet's own lifetime only).
    // About one screen, so you can't snipe enemies you can't see.
    public float maxRange = 9f;

    private readonly Queue<GameObject> pool = new Queue<GameObject>();

    void Awake()
    {
        for (int i = 0; i < initialSize; i++)
        {
            pool.Enqueue(CreateBullet());
        }
    }

    private GameObject CreateBullet()
    {
        GameObject bullet = Instantiate(bulletPrefab, transform);
        bullet.GetComponent<Bullet>().pool = this;
        bullet.SetActive(false);
        return bullet;
    }

    public GameObject GetBullet()
    {
        GameObject bullet = pool.Count > 0 ? pool.Dequeue() : CreateBullet();
        bullet.SetActive(true);
        return bullet;
    }

    public void ReturnBullet(GameObject bullet)
    {
        bullet.SetActive(false);
        pool.Enqueue(bullet);
    }
}
