using TMPro;
using UnityEngine;

public class QuestTrackerUI : MonoBehaviour
{
    [SerializeField]private GameObject root;

    [SerializeField]private TextMeshProUGUI questTitleText;
    [SerializeField]private TextMeshProUGUI questDescText;

    private void Start()
    {
        root.SetActive(false);

        QuestManager.Instance.OnQuestStarted +=
            HandleQuestStarted;

        QuestManager.Instance.OnQuestCompleted +=
            HandleQuestCompleted;
    }

    private void HandleQuestStarted(
        QuestData quest)
    {
        root.SetActive(true);

        questTitleText.text = quest.QuestTitle;
        questDescText.text = quest.Description;
    }

    private void HandleQuestCompleted(
        QuestData quest)
    {
        root.SetActive(false);
    }
}