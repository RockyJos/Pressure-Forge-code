using UnityEngine;

public class CoalSpawn : MonoBehaviour
{
    public GameObject coalPrefab;
    public Transform spawnPoint;
    public float spawnInterval = 3f;

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnCoal();
            timer = 0f;
        }
    }

    void SpawnCoal()
    {
        if (spawnPoint == null)
        {
            Debug.LogError("Spawn point not assigned!");
            return;
        }

        Instantiate(coalPrefab, spawnPoint.position, Quaternion.identity);
    }
}