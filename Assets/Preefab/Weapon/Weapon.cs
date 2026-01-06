using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    [Header("General Info")]
    public string weaponName = "Base Weapon";
    protected PlayerStats playerStats;

    // NEW: Reference to the weapon-specific audio controller
    protected WeaponAudioController weaponAudioController;

    [Header("Weapon Stats")]
    public float baseDamage = 10f;
    public float baseSpeed = 5f;
    public float baseDuration = 2f;
    public float baseCooldown = 1f;
    public int baseProjectileCount = 1;
    public float baseCritChance = 0.1f;
    public float baseCritDamage = 2f;

    [Header("Level Settings")]
    public int level = 1;
    public int maxLevel = 10;

    // Actual values after modifiers
    protected float damage;
    protected float speed;
    protected float duration;
    protected float cooldown;
    protected int projectileCount;
    protected float critChance;
    protected float critDamage;

    protected float cooldownTimer;

    protected virtual void Start()
    {
        playerStats = FindAnyObjectByType<PlayerStats>();

        // NEW: Get the WeaponAudioController from the same GameObject
        weaponAudioController = GetComponent<WeaponAudioController>();
        if (weaponAudioController == null)
            Debug.LogError($"WeaponAudioController missing on {gameObject.name}. Sound effects will not play.");

        ApplyPlayerStats();
    }

    protected virtual void Update()
    {
        ApplyPlayerStats();
        cooldownTimer += Time.deltaTime;

        if (cooldownTimer >= cooldown)
        {
            // NEW: Play the attack sound effect BEFORE calling OnAttack
            if (weaponAudioController != null)
            {
                weaponAudioController.PlayAttackSFX();
            }

            OnAttack();
            cooldownTimer = 0f;
        }
    }

    protected abstract void OnAttack();

    public virtual void ApplyPlayerStats()
    {
        if (playerStats == null) return;

        damage = baseDamage + playerStats.damageAdd;
        speed = baseSpeed + playerStats.projectileSpeedAdd;
        duration = baseDuration + playerStats.durationAdd;
        cooldown = Mathf.Max(0.1f, baseCooldown - playerStats.cooldownAdd);
        projectileCount = baseProjectileCount + Mathf.FloorToInt(playerStats.projectileCountAdd);
        critChance = baseCritChance + playerStats.critChanceAdd;
        critDamage = baseCritDamage + playerStats.critDamageAdd;
    }

    protected float CalculateDamage(out bool isCritical)
    {
        isCritical = Random.value < critChance;
        return isCritical ? damage * critDamage : damage;
    }

    public virtual void LevelUp()
    {
        if (level >= maxLevel)
            return;

        level++;

        baseDamage += 1f;
        baseSpeed += 0.2f;
        baseCooldown = Mathf.Max(0.1f, baseCooldown - 0.05f);

        ApplyPlayerStats();
    }
}