using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    private PlayerStats playerStats;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    [Header("Movement State")]
    private Vector2 moveInput;
    public bool isMoving { get; private set; }
    public bool isIdle => !isMoving;
    public bool interact = false;
    private float pullForce = 10f;
    [Header("Particles")]
    public ParticleSystem walkParticles; // Assign in inspector or get child in Start

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerStats = GetComponent<PlayerStats>();

        // Automatically find particle system in children if not assigned
        if (walkParticles == null)
            walkParticles = GetComponentInChildren<ParticleSystem>();
    }

    void Update()
    {
        HandleSpriteFlip();
        UpdateMovementState();
        HandleWalkParticles();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * playerStats.speed;
        PullCoinsInRange();
    }

    public void Interact(InputAction.CallbackContext context)
    {
        interact = context.performed;
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.performed)
            FindAnyObjectByType<UIScript>().Pause();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void UpdateMovementState()
    {
        isMoving = moveInput.magnitude > 0.05f;
    }

    private void HandleSpriteFlip()
    {
        if (moveInput.x > 0.05f)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else if (moveInput.x < -0.05f)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }

    private void HandleWalkParticles()
    {
        if (walkParticles == null) return;

        var emission = walkParticles.emission;
        emission.enabled = isMoving;

        // Optional: only play when starting to move
        if (isMoving && !walkParticles.isPlaying)
            walkParticles.Play();
        else if (!isMoving && walkParticles.isPlaying)
            walkParticles.Stop();
    }

    private void PullCoinsInRange()
    {
        // Find all objects tagged as "Coin"
        GameObject[] coins = GameObject.FindGameObjectsWithTag("Coin");

        foreach (GameObject coin in coins)
        {
            if (coin == null) continue;

            Rigidbody2D coinRb = coin.GetComponent<Rigidbody2D>();
            if (coinRb == null) continue;

            Vector2 playerPos = transform.position; // convert player position to Vector2
            float distance = Vector2.Distance(playerPos, coinRb.position);

            // Only pull if within collect range
            if (distance <= playerStats.collectRange)
            {
                Vector2 direction = (playerPos - coinRb.position).normalized;

                // Make pull weaker as it gets farther away
                float pullStrength = pullForce * (1 - distance / playerStats.collectRange);

                // Apply velocity toward player
                coinRb.linearVelocity = direction * pullStrength;

                // Optional auto-collect when very close
                if (distance < 0.3f)
                {
                    playerStats.AddCoins(1);
                    Destroy(coin);
                    continue;
                }
            }
        }
    }

    // Optional: visualize collection range in editor
    private void OnDrawGizmosSelected()
    {
        if (playerStats == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, playerStats.collectRange);
    }

}
