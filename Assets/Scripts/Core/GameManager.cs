
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public StatueData SelectedStatue { get; private set; }

    private void Awake()
    {
        // Prevent duplicate GameManagers.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Keep GameManager alive between scenes.
        DontDestroyOnLoad(gameObject);
    }

    public void SelectStatue(StatueData statueData)
    {
        if (statueData == null)
        {
            Debug.LogWarning("Cannot select a null statue.");
            return;
        }

        if (statueData.statuePrefab == null)
        {
            Debug.LogWarning(
                $"Statue prefab is missing: {statueData.statueName}"
            );
            return;
        }

        SelectedStatue = statueData;

        Debug.Log($"Selected statue: {SelectedStatue.statueName}");
    }

    public void ClearSelectedStatue()
    {
        SelectedStatue = null;
    }
}
