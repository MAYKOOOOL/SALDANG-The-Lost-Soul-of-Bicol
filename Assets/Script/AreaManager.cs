using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AreaManager : MonoBehaviour
{
    public static AreaManager Instance;
    public string areaName;
    [Header("Stage Management")]
    public List<string> stageDisplayNames;   // Stores scene names
    public string mainMenuScene;
    public int currentStage = 0;
    public GameObject gameoverPanel;
    public GameObject pausePanel;

    void Awake()
    {
        // Make this persist between scenes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning("Tried to load an empty scene name!");
            return;
        }

        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError($"Scene '{sceneName}' not found in Build Settings!");
        }
    }

    public void AreaComplete()
    {
        LoadScene(mainMenuScene);
        Destroy(gameObject);
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        if (gameoverPanel != null)
            gameoverPanel.SetActive(true);
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }
}
