using UnityEngine;

public class CutsceneTrigger : MonoBehaviour
{
    [SerializeField] private TextAsset cutsceneInk;
    [SerializeField] private bool triggerOnce = true;

    private bool triggered;

    public void TryTrigger()
    {
        if (triggered && triggerOnce)
            return;

        triggered = true;

        CutsceneManager.Instance.PlayCutscene(cutsceneInk);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        TryTrigger();
    }
}