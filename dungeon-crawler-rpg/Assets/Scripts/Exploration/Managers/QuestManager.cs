using System;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    private QuestData activeQuest;

    public QuestData ActiveQuest => activeQuest;

    public event Action<QuestData> OnQuestStarted;
    public event Action<QuestData> OnQuestCompleted;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    public void StartQuest(QuestData quest)
    {
        if (quest == null)
            return;

        activeQuest = quest;

        Debug.Log(
            $"QUEST STARTED: {quest.QuestTitle}");

        OnQuestStarted?.Invoke(quest);
    }

    public void CompleteQuest(string questId)
    {
        if (activeQuest == null)
            return;

        if (activeQuest.QuestId != questId)
            return;

        EventFlagManager.Instance.SetFlag(
            $"quest_completed_{questId}");

        OnQuestCompleted?.Invoke(activeQuest);

        activeQuest = null;
    }

    public bool HasActiveQuest(string questId)
    {
        return activeQuest != null &&
            activeQuest.QuestId == questId;
    }

    public bool HasCompletedQuest(string questId)
    {
        return EventFlagManager.Instance.GetFlag(
            $"quest_completed_{questId}");
    }
}