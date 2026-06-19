using UnityEngine;

public class CutsceneTriggerManager : MonoBehaviour
{
    public static CutsceneTriggerManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void CheckCurrentPosition()
    {
        PlayerMovement player =
            PlayerManager.Instance.Player;

        if (player == null)
            return;

        Collider2D[] hits =
            Physics2D.OverlapCircleAll(
                player.transform.position,
                0.1f);

        foreach (Collider2D hit in hits)
        {
            CutsceneTrigger trigger =
                hit.GetComponent<CutsceneTrigger>();

            if (trigger != null)
            {
                trigger.TryTrigger();
            }
        }
    }
}