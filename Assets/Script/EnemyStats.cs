using UnityEngine;

[System.Serializable]
public class EnemyStats : MonoBehaviour
{
    [Header("Basic Stats")]
    public float health = 100f;
    public float speed = 3f;
    public float attackRange = 2f;
    public float attackDamage = 10f;
    public float attackCooldown = 1f;
    public float coinDropAmount = 5;



    
}