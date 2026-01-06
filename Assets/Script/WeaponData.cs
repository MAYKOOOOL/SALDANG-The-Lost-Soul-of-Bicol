using UnityEngine;

public class WeaponData : ScriptableObject
{
    public string weaponName;
    [TextArea] public string description;


    [Header("Prefabs")]
    public GameObject weaponPrefab;   // the actual weapon prefab with Weapon script
    public GameObject prefabIcon;     // the UI icon prefab for grids or reward popup
}
