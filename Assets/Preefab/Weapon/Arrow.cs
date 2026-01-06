using UnityEngine;

public class Arrow : Weapon
{
    [Header("References")]
    public GameObject projectilePrefab;

    protected override void OnAttack()
    {
        if (projectilePrefab == null)
            return;

        // Roll for critical hit
        bool isCritical;
        float finalDamage = CalculateDamage(out isCritical);

        // Number of arrows to fire based on projectileCount
        int arrowsToFire = Mathf.Clamp(Mathf.CeilToInt(projectileCount), 1, 10);

        for (int i = 0; i < arrowsToFire; i++)
        {
            // Random fire direction (0–360°)
            float randomAngle = Random.Range(0f, 360f);
            Quaternion fireRotation = Quaternion.Euler(0f, 0f, randomAngle);
            Vector3 spawnPos = transform.position + fireRotation * Vector3.right * 0.5f;

            // Instantiate projectile
            GameObject proj = Instantiate(projectilePrefab, spawnPos, fireRotation);

            // Setup projectile behavior
            ArrowProjectile arrowProj = proj.GetComponent<ArrowProjectile>();
            if (arrowProj != null)
            {
                arrowProj.Setup(fireRotation * Vector3.right, speed, finalDamage, duration, level);
            }

            // Visual feedback for critical hits
            if (isCritical)
            {
                SpriteRenderer sr = proj.GetComponentInChildren<SpriteRenderer>();
                if (sr != null)
                    sr.color = Color.yellow;
            }
        }
    }

    public override void LevelUp()
    {
        if (level >= maxLevel)
            return;

        level++;

        // ?? Balanced scaling per level
        switch (level)
        {
            case <= 4:
                baseDamage += 1f;
                baseCooldown = Mathf.Max(0.8f, baseCooldown - 0.05f);
                baseSpeed += 0.3f;
                break;

            case 5:
                // Unlock momentum ricochet (speed increase per bounce)
                baseDamage += 2f;
                baseCooldown = 0.7f;
                baseSpeed += 0.5f;
                duration += 1f;
                break;

            case <= 9:
                baseDamage += 1.5f;
                baseSpeed += 0.4f;
                baseCooldown = Mathf.Max(0.6f, baseCooldown - 0.05f);
                break;

            case 10:
                // Unlock explosive ricochet and extreme speed
                baseDamage += 3f;
                baseSpeed += 1f;
                duration += 1.5f;
                baseCooldown = 0.5f;
                break;
        }

        // Slightly increase arrow count every few levels
        if (level % 3 == 0)
            baseProjectileCount++;

        ApplyPlayerStats();
    }
}
