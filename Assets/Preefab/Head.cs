using UnityEngine;

public class Head : MonoBehaviour
{
    [Header("Sprites (Head, Mouth, etc.)")]
    public SpriteRenderer[] sprites;

    [Header("Hit Flash Settings")]
    public Color hitColor = Color.gray;
    public float flashDuration = 0.1f;

    private float hitTimer;

    void Update()
    {
        // If hit timer is active, count down
        if (hitTimer > 0)
        {
            hitTimer -= Time.deltaTime;

            // Keep sprites gray while hit timer active
            foreach (var s in sprites)
            {
                if (s != null)
                    s.color = hitColor;
            }
        }
        else
        {
            // Return to white after timer expires
            foreach (var s in sprites)
            {
                if (s != null)
                    s.color = Color.white;
            }
        }
    }

    public void Hit()
    {
        // Refresh timer if hit again quickly
        hitTimer = flashDuration;
    }
}
