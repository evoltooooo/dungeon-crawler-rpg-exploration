using UnityEngine;

public class QuestDebugStarter : MonoBehaviour
{
    [SerializeField]
    private QuestData quest;

    private void Start()
    {
        QuestManager.Instance.StartQuest(
            quest);
    }
}