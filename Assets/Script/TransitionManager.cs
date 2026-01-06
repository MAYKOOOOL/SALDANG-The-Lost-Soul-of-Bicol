using UnityEngine;

public class RandomTransitionManager : MonoBehaviour
{
    public static RandomTransitionManager Instance;

    [Header("Transition Prefabs (Assign in Inspector)")]
    public GameObject[] transitions;   // Transition1, Transition2, etc.

    private void Awake()
    {
        // Basic Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Instantiates a random transition prefab and returns it.
    /// </summary>
    public GameObject PlayRandomTransition()
    {
        if (transitions.Length == 0)
        {
            Debug.LogWarning("No transitions assigned in RandomTransitionManager!");
            return null;
        }

        int index = Random.Range(0, transitions.Length);  // Pick random transition
        GameObject chosen = Instantiate(transitions[index]);

        return chosen;
    }
}
