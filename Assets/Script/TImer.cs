using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [Header("UI")]
    public Slider timeSlider;

    private StageManager stageManager;

    private void Start()
    {
        stageManager = FindAnyObjectByType<StageManager>();

        if (stageManager != null)
        {
            timeSlider.minValue = 0f;
            timeSlider.maxValue = stageManager.stageDuration;
        }
        else
        {
            Debug.LogWarning("No StageManager found for Timer!");
        }
    }

    private void Update()
    {
        if (stageManager == null) return;

        // Read the shared timer from StageManager
        timeSlider.value = stageManager.timerCountup;
    }
}
