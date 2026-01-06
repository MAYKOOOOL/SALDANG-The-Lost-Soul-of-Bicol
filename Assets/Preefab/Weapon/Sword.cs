using UnityEngine;

public class Sword : Weapon
{
    [Header("References")]
    public GameObject projectilePrefab;
    private Rotation rotationScript;

    [Header("Attack Delay")]
    public float minAttackDelay = 0.1f;
    public float maxAttackDelay = 0.3f;

    protected override void Start()
    {
        base.Start();
        rotationScript = transform.parent != null
            ? transform.parent.GetComponentInChildren<Rotation>()
            : GetComponentInChildren<Rotation>();
    }

    // ---------------------------------------------------------
    // ATTACK WITH RANDOM INVOKE DELAY
    // ---------------------------------------------------------
    protected override void OnAttack()
    {
        if (rotationScript == null || projectilePrefab == null)
            return;

        float delay = Random.Range(minAttackDelay, maxAttackDelay);
        Invoke(nameof(DoAttack), delay);
    }

    private void DoAttack()
    {
        bool isCritical;
        float finalDamage = CalculateDamage(out isCritical);

        if (level >= 10)
            FireInFourDirections(finalDamage, isCritical);
        else if (level >= 5)
            FireFrontAndBack(finalDamage, isCritical);
        else
            FireForward(finalDamage, isCritical);
    }

    // ---------------------------------------------------------
    // FIRING PATTERNS
    // ---------------------------------------------------------
    private void FireForward(float damage, bool isCritical)
    {
        int count = Mathf.CeilToInt(projectileCount);
        Quaternion forwardRotation = rotationScript.transform.rotation;

        for (int i = 0; i < count; i++)
            SpawnProjectile(forwardRotation, damage, isCritical);
    }

    private void FireFrontAndBack(float damage, bool isCritical)
    {
        int count = Mathf.CeilToInt(projectileCount);
        Quaternion forward = rotationScript.transform.rotation;
        Quaternion backward = forward * Quaternion.Euler(0, 0, 180f);

        for (int i = 0; i < count; i++)
        {
            SpawnProjectile(forward, damage, isCritical);
            SpawnProjectile(backward, damage, isCritical);
        }
    }

    private void FireInFourDirections(float damage, bool isCritical)
    {
        int count = Mathf.CeilToInt(projectileCount);
        Quaternion[] dirs = new Quaternion[]
        {
            rotationScript.transform.rotation,
            rotationScript.transform.rotation * Quaternion.Euler(0, 0, 180f),
            rotationScript.transform.rotation * Quaternion.Euler(0, 0, 90f),
            rotationScript.transform.rotation * Quaternion.Euler(0, 0, -90f)
        };

        foreach (var dir in dirs)
        {
            for (int i = 0; i < count; i++)
                SpawnProjectile(dir, damage, isCritical);
        }
    }

    // ---------------------------------------------------------
    // PROJECTILE SPAWN
    // ---------------------------------------------------------
    private void SpawnProjectile(Quaternion direction, float damage, bool isCritical)
    {
        Vector3 spawnPos = rotationScript.transform.position + direction * Vector3.right * 0.8f;
        GameObject proj = Instantiate(projectilePrefab, spawnPos, direction);

        Projectile p = proj.GetComponent<Projectile>();
        if (p != null)
            p.Setup(direction * Vector3.right, speed, damage, duration);

        if (isCritical)
        {
            SpriteRenderer sr = proj.GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
                sr.color = Color.yellow;
        }
    }

    // ---------------------------------------------------------
    // LEVEL UP
    // ---------------------------------------------------------
    public override void LevelUp()
    {
        if (level >= maxLevel)
            return;

        level++;

        switch (level)
        {
            case 2:
                baseDamage += 1f;
                baseCooldown = Mathf.Max(0.5f, baseCooldown - 0.05f);
                baseProjectileCount += 1;
                break;
            case <= 4:
                baseDamage += 1.5f;
                baseCooldown = Mathf.Max(0.4f, baseCooldown - 0.05f);
                baseSpeed += 0.5f;
                break;
            case 5:
                baseDamage += 2f;
                baseProjectileCount += 1;
                baseCooldown -= 0.1f;
                break;
            case <= 9:
                baseDamage += 2f;
                baseSpeed += 0.3f;
                baseCooldown = Mathf.Max(0.3f, baseCooldown - 0.05f);
                break;
            case 10:
                baseDamage += 3f;
                baseProjectileCount += 1;
                baseSpeed += 0.5f;
                baseCooldown = 0.25f;
                break;
        }

        ApplyPlayerStats();
    }
}
