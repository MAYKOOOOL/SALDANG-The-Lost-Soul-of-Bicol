using System.Collections.Generic;
using UnityEngine;

public class FireflyManager : MonoBehaviour
{
    [Header("Firefly Settings")]
    public GameObject fireflyPrefab;

    [Header("Spawn Settings")]
    public Transform spawnCenter;
    public float xOffset = 30f;
    public float yOffset = 30f;
    public float spawnDelay = 5f;
    public int maxFireflies = 5;

    private List<GameObject> activeFireflies = new List<GameObject>();
    private float spawnTimer;

    private void Update()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnDelay && activeFireflies.Count < maxFireflies)
        {
            SpawnFirefly();
            spawnTimer = 0f;
        }

        CleanUpDestroyedFireflies();
    }

    private void SpawnFirefly()
    {
        if (fireflyPrefab == null || spawnCenter == null) return;

        Vector3 spawnPos = new Vector3(
            spawnCenter.position.x + Random.Range(-xOffset, xOffset),
            spawnCenter.position.y + Random.Range(-yOffset, yOffset),
            0f
        );

        GameObject firefly = Instantiate(fireflyPrefab, spawnPos, Quaternion.identity);
        activeFireflies.Add(firefly);
    }

    private void CleanUpDestroyedFireflies()
    {
        // Remove any null (destroyed) entries from the list
        activeFireflies.RemoveAll(f => f == null);
    }
}
