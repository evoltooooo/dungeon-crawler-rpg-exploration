using UnityEngine;

public class OpeningCutscene : MonoBehaviour
{
    [SerializeField]
    private TextAsset introCutscene;

    private void Start()
    {
        CutsceneManager.Instance.PlayCutscene(
            introCutscene);
    }
}