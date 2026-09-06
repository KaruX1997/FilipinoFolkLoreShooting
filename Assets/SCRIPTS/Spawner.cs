using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject itemPrefab;
    public float spawnInterval = 4f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnItem), 1f, spawnInterval);
    }

    void SpawnItem()
    {
        Vector3 spawnPos = new Vector3(
            Random.Range(-8f, 8f),
            Random.Range(-4f, 4f),
            0f
        );

        Instantiate(itemPrefab, spawnPos, Quaternion.identity);
    }
}