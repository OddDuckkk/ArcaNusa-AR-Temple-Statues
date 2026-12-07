
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARPlacementManager : MonoBehaviour
{
    // =====================================================
    // AR References
    // =====================================================

    [Header("AR References")]
    [SerializeField] private ARRaycastManager raycastManager;


    // =====================================================
    // Placement Settings
    // =====================================================

    [Header("Placement")]
    [SerializeField] private Transform placedObjectParent;
    [SerializeField] private float placementDistance = 2f;


    // =====================================================
    // Runtime Data
    // =====================================================

    private GameObject selectedPrefab;
    private GameObject placedObject;

    private bool isDragging;

    private static readonly List<ARRaycastHit> raycastHits = new();


    // =====================================================
    // Unity Lifecycle
    // =====================================================

    private void Start()
    {
        LoadSelectedStatue();
    }

    private void Update()
    {
        // Automatically spawn the statue when a plane
        // is detected near the center of the screen.
        if (placedObject == null)
        {
            TryAutoPlaceStatue();
            return;
        }

        HandleTouchInput();
    }


    // =====================================================
    // Statue Selection
    // =====================================================

    private void LoadSelectedStatue()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager instance not found.");
            return;
        }

        StatueData selectedStatue = GameManager.Instance.SelectedStatue;

        if (selectedStatue == null || selectedStatue.statuePrefab == null)
        {
            Debug.LogError("No statue has been selected.");
            return;
        }

        selectedPrefab = selectedStatue.statuePrefab;

        Debug.Log($"Loaded statue: {selectedStatue.statueName}");
    }


    // =====================================================
    // Automatic Placement
    // =====================================================

    private void TryAutoPlaceStatue()
    {
        if (selectedPrefab == null)
            return;

        Vector2 screenCenter = new Vector2(
            Screen.width * 0.5f,
            Screen.height * 0.5f
        );

        if (!TryGetPlacementPose(screenCenter, out Pose hitPose))
            return;

        placedObject = Instantiate(
            selectedPrefab,
            hitPose.position,
            hitPose.rotation,
            placedObjectParent
        );

        Debug.Log("Statue automatically placed.");
    }


    // =====================================================
    // Touch Input
    // =====================================================

    private void HandleTouchInput()
    {
        if (Input.touchCount == 0)
        {
            isDragging = false;
            return;
        }

        Touch touch = Input.GetTouch(0);

        switch (touch.phase)
        {
            case TouchPhase.Began:

                if (IsTouchOverUI(touch.fingerId))
                    return;

                isDragging = true;

                MoveStatue(touch.position);

                break;

            case TouchPhase.Moved:

                if (isDragging)
                    MoveStatue(touch.position);

                break;

            case TouchPhase.Ended:
            case TouchPhase.Canceled:

                isDragging = false;

                break;
        }
    }


    // =====================================================
    // Statue Movement
    // =====================================================

    private void MoveStatue(Vector2 screenPosition)
    {
        if (!TryGetPlacementPose(screenPosition, out Pose hitPose))
            return;

        placedObject.transform.position = hitPose.position;
    }


    // =====================================================
    // AR Raycasting
    // =====================================================

    private bool TryGetPlacementPose(Vector2 screenPosition, out Pose hitPose)
    {
        hitPose = default;

        bool hitDetected = raycastManager.Raycast(
            screenPosition,
            raycastHits,
            TrackableType.PlaneWithinPolygon
        );

        if (!hitDetected)
            return false;

        hitPose = raycastHits[0].pose;

        return true;
    }


    // =====================================================
    // UI Interaction
    // =====================================================

    private bool IsTouchOverUI(int fingerId)
    {
        return EventSystem.current != null &&
               EventSystem.current.IsPointerOverGameObject(fingerId);
    }
}
