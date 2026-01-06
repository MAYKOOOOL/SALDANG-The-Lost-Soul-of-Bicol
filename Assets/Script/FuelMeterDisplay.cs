using UnityEngine;
using UnityEngine.UI; // Must include this namespace for UI elements

public class FuelMeterDisplay : MonoBehaviour
{
    // Drag the Slider component of this object here in the Inspector
    private Slider fuelSlider;

    // Drag the Player's Light object (which has the fuel script) here
    [SerializeField] private PlayerLightFuel playerFuelScript;

    void Start()
    {
        fuelSlider = GetComponent<Slider>();
        playerFuelScript = FindObjectOfType<PlayerLightFuel>();
        if (playerFuelScript == null)
        {
            Debug.LogError("Player Fuel Script reference is missing on the Fuel Meter Display!");
        }
        if (fuelSlider == null)
        {
            Debug.LogError("Slider component not found on this object!");
        }

        if (playerFuelScript != null && fuelSlider != null)
        {
            fuelSlider.minValue = 0f;
            fuelSlider.maxValue = playerFuelScript.maxFuel;
            UpdateFuelMeter(); 
        }
    }

    void Update()
    {
        UpdateFuelMeter();
    }

    public void UpdateFuelMeter()
    {
        if (playerFuelScript != null && fuelSlider != null)
        {
            fuelSlider.value = playerFuelScript.currentFuel;
        }
    }
}