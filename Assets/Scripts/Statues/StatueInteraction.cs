
using UnityEngine;
using UnityEngine.EventSystems;

public class StatueInteraction : MonoBehaviour
{
    // =====================================================
    // Rotation Settings
    // =====================================================

    [Header("Rotation")]
    [SerializeField] private float rotationStep = 15f;


    // =====================================================
    // Scaling Settings
    // =====================================================

    [Header("Scaling")]
    [SerializeField] private float minScale = 0.5f;
    [SerializeField] private float maxScale = 2f;


    // =====================================================
    // Initial Transform
    // =====================================================

    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private Vector3 initialScale;

    private float currentScaleFactor = 1f;
    private float previousPinchDistance;

    
    // =====================================================
    // Unity Lifecycle
    // =====================================================

    private void Start()
    {
        SaveInitialTransform();
    }

    private void Update()
    {
        HandlePinchScaling();
    }


    // =====================================================
    // Initial Transform
    // =====================================================

    private void SaveInitialTransform()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
        initialScale = transform.localScale;
    }


    // =====================================================
    // Rotation
    // =====================================================

    public void RotateLeft()
    {
        transform.Rotate(
            Vector3.up,
            -rotationStep,
            Space.World
        );
    }

    public void RotateRight()
    {
        transform.Rotate(
            Vector3.up,
            rotationStep,
            Space.World
        );
    }


    // =====================================================
    // Scaling
    // =====================================================

    private void HandlePinchScaling()
    {
        if (Input.touchCount != 2)
        {
            previousPinchDistance = 0f;
            return;
        }

        Touch touch0 = Input.GetTouch(0);
        Touch touch1 = Input.GetTouch(1);

        if (IsTouchOverUI(touch0.fingerId) ||
            IsTouchOverUI(touch1.fingerId))
        {
            previousPinchDistance = 0f;
            return;
        }

        float currentDistance = Vector2.Distance(
            touch0.position,
            touch1.position
        );

        if (previousPinchDistance <= 0f)
        {
            previousPinchDistance = currentDistance;
            return;
        }

        float scaleChange = currentDistance / previousPinchDistance;

        currentScaleFactor = Mathf.Clamp(
            currentScaleFactor * scaleChange,
            minScale,
            maxScale
        );

        transform.localScale = initialScale * currentScaleFactor;

        previousPinchDistance = currentDistance;
    }


    // =====================================================
    // Reset
    // =====================================================

    public void ResetTransform()
    {
        transform.SetPositionAndRotation(
            initialPosition,
            initialRotation
        );

        transform.localScale = initialScale;

        currentScaleFactor = 1f;
        previousPinchDistance = 0f;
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
