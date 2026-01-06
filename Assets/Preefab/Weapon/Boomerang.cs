using UnityEngine;

public class BoomerangWeapon : Weapon
{
    [Header("References")]
    public GameObject projectilePrefab;

    protected override void OnAttack()
    {
        bool isCritical;
        float finalDamage = CalculateDamage(out isCritical);

        float randomAngle = Random.Range(0f, 360f);
        Quaternion rotation = Quaternion.Euler(0f, 0f, randomAngle);
        Vector3 spawnPos = transform.position + rotation * Vector3.right * 0.8f;

        GameObject proj = Instantiate(projectilePrefab, spawnPos, rotation);

        // level 10 boomerang can stay
        bool canStay = (level >= 10);

        if (level == 10)
            proj.transform.localScale *= 1.4f;

        BoomerangProjectile boomerang = proj.GetComponent<BoomerangProjectile>();
        if (boomerang != null)
        {
            Vector3 origin = spawnPos;
            boomerang.Setup(speed, finalDamage, duration, origin, level, canStay);
        }
    }

    public override void LevelUp()
    {
        if (level >= maxLevel) return;
        level++;

        baseDamage += 2f;
        baseDuration += 0.3f;

        if (level < 10)
            baseSpeed += 0.15f;
        else
            baseSpeed += 0.5f;

        baseCooldown = Mathf.Max(0.5f, baseCooldown - 0.1f);

        ApplyPlayerStats();
    }
}
