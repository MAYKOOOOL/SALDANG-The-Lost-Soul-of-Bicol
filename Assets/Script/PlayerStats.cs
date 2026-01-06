using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    [Header("Health Stats")]
    public float maxHealth = 100f;
    public float health = 100f;

    //[Header("Base Stats (permanent, affected by buffs)")]
    //public float baseSpeed = 4f;
    //public float baseDamageAdd = 0f;
    //public float baseCollectRange = 5f;
    //public float baseCooldownAdd = 0f;
    //public float baseProjectileCountAdd = 0f;
    //public float basePojectileSpeedAdd = 0f;
    //public float baseDurationAdd = 0f;
    //public float baseKnockbackAdd = 0f;
    //public float baseCritChanceAdd = 0f;
    //public float baseCritDamageAdd = 0f;
    //public float baseCoinMultiplier = 1f;

    [Header("Current Stats (base + temporary light effects)")]
    public float speed;
    public float damageAdd;
    public float collectRange;
    public float cooldownAdd;
    public float projectileCountAdd;
    public float projectileSpeedAdd;
    public float durationAdd;
    public float knockbackAdd;
    public float critChanceAdd;
    public float critDamageAdd;
    public float coinMultiplier;

    [Header("Coin System")]
    public float coins = 0f;

    [Header("UI References")]
    public Slider healthSlider;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI coinText;

    [HideInInspector]
    public float lightPercent = 0.5f;

    private void Start()
    {
        InitializeUI();
        InitializeStats();
    }

    // ------------------------------
    // INITIALIZATION
    // ------------------------------
    public void InitializeUI()
    {
        UIScript uiScript = FindAnyObjectByType<UIScript>();

        if (healthSlider == null)
            healthSlider = uiScript?.playerHealthSlider;
        if (healthText == null)
            healthText = uiScript?.playerHealthSlider?.GetComponentInChildren<TextMeshProUGUI>();
        if (coinText == null)
            coinText = uiScript?.cointText;
    }

    public void InitializeStats()
    {
        health = Mathf.Clamp(health, 0, maxHealth);

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = health;
        }

        UpdateHealthUI();
        UpdateCoinUI();

        // Initial stats update
        //AdjustStatsBasedOnLight(lightPercent);
    }

    // ------------------------------
    // HEALTH SYSTEM
    // ------------------------------
    public void TakeDamage(float damage)
    {
        health -= damage;
        health = Mathf.Clamp(health, 0, maxHealth);
        UpdateHealthUI();

        if (health <= 0)
            Die();
    }

    public void Heal(float amount)
    {
        health += amount;
        health = Mathf.Clamp(health, 0, maxHealth);
        UpdateHealthUI();
    }

    public void Die()
    {
        FindAnyObjectByType<UIScript>()?.GameOver();
    }

    // ------------------------------
    // COIN SYSTEM
    // ------------------------------
    public void AddCoins(float value)
    {
        coins += value * coinMultiplier;
        UpdateCoinUI();
    }

    public void SetCoins(float value)
    {
        coins = value;
        UpdateCoinUI();
    }

    // ------------------------------
    // UI UPDATE METHODS
    // ------------------------------
    public void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = health;
        }

        if (healthText != null)
            healthText.text = $"{health}/{maxHealth}";
    }

    public void UpdateCoinUI()
    {
        if (coinText != null)
            coinText.text = coins.ToString("0");
    }

    // ------------------------------
    // PLAYER DATA SAVE/LOAD
    // ------------------------------
    public void ApplySavedData(float savedHealth, int savedCoins)
    {
        health = savedHealth > 0 ? Mathf.Clamp(savedHealth, 0, maxHealth) : maxHealth;
        coins = savedCoins;

        UpdateHealthUI();
        UpdateCoinUI();
    }

    // ------------------------------
    // TEMPORARY LIGHT EFFECTS
    // ------------------------------
    //public void AdjustStatsBasedOnLight(float newLightPercent)
    //{
    //    lightPercent = Mathf.Clamp01(newLightPercent);

    //    // Start from base stats (equipment buffs included)
    //    speed = baseSpeed;
    //    damageAdd = baseDamageAdd;
    //    collectRange = baseCollectRange;
    //    cooldownAdd = baseCooldownAdd;
    //    projectileCountAdd = baseProjectileCountAdd;
    //    durationAdd = baseDurationAdd;
    //    knockbackAdd = baseKnockbackAdd;
    //    critChanceAdd = baseCritChanceAdd;
    //    critDamageAdd = baseCritDamageAdd;
    //    coinMultiplier = baseCoinMultiplier;

    //    // Apply temporary light adjustments
    //    if (lightPercent >= 0.9f)
    //    {
    //        speed += 3f;
    //        damageAdd += 2f;
    //        collectRange += 5f;
    //        cooldownAdd += 0.2f;
    //    }
    //    else if (lightPercent >= 0.7f)
    //    {
    //        speed += 0.8f;
    //        damageAdd += 1f;
    //        collectRange += 2f;
    //    }
    //    else if (lightPercent >= 0.5f)
    //    {
    //        cooldownAdd -= 0.2f;
    //    }
    //    else if (lightPercent >= 0.4f)
    //    {
    //        speed -= 0.8f;
    //        damageAdd -= 0.5f;
    //        collectRange -= 0.5f;
    //    }
    //    else if (lightPercent >= 0.3f)
    //    {
    //        speed -= 1.5f;
    //        damageAdd -= 1f;
    //        collectRange -= 1f;
    //    }
    //    else if (lightPercent >= 0.2f)
    //    {
    //        speed -= 2.2f;
    //        damageAdd -= 1.5f;
    //        collectRange -= 1.5f;
    //    }
    //    else if (lightPercent > 0f)
    //    {
    //        speed -= 2.7f;
    //        damageAdd -= 2f;
    //        collectRange -= 2f;
    //    }
    //    else
    //    {
    //        speed -= 3f;
    //        damageAdd -= 3f;
    //        collectRange -= 2.5f;
    //    }

    //    // Update weapons if any
    //    foreach (Weapon w in FindObjectsOfType<Weapon>())
    //    {
    //        w.ApplyPlayerStats();
    //    }
    //}
}
