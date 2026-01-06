using UnityEngine;

public class Shield : MonoBehaviour
{
    [Header("References")]
    public GameObject shieldPrefab;
    private GameObject activeShield;

    [Header("Stats")]
    public float cooldown = 5f;
    private float cooldownTimer = 0f;
    private bool isOnCooldown = false;

    [Header("Shield Settings")]
    public float shieldHealth = 20f;

    void Update()
    {
        // If shield exists and is active, do nothing
        if (activeShield != null)
            return;

        // Only count cooldown once shield is destroyed
        if (isOnCooldown)
        {
            cooldownTimer += Time.deltaTime;
            if (cooldownTimer >= cooldown)
            {
                SpawnShield();
                isOnCooldown = false;
                cooldownTimer = 0f;
            }
        }
        else if (activeShield == null)
        {
            // First spawn at start (if none yet)
            SpawnShield();
        }
    }

    void SpawnShield()
    {
        activeShield = Instantiate(shieldPrefab, transform.position, Quaternion.identity, transform);

        // Set up shield health behavior
        ShieldProjectile shield = activeShield.GetComponent<ShieldProjectile>();
        if (shield != null)
        {
            shield.Initialize(shieldHealth, this);
        }
    }

    // Called by ShieldHealth when the shield is destroyed
    public void OnShieldDestroyed()
    {
        activeShield = null;
        isOnCooldown = true;
        cooldownTimer = 0f;
    }
}
