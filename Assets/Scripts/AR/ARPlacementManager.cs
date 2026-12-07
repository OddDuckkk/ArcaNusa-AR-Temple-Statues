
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

    [Header("UI References")]
    [SerializeField] private ARUIController uiController;


    // =====================================================
    // Placement Settings
    // =====================================================

    [Header("Placement")]
    [SerializeField] private Transform placedObjectParent;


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

        if (selectedStatue == null)
        {
            Debug.LogError("No statue has been selected.");
            return;
        }

        if (selectedStatue.statuePrefab == null)
        {
            Debug.LogError("Selected statue does not have a prefab assigned.");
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

        if (placedObjectParent == null)
        {
            Debug.LogError("Placed Object Parent reference is missing.");
            return;
        }

        placedObject = Instantiate(
            selectedPrefab,
            hitPose.position,
            hitPose.rotation,
            placedObjectParent
        );

        StatueInteraction interaction =
            placedObject.GetComponent<StatueInteraction>();

        if (interaction == null)
        {
            Debug.LogWarning(
                "StatueInteraction component was not found on the spawned statue."
            );
        }
        else if (uiController != null)
        {
            uiController.SetCurrentStatue(interaction);
        }

        Debug.Log("Statue automatically placed.");
    }


    // =====================================================
    // Touch Input
    // =====================================================

    private void HandleTouchInput()
    {
        // Reserve two-finger gestures for scaling.
        if (Input.touchCount > 1)
        {
            isDragging = false;
            return;
        }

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
        if (placedObject == null)
            return;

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

        if (raycastManager == null)
        {
            Debug.LogError("ARRaycastManager reference is missing.");
            return false;
        }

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
