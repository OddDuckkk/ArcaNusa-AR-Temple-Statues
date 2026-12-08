
using UnityEngine;
using UnityEngine.SceneManagement;

public class StatuePageManager : MonoBehaviour
{
    // =====================================================
    // Page References
    // =====================================================

    [Header("Page References")]
    [SerializeField] private GameObject statueListPage;
    [SerializeField] private GameObject statueDetailPage;


    // =====================================================
    // UI References
    // =====================================================

    [Header("UI References")]
    [SerializeField] private StatueDetailUI detailUI;
    [SerializeField] private BottomNavigationController bottomNavigation;


    // =====================================================
    // Initialization
    // =====================================================

    private void Start()
    {
        RegisterStatueCards();
    }

    private void RegisterStatueCards()
    {
        if (statueListPage == null)
        {
            Debug.LogError("Statue List Page reference is missing.", this);
            return;
        }

        StatueCardUI[] cards =
            statueListPage.GetComponentsInChildren<StatueCardUI>(true);

        foreach (StatueCardUI card in cards)
        {
            card.SetPageManager(this);
        }

        Debug.Log($"Registered {cards.Length} statue cards.");
    }


    // =====================================================
    // Detail Navigation
    // =====================================================

    public void ShowDetail(StatueData data, string categoryName)
    {
        if (data == null || detailUI == null)
        {
            Debug.LogError("Statue data or Detail UI is missing.", this);
            return;
        }

        detailUI.DisplayStatue(data, categoryName);

        bottomNavigation.ShowStatueDetail();
    }

    public void BackToList()
    {
        bottomNavigation.ShowStatueList();
    }


    // =====================================================
    // AR Navigation
    // =====================================================

    public void OpenAR(StatueData data)
    {
        if (data == null)
            return;

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager instance not found.");
            return;
        }

        GameManager.Instance.SelectStatue(data);

        if (GameManager.Instance.SelectedStatue != data)
            return;

        SceneManager.LoadScene("ARScene");
    }
}
