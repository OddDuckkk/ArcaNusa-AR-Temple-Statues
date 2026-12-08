
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NavigationButtonUI : MonoBehaviour
{
    [Header("Button References")]
    [SerializeField] private Button button;
    [SerializeField] private GameObject activeBackground;
    [SerializeField] private GameObject activeIndicator;
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text labelText;

    [Header("Active Colors")]
    [SerializeField] private Color activeIconColor =
        new Color32(7, 155, 40, 255);

    [SerializeField] private Color activeLabelColor =
        new Color32(51, 51, 51, 255);

    [Header("Inactive Colors")]
    [SerializeField] private Color inactiveIconColor =
        new Color32(119, 119, 119, 255);

    [SerializeField] private Color inactiveLabelColor =
        new Color32(119, 119, 119, 255);

    public Button Button => button;

    private void Reset()
    {
        button = GetComponent<Button>();
    }

    public void SetActiveState(bool isActive)
    {
        if (activeBackground != null)
            activeBackground.SetActive(isActive);

        if (activeIndicator != null)
            activeIndicator.SetActive(isActive);

        if (iconImage != null)
            iconImage.color = isActive
                ? activeIconColor
                : inactiveIconColor;

        if (labelText != null)
            labelText.color = isActive
                ? activeLabelColor
                : inactiveLabelColor;
    }
}
