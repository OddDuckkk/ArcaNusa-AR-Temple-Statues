
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StatueSelectionManager : MonoBehaviour
{
    [Header("Available Statues")]
    [SerializeField] private List<StatueData> availableStatues = new();

    private StatueData selectedStatue;

    public StatueData SelectedStatue => selectedStatue;

    public void SelectStatue(int index)
    {
        if (index < 0 || index >= availableStatues.Count)
        {
            Debug.LogWarning("Invalid statue index.");
            return;
        }

        StatueData statue = availableStatues[index];

        if (statue == null || statue.statuePrefab == null)
        {
            Debug.LogWarning("Statue data or prefab is missing.");
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager instance not found.");
            return;
        }

        selectedStatue = statue;

        GameManager.Instance.SelectStatue(statue);

        Debug.Log($"Selected statue: {statue.statueName}");
    }

    public void OpenARScene()
    {
        if (selectedStatue == null)
        {
            Debug.LogWarning("Please select a statue first.");
            return;
        }

        SceneManager.LoadScene("ARScene");
    }
}
