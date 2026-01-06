using System.Collections.Generic;
using UnityEngine;

public class ChestManager1 : MonoBehaviour
{
    [Header("Settings")]
    public GameObject chestPrefab;
    public GameObject freeChestPrefab;
    public int chestValue = 10;

    [Header("Spawn Offsets")]
    public float xOffset = 30f;
    public float yOffset = 30f;

    [Header("Spawn Control")]
    public int maxChests = 10;        // spawn after reaching this count
    public Transform spawnCenter;     // optional: reference (e.g., player or world center)

    private List<GameObject> activeChests = new List<GameObject>();
    public int chestCount => activeChests.Count; // automatically updated count

    private void Update()
    {
        // Clean up null (destroyed) chests from the list
        CleanupDestroyedChests();

        // Spawn new chest if under limit
        if (chestCount < maxChests)
        {
            bool isFreeChest = RandomValue();

            if (isFreeChest)
                SpawnFreeChest();
            else
                SpawnChest();
        }
    }

    private bool RandomValue()
    {
        int value = Random.Range(0, 10); // 0–9
        return value < 1; // 10% chance
    }

    private void SpawnChest()
    {
        Vector3 spawnPos = GetRandomSpawnPosition();
        GameObject newChest = Instantiate(chestPrefab, spawnPos, Quaternion.identity);
        activeChests.Add(newChest);
        Chest chestComponent = newChest.GetComponent<Chest>();
        Debug.Log($"Spawned regular chest at {spawnPos}");
    }

    private void SpawnFreeChest()
    {
        Vector3 spawnPos = GetRandomSpawnPosition();
        GameObject newChest = Instantiate(freeChestPrefab, spawnPos, Quaternion.identity);
        activeChests.Add(newChest);
        Debug.Log($"Spawned FREE chest at {spawnPos}");
    }

    private Vector3 GetRandomSpawnPosition()
    {
        float x = Random.Range(-xOffset, xOffset);
        float y = Random.Range(-yOffset, yOffset);
        Vector3 basePos = (spawnCenter != null) ? spawnCenter.position : Vector3.zero;
        return basePos + new Vector3(x, y, 0f);
    }


    private void CleanupDestroyedChests()
    {
        for (int i = activeChests.Count - 1; i >= 0; i--)
        {
            if (activeChests[i] == null)
            {
                activeChests.RemoveAt(i);
            }
        }
    }
}
