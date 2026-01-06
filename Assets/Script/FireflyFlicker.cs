using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FireflyFlicker : MonoBehaviour
{
    public float minIntensity = 5f;
    public float maxIntensity = 10f;
    public float flickerSpeed = 1f;

    private Light2D fireflyLight;

    void Start()
    {
        fireflyLight = GetComponentInChildren<Light2D>();

        if (fireflyLight == null)
        {
            Debug.LogWarning("FireflyFlicker script needs a Light2D child component!", this);
            enabled = false;
        }
    }

    void Update()
    {
        if (fireflyLight != null)
        {
            float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);

            fireflyLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, noise);
        }
    }
}