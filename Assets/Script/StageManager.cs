using UnityEngine;
using TMPro;

public class StageManager : MonoBehaviour
{
    [Header("Mode Settings")]
    public bool isEndlessMode = false;

    [Header("Stage Settings")]
    public int totalStages = 5;
    public float stageDuration = 900f;
    public float stageTransitionDelay = 3f;
    public int currentStage = 1;

    [Header("Difficulty Scaling")]
    public float enemyModifier = 1f;
    public float enemyModifierIncrease = 0.3f;

    [Header("Runtime")]
    public float timerCountup; // shared timer
    private float transitionTimer;
    private bool stageActive = true;
    private bool stageTransitioning = false;

    [Header("References")]
    public EnemySpawn enemySpawner;
    public ChestManager chestManager;
    public FireflyManager fireflySpawner;
    public Transform player;

    [Header("UI References")]
    public TextMeshProUGUI stageText;
    public GameObject gameOverPanel;

    private AreaManager areaManager;

    void Start()
    {
        PlayerData.instance.SpawnPlayer();

        areaManager = FindAnyObjectByType<AreaManager>();
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (enemySpawner == null)
            enemySpawner = FindAnyObjectByType<EnemySpawn>();

        if (chestManager == null)
            chestManager = FindAnyObjectByType<ChestManager>();

        if (fireflySpawner == null)
            fireflySpawner = FindAnyObjectByType<FireflyManager>();

        gameOverPanel = FindAnyObjectByType<UIScript>()?.gameOverPanel;

        timerCountup = 0f;
        if (enemySpawner != null)
            enemySpawner.stageManager = this;
    }

    void Update()
    {
        // ─────────────── STAGE ACTIVE TIMER ───────────────
        if (isEndlessMode)
        {
            // Endless mode: keep counting time but don't transition stages
            timerCountup += Time.deltaTime;
        }
        else
        {
            // Normal mode
            if (stageActive)
            {
                if (timerCountup < stageDuration)
                    timerCountup += Time.deltaTime;
            }

            else if (stageTransitioning)
            {
                transitionTimer -= Time.deltaTime;
                if (transitionTimer <= 0f)
                {
                    transitionTimer = 0f;
                    StartNextStage();
                }
            }
        }
    }

    // ==========================================================
    // 🏁 STAGE COMPLETE
    // ==========================================================
    public void TriggerStageComplete()
    {
        if (!stageActive) return;

        stageActive = false;
        stageTransitioning = true;
        transitionTimer = stageTransitionDelay;

        Debug.Log($"[StageManager] Stage {currentStage} complete! Preparing next stage...");
        enemyModifier += enemyModifierIncrease;

        // Reset enemy spawner for next stage
        if (enemySpawner != null)
            enemySpawner.OnStageComplete();

        ResetArea();
    }

    // ==========================================================
    // 🚀 START NEXT STAGE
    // ==========================================================
    private void StartNextStage()
    {
        stageTransitioning = false;
        currentStage++;

        if (currentStage > totalStages)
        {
            AreaComplete();
            return;
        }

        Debug.Log($"[StageManager] Starting Stage {currentStage}");
        timerCountup = 0f;
        stageActive = true;

        ReactivateSpawners();
    }

    private void ResetArea()
    {
        Debug.Log("[StageManager] Resetting area...");

        if (player != null)
            player.position = Vector3.zero;

        DestroyAllByTag("Enemy");
        DestroyAllByTag("Chest");
        DestroyAllByTag("Firefly");

        if (chestManager != null) chestManager.enabled = false;
        if (fireflySpawner != null) fireflySpawner.enabled = false;
    }

    private void ReactivateSpawners()
    {
        if (enemySpawner != null) enemySpawner.enabled = true;
        if (chestManager != null) chestManager.enabled = true;
        if (fireflySpawner != null) fireflySpawner.enabled = true;
    }

    private void AreaComplete()
    {
        Debug.Log("[StageManager] All stages complete — AREA COMPLETE!");
        if (areaManager != null)
            areaManager.AreaComplete();

        stageActive = false;
        stageTransitioning = false;
    }

    private void DestroyAllByTag(string tag)
    {
        foreach (var obj in GameObject.FindGameObjectsWithTag(tag))
            Destroy(obj);
    }
}
