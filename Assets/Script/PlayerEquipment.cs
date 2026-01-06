using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerEquipment : MonoBehaviour
{
    [Header("Starting Weapon")]
    public WeaponData startingWeapon;

    [Header("Inventory")]
    public List<GameObject> weaponObjects = new List<GameObject>();
    public List<BuffData> buffs = new List<BuffData>();
    public List<WeaponData> weapon = new List<WeaponData>();
    public Dictionary<BuffData, int> buffCounts = new Dictionary<BuffData, int>();

    [Header("UI Parents")]
    public Transform weaponIconParent;
    public Transform buffIconParent;
    private PlayerStats playerStats;

    

    void Start()
    {
        weaponIconParent = FindAnyObjectByType<UIScript>()?.weaponIcon;
        buffIconParent = FindAnyObjectByType<UIScript>()?.buffIcon;
        playerStats = GetComponent<PlayerStats>();
        AddWeapon(startingWeapon);
    }

    public void AddWeapon(WeaponData data)
    {
        if (data == null)
        {
            Debug.LogWarning("[PlayerEquipment] AddWeapon called with null data!");
            return;
        }

        Debug.Log($"[PlayerEquipment] Attempting to add weapon: {data.weaponName}");

        GameObject existingWeapon = weaponObjects.Find(w => w.GetComponent<Weapon>().weaponName == data.weaponName);

        if (existingWeapon != null)
        {
            Debug.Log($"[PlayerEquipment] Weapon already owned: {data.weaponName}. Leveling up.");
            existingWeapon.GetComponent<Weapon>().LevelUp();
            FindAnyObjectByType<UIScript>().ShowAnnouncement($"{data.weaponName} leveled up to {existingWeapon.GetComponent<Weapon>().level}!", 2f, Color.white);
        }
        else
        {
            Debug.Log($"[PlayerEquipment] Instantiating new weapon prefab: {data.weaponPrefab.name}");
            GameObject w = Instantiate(data.weaponPrefab, transform.position, Quaternion.identity, transform);
            weaponObjects.Add(w);
            FindAnyObjectByType<UIScript>().ShowAnnouncement($"{data.weaponName} collected!", 2f, Color.white);
            if (weaponIconParent && data.prefabIcon)
            {
                Instantiate(data.prefabIcon, weaponIconParent);
                Debug.Log($"[PlayerEquipment] Added weapon icon for {data.weaponName}");
            }
        }

        foreach (GameObject w in weaponObjects)
        {
            if (w != null)
                w.GetComponent<Weapon>().ApplyPlayerStats();
        }

        FindAnyObjectByType<UIScript>().UpdateWeaponIconLevels(weaponObjects);
    }

    public void AddBuff(BuffData data)
    {
        if (data == null)
        {
            Debug.LogWarning("[PlayerEquipment] AddBuff called with null data!");
            return;
        }

        Debug.Log($"[PlayerEquipment] Adding buff: {data.buffName}");
        UIScript ui = FindAnyObjectByType<UIScript>();

        // Already owned? Increase stack
        if (buffCounts.ContainsKey(data))
        {
            buffCounts[data]++;

            // Update existing icon count
            foreach (Transform icon in buffIconParent)
            {
                BuffIconDisplay display = icon.GetComponent<BuffIconDisplay>();
                if (display && display.buffData == data)
                {
                    display.UpdateCount(buffCounts[data]);
                    break;
                }
            }

            // 🔥 NEW — Announcement for stacking
            if (ui)
            {
                ui.ShowAnnouncement(
                    $"{data.buffName} increased to {buffCounts[data]}x!",
                    2f,
                    Color.yellow
                );
            }
        }
        else
        {
            // First time collecting this buff
            buffs.Add(data);
            buffCounts[data] = 1;

            // Create icon
            if (buffIconParent && data.prefabIcon)
            {
                GameObject icon = Instantiate(data.prefabIcon, buffIconParent);
                BuffIconDisplay display = icon.GetComponent<BuffIconDisplay>();
                if (display)
                {
                    display.buffData = data;
                    display.UpdateCount(1);
                }
            }

            // 🔥 NEW — Announcement for first pickup
            if (ui)
            {
                ui.ShowAnnouncement(
                    $"{data.buffName} collected! (1x)",
                    2f,
                    Color.yellow
                );
            }
        }

        ApplyBuff(data);
    }

    private void ApplyBuff(BuffData data)
    {
        if (playerStats == null) return;

        switch (data.buffName)
        {
            case "Damage Up":
                playerStats.damageAdd += 2f;
                break;
            case "Move Speed Up":
                playerStats.speed += 0.5f;
                break;
            case "Attack Speed Up":
                playerStats.cooldownAdd += 0.1f;
                break;
            case "Projectile Speed Up":
                playerStats.projectileCountAdd += 1f;
                break;
            case "Duration Up":
                playerStats.durationAdd += 1f;
                break;
            case "Crit Chance Up":
                playerStats.critChanceAdd += 0.05f;
                break;
            case "Crit Damage Up":
                playerStats.critDamageAdd += 0.2f;
                break;
            case "Knockback Up":
                playerStats.knockbackAdd += 0.5f;
                break;
            case "Speed Up":
                playerStats.projectileSpeedAdd += 0.2f;
                break;
            case "Coin Multiplier Up":
                playerStats.coinMultiplier += 0.1f;
                break;
            case "Projectile Count Up":
                playerStats.projectileCountAdd += 1f;
                break;
        }

        foreach (GameObject w in weaponObjects)
        {
            if (w != null)
                w.GetComponent<Weapon>().ApplyPlayerStats();
        }
    }
}
