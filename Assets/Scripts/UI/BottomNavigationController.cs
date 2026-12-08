
using UnityEngine;

public class BottomNavigationController : MonoBehaviour
{
    // =====================================================
    // Navigation Buttons
    // =====================================================

    [Header("Navigation Buttons")]
    [SerializeField] private NavigationButtonUI aboutUsButton;
    [SerializeField] private NavigationButtonUI statueListButton;
    [SerializeField] private NavigationButtonUI exitButton;


    // =====================================================
    // Page References
    // =====================================================

    [Header("Pages")]
    [SerializeField] private GameObject aboutUsPage;
    [SerializeField] private GameObject statueListPage;
    [SerializeField] private GameObject statueDetailPage;


    // =====================================================
    // Unity Lifecycle
    // =====================================================

    private void Start()
    {
        if (!ValidateReferences())
            return;

        RegisterButtonListeners();

        // Set initial page.
        ShowStatueList();
    }

    private void OnDestroy()
    {
        RemoveButtonListeners();
    }


    // =====================================================
    // Initialization
    // =====================================================

    private bool ValidateReferences()
    {
        bool isValid = true;

        if (aboutUsButton == null)
        {
            Debug.LogError("About Us Button reference is missing.", this);
            isValid = false;
        }

        if (statueListButton == null)
        {
            Debug.LogError("Statue List Button reference is missing.", this);
            isValid = false;
        }

        if (exitButton == null)
        {
            Debug.LogError("Exit Button reference is missing.", this);
            isValid = false;
        }

        if (aboutUsPage == null)
        {
            Debug.LogError("About Us Page reference is missing.", this);
            isValid = false;
        }

        if (statueListPage == null)
        {
            Debug.LogError("Statue List Page reference is missing.", this);
            isValid = false;
        }

        if (statueDetailPage == null)
        {
            Debug.LogError("Statue Detail Page reference is missing.", this);
            isValid = false;
        }

        if (isValid)
        {
            if (aboutUsButton.Button == null ||
                statueListButton.Button == null ||
                exitButton.Button == null)
            {
                Debug.LogError(
                    "One or more NavigationButtonUI components have missing Button references.",
                    this
                );

                isValid = false;
            }
        }

        return isValid;
    }


    // =====================================================
    // Button Listeners
    // =====================================================

    private void RegisterButtonListeners()
    {
        aboutUsButton.Button.onClick.AddListener(ShowAboutUs);
        statueListButton.Button.onClick.AddListener(ShowStatueList);
        exitButton.Button.onClick.AddListener(ExitApplication);
    }

    private void RemoveButtonListeners()
    {
        if (aboutUsButton != null && aboutUsButton.Button != null)
            aboutUsButton.Button.onClick.RemoveListener(ShowAboutUs);

        if (statueListButton != null && statueListButton.Button != null)
            statueListButton.Button.onClick.RemoveListener(ShowStatueList);

        if (exitButton != null && exitButton.Button != null)
            exitButton.Button.onClick.RemoveListener(ExitApplication);
    }


    // =====================================================
    // Page Navigation
    // =====================================================

    public void ShowAboutUs()
    {
        aboutUsPage.SetActive(true);
        statueListPage.SetActive(false);
        statueDetailPage.SetActive(false);

        UpdateNavigationState(aboutUsButton);
    }

    public void ShowStatueList()
    {
        aboutUsPage.SetActive(false);
        statueListPage.SetActive(true);
        statueDetailPage.SetActive(false);

        UpdateNavigationState(statueListButton);
    }

    public void ShowStatueDetail()
    {
        aboutUsPage.SetActive(false);
        statueListPage.SetActive(false);
        statueDetailPage.SetActive(true);

        // Keep Statue List selected in bottom navigation.
        UpdateNavigationState(statueListButton);
    }

    private void UpdateNavigationState(NavigationButtonUI activeButton)
    {
        aboutUsButton.SetActiveState(activeButton == aboutUsButton);
        statueListButton.SetActiveState(activeButton == statueListButton);
        exitButton.SetActiveState(false);
    }


    // =====================================================
    // Application
    // =====================================================

    private void ExitApplication()
    {
        Debug.Log("Exiting application...");
        Application.Quit();
    }
}
