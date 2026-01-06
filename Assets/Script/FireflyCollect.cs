using UnityEngine;

public class FireflyCollectible : MonoBehaviour
{
    [Header("Visual Feedback")]
    public GameObject FireflyCollectParticleSystem;

    [Header("Settings")]
    public string playerTag = "Player";
    public float collectionTime = 3.0f;
    public float collectionRadius = 1.0f;
    public float fuelRechargeAmount = 10f;
    public float collectionRate = 0.5f;
    public Color collectingColor = Color.cyan;

    private float timer = 0f;
    private bool isCollecting = false;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private GameObject playerInsideRadius;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    void Update()
    {
        CheckForPlayer();

        if (isCollecting)
        {
            timer += Time.deltaTime;

            // Animate color while collecting
            if (spriteRenderer != null)
            {
                spriteRenderer.color = Color.Lerp(originalColor, collectingColor, Mathf.PingPong(Time.time * collectionRate, 1.0f));
            }

            if (timer >= collectionTime)
            {
                Collect();
            }
        }
        else
        {
            // Reset color if not collecting
            if (spriteRenderer != null)
                spriteRenderer.color = originalColor;

            timer = 0f;
        }
    }

    void CheckForPlayer()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, collectionRadius);

        playerInsideRadius = null;

        foreach (Collider2D col in colliders)
        {
            if (col.CompareTag(playerTag))
            {
                playerInsideRadius = col.gameObject;
                break;
            }
        }

        isCollecting = playerInsideRadius != null;
    }

    void Collect()
    {
        // Spawn particle system
        if (FireflyCollectParticleSystem != null)
        {
            GameObject particles = Instantiate(FireflyCollectParticleSystem, transform.position, Quaternion.identity);
            ParticleSystem ps = particles.GetComponent<ParticleSystem>();
            if (ps != null)
                Destroy(particles, ps.main.duration + ps.main.startLifetimeMultiplier);
            else
                Destroy(particles, 3.5f);
        }

        // Recharge player's lamp
        if (playerInsideRadius != null)
        {
            PlayerLamp lamp = playerInsideRadius.GetComponent<PlayerLamp>();
            if (lamp != null)
            {
                lamp.IncreaseCharge(fuelRechargeAmount);
                Debug.Log("Collected firefly: Increased lamp charge by " + fuelRechargeAmount);
            }
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, collectionRadius);
    }
}
