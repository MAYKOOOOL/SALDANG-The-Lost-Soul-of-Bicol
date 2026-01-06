using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public enum ChestType
{
    Weapon,
    Buff,
    Random
}

public class Chest : MonoBehaviour
{
    public ChestType chestType;

    public ParticleSystem particleEffect;
    public GameObject lightEffect;
    [Header("UI References")]
    public TextMeshProUGUI priceText;
    public TextMeshProUGUI interactText;
    public Image rewardImage;

    [Header("Chest Settings")]
    public int value = 0;
    public ChestManager chestManager;

    [Header("Reward Timing")]
    public float rewardDelay = 3f;
    public float iconChangeInterval = 0.1f;

    private PlayerMovement playerMovement;
    private PlayerStats playerStats;
    private PlayerEquipment playerEquipment;
    private GameObject player;

    private bool isOpened = false;
    private bool rewardReady = false;
    private bool isBuffReward = false;
    private bool waitingForReward = false;

    private float rewardTimer = 0f;
    private float iconTimer = 0f;

    private BuffData buffReward;
    private WeaponData weaponReward;
    public Sprite[] chestIcon;
    public Sprite[] openChestIcon;
    [Header("Available Icons")]
    public List<Sprite> allBuffIcons = new List<Sprite>();
    public List<Sprite> allWeaponIcons = new List<Sprite>();

    

    bool playerNear = false;

    void Start()
    {
        
        priceText.text = value.ToString();
        priceText.gameObject.SetActive(false);
        if (rewardImage) rewardImage.gameObject.SetActive(false);
        if (interactText) interactText.gameObject.SetActive(false);

        

        player = GameObject.FindGameObjectWithTag("Player");
        playerMovement = player.GetComponent<PlayerMovement>();
        playerStats = player.GetComponent<PlayerStats>();
        playerEquipment = player.GetComponent<PlayerEquipment>();

        
    }

    void Update()
    {
        if (waitingForReward)
        {
            rewardTimer += Time.deltaTime;
            iconTimer += Time.deltaTime;

            OpenChest(chestType);

            if (rewardImage && iconTimer >= iconChangeInterval)
            {
                iconTimer = 0f;
                Sprite randomSprite = GetRandomSpinIcon();
                if (randomSprite != null)
                    rewardImage.sprite = randomSprite;
            }

            if (rewardTimer >= rewardDelay)
            {
                waitingForReward = false;
                Debug.Log("[Chest] Reward roll finished — calling ChestManager.ChestOpened()");
                chestManager.ChestOpened(gameObject, player);
                UpdateInteractText();
            }
        }

        if (player != null && playerMovement != null && playerMovement.interact && playerNear)
        {
            if (!isOpened && playerStats.coins >= value)
            {
                Debug.Log("[Chest] Player opening chest...");
                if (particleEffect) particleEffect.Play();

                playerStats.AddCoins(-value);
                isOpened = true;
                waitingForReward = true;
                rewardTimer = 0f;
                iconTimer = 0f;

                if (rewardImage)
                    rewardImage.gameObject.SetActive(true);

                UpdateInteractText();
            }
            else if (isOpened && rewardReady)
            {
                Debug.Log("[Chest] Player collecting reward...");
                CollectReward();
                Destroy(gameObject);
            }
        }
    }

    public void ShowReward(GameObject iconPrefab, bool isBuff, ScriptableObject data)
    {
        isBuffReward = isBuff;
        rewardReady = true;

        if (isBuff)
            buffReward = data as BuffData;
        else
            weaponReward = data as WeaponData;

        Debug.Log($"[Chest] Showing reward: {(isBuff ? buffReward.buffName : weaponReward.weaponName)}");

        if (rewardImage != null)
        {
            rewardImage.gameObject.SetActive(true);
            GameObject iconSource = isBuff ? buffReward.prefabIcon : weaponReward.prefabIcon;
            if (iconSource != null)
            {
                Image sourceImage = iconSource.GetComponent<Image>();
                if (sourceImage != null)
                    rewardImage.sprite = sourceImage.sprite;
            }
        }

        UpdateInteractText();
    }

    private void CollectReward()
    {
        Debug.Log($"[Chest] CollectReward() — isBuff={isBuffReward}, weaponReward={weaponReward}");

        if (playerEquipment == null)
        {
            Debug.LogWarning("[Chest] PlayerEquipment is null!");
            return;
        }

        if (isBuffReward && buffReward != null)
            playerEquipment.AddBuff(buffReward);
        else if (weaponReward != null)
            playerEquipment.AddWeapon(weaponReward);

        if (rewardImage)
            rewardImage.gameObject.SetActive(false);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        playerNear = true;
        interactText.gameObject.SetActive(true);
        UpdateInteractText();

        if (!isOpened && !waitingForReward && !rewardReady)
            priceText.gameObject.SetActive(true);
        else
            priceText.gameObject.SetActive(false);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        playerNear = false;
        interactText.gameObject.SetActive(false);
        priceText.gameObject.SetActive(false);
    }

    private void UpdateInteractText()
    {
        if (!interactText) return;

        if (!isOpened)
            interactText.text = "Press E to open";
        else if (waitingForReward)
            interactText.text = "Opening...";
        else if (rewardReady)
            interactText.text = "Press E to collect reward";
    }

    private Sprite GetRandomSpinIcon()
    {
        List<Sprite> pool = new List<Sprite>();
        pool.AddRange(allBuffIcons);
        pool.AddRange(allWeaponIcons);
        if (pool.Count == 0) return null;
        return pool[Random.Range(0, pool.Count)];
    }

    public void ApplyChest(ChestType chestType)
    {
        this.chestType = chestType;
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        switch (chestType)
        {
            case ChestType.Weapon:
                sr.sprite = chestIcon[1];
                break;
            case ChestType.Buff:
                sr.sprite = chestIcon[0];
                break;
            case ChestType.Random:
                sr.sprite = chestIcon[2];
                value = 0;
                break;
        }
    }

    public void OpenChest(ChestType chestType)
    {
        lightEffect.SetActive(true);
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        switch (chestType)
        {
            case ChestType.Weapon:
                sr.sprite = openChestIcon[1];
                break;
            case ChestType.Buff:
                sr.sprite = openChestIcon[0];
                break;
            case ChestType.Random:
                sr.sprite = openChestIcon[2];
                break;
        }
    }
}
