using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Projectile : MonoBehaviour
{
    protected Rigidbody2D rb;
    protected float damage;
    protected float duration;

    [Header("Projectile Settings")]
    [Tooltip("Destroy the projectile when it hits an enemy")]
    public ParticleSystem particles;
    public bool destroyOnHit = true;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        particles = GetComponentInChildren<ParticleSystem>();
    }

    public virtual void Setup(Vector3 direction, float speed, float dmg, float dur)
    {
        damage = dmg;
        duration = dur;

        rb.linearVelocity = direction.normalized * speed;

        Destroy(gameObject, duration);
    }

    protected virtual void Start()
    {
        // Always ignore collision with player by default
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Collider2D playerCol = player.GetComponent<Collider2D>();
            Collider2D myCol = GetComponent<Collider2D>();
            if (playerCol != null && myCol != null)
                Physics2D.IgnoreCollision(myCol, playerCol);
        }
    }

    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            Snake snake = collision.GetComponent<Snake>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
            else if (snake != null)
            {
                snake.TakeHit(damage);
            }

            if (destroyOnHit)
            {
                if(particles != null)
                {
                    particles.gameObject.transform.parent = null;
                }
                Destroy(gameObject);
            }

            
        }
    }
}
