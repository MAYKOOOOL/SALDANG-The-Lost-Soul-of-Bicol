using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class EnemySpawn : MonoBehaviour
{
    [Header("Mode Settings")]
    public bool isEndlessMode = false;
    private float miniBossTimer = 0f;
    private float bossTimer = 0f;
    public float miniBossInterval = 250f; // 5 minutes
    public float bossInterval = 600f;     // 10 minutes

    [Header("Coin Scaling Over Time")]
    public float coinScaleInterval = 60f;   // every 60 seconds
    public float coinIncreasePerInterval = 0.05f; // +10%
    private float coinScaleTimer = 0f;
    private float coinTimeMultiplier = 1f;  // grows over time


    [Header("References")]
    public Transform player;
    public UIScript uiScript;
    public StageManager stageManager;

    [Header("Spawn Settings")]
    public GameObject[] enemyPrefabs;
    public List<GameObject> miniBossPrefabs;
    public GameObject bossPrefab;

    public float minSpawnDistance = 8f;
    public float maxSpawnDistance = 15f;

    [Header("Wave Settings")]
    public int initialSpawnCount = 2;
    public int maxSpawnCount = 20;
    public int spawnCountIncrease = 3;
    public float spawnIncreaseInterval = 60f;

    [Header("Spawn Rate Settings")]
    public float initialSpawnDelay = 5f;
    public float minSpawnDelay = 0.5f;
    public float spawnDecreaseAmount = 0.2f;
    public float spawnRateAdjustInterval = 60f;

    [Header("Enemy Stat Scaling")]
    public float statIncreaseInterval = 180f;
    public float healthMultiplierIncrease = 0.1f;
    public float damageMultiplierIncrease = 0.05f;
    public float speedMultiplierIncrease = 0.05f;

    [Header("Huge Wave Settings")]
    public float hugeWaveWarningTime = 3f;
    public string hugeWaveMessage = "⚠ HUGE WAVE INCOMING ⚠";

    [Header("Runtime Info")]
    public float timeSinceStart;
    public int currentWaveCount;
    public float currentDelay;

    private float spawnTimer;
    private float spawnRateTimer;
    private float spawnIncreaseTimer;
    private float statScaleTimer;

    private float healthMultiplier = 1f;
    private float damageMultiplier = 1f;
    private float speedMultiplier = 1f;

    private bool hugeWaveComing = false;
    private float warningTimer = 0f;

    private bool miniBossSpawned = false;
    private bool bossSpawned = false;

    private float lightFactor = 1f; // from AdjustSpawnBasedOnLight()

    void Start()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (uiScript == null)
            uiScript = FindAnyObjectByType<UIScript>();

        if (stageManager == null)
            stageManager = FindAnyObjectByType<StageManager>();

        currentWaveCount = initialSpawnCount;
        currentDelay = initialSpawnDelay;
    }

    void Update()
    {
        if(player == null)
        {
            player = FindAnyObjectByType<PlayerStats>()?.transform;
        }

        timeSinceStart += Time.deltaTime;
        spawnTimer += Time.deltaTime;
        spawnRateTimer += Time.deltaTime;
        spawnIncreaseTimer += Time.deltaTime;
        statScaleTimer += Time.deltaTime;


        coinScaleTimer += Time.deltaTime;

        if (coinScaleTimer >= coinScaleInterval)
        {
            coinTimeMultiplier += coinIncreasePerInterval;
            coinScaleTimer = 0f;

            Debug.Log("Coin multiplier increased to: " + coinTimeMultiplier);
        }

        if (isEndlessMode)
        {
            HandleMiniAndBossSpawnEndless(); // spawn by timer
        }
        else
        {
            HandleMiniAndBossSpawn(); // spawn by stage duration
        }


        HandleNormalSpawns();
        HandleHugeWave();
        HandleScaling();
    }

    // -------------------- Core Spawning --------------------

    private void HandleNormalSpawns()
    {
        if (!hugeWaveComing && spawnTimer >= currentDelay)
        {
            SpawnNormalWave();
            spawnTimer = 0f;
        }
    }

    private void HandleHugeWave()
    {
        if (!hugeWaveComing && (timeSinceStart >= 100f && timeSinceStart < 100f + Time.deltaTime))
        {
            hugeWaveComing = true;
            warningTimer = hugeWaveWarningTime;
            uiScript?.ShowAnnouncement("Huge Wave Incoming!!", 2, Color.red);
        }

        if (hugeWaveComing)
        {
            warningTimer -= Time.deltaTime;
            if (warningTimer <= 0f)
            {
                hugeWaveComing = false;
                SpawnHugeWave();
                spawnTimer = 0f;
            }
        }
    }

    private void HandleMiniAndBossSpawn()
    {
        if (stageManager == null) return;

        // use the actual stage timer for timing
        if (!miniBossSpawned && stageManager.timerCountup >= stageManager.stageDuration)
        {
            if (stageManager.currentStage < stageManager.totalStages)
            {
                SpawnMiniBoss();
                miniBossSpawned = true;
            }
            else if (!bossSpawned)
            {
                SpawnBoss();
                bossSpawned = true;
            }
        }
    }

    private void HandleMiniAndBossSpawnEndless()
    {
        miniBossTimer += Time.deltaTime;
        bossTimer += Time.deltaTime;

        if (miniBossTimer >= miniBossInterval && miniBossPrefabs.Count > 0)
        {
            SpawnMiniBoss();
            miniBossTimer = 0f;
        }

        if (bossTimer >= bossInterval && bossPrefab != null)
        {
            SpawnBoss();
            bossTimer = 0f;
        }
    }

    private void HandleScaling()
    {
        if (spawnRateTimer >= spawnRateAdjustInterval)
        {
            currentDelay = Mathf.Max(minSpawnDelay, currentDelay - spawnDecreaseAmount);
            spawnRateTimer = 0f;
        }

        if (spawnIncreaseTimer >= spawnIncreaseInterval)
        {
            currentWaveCount = Mathf.Min(maxSpawnCount, currentWaveCount + spawnCountIncrease);
            spawnIncreaseTimer = 0f;
        }

        if (statScaleTimer >= statIncreaseInterval)
        {
            healthMultiplier += healthMultiplierIncrease;
            damageMultiplier += damageMultiplierIncrease;
            speedMultiplier += speedMultiplierIncrease;
            statScaleTimer = 0f;
        }
    }

    // -------------------- Spawn Types --------------------

    private void SpawnNormalWave()
    {
        int adjustedCount = Mathf.RoundToInt(currentWaveCount * lightFactor);
        SpawnWave(adjustedCount, false);


    }

    private void SpawnHugeWave()
    {
        uiScript?.ShowAnnouncement("Huge Wave Spawned!", 3f, Color.red);
        SpawnWave(currentWaveCount + 5, true);
    }

    private void SpawnMiniBoss()
    {
        if (miniBossPrefabs.Count == 0) return;

        GameObject mini = miniBossPrefabs[Random.Range(0, miniBossPrefabs.Count)];
        Vector3 spawnPos = player.position + Vector3.up * 10f;
        GameObject e = Instantiate(mini, spawnPos, Quaternion.identity);
        Enemy enemy = e.GetComponent<Enemy>();
        uiScript?.ShowAnnouncement("Mini Boss Incoming!", 4f, Color.red);

        enemy.coinValue *= GetCoinStageMultiplier();
        enemy.coinValue = Mathf.RoundToInt(enemy.coinValue * coinTimeMultiplier);
    }

    private void SpawnBoss()
    {
        if (bossPrefab == null) return;

        Vector3 spawnPos = player.position + Vector3.up * 12f;
        bossPrefab.SetActive(true);
        uiScript?.ShowAnnouncement("Final Boss Appears! ", 5f, Color.red);


    }

    private void SpawnWave(int count, bool isHuge)
    {
        if (enemyPrefabs.Length == 0 || player == null) return;

        float stageMultiplier = stageManager != null ? stageManager.enemyModifier : 1f;

        for (int i = 0; i < count; i++)
        {
            int lastIndex = enemyPrefabs.Length - 1;
            float heavyChance = 0.2f; // 20% chance for heavy enemy

            GameObject prefab;

            if (Random.value < heavyChance)
            {
                prefab = enemyPrefabs[lastIndex]; // spawn heavy
            }
            else
            {
                prefab = enemyPrefabs[Random.Range(0, lastIndex)]; // spawn normal enemies only
            }
            Vector2 dir = Random.insideUnitCircle.normalized;
            float dist = Random.Range(minSpawnDistance, maxSpawnDistance);
            Vector3 spawnPos = player.position + (Vector3)(dir * dist);
            spawnPos.z = 0;

            GameObject enemyObj = Instantiate(prefab, spawnPos, Quaternion.identity);

            Enemy enemy = enemyObj.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.health *= healthMultiplier * stageMultiplier;
                enemy.damage *= damageMultiplier * stageMultiplier;
                enemy.moveSpeed *= speedMultiplier * stageMultiplier;

                // 💰 Apply stage-based coin scaling
                enemy.coinValue *= GetCoinStageMultiplier();
                enemy.coinValue = Mathf.RoundToInt(enemy.coinValue * coinTimeMultiplier);
            }
        }
    }

    private float GetCoinStageMultiplier()
    {
        // Example: stage 1 = 1.0x, stage 2 = 1.2x, stage 3 = 1.4x, etc.
        int currentStage = stageManager != null ? stageManager.currentStage : 1;
        return 1f + 0.2f * (currentStage - 1);
    }

    // -------------------- Stage Transition --------------------

    public void OnStageComplete()
    {
        spawnTimer = spawnRateTimer = spawnIncreaseTimer = statScaleTimer = 0f;
        currentDelay = initialSpawnDelay;
        currentWaveCount = initialSpawnCount;
        healthMultiplier = damageMultiplier = speedMultiplier = 1f;

        if (stageManager != null)
        {
            healthMultiplier *= stageManager.enemyModifier;
            damageMultiplier *= stageManager.enemyModifier;
            speedMultiplier *= stageManager.enemyModifier;
        }

        miniBossSpawned = false;
        bossSpawned = false;
        timeSinceStart = 0f;
    }

    // -------------------- Light Adjustment --------------------
    public void AdjustSpawnBasedOnLight(float lightPercent)
    {
        // additive passive — higher light = more enemies
        float intensity = Mathf.Clamp01(lightPercent);
        lightFactor = Mathf.Lerp(0.8f, 1.3f, intensity); // enemies spawn 80%–130% depending on light
    }
}
