using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [Header("References")]
    public GameObject target;
    public GameObject coinPrefab;
    public ParticleSystem hitEffect;
    public ParticleSystem dieEffect;

    [Header("Stats")]
    public float health = 10f;
    public float damage = 2f;
    public float moveSpeed = 2f;
    public float attackRange = 1.5f;
    public float attackCooldown = 1f;
    public int coinDropAmount = 5;
    public float coinValue = 1;

    [Header("Behavior")]
    public float stunDuration = 0f;

    protected Rigidbody2D rb;
    protected bool isDead;
    protected bool isStunned;
    protected float stunTimer;
    protected float lastAttackTime;
    public bool isBoss = false;
    public GameObject portalPrefab;

    public EnemyAnimation anim;

    private Vector3 originalScale;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    protected virtual void Start()
    {
        if (target == null)
            target = GameObject.FindGameObjectWithTag("Player");

        anim = GetComponentInChildren<EnemyAnimation>();
        originalScale = transform.localScale;   // store default scale
    }

    protected virtual void Update()
    {
        if (isDead) return;

        HandleStun();

        if (target == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        MoveEnemy();
        FlipSprite(target.transform.position.x - transform.position.x);
        TryAttack();
    }

    protected void HandleStun()
    {
        if (!isStunned) return;

        stunTimer -= Time.deltaTime;
        if (stunTimer <= 0f)
            isStunned = false;
        else
            rb.linearVelocity = Vector2.zero;

        if (anim != null)
            anim.SetRunning(false);
    }

    protected virtual void MoveEnemy()
    {
        if (isStunned) return;

        Vector2 direction = (target.transform.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;

        if (anim != null)
            anim.SetRunning(true);
    }

    // ✅ FIXED FLIPPING (no more violent scaling)
    protected void FlipSprite(float directionX)
    {
        if (directionX > 0.01f)
        {
            // Face right
            transform.localScale = new Vector3(-originalScale.x, originalScale.y, originalScale.z);
        }
        else if (directionX < -0.01f)
        {
            // Face left
            transform.localScale = new Vector3(originalScale.x, originalScale.y, originalScale.z);
        }
    }

    protected virtual void TryAttack()
    {
        if (Time.time < lastAttackTime + attackCooldown) return;

        float distance = Vector2.Distance(transform.position, target.transform.position);
        if (distance <= attackRange)
        {
            lastAttackTime = Time.time;

            // STOP run animation before attacking
            if (anim != null)
                anim.SetRunning(false);

            // Play attack animation
            if (anim != null)
                anim.PlayAttack();

            PlayerStats playerStats = target.GetComponent<PlayerStats>();
            if (playerStats != null)
                playerStats.TakeDamage(damage);
        }
    }

    public virtual void TakeDamage(float amount)
    {
        if (isDead) return;

        health -= amount;
        if(anim != null)
            anim.Hit();

        if (hitEffect != null)
            Instantiate(hitEffect, transform.position, Quaternion.identity);

        if (health <= 0)
            Die();
    }

    public virtual void Stun(float duration)
    {
        if (isDead) return;

        isStunned = true;
        stunTimer = duration;
        rb.linearVelocity = Vector2.zero;
    }

    protected virtual void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;

        if (dieEffect != null)
            Instantiate(dieEffect, transform.position, Quaternion.identity);

        DropCoins();

        if (isBoss)
            Instantiate(portalPrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }

    protected virtual void DropCoins()
    {
        if (coinPrefab == null || coinDropAmount <= 0) return;

        for (int i = 0; i < coinDropAmount; i++)
        {
            Vector3 spawnOffset = Random.insideUnitCircle * 0.3f;
            GameObject coinObj = Instantiate(coinPrefab, transform.position + spawnOffset, Quaternion.identity);

            Coin coin = coinObj.GetComponent<Coin>();
            if (coin != null)
            {
                float finalValue = coin.value * coinValue;
                coin.value = Mathf.RoundToInt(finalValue);
            }
        }
    }
}
