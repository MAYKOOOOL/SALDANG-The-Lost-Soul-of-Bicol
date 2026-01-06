using UnityEngine;

using UnityEngine.SceneManagement;



public class GameModeManager : MonoBehaviour

{

    [SerializeField] private GameObject gameModePanel;

    [SerializeField] private GameObject upgradePanel;

    [SerializeField] private GameObject settingsPanel;

    [SerializeField] private Scene sceneLoader;



    private void Start()

    {

        // Set initial states to hidden

        if (gameModePanel != null)

        {

            gameModePanel.SetActive(false);

        }

        if (upgradePanel != null)

        {

            upgradePanel.SetActive(false);

        }

        if (settingsPanel != null) // Initialize new panel state

        {

            settingsPanel.SetActive(false);

        }

    }



    // --- Game Mode Panel Functions ---



    public void OpenGameModePanel()

    {

        if (gameModePanel != null)

        {

            gameModePanel.SetActive(true);

            Debug.Log("Game Mode Selection Panel Opened.");

        }

    }



    public void CloseGameModePanel()

    {

        if (gameModePanel != null)

        {

            gameModePanel.SetActive(false);

            Debug.Log("Game Mode Selection Panel Closed.");

        }

    }



    public void SelectGameModeAndLoadScene(string sceneName)

    {

        if (sceneLoader != null)

        {

            if (gameModePanel != null)

            {

                gameModePanel.SetActive(false);

            }



            sceneLoader.LoadScene(sceneName);



            Debug.Log("Loading Scene: " + sceneName);

        }

        else

        {

            Debug.LogError("Scene Loader is not assigned in the Inspector!");

        }

    }



    // --- Upgrade Panel Functions ---



    public void OpenUpgradePanel()

    {

        if (upgradePanel != null)

        {

            upgradePanel.SetActive(true);

            Debug.Log("Upgrade Panel Opened.");

        }

    }



    public void CloseUpgradePanel()

    {

        if (upgradePanel != null)

        {

            upgradePanel.SetActive(false);

            Debug.Log("Upgrade Panel Closed.");

        }

        else

        {

            Debug.LogError("Upgrade Panel GameObject is not assigned in the Inspector!");

        }

    }



    // --- Settings Panel Functions (NEW) ---



    public void OpenSettingsPanel()

    {

        if (settingsPanel != null)

        {

            settingsPanel.SetActive(true);

            Debug.Log("Settings Panel Opened.");

        }

    }



    public void CloseSettingsPanel()

    {

        if (settingsPanel != null)

        {

            settingsPanel.SetActive(false);

            Debug.Log("Settings Panel Closed.");

        }

        else

        {

            Debug.LogError("Settings Panel GameObject is not assigned in the Inspector!");

        }

    }

}