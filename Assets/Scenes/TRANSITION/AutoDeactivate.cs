using UnityEngine;

public class AutoDeactivate : MonoBehaviour
{
    public bool IsDone { get; private set; }

    private void OnEnable()
    {
        IsDone = false;
        StartCoroutine(DeactivateAfterDelay());
    }

    private System.Collections.IEnumerator DeactivateAfterDelay()
    {
        yield return new WaitForSecondsRealtime(4.5f); // ignores Time.timeScale
        IsDone = true;
        gameObject.SetActive(false);
    }
}
