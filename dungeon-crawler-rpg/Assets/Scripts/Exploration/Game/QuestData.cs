using UnityEngine;

[CreateAssetMenu(menuName = "RPG/Quest Data")]
public class QuestData : ScriptableObject
{
    [SerializeField] private string questId;

    [SerializeField] private string questTitle;

    [TextArea]
    [SerializeField] private string description;

    public string QuestId => questId;
    public string QuestTitle => questTitle;
    public string Description => description;
}