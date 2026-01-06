using UnityEngine;

public class Body : MonoBehaviour
{
    [Header("Follow Settings")]
    public GameObject target;        // The segment or head to follow
    public float baseFollowSpeed = 0.9f;
    public float rotationSpeed = 10f;
    public float followDelay = 0.2f;

    [Header("Distance Control")]
    public float minDistance = 0.3f; // Minimum spacing between parts

    private Snake snake;

    void Start()
    {
        snake = FindAnyObjectByType<Snake>();
    }

    void Update()
    {
        if (target == null) return;

        // Dynamically scale follow speed
        float followSpeed = baseFollowSpeed;
        if (snake != null)
            followSpeed = baseFollowSpeed * (snake.speed / 3f);

        // Compute direction and distance to target
        Vector3 dirToTarget = target.transform.position - transform.position;
        float distance = dirToTarget.magnitude;

        if (distance > 0.001f)
        {
            Vector3 dir = dirToTarget.normalized;

            // Clamp distance so it never goes below minDistance
            // and never above the intended delay distance
            float targetDistance = Mathf.Clamp(distance, minDistance, followDelay);

            // Compute target position based on clamped distance
            Vector3 targetPos = target.transform.position - dir * targetDistance;

            // Move smoothly toward it
            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * followSpeed);

            // Rotate to match direction
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            Quaternion targetRot = Quaternion.Euler(0, 0, angle + 180f);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, Time.deltaTime * rotationSpeed);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerStats player = collision.GetComponent<PlayerStats>();
            player.TakeDamage(5);
        }
    }
}
