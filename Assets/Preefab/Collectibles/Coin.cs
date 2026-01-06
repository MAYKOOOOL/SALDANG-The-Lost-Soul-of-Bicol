using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Coin : MonoBehaviour
{
    [Header("Coin Settings")]
    public float value = 1f;
    public float scatterForce = 1f;  // how hard it gets pushed on spawn
    public float stopDelay = 1f;     // how long before it stops moving
    //public float lifetime = 30f;     // optional auto-despawn

    private Rigidbody2D rb;
    private bool canMove = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Ensure no gravity
        rb.gravityScale = 0f;

        // Apply small random push in any direction
        Vector2 randomDir = Random.insideUnitCircle.normalized;
        rb.AddForce(randomDir * scatterForce, ForceMode2D.Impulse);

        // Stop movement after short time
        Invoke(nameof(StopMovement), stopDelay);

        // Optional cleanup after a while
        //Destroy(gameObject, lifetime);
    }

    void StopMovement()
    {
        canMove = false;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!canMove && collision.CompareTag("Player"))
        {
            PlayerStats playerStats = collision.GetComponent<PlayerStats>();
            if (playerStats != null)
                playerStats.AddCoins(value);

            Destroy(gameObject);
        }
    }
}
