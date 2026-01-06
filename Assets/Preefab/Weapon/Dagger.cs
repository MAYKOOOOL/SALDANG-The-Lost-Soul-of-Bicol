using UnityEngine;

public class Dagger : Weapon
{
    [Header("References")]
    public GameObject projectilePrefab;

    [Header("Rotation Settings")]
    public float rotateSpeed = 45f;  // Degrees per second

    [Header("Attack Delay")]
    public float attackDelay = 0.1f; // constant delay before each shot

    protected override void Update()
    {
        // Rotate weapon continuously around player
        transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);

        // Run base cooldown update
        base.Update();
    }

    protected override void OnAttack()
    {
        // Always fire after a constant delay
        Invoke(nameof(Fire), attackDelay);
    }

    private void Fire()
    {
        bool isCritical;
        float finalDamage = CalculateDamage(out isCritical);

        // ONE projectile only (no fan, no spread)
        Quaternion fireRotation = transform.rotation;
        Vector3 spawnPos = transform.position + fireRotation * Vector3.right * 0.8f;

        GameObject proj = Instantiate(projectilePrefab, spawnPos, fireRotation);

        Projectile p = proj.GetComponent<Projectile>();
        if (p != null)
            p.Setup(fireRotation * Vector3.right, speed, finalDamage, duration);

        if (isCritical)
        {
            SpriteRenderer sr = proj.GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
                sr.color = Color.yellow;
        }
    }

    public override void LevelUp()
    {
        if (level >= maxLevel) return;

        level++;

        // Simple linear scaling
        baseDamage += 0.3f;
        baseCooldown = Mathf.Max(0.05f, baseCooldown - 0.05f);
        baseSpeed += 0.25f;

        // Rotation speed progression
        if (level == 3) rotateSpeed = 90f;
        if (level == 7) rotateSpeed = 135f;

        if (level == 10)
        {
            rotateSpeed = 180f;
            baseCritChance += 0.15f;
            baseCritDamage *= 2f;
            baseDamage = 1f;         // low dmg but fast
            baseCooldown = 0.05f;
            baseSpeed = 10f;
        }

        ApplyPlayerStats();
    }
}
