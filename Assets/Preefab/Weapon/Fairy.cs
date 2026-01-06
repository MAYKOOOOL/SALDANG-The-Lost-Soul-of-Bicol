using UnityEngine;
using System.Collections.Generic;

public class Fairy : Weapon
{
    [Header("References")]
    public GameObject projectilePrefab;  // Fairy projectile prefab

    [Header("Targeting Settings")]
    public float range = 5f; // How far the fairy can detect enemies
    public int maxTargets = 1; // Starts at 1 target, increases with level
    private List<GameObject> targets = new List<GameObject>();

    protected override void Update()
    {
        // Scan enemies each frame before firing
        FindTargets();

        base.Update(); // Handles cooldown + firing logic
    }

    protected override void OnAttack()
    {
        if (targets.Count == 0 || projectilePrefab == null)
            return;

        // Number of active fairy shots based on projectileCount
        int count = Mathf.Max(1, projectileCount);

        // Attack up to maxTargets enemies in range
        int targetCount = Mathf.Min(maxTargets, targets.Count);

        for (int t = 0; t < targetCount; t++)
        {
            GameObject target = targets[t];
            if (target == null) continue;

            // Fire multiple projectiles per target if leveled up
            for (int i = 0; i < count; i++)
            {
                // Calculate damage (crit included)
                bool isCritical;
                float finalDamage = CalculateDamage(out isCritical);

                // Determine direction
                Vector3 dir = (target.transform.position - transform.position).normalized;

                // Spawn projectile
                GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);

                // Setup projectile (damage, speed, duration)
                Projectile p = proj.GetComponent<Projectile>();
                if (p != null)
                {
                    p.Setup(dir, speed, finalDamage, duration);
                }

                // Visual feedback for crits
                if (isCritical)
                {
                    SpriteRenderer sr = proj.GetComponentInChildren<SpriteRenderer>();
                    if (sr != null)
                        sr.color = Color.yellow;
                }
            }
        }
    }

    private void FindTargets()
    {
        // Clean up destroyed enemies
        targets.RemoveAll(t => t == null);

        // Detect all enemies within range
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Enemy") && !targets.Contains(hit.gameObject))
                targets.Add(hit.gameObject);
        }

        // Sort enemies by distance (nearest first)
        targets.Sort((a, b) =>
        {
            float da = Vector2.Distance(transform.position, a.transform.position);
            float db = Vector2.Distance(transform.position, b.transform.position);
            return da.CompareTo(db);
        });
    }

    public override void LevelUp()
    {
        if (level >= maxLevel)
            return;

        level++;

        // Stat progression per level
        switch (level)
        {
            case <= 4:
                baseDamage += 0.5f;       // slight damage growth
                baseCooldown = Mathf.Max(0.3f, baseCooldown - 0.05f); // faster attack rate
                maxTargets = Mathf.Min(2 + level / 2, 3);
                break;

            case 5:
                // Unlock multi-beam shot
                baseDamage += 1f;
                baseProjectileCount += 1;
                baseCooldown = 0.25f;
                maxTargets = 3;
                break;

            case <= 9:
                baseDamage += 0.5f;
                baseProjectileCount += 1;
                baseCooldown = Mathf.Max(0.15f, baseCooldown - 0.02f);
                maxTargets = Mathf.Min(4, maxTargets + 1);
                break;

            case 10:
                // Ultimate evolution: Fairy storm
                baseDamage *= 2f;
                baseProjectileCount += 2;
                baseCooldown = 0.1f;
                maxTargets = 6;
                range += 2f; // larger targeting range
                break;
        }

        ApplyPlayerStats();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
