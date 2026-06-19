using UnityEngine;

public class CutsceneManager : MonoBehaviour
{
    public static CutsceneManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void PlayCutscene(TextAsset ink)
    {
        GameManager.Instance.SetState(GameState.Cutscene);

        DialogueManager.Instance.StartCutscene(ink);
    }
}