using Ink.Runtime;
using UnityEngine;

public class InkGlobalsManager : MonoBehaviour
{
    public static InkGlobalsManager Instance;

    [SerializeField] private TextAsset globalsJSON;

    private Story globalsStory;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        globalsStory = new Story(globalsJSON.text);
    }

    public void SyncVariables(Story targetStory)
    {
        foreach (var variableName in globalsStory.variablesState)
        {
            targetStory.variablesState[variableName] =
                globalsStory.variablesState[variableName];
        }
    }

    public void SaveVariables(Story sourceStory)
    {
        foreach (var variableName in sourceStory.variablesState)
        {
            globalsStory.variablesState[variableName] =
                sourceStory.variablesState[variableName];
        }
    }
}