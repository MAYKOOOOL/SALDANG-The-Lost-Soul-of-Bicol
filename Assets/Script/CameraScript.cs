using UnityEngine;

public class CameraScript : MonoBehaviour
{
    [Header("Target to Follow")]
    public Transform target;

    [Header("Follow Settings")]
    public float smoothSpeed = 5f; // higher = snappier
    public Vector3 offset = new Vector3(0, 0, -10f);

    [Header("Zoom Settings")]
    public float zoomSpeed = 2f; // how fast the camera zooms
    private float targetSize;
    private Camera cam;

    [Header("Shake Settings")]
    public float shakeMagnitude = 0.2f;
    public float shakeDuration = 0.3f;
    private float shakeTimer = 0f;
    private Vector3 initialCamLocalPos;
    private Vector3 shakeOffset;

    // --- Target switching ---
    private Transform mainTarget;
    private float holdTimer = 0f;
    private bool isTemporaryTarget = false;

    void Start()
    {
        target = FindAnyObjectByType<PlayerStats>()?.transform;
        cam = GetComponentInChildren<Camera>();
        if (cam == null)
        {
            Debug.LogError("CameraScript: No Camera found in children!");
            enabled = false;
            return;
        }

        targetSize = cam.orthographicSize;
        initialCamLocalPos = cam.transform.localPosition;

        // Save the initial target (likely the player)
        mainTarget = target;
    }

    private void FixedUpdate()
    {
        if(target == null)
        {
           target = FindAnyObjectByType<PlayerStats>()?.transform;
        }

        HandleTargetFollow();
        HandleZoom();
        HandleShake();
        HandleReturnToMain();
    }

    private void HandleTargetFollow()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;
    }

    private void HandleZoom()
    {
        if (Mathf.Abs(cam.orthographicSize - targetSize) > 0.01f)
        {
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetSize, zoomSpeed * Time.deltaTime);
        }
    }

    private void HandleShake()
    {
        if (shakeTimer > 0)
        {
            shakeTimer -= Time.deltaTime;
            float shakeProgress = shakeTimer / shakeDuration;
            float currentMagnitude = shakeMagnitude * shakeProgress;

            shakeOffset = new Vector3(
                Random.Range(-1f, 1f) * currentMagnitude,
                Random.Range(-1f, 1f) * currentMagnitude,
                0f
            );

            cam.transform.localPosition = initialCamLocalPos + shakeOffset;
        }
        else
        {
            cam.transform.localPosition = initialCamLocalPos;
        }
    }

    private void HandleReturnToMain()
    {
        if (isTemporaryTarget)
        {
            holdTimer -= Time.deltaTime;
            if (holdTimer <= 0f)
            {
                target = mainTarget;
                isTemporaryTarget = false;
            }
        }
    }

    /// <summary>
    /// Instantly change camera target and stay for given duration, then return to player.
    /// </summary>
    public void ChangeTarget(Transform newTarget)
    {
        if (newTarget == null || newTarget == target) return;
        target = newTarget;
    }

    public void UpdateCameraSize(float size)
    {
        targetSize = size;
    }

    public void ShakeCamera(float duration = -1f, float magnitude = -1f)
    {
        shakeDuration = (duration > 0f) ? duration : shakeDuration;
        shakeMagnitude = (magnitude > 0f) ? magnitude : shakeMagnitude;
        shakeTimer = shakeDuration;
    }
}
    