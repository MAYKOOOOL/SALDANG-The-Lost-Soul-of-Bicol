using UnityEngine;
using UnityEngine.InputSystem;

public class Rotation : MonoBehaviour
{
    private Camera mainCamera;
    private Vector2 mousePosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;

    }

    public void OnLook(InputAction.CallbackContext context)
    {
        mousePosition = context.ReadValue<Vector2>();
    }

    // Update is called once per frame
    void Update()
    {
        RotateTowardMouse();
    }

    void RotateTowardMouse()
    {
        // Convert mouse position from screen space to world space
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, 0f));

        // Calculate direction from sword to mouse
        Vector3 direction = mouseWorldPos - transform.position;
        direction.z = 0f; // keep rotation in 2D plane

        // Compute the angle
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Apply rotation (adjust offset if sprite faces the wrong way)
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}
