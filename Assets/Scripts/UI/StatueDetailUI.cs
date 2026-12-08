
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StatueDetailUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button backButton;
    [SerializeField] private Image statueImage;
    [SerializeField] private TMP_Text categoryLabel;
    [SerializeField] private TMP_Text statueName;
    [SerializeField] private TMP_Text shortDescription;
    [SerializeField] private TMP_Text historyDescription;
    [SerializeField] private TMP_Text culturalDescription;
    [SerializeField] private Button viewStatueButton;

    [Header("Page Manager")]
    [SerializeField] private StatuePageManager pageManager;

    private StatueData currentStatue;

    private void Awake()
    {
        backButton.onClick.AddListener(BackToList);
        viewStatueButton.onClick.AddListener(ViewStatue);
    }

    private void OnDestroy()
    {
        if (backButton != null)
            backButton.onClick.RemoveListener(BackToList);

        if (viewStatueButton != null)
            viewStatueButton.onClick.RemoveListener(ViewStatue);
    }

    public void DisplayStatue(StatueData data, string categoryName)
    {
        if (data == null)
            return;

        currentStatue = data;

        statueImage.sprite = data.thumbnail;
        categoryLabel.text = categoryName;
        statueName.text = data.statueName;
        shortDescription.text = data.description;
        historyDescription.text = data.history;
        culturalDescription.text = data.culturalSignificance;
    }

    private void BackToList()
    {
        pageManager.BackToList();
    }

    private void ViewStatue()
    {
        if (currentStatue == null)
            return;

        pageManager.OpenAR(currentStatue);
    }
}
