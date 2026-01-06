using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject mainTutorialPanel;
    public GameObject[] tutorialPages;

    [Header("Logic")]
    private int currentPageIndex = 0;

    public void OpenTutorialPanel()
    {
        if (mainTutorialPanel != null)
        {
            mainTutorialPanel.SetActive(true);
            currentPageIndex = 0; 
            UpdateTutorialUI();
        }
    }

    public void CloseTutorialPanel()
    {
        if (mainTutorialPanel != null)
        {
            mainTutorialPanel.SetActive(false);
        }
    }


    public void GoToNextPage()
    {
        if (currentPageIndex < tutorialPages.Length - 1)
        {
            currentPageIndex++;
            UpdateTutorialUI();
        }
    }

    public void GoToPreviousPage()
    {
        if (currentPageIndex > 0)
        {
            currentPageIndex--;
            UpdateTutorialUI();
        }
    }


    private void UpdateTutorialUI()
    {
        for (int i = 0; i < tutorialPages.Length; i++)
        {
            tutorialPages[i].SetActive(i == currentPageIndex);
        }
    }
}