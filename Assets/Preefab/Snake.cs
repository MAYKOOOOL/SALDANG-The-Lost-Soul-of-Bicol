using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Snake : MonoBehaviour
{
    public enum SnakeState
    {
        Intro,
        Neutral,
        RangedAttack,
        DashAttack,
        Stunned
    }

    public enum RangedAttackType
    {
        Spread,
        RapidFire
    }

    private bool isDead = false;

    [Header("Intro Settings")]
    public Transform introPoint;         // where the boss rushes to
    public float introMoveSpeed = 12f;   // rush speed
    public ParticleSystem roarEffect;    // roar VFX
    public float introWaitTime = 2.5f;   // how long to wait before starting normal behavior
    public bool hasPlayedIntro = false;  // ensure it only runs once

    private float introTimer = 0f;
    private CameraScript cam;

    [Header("Stats")]
    public float health = 200f;
    public float speed = 3f;
    public float damage = 10f;

    [Header("Attack Settings")]
    public float minNeutralDuration = 2f;
    public float maxNeutralDuration = 5f;
    public float minAttackDuration = 2f;
    public float maxAttackDuration = 4f;

    [Header("Dash Settings")]
    public float dashSpeed = 10f;
    public float dashDelay = 0.8f;
    public float dashDuration = 0.4f;
    public float dashCooldown = 1f;
    public int minDashCount = 2;
    public int maxDashCount = 5;

    [Header("Ranged Settings")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float projectileSpeed = 8f;
    public float shootCooldown = 0.8f; // time between each projectile
    private float shootTimer = 0f;
    public float projectileDamage = 5f;
    public float projectileDuration = 5f;

    [Header("Ranged Variations")]
    public float spreadAngle = 45f; // total spread cone
    public int spreadProjectileCount = 6;
    public float rapidFireCooldown = 0.15f;
    public float spreadCooldown = 1.5f;

    private RangedAttackType currentAttackType;

    [Header("Stun Settings")]
    public float stunDuration = 2f;
    public int hitsToStun = 5;
    private int currentHitCount = 0;

    [Header("References")]
    public GameObject player;
    public GameObject head;
    public GameObject[] body;
    public GameObject warningHead;

    private SnakeState currentState = SnakeState.Neutral;
    private float stateTimer = 0f;
    private float stateDuration = 0f;
    private Rigidbody2D rb;

    // --- Dash Variables ---
    private float dashTimer = 0f;
    private Vector3 dashTarget;
    private Vector2 dashDirection;
    private bool isAiming = false;
    private bool isDashing = false;
    private bool isCoolingDown = false;
    private int currentDashCount = 0;
    private int totalDashCount = 0;

    public Animator animator;
    public Head headScript;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = FindAnyObjectByType<PlayerMovement>()?.gameObject;
        cam = FindAnyObjectByType<CameraScript>();
        headScript = head.GetComponent<Head>();

        for (int i = 0; i < body.Length; i++)
        {
            Body bodyScript = body[i].GetComponent<Body>();
            if (bodyScript != null)
                bodyScript.target = (i == 0) ? head : body[i - 1];
        }

        if (warningHead != null)
            warningHead.SetActive(false);
        
        //// 👇 Start intro first if not done
        //if (!hasPlayedIntro && introPoint != null)
        //    EnterState(SnakeState.Intro);
        //else
        //    EnterState(SnakeState.Neutral);
        EnterState(SnakeState.Intro);
    }

    void Update()
    {
        if (player == null || isDead) return;
        stateTimer += Time.deltaTime;

        switch (currentState)
        {
            case SnakeState.Intro:
                IntroUpdate();
                break;
            case SnakeState.Neutral:
                NeutralUpdate();
                break;
            case SnakeState.RangedAttack:
                RangedAttackUpdate();
                break;
            case SnakeState.DashAttack:
                DashAttackUpdate();
                break;
            case SnakeState.Stunned:
                StunnedUpdate();
                break;
        }

        if (currentState != SnakeState.Stunned && currentState != SnakeState.DashAttack && stateTimer >= stateDuration)
            ChooseNextState();
    }

    // ---------------------- NEUTRAL ----------------------
    private void NeutralUpdate()
    {
        FollowPlayer();
    }

    private void FollowPlayer(float speedMultiplier = 1f)
    {
        if (player == null) return;

        Vector2 dir = (player.transform.position - transform.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        rb.MoveRotation(angle + 180f);
        rb.linearVelocity = dir * speed * speedMultiplier;
    }

    // ---------------------- RANGED ----------------------
    private void RangedAttackUpdate()
    {
        FollowPlayer(0.5f);
        shootTimer += Time.deltaTime;

        // show warning briefly before each shot
        if (warningHead != null)
        {
            warningHead.SetActive(true);
        }

        if (shootTimer >= shootCooldown)
        {
            ShootProjectile();
            shootTimer = 0f;
        }

        if (stateTimer >= stateDuration - 0.3f) { };
            //animator.SetTrigger("Close");
    }

    private void ShootProjectile()
    {
        if (projectilePrefab == null || player == null) return;

        if (warningHead != null)
            warningHead.SetActive(false);

        Vector2 baseDir = (player.transform.position - head.transform.position).normalized;

        if (currentAttackType == RangedAttackType.Spread)
        {
            // 🔥 Spread Fire
            float halfAngle = spreadAngle * 0.5f;

            for (int i = 0; i < spreadProjectileCount; i++)
            {
                float t = (float)i / (spreadProjectileCount - 1);
                float angle = Mathf.Lerp(-halfAngle, halfAngle, t);
                Vector2 dir = Quaternion.Euler(0, 0, angle) * baseDir;

                GameObject proj = Instantiate(projectilePrefab,
                    firePoint != null ? firePoint.position : head.transform.position,
                    Quaternion.identity);

                Projectile p = proj.GetComponent<Projectile>();
                p.Setup(dir, projectileSpeed, projectileDamage, projectileDuration);
            }
        }
        else
        {
            // ⚡ Rapid Fire
            GameObject proj = Instantiate(projectilePrefab,
                firePoint != null ? firePoint.position : head.transform.position,
                Quaternion.identity);

            Projectile p = proj.GetComponent<Projectile>();
            p.Setup(baseDir, projectileSpeed, projectileDamage, projectileDuration);
        }
    }

    // ---------------------- DASH ----------------------
    private void DashAttackUpdate()
    {
        dashTimer += Time.deltaTime;

        if (isAiming)
        {
            FollowPlayer();

            if (warningHead != null && !warningHead.activeSelf)
                warningHead.SetActive(true);

            if (dashTimer >= dashDelay)
                StartDash();
            return;
        }

        if (isDashing)
        {
            rb.linearVelocity = dashDirection * dashSpeed;

            if (dashTimer >= dashDuration)
                EndDash();
            return;
        }

        if (isCoolingDown)
        {
            FollowPlayer();

            if (dashTimer >= dashCooldown)
            {
                if (currentDashCount >= totalDashCount)
                {
                    ChooseNextState();
                    return;
                }
                StartAiming();
            }
        }
        else if (!isAiming && !isDashing)
        {
            StartAiming();
        }
    }


    private void StartAiming()
    {
        isAiming = true;
        isDashing = false;
        isCoolingDown = false;
        dashTimer = 0f;

        if (warningHead != null)
            warningHead.SetActive(true);

        animator.SetTrigger("Open"); // ✅ open mouth when aiming
    }


    private void StartDash()
    {
        isAiming = false;
        isDashing = true;
        dashTimer = 0f;

        dashTarget = player.transform.position;
        dashDirection = (dashTarget - transform.position).normalized;

        if (warningHead != null)
            warningHead.SetActive(false);
    }

    private void EndDash()
    {
        isDashing = false;
        isCoolingDown = true;
        dashTimer = 0f;
        currentDashCount++;
        // mouth closes after dash sequence completes handled in DashAttackUpdate
    }

    // ---------------------- STUNNED ----------------------
    private void StunnedUpdate()
    {
        rb.linearVelocity = Vector2.zero;
        if (warningHead != null)
            warningHead.SetActive(false);

        if (stateTimer >= stunDuration)
        {
            
            ChooseNextState();
        }
    }

    // ---------------------- STATE MANAGEMENT ----------------------
    private void EnterState(SnakeState newState)
    {
        currentState = newState;
        stateTimer = 0f;
        rb.linearVelocity = Vector2.zero;

        switch (newState)
        {
            case SnakeState.Intro:
                IntroUpdate();
                stateDuration = 999f;
                break;

            case SnakeState.Neutral:
                stateDuration = Random.Range(minNeutralDuration, maxNeutralDuration);
                animator.SetTrigger("Close"); // always close when resting
                break;

            case SnakeState.RangedAttack:
                stateDuration = Random.Range(minAttackDuration, maxAttackDuration);
                shootTimer = 0f;
                currentAttackType = (Random.value > 0.5f) ? RangedAttackType.Spread : RangedAttackType.RapidFire;
                shootCooldown = (currentAttackType == RangedAttackType.Spread) ? spreadCooldown : rapidFireCooldown;

                animator.SetTrigger("Open"); // open at start of ranged
                break;

            case SnakeState.DashAttack:
                totalDashCount = Random.Range(minDashCount, maxDashCount + 1);
                currentDashCount = 0;
                isAiming = false;
                isDashing = false;
                isCoolingDown = false;
                dashTimer = 0f;
                stateDuration = 999f;
                animator.SetTrigger("Close"); // start closed
                break;

            case SnakeState.Stunned:
                stateDuration = stunDuration;
                animator.SetTrigger("Close");
                break;
        }

        if (newState == SnakeState.DashAttack && warningHead != null)
            warningHead.SetActive(false);
    }


    private void ChooseNextState()
{
    // close the mouth if leaving ranged state
    if (currentState == SnakeState.RangedAttack)
        animator.SetTrigger("Close"); // ✅ close mouth when ranged ends

    int rand = Random.Range(0, 3); // 0 = neutral, 1 = ranged, 2 = dash

    if (rand == 0)
        EnterState(SnakeState.Neutral);
    else if (rand == 1)
        {
            animator.SetTrigger("Open"); // open at start of ranged
            EnterState(SnakeState.RangedAttack);
        }
        
    else
        EnterState(SnakeState.DashAttack);
}

    // ---------------------- HIT/STUN ----------------------
    public void TakeHit(float damage)
    {
        health -= damage;
        currentHitCount++;
        headScript.Hit();
        UIScript ui = FindAnyObjectByType<UIScript>();
        if (ui != null)
            ui.UpdateBossHealth(health);
        if (currentHitCount >= hitsToStun)
        {
            cam.ShakeCamera(1f, 0.6f);
            currentHitCount = 0;
            hitsToStun += 15;
            EnterState(SnakeState.Stunned);
        }
            
        if (health <= 0f)
            Die();
    }

    private void Die()
    {
        if (isDead) return; // prevents double-trigger

        isDead = true;
        rb.linearVelocity = Vector2.zero;

        // open mouth animation
        if (animator != null)
            animator.SetTrigger("Open");

        // play roar VFX
        if (roarEffect != null)
        {
            roarEffect.loop = true;
            roarEffect.Play();
            
        }

        // big shake to start death
        if (cam != null)
            cam.ShakeCamera(20f, 1.5f);

        // call UI ending
        UIScript ui = FindAnyObjectByType<UIScript>();
        if (ui != null)
            ui.GameFinished();   // 👈 YOU MUST have this method in UIScript

        // stop warning indicator
        if (warningHead != null)
            warningHead.SetActive(false);

        // disable collider so player cannot hit him anymore
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;
    }


    private void IntroUpdate()
    {
        if (introPoint == null)
        {
            // fallback if no intro point assigned
            hasPlayedIntro = true;
            EnterState(SnakeState.Neutral);
            return;
        }

        if (!hasPlayedIntro)
        {
            // Step 1: Move toward intro point quickly
            Vector2 dir = (introPoint.position - transform.position).normalized;
            float distance = Vector2.Distance(transform.position, introPoint.position);

            rb.linearVelocity = dir * introMoveSpeed;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            rb.MoveRotation(angle + 180f);

            // Step 2: Arrived
            if (distance < 0.3f)
            {
                rb.linearVelocity = Vector2.zero;
                introTimer += Time.deltaTime;

                // First frame of arrival
                if (introTimer <= Time.deltaTime)
                {
                    if (cam != null)
                    {
                        cam.ChangeTarget(transform);
                        cam.UpdateCameraSize(5.5f);
                        cam.ShakeCamera(1f, 0.6f);
                    }

                    animator.SetTrigger("Open");
                    if (roarEffect != null) roarEffect.Play();
                }

                // Step 3: Wait before starting fight
                if (introTimer >= introWaitTime)
                {
                    hasPlayedIntro = true;
                    if (cam != null)
                    {
                        cam.ChangeTarget(FindAnyObjectByType<PlayerMovement>().transform);
                        cam.UpdateCameraSize(16f);

                    }

                    EnterState(SnakeState.Neutral);
                    UIScript ui = FindAnyObjectByType<UIScript>();
                    if (ui != null)
                        ui.ActivateBossHealth();
                }
            }
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerStats playerHealth = collision.GetComponent<PlayerStats>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }

        if (collision.CompareTag("Enemy"))
        {
            Enemy enemyHealth = collision.GetComponent<Enemy>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage*5);
            }
        }
    }
}
