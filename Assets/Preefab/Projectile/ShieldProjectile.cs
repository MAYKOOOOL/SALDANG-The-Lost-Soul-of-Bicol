using UnityEngine;

public class ShieldProjectile : MonoBehaviour
{
    [Header("Shield Stats")]
    public float maxHealth = 20f; 
    private float currentHealth;

    private Shield owner;

    [Header("Visuals")]
    public GameObject breakEffect;
    public void Initialize(float health, Shield shieldOwner)
    {
        maxHealth = health;
        currentHealth = maxHealth;
        owner = shieldOwner;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            BreakShield();
        }
    }

    void BreakShield()
    {

        // Notify parent Shield that this shield is destroyed
        if (owner != null)
        {
            owner.OnShieldDestroyed();
        }

        Destroy(gameObject);
    }

    // Handle collisions with enemy projectiles or enemies
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("EnemyProjectile"))
        {
            // Example: enemy projectile deals 5 damage
            TakeDamage(5f);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Enemy"))
        {
            // Example: enemy contact deals 10 damage
            TakeDamage(10f);
        }
    }
}
