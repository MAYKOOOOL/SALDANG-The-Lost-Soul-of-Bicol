using UnityEngine;

public class GameStarter : MonoBehaviour
{
    public AutoDeactivate transitionObject;
    private bool started;

    private void Start()
    {
        Time.timeScale = 0f; // Freeze gameplay
    }

    private void Update()
    {
        if (!started && transitionObject.IsDone)
        {
            Time.timeScale = 1f; // Unfreeze gameplay
            started = true;
        }
    }
}
