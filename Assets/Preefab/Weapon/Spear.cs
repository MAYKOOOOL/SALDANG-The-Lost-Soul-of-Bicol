using UnityEngine;

public class Spear : Weapon
{
    [Header("References")]
    public GameObject projectilePrefab;

    protected override void OnAttack()
    {
        Fire();
    }

    private void Fire()
    {
        int projCount = projectileCount; // now strictly int

        // Roll for critical damage
        bool isCritical;
        float finalDamage = CalculateDamage(out isCritical);

        for (int i = 0; i < projCount; i++)
        {
            float randomAngle = Random.Range(0f, 360f);
            Quaternion fireRotation = Quaternion.Euler(0f, 0f, randomAngle);

            Vector3 spawnPos = transform.position + fireRotation * Vector3.right * 1.5f;

            GameObject proj = Instantiate(projectilePrefab, spawnPos, fireRotation);
            Projectile p = proj.GetComponent<Projectile>();
            if (p != null)
            {
                p.Setup(fireRotation * Vector3.right, speed, finalDamage, duration);
            }

            // Optional: indicate critical visually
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
        if (level >= maxLevel) return;

        level++;

        // Gradual stat scaling
        damage += 2f;       // high damage scaling
        cooldown = Mathf.Max(0.8f, cooldown - 0.1f);
        speed += 0.5f;      // faster projectiles at higher levels
        projectileCount += 1; // integer increment

        if (level == 10)
        {
            damage *= 2.5f;
            speed += 2f; // very fast at max level
        }
    }
}
