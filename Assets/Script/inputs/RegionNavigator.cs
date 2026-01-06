using UnityEngine;
using System.Collections.Generic;

public class RegionNavigator : MonoBehaviour
{
    [Header("Region Snap Points")]
    [Tooltip("List of Transforms for each region's camera position.")]
    public List<Transform> snapPoints;

    [Header("Region Name UI GameObjects")]
    [Tooltip("List of the TextMeshPro GameObjects for each region. Order MUST match snapPoints.")]
    public List<GameObject> regionNameGameObjects; // **<-- NEW: List of GameObjects**

    [Header("Navigation Settings")]
    [Tooltip("Speed of smooth snap transition.")]
    public float snapSpeed = 5f;
    [Tooltip("The initial index of the region to start at.")]
    public int startIndex = 0;

    private int _currentRegionIndex = 0;
    private bool _snapping = false;

    private void Awake()
    {
        // Set the camera to the starting position immediately and update the text
        if (snapPoints != null && snapPoints.Count > 0)
        {
            _currentRegionIndex = Mathf.Clamp(startIndex, 0, snapPoints.Count - 1);
            transform.position = snapPoints[_currentRegionIndex].position;
            transform.SetParent(snapPoints[_currentRegionIndex]);

            // **Initial UI update**
            UpdateRegionNameUI();
        }
    }

    private void LateUpdate()
    {
        if (_snapping)
        {
            Transform targetPoint = snapPoints[_currentRegionIndex];

            // Smoothly move camera toward the target snap point
            transform.position = Vector3.Lerp(
                transform.position,
                targetPoint.position,
                Time.deltaTime * snapSpeed
            );

            // Check if we are close enough to stop snapping
            if (Vector3.Distance(transform.position, targetPoint.position) < 0.05f)
            {
                transform.position = targetPoint.position;
                transform.SetParent(targetPoint);
                _snapping = false;

                // **Final UI update after the snap is complete**
                UpdateRegionNameUI();
            }
        }
    }

    public void GoToNextRegion()
    {
        if (_currentRegionIndex < snapPoints.Count - 1)
        {
            _currentRegionIndex++;
            StartSnap();
        }
    }

    public void GoToPreviousRegion()
    {
        if (_currentRegionIndex > 0)
        {
            _currentRegionIndex--;
            StartSnap();
        }
    }

    private void StartSnap()
    {
        if (snapPoints == null || snapPoints.Count == 0) return;

        transform.SetParent(null);
        _snapping = true;

        // **Optional: Update UI immediately when navigation starts (pre-snap)**
        // This gives a quick feedback response, but you may prefer to wait until the snap finishes.
        // UpdateRegionNameUI(); 
    }

    /// <summary>
    /// Activates the GameObject for the current region and deactivates all others.
    /// </summary>
    private void UpdateRegionNameUI()
    {
        if (regionNameGameObjects == null || regionNameGameObjects.Count == 0) return;

        for (int i = 0; i < regionNameGameObjects.Count; i++)
        {
            // Ensure the list item exists before trying to access it
            if (regionNameGameObjects[i] != null)
            {
                // Activate only the one matching the current index, deactivate all others
                bool shouldBeActive = (i == _currentRegionIndex);
                regionNameGameObjects[i].SetActive(shouldBeActive);
            }
        }
    }
}