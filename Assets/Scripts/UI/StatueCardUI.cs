
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class StatueCardUI : MonoBehaviour
{
    // =====================================================
    // Statue Data
    // =====================================================

    [Header("Statue Data")]
    [SerializeField] private StatueData statueData;
    [SerializeField] private string categoryName;


    // =====================================================
    // UI References
    // =====================================================

    [Header("UI References")]
    [SerializeField] private Image statueImage;
    [SerializeField] private TMP_Text statueNameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private Button learnMoreButton;
    [SerializeField] private Button viewStatueButton;


    // =====================================================
    // Runtime References
    // =====================================================

    private StatuePageManager pageManager;


    // =====================================================
    // Unity Lifecycle
    // =====================================================

    private void Awake()
    {
        if (learnMoreButton != null)
            learnMoreButton.onClick.AddListener(OpenDetail);

        if (viewStatueButton != null)
            viewStatueButton.onClick.AddListener(OpenAR);
    }

    private void Start()
    {
        UpdateCardUI();
    }

    private void OnDestroy()
    {
        if (learnMoreButton != null)
            learnMoreButton.onClick.RemoveListener(OpenDetail);

        if (viewStatueButton != null)
            viewStatueButton.onClick.RemoveListener(OpenAR);
    }


    // =====================================================
    // Initialization
    // =====================================================

    public void Initialize(
        StatueData data,
        string category,
        StatuePageManager manager)
    {
        statueData = data;
        categoryName = category;
        pageManager = manager;

        UpdateCardUI();
    }


    // =====================================================
    // UI Update
    // =====================================================

    private void UpdateCardUI()
    {
        if (statueData == null)
        {
            Debug.LogError("StatueData is missing.", this);
            return;
        }

        if (statueImage != null)
            statueImage.sprite = statueData.thumbnail;

        if (statueNameText != null)
            statueNameText.text = statueData.statueName;

        if (descriptionText != null)
            descriptionText.text = statueData.description;
    }


    // =====================================================
    // Detail Page
    // =====================================================

    private void OpenDetail()
    {
        if (statueData == null)
        {
            Debug.LogWarning("Cannot open detail: StatueData is missing.", this);
            return;
        }

        if (pageManager == null)
        {
            Debug.LogError("StatuePageManager reference is missing.", this);
            return;
        }

        pageManager.ShowDetail(statueData, categoryName);
    }


    // =====================================================
    // AR Scene
    // =====================================================

    private void OpenAR()
    {
        if (statueData == null)
        {
            Debug.LogWarning("Cannot open AR: StatueData is missing.", this);
            return;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager instance not found.");
            return;
        }

        GameManager.Instance.SelectStatue(statueData);

        if (GameManager.Instance.SelectedStatue != statueData)
            return;

        SceneManager.LoadScene("ARScene");
    }


    // =====================================================
    // Runtime Reference Setter
    // =====================================================

    public void SetPageManager(StatuePageManager manager)
    {
        pageManager = manager;
    }
}
