using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class ArrowProjectile : Projectile
{
    private float currentSpeed;
    private int bounces;
    private bool explosive;
    private bool momentumBounce;
    public int level;
    public ParticleSystem explosionEffect;

    [Header("Arrow Settings")]
    public float speedIncreaseFactor = 1.2f; // +20% per bounce
    public int maxBounces = 5;
    public float explosionRadius = 1.5f;

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
    }

    public void Setup(Vector3 direction, float speed, float dmg, float dur, int lvl = 1)
    {
        base.Setup(direction, speed, dmg, dur);
        currentSpeed = speed;
        level = lvl;

        if (level >= 5)
            momentumBounce = true;
        if (level >= 10)
            explosive = true;
    }

    protected override void OnCollisionEnter2D(Collision2D col)
    {
        // Only destroy on hitting something other than player/enemy if needed
        if (col.collider.CompareTag("Enemy"))
        {
            target enemy = col.collider.GetComponent<target>();
            if (enemy != null)
                enemy.TakeDamage(GetDamage());
        }

        // Bounce logic
        if (bounces < maxBounces)
        {
            HandleBounce(col.contacts[0].normal);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void HandleBounce(Vector2 normal)
    {
        if (rb == null) return;

        Vector2 reflectDir = Vector2.Reflect(rb.linearVelocity.normalized, normal);

        if (momentumBounce)
            currentSpeed *= speedIncreaseFactor;

        rb.linearVelocity = reflectDir * currentSpeed;
        bounces++;

        if (explosive && explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
            DealExplosionDamage();
        }
    }

    private void DealExplosionDamage()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                target enemy = hit.GetComponent<target>();
                if (enemy != null)
                    enemy.TakeDamage(GetDamage() * 0.8f); // slightly reduced damage for splash
            }
        }
    }

    // Get damage from base class directly
    private float GetDamage() => damage; // baseDamage is protected in Projectile now

    void OnDrawGizmosSelected()
    {
        if (explosive)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, explosionRadius);
        }
    }
}
