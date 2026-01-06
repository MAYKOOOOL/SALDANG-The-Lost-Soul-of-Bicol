using System.Collections.Generic;
using UnityEngine;

public class Thunder : Weapon
{
    [Header("References")]
    public GameObject projectilePrefab;

    [Header("Thunder Settings")]
    public float range = 5f;
    public int maxCharges = 10;
    public float shotDelay = 0.3f;
    public float stunDuration = 2f;

    [Header("Recharge Settings")]
    public float rechargeCooldown = 1f; // How fast charges refill

    public int currentCharges = 0;
    private float shotTimer = 0f;
    private float rechargeTimer = 0f;

    private int enemyIndex = 0;

    protected override void Start()
    {
        base.Start();
        currentCharges = maxCharges; // Start full
    }

    protected override void Update()
    {
        // DO NOT call base.Update();
        // Thunder does NOT use Weapon cooldown
        ApplyPlayerStats();

        // -------------------------
        // 🔥 CHARGE RECHARGE SYSTEM
        // -------------------------
        rechargeTimer += Time.deltaTime;
        if (rechargeTimer >= rechargeCooldown)
        {
            if (currentCharges < maxCharges)
            {
                currentCharges++;
            }

            rechargeTimer = 0f;
        }

        // -----------------------------------
        // 🔥 Find enemies inside Thunder range
        // -----------------------------------
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);
        List<GameObject> enemiesInRange = new List<GameObject>();

        foreach (var hit in hits)
        {
            if (hit.CompareTag("Enemy"))
                enemiesInRange.Add(hit.gameObject);
        }

        enemiesInRange.RemoveAll(e => e == null);

        // No enemies → stop firing timer
        if (enemiesInRange.Count == 0)
        {
            shotTimer = 0f;
            return;
        }

        // No charges → cannot shoot
        if (currentCharges <= 0)
        {
            shotTimer = 0f;
            return;
        }

        // ---------------------------
        // 🔥 Automatic Fire Loop
        // ---------------------------
        shotTimer += Time.deltaTime;

        if (shotTimer >= shotDelay)
        {
            FireAtNextEnemy(enemiesInRange);
            shotTimer = 0f;
        }
    }

    // -------------------------
    // 🔥 Fire Lightning Strike
    // -------------------------
    private void FireAtNextEnemy(List<GameObject> enemies)
    {
        if (enemies.Count == 0) return;

        GameObject target = enemies[enemyIndex % enemies.Count];
        enemyIndex++;

        bool isCritical;
        float finalDamage = CalculateDamage(out isCritical);

        // Every 10 charges = crit (optional behavior)
        if (currentCharges % 10 == 0)
        {
            finalDamage *= critDamage;
        }

        // Spawn projectile at enemy
        if (projectilePrefab != null)
        {
            GameObject proj = Instantiate(projectilePrefab, target.transform.position, Quaternion.identity);
            Projectile projectile = proj.GetComponent<Projectile>();

            if (projectile != null)
            {
                projectile.Setup(Vector3.zero, speed, finalDamage, duration);
            }
        }

        // Level 10 = stun upgrade
        if (level >= 10)
        {
            Enemy e = target.GetComponent<Enemy>();
            if (e != null)
                e.Stun(stunDuration);
        }

        // Use one charge
        currentCharges--;
    }

    // Thunder does not use Weapon.OnAttack
    protected override void OnAttack() { }

    // For debugging — shows range circle in editor
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
