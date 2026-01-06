using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WordsManager : MonoBehaviour
{
    public int wordsCompleted = 0;

    [Header("Word Chest Settings")]
    public GameObject wordChestPrefab;    // Assign your WordChest prefab here
    public Transform spawnCenter;         // Where it spawns
    public float spawnOffsetX = 30f;
    public float spawnOffsetY = 30f;

    public GameObject activeWordChest;   // Keep track of the spawned chest

    [Header("Word Settings")]
    public List<string> words = new List<string>();    // List of words
    public Sprite[] letters;                           // 0 = question mark, 1 = A, 2 = B, ...
    public Image[] letterSlots;                        // UI slots for showing letters

    public List<int> currentWordIndices = new List<int>(); // current word as indices
    private int wordLength;

    void Start()
    {
        SetRandomWord();
        SpawnWordChest();
    }

    public void SetRandomWord()
    {
        if (words.Count == 0) return;

        string word = words[Random.Range(0, words.Count)].ToUpper();
        currentWordIndices.Clear();
        wordLength = word.Length;

        for (int i = 0; i < wordLength; i++)
        {
            int index = LetterToIndex(word[i]);
            currentWordIndices.Add(index);
        }

        // Reset UI slots
        for (int i = 0; i < letterSlots.Length; i++)
        {
            if (i < wordLength)
                letterSlots[i].sprite = letters[0]; // question mark
            else
                letterSlots[i].gameObject.SetActive(false);
        }
    }

    private int LetterToIndex(char c)
    {
        c = char.ToUpper(c);       // ensure uppercase
        return (int)c - 64;        // 'A'=65, so A=1, B=2, etc.
    }

    public void CollectLetter(int letterIndex)
    {
        // Fill the first empty slot that matches this letter
        for (int i = 0; i < currentWordIndices.Count; i++)
        {
            if (currentWordIndices[i] == letterIndex && letterSlots[i].sprite == letters[0])
            {
                letterSlots[i].sprite = letters[letterIndex];

                FindAnyObjectByType<UIScript>()?.ShowAnnouncement($"Letter {IndexToLetter(letterIndex)} Collected!", 2f,Color.yellow);
                break; // only fill first empty slot for this letter
            }
        }

        CheckWordComplete();
    }

    private void CheckWordComplete()
    {
        for (int i = 0; i < wordLength; i++)
        {
            if (letterSlots[i].sprite == letters[0])
                return; // still has empty slots
        }

        wordsCompleted++;
        Debug.Log("Word Completed! Total: " + wordsCompleted);
        FindAnyObjectByType<UIScript>()?.ShowAnnouncement($"Word Complete! ({wordsCompleted})", 3f, Color.yellow);
        // Reset all slots and pick a new word
        SetRandomWord();
    }

    public void SpawnWordChest()
    {
        // Only spawn if there isn’t already an active word chest
        if (activeWordChest != null) return;

        Vector3 spawnPos = spawnCenter.position +
                           new Vector3(Random.Range(-spawnOffsetX, spawnOffsetX),
                                       Random.Range(-spawnOffsetY, spawnOffsetY),
                                       0f);

        activeWordChest = Instantiate(wordChestPrefab, spawnPos, Quaternion.identity);

        // Optional: assign the WordsManager reference to the chest
        WordChest chestScript = activeWordChest.GetComponent<WordChest>();
        if (chestScript != null)
        {
            chestScript.wordsManager = this;
            chestScript.value = 100; // keep fixed price
        }
    }

    private char IndexToLetter(int index)
    {
        return (char)(index + 64); // 1=A, 2=B, etc.
    }
}
