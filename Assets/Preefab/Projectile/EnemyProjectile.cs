using UnityEngine;
using static UnityEngine.ParticleSystem;

public class EnemyProjectile : Projectile
{
    protected override void Start()
    {
        // Enemy projectiles should not ignore the player
        // If you want, you can still ignore collisions with other enemies
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Collider2D myCol = GetComponent<Collider2D>();
        foreach (var enemy in enemies)
        {
            Collider2D enemyCol = enemy.GetComponent<Collider2D>();
            if (enemyCol != null && myCol != null)
                Physics2D.IgnoreCollision(myCol, enemyCol);
        }
    }
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        // Hit player instead of enemies
        if (collision.CompareTag("Player"))
        {
            Debug.Log("putanginamohayop");
            PlayerStats player = collision.GetComponent<PlayerStats>();
            if (player != null)
            {
                Debug.Log("dealing damage to player");
                player.TakeDamage(damage); // Make sure Player script has TakeDamage
            }

            if (particles != null)
            {
                particles.transform.parent = null; // Detach particle system
            }
            Destroy(gameObject);
        }
    }
}