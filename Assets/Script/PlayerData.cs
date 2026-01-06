using System.Collections.Generic;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public static PlayerData instance;

    [Header("Player Prefabs")]
    public List<GameObject> oragonPrefabs = new List<GameObject>();
    private int playerIndex = 0;

    [Header("Persistent Player Stats")]
    public int playerCoins = 0;

    private PlayerStats currentPlayer;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    // ---------------------------------------------------------
    // PLAYER SPAWNING
    // ---------------------------------------------------------
    public void PlayerIndex(int index)
    {
        playerIndex = index;
    }

    public void SpawnPlayer()
    {
        if (currentPlayer != null)
        {
            Debug.Log("[PlayerData] Player already exists, skipping spawn.");
            return;
        }

        if (oragonPrefabs == null || oragonPrefabs.Count == 0)
        {
            Debug.LogWarning("[PlayerData] No player prefabs assigned!");
            return;
        }

        GameObject playerObj = Instantiate(oragonPrefabs[playerIndex], transform.position, Quaternion.identity);
        currentPlayer = playerObj.GetComponent<PlayerStats>();

        if (currentPlayer == null)
        {
            Debug.LogError("[PlayerData] Spawned player missing PlayerStats component!");
            return;
        }

        currentPlayer.SetCoins(playerCoins);
        DontDestroyOnLoad(playerObj);

        Debug.Log($"[PlayerData] Player spawned with {playerCoins} coins.");
    }

    public void AddCoin(int amount)
    {
        playerCoins += amount;
        if (currentPlayer != null)
            currentPlayer.UpdateCoinUI();
        Debug.Log($"[PlayerData] +{amount} coins (Total: {playerCoins})");
    }

    public void SavePlayerData()
    {
        if (currentPlayer != null)
            playerCoins = Mathf.RoundToInt(currentPlayer.coins);
        Debug.Log($"[PlayerData] Coins saved: {playerCoins}");
    }

    public void LoadPlayerData()
    {
        if (currentPlayer != null)
            currentPlayer.SetCoins(playerCoins);
        Debug.Log($"[PlayerData] Coins loaded: {playerCoins}");
    }

    public void ResetPlayerData()
    {
        playerCoins = 0;
        Debug.Log("[PlayerData] Coins reset.");
    }

    public PlayerStats GetCurrentPlayer() => currentPlayer;
}
