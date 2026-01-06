using UnityEngine;

public class BoomerangProjectile : Projectile
{
    private Vector3 originPosition;
    private int level;
    private bool returning = false;
    private bool staying = false;
    private float currentSpeed;
    private float lifetimeTimer;
    private float stayTimer;

    [Header("Boomerang Settings")]
    public float returnSpeedMultiplier = 1.3f;
    public float stayDuration = 0.8f; // how long it stays spinning before returning
    public Transform rotatingChild;
    public float rotationSpeed = 720f;

    [Header("Special Behavior")]
    public bool canStay = false; // whether boomerang can hover/spin before returning

    protected override void Awake()
    {
        if (rotatingChild == null && transform.childCount > 0)
            rotatingChild = transform.GetChild(0);

        base.Awake();
    }

    public void Setup(float speed, float dmg, float dur, Vector3 origin, int lvl, bool stay = false)
    {
        base.Setup(Vector3.right, speed, dmg, dur);

        originPosition = origin;
        level = lvl;
        currentSpeed = speed;
        canStay = stay;
        lifetimeTimer = 0f;
        stayTimer = stayDuration;

        // start moving forward
        rb.linearVelocity = transform.right * (level < 10 ? speed * 0.8f : speed);
    }

    private void Update()
    {
        lifetimeTimer += Time.deltaTime;

        // Rotate the visual
        if (rotatingChild != null)
            rotatingChild.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);

        // half-duration check (decide to return or stay)
        if (!returning && lifetimeTimer >= duration * 0.5f)
        {
            if (canStay)
            {
                staying = true;
                rb.linearVelocity = Vector2.zero; // stop movement
            }
            else
            {
                returning = true; // go back immediately
            }
        }

        // ⏳ Stay spinning logic
        if (staying)
        {
            stayTimer -= Time.deltaTime;
            if (stayTimer <= 0)
            {
                staying = false;
                returning = true; // after staying, start returning
            }
            return;
        }

        //Returning phase
        if (returning)
        {
            Vector2 dir = (originPosition - transform.position).normalized;
            float spd = currentSpeed * (level >= 10 ? returnSpeedMultiplier * 1.2f : returnSpeedMultiplier);
            rb.linearVelocity = dir * spd;

            // once it reaches back, destroy
            if (Vector2.Distance(transform.position, originPosition) <= 0.25f)
            {
                Destroy(gameObject);
            }
        }
    }
}
