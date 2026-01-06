using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class PlayerLamp : MonoBehaviour
{
    [Header("References")]
    public Light2D lampLight;
    public Slider intensitySlider;
    public Slider chargeSlider;

    [Header("Light Settings")]
    [Range(0f, 1f)]
    public float lightPercent = 0.5f; // controlled by player
    public float minIntensity = 0f;
    public float maxIntensity = 1f;

    public float lampCharge = 100f;      // current charge (0 - 100)
    public float maxCharge = 100f;       // max charge
    public float maxOuterRadius = 15f;   // radius at full charge

    public float maxConsumptionRate = 1f; // charge drained per second at max intensity

    public EnemySpawn enemySpawner;
    public PlayerStats playerStats;

    void Start()
    {
        chargeSlider = FindAnyObjectByType<UIScript>()?.lampSlider;
        lampLight = GetComponentInChildren<Light2D>();

        // Setup intensity slider
        if (intensitySlider != null)
        {
            intensitySlider.minValue = 0f;
            intensitySlider.maxValue = 1f;
            intensitySlider.value = lightPercent;
        }

        // Setup charge slider
        if (chargeSlider != null)
        {
            chargeSlider.minValue = 0f;
            chargeSlider.maxValue = 1f;
            chargeSlider.value = lampCharge / maxCharge;
        }

        UpdateLight();
    }

    void Update()
    {
        // Drain lamp charge based on current intensity
        if (lampCharge > 0f)
        {
            float consumption = maxConsumptionRate * lightPercent * Time.deltaTime;
            lampCharge -= consumption;
            lampCharge = Mathf.Clamp(lampCharge, 0f, maxCharge);
        }

        // If charge is zero, force lightPercent to zero
        if (lampCharge <= 0f)
        {
            lightPercent = 0f;
        }

        UpdateLight();
    }

    public void IncreaseLight(InputAction.CallbackContext context)
    {
        if (context.performed && lampCharge > 0f)
        {
            lightPercent = Mathf.Clamp01(lightPercent + 0.1f);
            UpdateLight();
            if (intensitySlider != null)
                intensitySlider.value = lightPercent;
        }
    }

    public void DecreaseLight(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            lightPercent = Mathf.Clamp01(lightPercent - 0.1f);
            UpdateLight();
            if (intensitySlider != null)
                intensitySlider.value = lightPercent;
        }
    }

    void UpdateLight()
    {
        // Intensity depends on player input
        lampLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, lightPercent);

        // Outer radius depends on lamp charge
        lampLight.pointLightOuterRadius = Mathf.Lerp(0f, maxOuterRadius, lampCharge / maxCharge);

        // Update sliders
        if (chargeSlider != null)
            chargeSlider.value = lampCharge / maxCharge;
        if (intensitySlider != null)
            intensitySlider.value = lightPercent;

        // Optional: affect enemy spawns or player stats
        if (enemySpawner != null)
            enemySpawner.AdjustSpawnBasedOnLight(lightPercent);

        //if (playerStats != null)
            //playerStats.AdjustStatsBasedOnLight(lightPercent);
    }

    public void IncreaseCharge(float value)
    {
        lampCharge = Mathf.Clamp(lampCharge + value, 0f, maxCharge);
        UpdateLight();
    }
}
