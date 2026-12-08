
using UnityEngine;
using UnityEngine.UI;

public class CategoryDropdown : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button categoryButton;
    [SerializeField] private GameObject contentContainer;
    [SerializeField] private RectTransform arrowIcon;

    [Header("Settings")]
    [SerializeField] private float expandedRotation = 180f;

    private bool isExpanded = false;

    private void Awake()
    {
        categoryButton.onClick.AddListener(ToggleDropdown);
    }

    private void Start()
    {
        SetDropdownState(false);
    }

    private void OnDestroy()
    {
        if (categoryButton != null)
            categoryButton.onClick.RemoveListener(ToggleDropdown);
    }

    private void ToggleDropdown()
    {
        SetDropdownState(!isExpanded);
    }

    private void SetDropdownState(bool expanded)
    {
        isExpanded = expanded;

        contentContainer.SetActive(isExpanded);

        if (arrowIcon != null)
        {
            float rotation = isExpanded ? expandedRotation : 0f;
            arrowIcon.localRotation = Quaternion.Euler(0f, 0f, rotation);
        }
    }
}
