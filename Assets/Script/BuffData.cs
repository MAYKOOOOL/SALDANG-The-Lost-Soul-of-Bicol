using UnityEngine;

[CreateAssetMenu(menuName = "Game/Buff Data")]
public class BuffData : ScriptableObject
{
    public string buffName;
    [TextArea] public string description;

    [Header("Prefab")]
    public GameObject prefabIcon; // UI icon for buff grid
}
