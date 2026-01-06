using UnityEngine;

public class RangeEnemy : Enemy
{
    [Header("Projectile Settings")]
    public GameObject projectilePrefab;    // Assign projectile prefab
    public float projectileSpeed = 5f;     // Speed of the projectile
    public float projectileDamage = 5f;    // Damage of projectile
    public float projectileDuration = 7f;

    protected override void Update()
    {
        if (isDead) return;

        // Handle stun
        if (isStunned)
        {
            stunTimer -= Time.deltaTime;
            if (stunTimer <= 0f)
                isStunned = false;
            else
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }
        }

        if (target == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float distance = Vector2.Distance(transform.position, target.transform.position);

        if (distance > attackRange)
        {
            // Move towards player if out of range
            Vector2 direction = (target.transform.position - transform.position).normalized;
            rb.linearVelocity = direction * moveSpeed;

            // Flip sprite based on movement direction
            FlipSprite(direction.x);
        }
        else
        {
            // Stop moving if in range
            rb.linearVelocity = Vector2.zero;

            // Attack if cooldown is ready
            TryAttack();
        }
    }

    protected override void TryAttack()
    {
        if (Time.time < lastAttackTime + attackCooldown) return;

        lastAttackTime = Time.time;

        if (projectilePrefab != null && target != null)
        {
            Vector3 spawnPos = transform.position;
            Vector2 direction = (target.transform.position - transform.position).normalized;

            // Fire projectile in the direction of the player at the moment
            GameObject proj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
            Projectile p = proj.GetComponent<Projectile>();
            if (p != null)
            {
                // The projectile moves in a straight line along 'direction'
                p.Setup(direction, projectileSpeed, projectileDamage, projectileDuration); // 0f duration for instant movement
            }
        }
    }
}
