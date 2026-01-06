using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreenManagement : MonoBehaviour
{
    public string nextSceneName = "MainMenu";
    public GameObject creditsPanel;

    public void StartGame()
    {
        Debug.Log("Loading next scene: " + nextSceneName + " (called by Animation Event)");
        SceneManager.LoadScene(nextSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        Debug.Log("Game Quit command issued.");
#endif
    }
    public void OpenCreditsPanel()
    {
        if (creditsPanel != null)
        {
            creditsPanel.SetActive(true); // Turns the panel ON
        }
    }
    public void CloseCreditsPanel()
    {
        if (creditsPanel != null)
        {
            creditsPanel.SetActive(false); // Turns the panel OFF
        }
    }
}