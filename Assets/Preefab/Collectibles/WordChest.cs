using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WordChest : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI interactText;
    public TextMeshProUGUI priceText;
    public Image rewardImage;

    [Header("Chest Appearance")]
    public Sprite closedChestSprite;
    public Sprite openChestSprite;
    public GameObject lightEffect;

    [Header("Chest Settings")]
    public int value = 100;
    public float rewardDelay = 3f;
    public float iconChangeInterval = 0.07f;

    private SpriteRenderer sr;
    private bool playerNear = false;
    private bool isOpened = false;
    private bool waitingForReward = false;
    private bool rewardReady = false;

    private float rewardTimer = 0f;
    private float iconTimer = 0f;

    public int letterIndexToGive;
    public WordsManager wordsManager;

    private PlayerMovement playerMovement;
    private PlayerStats playerStats;
    private Animator anim;

    void Start()
    {
        interactText = FindAnyObjectByType<UIScript>().interactText;
        sr = GetComponentInChildren<SpriteRenderer>();
        wordsManager = FindAnyObjectByType<WordsManager>();

        playerMovement = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        playerStats = playerMovement.GetComponent<PlayerStats>();
        anim = FindAnyObjectByType<UIScript>().words.GetComponent<Animator>();

        if (rewardImage) rewardImage.gameObject.SetActive(false);
        if (interactText) interactText.gameObject.SetActive(false);
        if (priceText)
        {
            priceText.text = value.ToString();
            priceText.gameObject.SetActive(false);
        }
        if (lightEffect) lightEffect.SetActive(false);

        Invoke(nameof(RandomizeLetter), 0.5f);
    }

    void Update()
    {
        if (waitingForReward)
        {
            rewardTimer += Time.deltaTime;
            iconTimer += Time.deltaTime;

            if (iconTimer >= iconChangeInterval)
            {
                iconTimer = 0f;
                ShowRandomSpinLetter();
            }

            if (rewardTimer >= rewardDelay)
            {
                waitingForReward = false;
                rewardReady = true;

                rewardImage.sprite = wordsManager.letters[letterIndexToGive];
                UpdateInteractText();
            }
        }

        if (playerNear && playerMovement.interact)
        {
            if (!isOpened)
                TryOpenChest();
            else if (rewardReady)
                CollectReward();
        }
    }

    private void TryOpenChest()
    {
        if (playerStats.coins < value)
        {
            interactText.text = "Not enough coins";
            return;
        }

        playerStats.AddCoins(-value);

        isOpened = true;
        waitingForReward = true;

        rewardTimer = 0f;
        iconTimer = 0f;

        if (sr) sr.sprite = openChestSprite;
        if (lightEffect) lightEffect.SetActive(true);
        if (rewardImage) rewardImage.gameObject.SetActive(true);
        if (priceText) priceText.gameObject.SetActive(false);

        interactText.text = "Opening...";
    }

    private void CollectReward()
    {
        anim.Play("WordsAnim", -1, 0f);
        wordsManager.CollectLetter(letterIndexToGive);

        if (rewardImage)
            rewardImage.gameObject.SetActive(false);
        if (wordsManager != null)
            wordsManager.activeWordChest = null;

        wordsManager.SpawnWordChest();
        
        Destroy(gameObject);
    }

    private void RandomizeLetter()
    {
        if (wordsManager.currentWordIndices.Count > 0)
        {
            int randomSlot = Random.Range(0, wordsManager.currentWordIndices.Count);
            letterIndexToGive = wordsManager.currentWordIndices[randomSlot];
            Debug.Log("Chest letter index: " + letterIndexToGive);
        }
    }

    private void ShowRandomSpinLetter()
    {
        int r = Random.Range(0, wordsManager.letters.Length);
        rewardImage.sprite = wordsManager.letters[r];
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        playerNear = true;
        interactText.gameObject.SetActive(true);
        UpdateInteractText();

        if (!isOpened)
            priceText.gameObject.SetActive(true);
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
        if (!isOpened)
            interactText.text = "Press E to open";
        else if (waitingForReward)
            interactText.text = "Opening...";
        else if (rewardReady)
            interactText.text = "Press E to collect";
    }
}
