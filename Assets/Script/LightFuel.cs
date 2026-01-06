using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PlayerLightFuel : MonoBehaviour
{
    public float maxFuel = 100f;
    public float currentFuel = 100f;
    public float consumptionRate = 5f;

    public float fullIntensity = 10f;
    public float darkIntensity = 0f;

    public float flickerSpeed = 1.5f;
    public float flickerMagnitude = 0.2f;

    private Light2D playerLight;
    private float baseIntensity;

    void Awake()
    {
        playerLight = GetComponent<Light2D>();
        currentFuel = Mathf.Clamp(currentFuel, 0, maxFuel);
    }

    void Update()
    {
        ConsumeFuel();
        UpdateBaseIntensity();
        ApplyFlicker();
    }

    void ConsumeFuel()
    {
        if (currentFuel > 0)
        {
            currentFuel -= consumptionRate * Time.deltaTime;
            currentFuel = Mathf.Clamp(currentFuel, 0, maxFuel);
        }
    }

    void UpdateBaseIntensity()
    {
        float fuelRatio = currentFuel / maxFuel;

        baseIntensity = Mathf.Lerp(darkIntensity, fullIntensity, fuelRatio);

        if (playerLight != null)
        {
            playerLight.intensity = baseIntensity;
        }
    }

    void ApplyFlicker()
    {
        if (playerLight == null || currentFuel <= 0)
            return;

        float flickerNoise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);

        float flickerOffset = (flickerNoise - 0.5f) * 2f * baseIntensity * flickerMagnitude;

        playerLight.intensity = baseIntensity + flickerOffset;
    }

    public void AddFuel(float amount)
    {
        currentFuel += amount;
        currentFuel = Mathf.Clamp(currentFuel, 0, maxFuel);
    }
}