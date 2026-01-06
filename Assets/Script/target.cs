using UnityEngine;

public abstract class target : MonoBehaviour
{
    [Header("References")]
    public GameObject player;
    public GameObject coinPrefab;

    public EnemyStats stats;

    protected float lastAttackTime;
    public ParticleSystem dieEffect;
    protected virtual void Start()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player");
        stats = GetComponent<EnemyStats>();
        dieEffect = GetComponent<ParticleSystem>();
    }

    public virtual void Update()
    {
        if (player == null || stats == null) return;

        float distance = Vector3.Distance(transform.position, player.transform.position);

        if (distance > stats.attackRange)
        {
            MoveTowardsPlayer();
        }
        else
        {
            if (Time.time >= lastAttackTime + stats.attackCooldown)
            {
                AttackPlayer();
                lastAttackTime = Time.time;
            }
        }
    }

    public virtual void MoveTowardsPlayer()
    {
        if (player == null) return;

        // Move toward player’s position
        Vector3 direction = (player.transform.position - transform.position).normalized;
        transform.position += direction * stats.speed * Time.deltaTime;

        // Optional: face the player (2D example)
        Vector3 scale = transform.localScale;
        if (direction.x < 0)
            scale.x = Mathf.Abs(scale.x);
        else if (direction.x > 0)
            scale.x = -Mathf.Abs(scale.x);
        transform.localScale = scale;
    }
    public abstract void AttackPlayer();

    public virtual void TakeDamage(float amount)
    {

        stats.health -= amount;
        if (stats.health <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        
        for (int i = 0; i < stats.coinDropAmount; i++)
        {
            // Random offset around the enemy’s position
            Vector2 randomOffset = Random.insideUnitCircle * 0.5f; // 0.5 = radius range (tweak as you like)
            Vector3 spawnPosition = transform.position + new Vector3(randomOffset.x, randomOffset.y, 0);

            // Instantiate coin
            Coin coinObj = Instantiate(coinPrefab, spawnPosition, Quaternion.identity).GetComponent<Coin>();

            // Assign value
            coinObj.value = stats.coinDropAmount;
        }

        Destroy(gameObject);
    }
}