using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System;

public class UIScript : MonoBehaviour
{
    [Header("UI References")]
    public Slider playerHealthSlider;
    public Slider waveSlider;
    public Slider lampSlider;
    public TextMeshProUGUI cointText;
    public Transform weaponIcon; // parent for weapon icons
    public Transform buffIcon;
    public TextMeshProUGUI interactText;
    public GameObject words;
    public TextMeshProUGUI finalTimer;
    public TextMeshProUGUI wordText;

    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject gameFinisehdPanel;

    [Header("Announcements")]
    public Transform announcementParent;
    public GameObject announcementText;
    public float announcementTimer = 0f;

    [Header("Boss UI")]
    public GameObject bossParent;
    public Slider bossHealth;
    public float bossHealthFillSpeed = 1f; // how fast it fills up

    private bool isBossHealthFilling = false;
    private float targetBossHealth = 0f;

    void Update()
    {
        // Handle boss health bar intro animation
        if (isBossHealthFilling && bossHealth != null)
        {
            bossHealth.value = Mathf.MoveTowards(bossHealth.value, targetBossHealth, bossHealthFillSpeed * Time.deltaTime);

            // Stop when full
            if (Mathf.Approximately(bossHealth.value, targetBossHealth))
                isBossHealthFilling = false;
        }
    }

    /// <summary>
    /// Displays a temporary announcement message for the given duration.
    /// </summary>
    public void ShowAnnouncement(string message, float duration, Color color)
    {
        if (announcementText == null)
        {
            Debug.LogWarning("Announcement Text is not assigned in UIScript!");
            return;
        }

        TextMeshProUGUI text = Instantiate(announcementText, announcementParent).GetComponent<TextMeshProUGUI>();
        text.text = message;
        text.color = color;
        Destroy(text.gameObject, duration);
    }

    public void UpdateWeaponIconLevels(List<GameObject> weaponObjects)
    {
        if (weaponIcon == null || weaponObjects == null)
            return;

        for (int i = 0; i < weaponIcon.childCount; i++)
        {
            Transform icon = weaponIcon.GetChild(i);

            if (i < weaponObjects.Count && weaponObjects[i] != null)
            {
                Weapon weapon = weaponObjects[i].GetComponent<Weapon>();
                if (weapon != null)
                {
                    TextMeshProUGUI levelText = icon.GetComponentInChildren<TextMeshProUGUI>();
                    if (levelText != null)
                        levelText.text = $"Lv{weapon.level}";
                }
            }
        }
    }

    public void UpdateBuffIcons()
    {

    }

    public void Pause()
    {
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }

    public void Quit(string sceneName)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            Destroy(player);

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    public void GameOver()
    {
        StageManager stageManager = FindAnyObjectByType<StageManager>();

        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);

        if(stageManager.isEndlessMode)
        {
            wordText.gameObject.SetActive(true);
            wordText.text = $"{FindAnyObjectByType<WordsManager>()?.wordsCompleted}";

        }
        else
        {
            wordText.gameObject.SetActive(false);
        }

        float timer = stageManager.timerCountup; // in seconds
        TimeSpan time = TimeSpan.FromSeconds(timer);

        finalTimer.text = time.ToString(@"mm\:ss");
    }

    public void InteractText(string text, bool active)
    {
        interactText.gameObject.SetActive(active);
        interactText.text = text;
    }

    /// <summary>
    /// Activates boss health UI and animates its fill from 0 to max.
    /// </summary>
    public void ActivateBossHealth()
    {
        if (bossHealth == null) return;

        // Disable wave UI
        if (waveSlider != null)
            waveSlider.gameObject.SetActive(false);

        // Show boss bar
        bossParent.SetActive(true);

        // Reset and set up fill
        bossHealth.value = 0f;
        Snake snake = FindAnyObjectByType<Snake>();

        if (snake != null)
        {
            bossHealth.maxValue = snake.health;
            targetBossHealth = bossHealth.maxValue;
            isBossHealthFilling = true;
        }
        else
        {
            Debug.LogWarning("No Snake found to assign boss health bar!");
        }
    }

    /// <summary>
    /// Updates boss health value dynamically.
    /// </summary>
    public void UpdateBossHealth(float currentHealth)
    {
        if (bossHealth != null)
            bossHealth.value = Mathf.Clamp(currentHealth, 0f, bossHealth.maxValue);
    }

    public void ShowWords()
    {
        Animator anim = words.GetComponent<Animator>();

        anim.Play("WordsAnim", 0, 0f);
        anim.Update(0f); // forces restart instantly
    }

    public void GameFinished()
    {
        gameFinisehdPanel.SetActive(true);
    }
}
