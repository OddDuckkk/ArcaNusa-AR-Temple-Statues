
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StatueSelectionManager : MonoBehaviour
{
    // =====================================================
    // UI References
    // =====================================================

    [Header("UI References")]
    [SerializeField] private Transform statueListContainer;
    [SerializeField] private Button statueButtonPrefab;

    [SerializeField] private TMP_Text selectedStatueName;
    [SerializeField] private TMP_Text selectedStatueDescription;

    [SerializeField] private Button continueButton;


    // =====================================================
    // Available Statues
    // =====================================================

    [Header("Available Statues")]
    [SerializeField] private List<StatueData> availableStatues = new();


    // =====================================================
    // Runtime Data
    // =====================================================

    private StatueData selectedStatue;


    // =====================================================
    // Unity Lifecycle
    // =====================================================

    private void Start()
    {
        GenerateStatueButtons();

        if (continueButton != null)
        {
            continueButton.interactable = false;
        }

        UpdateSelectedStatueUI();
    }


    // =====================================================
    // Generate Statue Buttons
    // =====================================================

    private void GenerateStatueButtons()
    {
        if (statueListContainer == null || statueButtonPrefab == null)
        {
            Debug.LogError("Statue list container or button prefab is missing.");
            return;
        }

        foreach (StatueData statue in availableStatues)
        {
            if (statue == null)
                continue;

            Button button = Instantiate(
                statueButtonPrefab,
                statueListContainer
            );

            TMP_Text buttonText = button.GetComponentInChildren<TMP_Text>();

            if (buttonText != null)
            {
                buttonText.text = statue.statueName;
            }

            button.onClick.AddListener(() => SelectStatue(statue));
        }
    }


    // =====================================================
    // Statue Selection
    // =====================================================

    private void SelectStatue(StatueData statue)
    {
        if (statue == null)
            return;

        selectedStatue = statue;

        UpdateSelectedStatueUI();

        if (continueButton != null)
        {
            continueButton.interactable = true;
        }

        Debug.Log($"Selected statue: {statue.statueName}");
    }


    // =====================================================
    // Update Selection UI
    // =====================================================

    private void UpdateSelectedStatueUI()
    {
        if (selectedStatue == null)
        {
            if (selectedStatueName != null)
                selectedStatueName.text = "No statue selected";

            if (selectedStatueDescription != null)
                selectedStatueDescription.text = "Select a statue to see its information.";

            return;
        }

        if (selectedStatueName != null)
        {
            selectedStatueName.text = selectedStatue.statueName;
        }

        if (selectedStatueDescription != null)
        {
            selectedStatueDescription.text = selectedStatue.description;
        }
    }


    // =====================================================
    // Scene Navigation
    // =====================================================

    public void OpenARScene()
    {
        if (selectedStatue == null)
        {
            Debug.LogWarning("Please select a statue first.");
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager instance not found.");
            return;
        }

        GameManager.Instance.SelectStatue(selectedStatue);

        SceneManager.LoadScene("ARScene");
    }


    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
