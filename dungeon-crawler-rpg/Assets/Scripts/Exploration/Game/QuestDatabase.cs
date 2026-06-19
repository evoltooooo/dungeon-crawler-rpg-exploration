using System.Collections.Generic;
using UnityEngine;

public class QuestDatabase : MonoBehaviour
{
    public static QuestDatabase Instance;

    [SerializeField]private List<QuestData> quests;

    private Dictionary<string, QuestData>questLookup = new();

    private void Awake()
    {
        Instance = this;

        foreach (QuestData quest in quests)
        {
            questLookup.Add(
                quest.QuestId,
                quest);
        }
    }

    public void StartQuestById(
        string questId)
    {
        if (questLookup.TryGetValue(
            questId,
            out QuestData quest))
        {
            QuestManager.Instance
                .StartQuest(quest);
        }
    }

    public void CompleteQuestById(string questId)
    {
        QuestManager.Instance
            .CompleteQuest(questId);
    }
}