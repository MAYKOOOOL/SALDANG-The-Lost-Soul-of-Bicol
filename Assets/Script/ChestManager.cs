using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class ChestManager : MonoBehaviour
{
    public TextMeshProUGUI interactText;
    public GameObject collectText;

    [Header("Chest Settings")]
    public GameObject chestPrefab;
    public int chestValue = 10; // starting chest cost

    [Header("Reward Pools")]
    public List<WeaponData> weaponRewards = new List<WeaponData>();
    public List<BuffData> buffRewards = new List<BuffData>();

    [Header("Spawn Settings")]
    public Transform spawnCenter;
    public float xOffset = 30f;
    public float yOffset = 30f;
    public float spawnDelay = 5f;
    public int maxChests = 5;

    private List<GameObject> activeChests = new List<GameObject>();
    private float spawnTimer;

    private void Update()
    {
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnDelay && activeChests.Count < maxChests)
        {
            SpawnChest();
            spawnTimer = 0f;
        }

        // Clean up destroyed chests
        activeChests.RemoveAll(c => c == null);
    }

    private void SpawnChest()
    {
        Vector3 pos = spawnCenter.position + new Vector3(Random.Range(-xOffset, xOffset), Random.Range(-yOffset, yOffset), 0);
        GameObject chest = Instantiate(chestPrefab, pos, Quaternion.identity);
        Chest chestScript = chest.GetComponent<Chest>();
        chestScript.chestManager = this;
        chestScript.interactText = interactText;

        // Randomly decide type
        float roll = Random.value;
        if (roll < 0.4f) // 40%
            chestScript.ApplyChest(ChestType.Weapon);
        else if (roll < 0.8f) // 40%
            chestScript.ApplyChest(ChestType.Buff);
        else // 20%
            chestScript.ApplyChest(ChestType.Random);

        // Random chest is free
        if (chestScript.chestType == ChestType.Random)
            chestScript.value = 0;
        else
            chestScript.value = chestValue;

        activeChests.Add(chest);
    }

    public void ChestOpened(GameObject chest, GameObject player)
    {
        Chest chestScript = chest.GetComponent<Chest>();
        PlayerEquipment playerEquipment = player.GetComponent<PlayerEquipment>();
        if (playerEquipment == null) return;

        bool giveWeapon = false;

        switch (chestScript.chestType)
        {
            case ChestType.Weapon:
                giveWeapon = true;
                break;

            case ChestType.Buff:
                giveWeapon = false;
                break;

            case ChestType.Random:
                giveWeapon = Random.value < 0.5f; // 50/50
                break;
        }

        if (giveWeapon && weaponRewards.Count > 0)
        {
            WeaponData data = weaponRewards[Random.Range(0, weaponRewards.Count)];
            chestScript.ShowReward(data.prefabIcon, false, data);
        }
        else if (buffRewards.Count > 0)
        {
            BuffData data = buffRewards[Random.Range(0, buffRewards.Count)];
            chestScript.ShowReward(data.prefabIcon, true, data);
        }

        // Only paid chests increase price
        if (chestScript.chestType != ChestType.Random)
        {
            chestValue = Mathf.CeilToInt(chestValue * 1.2f);
            foreach (GameObject c in activeChests)
            {
                if (c == null) continue;
                Chest cScript = c.GetComponent<Chest>();
                if (cScript != null && cScript.chestType != ChestType.Random)
                {
                    cScript.value = chestValue;
                    if (cScript.priceText) cScript.priceText.text = chestValue.ToString();
                }
            }
        }
    }
}
